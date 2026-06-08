using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Office.Server.Search.Analytics.AzureClient;

public class ChangelogClient : AzureClientBase
{
	private const string ChangelogEndpoint = "safereadinterval";

	private const string MaxSizeKey = "MaxSize";

	private const string MaxBlobsKey = "MaxBlobs";

	private const string MaxChunksKey = "MaxChunks";

	private long maxSize;

	private int maxBlobs;

	private int maxChunks;

	public ChangelogClient(string endpoint, ICredentials credentials, string contentFarm, string serviceTenant)
		: base(endpoint, credentials, contentFarm, serviceTenant)
	{
	}

	public ChangelogClient(AzureConfiguration options)
		: base(options)
	{
	}

	public void GetChunkingConfig(Dictionary<string, string> analysisConfig)
	{
		if (analysisConfig == null)
		{
			return;
		}
		try
		{
			if (analysisConfig.ContainsKey("MaxSize"))
			{
				maxSize = Convert.ToInt64(analysisConfig["MaxSize"]);
			}
			if (analysisConfig.ContainsKey("MaxBlobs"))
			{
				maxBlobs = Convert.ToInt32(analysisConfig["MaxBlobs"]);
			}
			if (analysisConfig.ContainsKey("MaxChunks"))
			{
				maxChunks = Convert.ToInt32(analysisConfig["MaxChunks"]);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25261911u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)15, "Failed to parse max size limits. Will use defaults. Error: {0}", new object[1] { ex });
		}
	}

	private string AddQueryParameter(string key, long limit)
	{
		if (limit > 0)
		{
			return string.Format(CultureInfo.InvariantCulture, "&{0}={1}", new object[2] { key, limit });
		}
		return string.Empty;
	}

	private Uri ChangelogUri(ChangelogType changelogType, string from, string to)
	{
		string text = ((changelogType == ChangelogType.People) ? "people" : "documents");
		string text2 = string.Format(CultureInfo.InvariantCulture, "/{0}/{1}/{2}?ReadFrom={3}&ReadTo={4}", "analytics", text, "safereadinterval", from, to);
		text2 += AddQueryParameter("MaxSize", maxSize);
		text2 += AddQueryParameter("MaxBlobs", maxBlobs);
		text2 += AddQueryParameter("MaxChunks", maxChunks);
		ULS.SendTraceTag(23962969u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "Changelog request URI: {0}", new object[1] { text2 });
		return new Uri(text2, UriKind.Relative);
	}

	internal ChangelogInterval GetSafeReadInterval(string from, string to, ChangelogType changelogType)
	{
		try
		{
			using HttpClientHandler handler = CreateHttpClientHandler();
			using HttpClient httpClient = CreateHttpClient(handler);
			Uri url = ChangelogUri(changelogType, from, to);
			HttpRequestMessage request = CreateRequest(HttpMethod.Get, url);
			HttpResponseMessage result = httpClient.SendAsync(request).Result;
			if (result.StatusCode == HttpStatusCode.NoContent)
			{
				ULS.SendTraceTag(23962970u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "No content available for the given time interval");
				return new ChangelogInterval();
			}
			if (!result.IsSuccessStatusCode)
			{
				string message = $"Got failure status code. StatusCode={result.StatusCode}. Body: {result.Content.ReadAsStringAsync().Result}";
				throw new Exception(message);
			}
			string text = result.Headers.GetValues("X-ReadFrom").First();
			string text2 = result.Headers.GetValues("X-ReadTo").First();
			string result2 = result.Content.ReadAsStringAsync().Result;
			ULS.SendTraceTag(25261912u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "GetSafeReadInterval response: readFrom={0}, readTo={1}, intervals={2}", new object[3] { text, text2, result2 });
			return new ChangelogInterval(text, text2, result2);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23962971u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)15, "Get GetSafeReadInterval failed: {0}", new object[1] { ex });
			throw;
		}
	}
}
