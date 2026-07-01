using DAL_Celebrity;
using DAL_Celebrity_MSSQL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

namespace ASPA008_1.Filters
{
    public class InfoAsyncActionFilter : Attribute, IAsyncActionFilter
    {
        public const string Wikipedia = "WIKI";
        public const string Facebook = "FACE";

        private readonly string _infoType;

        public InfoAsyncActionFilter(string infoType = "")
        {
            _infoType = infoType.ToUpper();
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var resultContext = await next(); 

            if (resultContext.Result is ViewResult viewResult)
            {
                var model = viewResult.Model as Celebrity; 
                if (model != null)
                {
                    var links = new Dictionary<string, string> {
                { model.FullName, $"https://ru.wikipedia.org/wiki/{model.FullName}" }
            };
                    viewResult.ViewData["Wikipedia"] = links;
                }
            }
        }

        private static string GetFromFacebook(string fullName)
        {
            return "Info from Face";
        }
    }
    public class WikiInfoCelebrity
    {
        private readonly HttpClient _client;
        private readonly Dictionary<string, string> _wikiReferences;
        private readonly string _wikiURI;

        private WikiInfoCelebrity(string fullName)
        {
            _client = new HttpClient();
            _wikiReferences = new Dictionary<string, string>();
            _wikiURI = $"https://en.wikipedia.org/w/api.php?action=opensearch&search={Uri.EscapeDataString(fullName)}&prop=info&format=json";
        }

        public static async Task<Dictionary<string, string>> GetReferences(string fullName)
        {
            var info = new WikiInfoCelebrity(fullName);
            HttpResponseMessage message = await info._client.GetAsync(info._wikiURI);

            if (message.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var result = await message.Content.ReadFromJsonAsync<List<object>>();

                if (result != null && result.Count >= 4)
                {
                    var titles = JsonSerializer.Deserialize<List<string>>(result[1].ToString());
                    var urls = JsonSerializer.Deserialize<List<string>>(result[3].ToString());

                    if (titles != null && urls != null && titles.Count == urls.Count)
                    {
                        for (int i = 0; i < titles.Count; i++)
                        {
                            info._wikiReferences[titles[i]] = urls[i];
                        }
                    }
                }
            }

            return info._wikiReferences;
        }
    }
}
