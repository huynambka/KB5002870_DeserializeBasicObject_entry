using System;
using System.IO;
using System.Net;
using System.Web.Script.Serialization;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class LocalClientTokenProvider : IAuthProvider
{
	public void SetAuthorizationTokens(HttpWebRequest request, LogEvent diagnostics)
	{
		TelemetryHelper.RunWithStopWatch(delegate
		{
			request.Headers["Authorization"] = GetAuthTokenWithDatService(request.RequestUri.GetLeftPart(UriPartial.Authority));
		});
	}

	public void GetAuthenticationTime(HttpWebRequest request, ScenarioContext context, LogEvent diagnostics)
	{
	}

	private static string GetAuthTokenWithDatService(string url)
	{
		try
		{
			string requestUriString = $"http://localhost:3334/api/Dat/GetAccessToken?uri={url}&isPpe=false";
			if (!(WebRequest.Create(requestUriString) is HttpWebRequest httpWebRequest))
			{
				throw new ArgumentNullException("httpWebRequest");
			}
			httpWebRequest.Method = "GET";
			httpWebRequest.KeepAlive = false;
			HttpWebResponse httpWebResponse = new HttpWebRequestExecutor().ExecuteRequest(httpWebRequest, new byte[0], new LogEvent());
			string result = string.Empty;
			using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
			{
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				dynamic val = javaScriptSerializer.Deserialize<object>(streamReader.ReadToEnd());
				foreach (dynamic item in val)
				{
					if (string.Compare(item.Key, "Auth", StringComparison.OrdinalIgnoreCase) == 0)
					{
						result = (string)item.Value;
						return result;
					}
				}
			}
			return result;
		}
		catch (Exception inner)
		{
			throw new UnauthorizedAccessException("LocalClientTokenProvider failed.", inner);
		}
	}
}
