using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace SpPortal.Services
{
    public class SpNewsService
    {
        //Sharepoint Root Address
        private readonly string _siteUrl = ConfigurationManager.AppSettings["MySite"];

        public async Task<string> GetNewsAsync()
        {
            //SharePoint List URL
            var url = $"{_siteUrl}/_api/web/lists/GetByTitle('News')/items";

            //Windows Credentia
            var handler = new HttpClientHandler
            {
                UseDefaultCredentials = true
            };

            using (var client = new HttpClient(handler))
            {
                client.DefaultRequestHeaders.Add("Accept", "application/json;odata=verbose");

                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                return await response.Content.ReadAsStringAsync();
            }
        }
    }
}