using System.IO;
using System.Net;
using System.Text;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class TestAuthProvider : IAuthProvider
{
	private const string TokenCache = "C:\\Temp\\Token\\Substrate.txt";

	public void SetAuthorizationTokens(HttpWebRequest request, LogEvent diagnostics)
	{
		diagnostics.AuthTokenLatency = TelemetryHelper.RunWithStopWatch(delegate
		{
			GetAuthTokenForTesting(request);
		});
	}

	public void GetAuthenticationTime(HttpWebRequest request, ScenarioContext context, LogEvent diagnostics)
	{
	}

	private static void GetAuthTokenForTesting(HttpWebRequest request)
	{
		string arg = File.ReadAllText("C:\\Temp\\Token\\Substrate.txt", Encoding.UTF8);
		request.Headers.Add(HttpRequestHeader.Authorization, $"Bearer {arg}");
	}
}
