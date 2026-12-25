using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static StorageExplorer.Helper.AzureConnection;

namespace StorageExplorer.Helper
{

    public class StorageConnections
    {
        private List<IStorageConnection> _Connections = null;

        public class ConnectionConverter : JsonConverter
        {
            public override bool CanConvert(Type objectType)
            {
                return objectType == typeof(IStorageConnection);
            }

            public override bool CanWrite { get { return false; } }

            public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
            {
                var token = JToken.Load(reader);
                var typeToken = token["Type"];
                if (typeToken == null)
                    throw new InvalidOperationException("invalid object");
                Type actualType = null;
                

                actualType = Type.GetType($"StorageExplorer.Helper.{typeToken.ToString()}");

                if (existingValue == null || existingValue.GetType() != actualType)
                {
                    var contract = serializer.ContractResolver.ResolveContract(actualType);
                    existingValue = contract.DefaultCreator();
                }
                using (var subReader = token.CreateReader())
                {
                    // Using "populate" avoids infinite recursion.
                    serializer.Populate(subReader, existingValue);
                }
                return existingValue;
            }

            public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
            {
                throw new NotImplementedException();
            }
        }

        public delegate void ChangeDelegate (bool load);
        public event ChangeDelegate Change;
        public delegate void SaveDelegate();
        public event SaveDelegate NeedToSave;

        public void OnChange(bool load)
        {
            if (Change != null) Change(load);
        }
        public void OnNeedToSave()
        {
            if (NeedToSave != null) NeedToSave();
        }

        public void Import(string json)
        {
            IStorageConnection[] conf = null;
            var converter = new ConnectionConverter();

            conf = JsonConvert.DeserializeObject<IStorageConnection[]>(json, converter);

            foreach (var conn in conf)
            {
                var existConnection = _Connections.FindIndex(0,c => c.Name == conn.Name);
                if (existConnection >=0)
                {
                    conn.Id = _Connections[existConnection].Id;
                    _Connections[existConnection] = conn;
                }
                else
                {
                    conn.Id = MaxId + 1;
                    _Connections.Add(conn);
                    
                }
            }
            
            OnNeedToSave();
        }

        public void Export(string path)
        {
            File.WriteAllText(path, Newtonsoft.Json.JsonConvert.SerializeObject(_Connections));
        }

        public void Load(string json)
        {
            IStorageConnection[] conf = null;
            _Connections = new List<IStorageConnection>();

            var converter = new ConnectionConverter();
           
            try
            {
                int maxId = 0;
                bool toSave = false;

                if (json != "") // Have at least one connection defined
                {

                    conf = JsonConvert.DeserializeObject<IStorageConnection[]>(json, converter);
                    foreach (var conn in conf)
                    {
                        _Connections.Add(conn);
                        if (conn.Id > maxId) maxId = conn.Id;
                    }
                    maxId++;
                    foreach (var c in _Connections)
                    {
                        if (c.Id == 0)
                        {
                            c.Id = maxId;
                            toSave = true;
                        }
                        maxId++;
                    }
                    if (toSave) OnNeedToSave();
                }
                else
                    toSave = true;
                try
                {
                    _Connections.Sort(delegate (IStorageConnection x, IStorageConnection y)
                    {
                        return x.DisplayName.CompareTo(y.DisplayName);
                    });
                }
                catch(Exception ex)
                {
                    var e = ex;
                }

                OnChange(true);
            }
            catch (Exception jerr)
            {
                throw new IOException($"Error reading Json : {jerr.Message}", jerr);
            }
        }
        

       
       
        public string GetConfig()
        {
            var jsonSetting = new JsonSerializerSettings()
            {
                Formatting = Formatting.Indented,
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore

            };
            string content = Newtonsoft.Json.JsonConvert.SerializeObject(this.Connections, jsonSetting);

            return content;
        }

        private int MaxId 
        {  
            get
            {
                if (_Connections == null || _Connections.Count==0) return 0;
                return _Connections.Max(x => x.Id);
            }
        }

        public void Add(IStorageConnection connection)
        {
            connection.Id = MaxId+1;
            _Connections.Add(connection);
            OnNeedToSave();
            OnChange(false);
        }

        public void Update(IStorageConnection connection)
        {
            if (connection.Id<=0) connection.Id = MaxId + 1;
            OnNeedToSave();
            OnChange(false);
        }

        public void Remove(IStorageConnection connection)
        {
            _Connections.Remove(connection);
            OnNeedToSave();
            OnChange(false);
        }
        public IStorageConnection[] Connections { get {  return _Connections.ToArray(); } }
    }
}
