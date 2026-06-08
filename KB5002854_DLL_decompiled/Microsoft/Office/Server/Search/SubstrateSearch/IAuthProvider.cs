using System.Net;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal interface IAuthProvider
{
	void SetAuthorizationTokens(HttpWebRequest request, LogEvent diagnostics);

	void GetAuthenticationTime(HttpWebRequest request, ScenarioContext context, LogEvent diagnostics);
}
