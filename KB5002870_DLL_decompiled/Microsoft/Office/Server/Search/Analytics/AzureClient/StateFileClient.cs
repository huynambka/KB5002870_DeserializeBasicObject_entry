using System;
using System.Net;
using System.Net.Http;
using System.Text;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Office.Server.Search.Analytics.AzureClient;

public class StateFileClient : AzureClientBase
{
	private const string StateFileRoot = "statefile";

	private const string LatestEndpoint = "latest";

	private const string NoCacheAvailable = "NoCacheAvailable";

	public StateFileClient(string endpoint, ICredentials credentials, string contentFarm, string serviceTenant)
		: base(endpoint, credentials, contentFarm, serviceTenant)
	{
	}

	public StateFileClient(AzureConfiguration options)
		: base(options)
	{
	}

	private Uri LatestStateFileUri(string analysis, string cache)
	{
		string value = string.Format("/{0}/{1}/{2}?", "analytics", "statefile", "latest");
		StringBuilder stringBuilder = new StringBuilder(value);
		stringBuilder.AppendFormat("Analysis={0}&", analysis);
		stringBuilder.AppendFormat("State={0}", cache);
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(23962972u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "Get latest cache request URI: {0}", new object[1] { text });
		return new Uri(text, UriKind.Relative);
	}

	public string LatestCache(string analysis, string cache)
	{
		try
		{
			using HttpClientHandler handler = CreateHttpClientHandler();
			using HttpClient httpClient = CreateHttpClient(handler);
			Uri url = LatestStateFileUri(analysis, cache);
			HttpRequestMessage request = CreateRequest(HttpMethod.Get, url);
			HttpResponseMessage result = httpClient.SendAsync(request).Result;
			if (result.StatusCode == HttpStatusCode.NoContent)
			{
				ULS.SendTraceTag(23962973u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "No cache file available");
				return "NoCacheAvailable";
			}
			if (!result.IsSuccessStatusCode)
			{
				string message = $"Backend status code: {result.StatusCode}";
				throw new Exception(message);
			}
			return result.Content.ReadAsStringAsync().Result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23962974u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)15, "Get latest cache failed: {0}", new object[1] { ex });
			throw;
		}
	}
}
