using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace StorageExplorer
{
    public class AzureHelper
    {
        //https://database.windows.net//.default
        private static AzureApiParameters _AzureADParameters = null;
        private static string defaultJson= @"{	""ClientId"":""00000000-0000-0000-0000-000000000000"",""Scopes"":[""https://sql.azuresynapse.usgovcloudapi.net/user_impersonation""],""Tenant"": ""common""  }";
        private static string Instance = "https://login.microsoftonline.com/";
        public static void SetAzureParameters(AzureApiParameters parameters)
        {
            _AzureADParameters = parameters;
        }

        

        /// <summary>
        /// Get user Token
        /// </summary>
        /// <returns></returns>
        public static async Task<string> GetToken()
        {
            bool useWam = false;
            var client = new HttpClient();
            string token = "";

            if (_AzureADParameters == null)
                _AzureADParameters = AzureApiParameters.Create(defaultJson);

            var builder = PublicClientApplicationBuilder.Create(_AzureADParameters.ClientId)
                //.WithRedirectUri("https://login.live.com/oauth20_desktop.srf")
                .WithAuthority(AzureCloudInstance.AzurePublic, _AzureADParameters.Tenant)
                //.WithAuthority($"{Instance}{_AzureADParameters.Tenant}")
                //.WithRedirectUri($"ms-appx-web://microsoft.aad.brokerplugin/{_AzureADParameters.ClientId}")
                .WithRedirectUri("http://localhost")
                ;
            if (useWam)
            {
                builder.WithExperimentalFeatures();
                //builder.WithWindowsBrokerOptions(new WindowsBrokerOptions() );  // Requires redirect URI "ms-appx-web://microsoft.aad.brokerplugin/{client_id}" in app registration
            }
            var app= builder.Build();

            

            //var authResult = await _PublicClientApp.AcquireTokenInteractive(_AzureADParameters.Scopes).ExecuteAsync();

            var accounts = await app.GetAccountsAsync();
            IAccount firstAccount = null;
            if (useWam) firstAccount= PublicClientApplication.OperatingSystemAccount;
            if(firstAccount==null)
                firstAccount = accounts.FirstOrDefault();
            AuthenticationResult authResult = null;

            try
            {
                if (firstAccount!=null)
                    authResult = await app.AcquireTokenSilent(_AzureADParameters.Scopes, firstAccount).ExecuteAsync();
                else
                    authResult = await app.AcquireTokenSilent(_AzureADParameters.Scopes,"Connect to Azure").ExecuteAsync();

            }
            catch
            {
                try
                {
                    
                    var atoken = app.AcquireTokenInteractive(_AzureADParameters.Scopes)
                        .WithPrompt(Prompt.SelectAccount).WithEmbeddedWebViewOptions(new EmbeddedWebViewOptions() { 
                            Title="Connect to Azure"
                        });
                    authResult= await atoken.ExecuteAsync();
                }
                catch (MsalException msalex)
                {
                    
                    throw new ApplicationException ($"Error Acquiring Token:{System.Environment.NewLine}{msalex}");
                }

            }


            if (authResult != null)
            {
                token = authResult.AccessToken;

            }
            else
            {
                token = null;
                throw new Exception("Bad Token");

            }
            return token;

        }



    }
}
