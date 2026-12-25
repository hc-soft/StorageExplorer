using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StorageExplorer
{
    /// <summary>
    /// Class to manage azure AD parameters for API Call (Token)
    /// </summary>
    public class AzureApiParameters
    {
        /// <summary>
        /// Parameters list
        /// </summary>
        private static Dictionary<string, AzureApiParameters> _List = new Dictionary<string, AzureApiParameters>();

        /// <summary>
        /// Default constructor
        /// </summary>
        public AzureApiParameters()
        {
            RedirectUri = "https://mgmt.azurewebsites.net/.auth/login/done";
            Scopes = null; // new string[] { "user.read", "user_impersonation" };
            Token = "";
        }
        /// <summary>
        /// Token END Point
        /// (ex:https://login.windows.net/{tenantId}/oauth2/token)
        /// </summary>
        /// <example>https://login.windows.net/{tenantId}/oauth2/token</example>
        public string Authority { get; set; }
        /// <summary>
        /// WebAPI App Id
        /// </summary>
        public string Resource { get; set; }
        /// <summary>
        /// Client ID (App Client)
        /// </summary>
        public string ClientId { get; set; }
        /// <summary>
        /// Redirect URL
        /// </summary>
        /// <example>.azurewebsites.net/.auth/login/done</example>
        public string RedirectUri { get; set; }
        /// <summary>
        /// URL of API
        /// </summary>
        /// <example>xxx.azurewebsites.net/api</example>
        public string APIUrl { get; set; }
        /// <summary>
        /// Tenant ID (subscription)
        /// </summary>
        public string Tenant { get; set; }
        /// <summary>
        /// Client Secret
        /// </summary>
        public string ClientSecret { get; set; }
        /// <summary>
        /// Scope list
        /// </summary>
        /// <example>{ClientId}/.default</example>
        public string[] Scopes { get; set; }
        /// <summary>
        /// External token
        /// </summary>
        public string Token { get; set; }
        /// <summary>
        /// Create object from Json string
        /// </summary>
        /// <param name="json">json string
        /// { "Tenant": "...",
        ///   "ClientId": "...",
        ///   "ClientSecret": "...",
        ///   "Authority": "https://login.microsoftonline.com/{tenantId}",
        ///   "Scopes": [ ".../.default" ],
        ///   "Resource":"00000000-0000-0000-0000-000000000000",
        ///   "RedirectUri":"https://login.microsoftonline.com/common/oauth2/nativeclient" 
        /// }
        /// </param>
        /// <returns>AzureADParameters object</returns>
        public static AzureApiParameters Create(string json)
        {
            string jsonContent = json;
            string fileName = System.IO.Path.GetFullPath(json);
            if (System.IO.File.Exists(fileName))
            {
                jsonContent = System.IO.File.ReadAllText(json);
            }
            return Newtonsoft.Json.JsonConvert.DeserializeObject<AzureApiParameters>(jsonContent);
        }
        /// <summary>
        /// Load dictionary of Azure AD parameters from json string
        /// </summary>
        /// <param name="json">Dictionary&lt;string,AzureADParameters&gt; Json string</param>
        /// <returns>Dictionary&lt;string,AzureADParameters&gt;</returns>
        /// <example>
        /// { "name1": {
        ///         "Tenant": "...",
        ///         "ClientId": "...",
        ///         "ClientSecret": "...",
        ///         "Authority": "https://login.microsoftonline.com/{tenantId}",
        ///         "Scopes": [ ".../.default" ],
        ///         "Resource":"00000000-0000-0000-0000-000000000000",
        ///         "RedirectUri":"https://login.microsoftonline.com/common/oauth2/nativeclient" },
        ///         { ... }
        /// }
        /// </example>
        public static Dictionary<string, AzureApiParameters> LoadListFromJson(string json)
        {

            _List = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, AzureApiParameters>>(json);
            return _List;
        }

        /// <summary>
        /// Load dictionary of Azure AD parameters from file (json format)
        /// </summary>
        /// <param name="filename">Filename containing Json Dictionary&lt;string,AzureADParameters&gt; Json string</param>
        /// <returns>Dictionary&lt;string,AzureADParameters&gt;</returns>
        /// <example>File format
        /// { "name1": {
        ///         "Tenant": "...",
        ///         "ClientId": "...",
        ///         "ClientSecret": "...",
        ///         "Authority": "https://login.microsoftonline.com/{tenantId}",
        ///         "Scopes": [ ".../.default" ],
        ///         "Resource":"00000000-0000-0000-0000-000000000000",
        ///         "RedirectUri":"https://login.microsoftonline.com/common/oauth2/nativeclient" },
        ///         { ... }
        /// }
        /// </example>
        public static Dictionary<string, AzureApiParameters> LoadListFromFile(string filename)
        {

            string fileName = System.IO.Path.GetFullPath(filename);
            if (System.IO.File.Exists(fileName))
            {
                var jsonContent = System.IO.File.ReadAllText(filename);
                _List = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, AzureApiParameters>>(jsonContent);
                return _List;
            }
            else
                throw new FileNotFoundException($"File '{filename}' doesn't exists");
        }
        /// <summary>
        /// Get API parameter from list
        /// </summary>
        /// <param name="name">name of API</param>
        /// <returns></returns>
        public static AzureApiParameters GetAPIPArameter(string name)
        {
            return _List[name];
        }
    }
}
