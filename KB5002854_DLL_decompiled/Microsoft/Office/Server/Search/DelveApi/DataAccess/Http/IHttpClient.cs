using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;

public interface IHttpClient
{
	Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, bool followRedirects = true);

	Task<Stream> SendAsync(string requestMethod, string url, string authenticationRealm, string jsonBody, int maxAttempts = 2);

	Task<HttpResponseMessage> SendAsyncAndWrapResponse(HttpRequestMessage requestMessage);

	void SetAuthorizationToken(string token, string tokenType = null);

	Task<HttpResponseMessage> GetAsync(string requestUrl);
}
