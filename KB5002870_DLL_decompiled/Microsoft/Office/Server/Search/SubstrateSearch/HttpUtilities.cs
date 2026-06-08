using System.IO;
using System.Net;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

public static class HttpUtilities
{
	internal static JObject ConvertToJObectAndDisposeResponse(HttpWebResponse response)
	{
		string text;
		using (Stream stream = response.GetResponseStream())
		{
			using StreamReader streamReader = new StreamReader(stream);
			text = streamReader.ReadToEnd();
		}
		return JObject.Parse(text);
	}

	internal static void ExtractCommonHeadersAndUpdateTelemetry(WebResponse webResponse, LogEvent telemetry)
	{
		if (webResponse != null && webResponse.Headers != null)
		{
			telemetry.SubstrateHeaderRequestId = webResponse.Headers["request-id"] ?? string.Empty;
			telemetry.SubstrateHeaderBackendServer = webResponse.Headers["x-beserver"] ?? string.Empty;
			telemetry.SubstrateHeaderCalculatedBackendServer = webResponse.Headers["x-calculatedbetarget"] ?? string.Empty;
			telemetry.SubstrateHeaderMsDiagnostics = webResponse.Headers["x-ms-diagnostics"] ?? string.Empty;
			telemetry.SubstrateHeaderFrontendServer = webResponse.Headers["x-feserver"] ?? string.Empty;
			telemetry.SubstrateHeaderCalculatedFrontendServer = webResponse.Headers["x-calculatedfetarget"] ?? string.Empty;
			telemetry.SubstrateHeaderFrontendProxyServer = webResponse.Headers["x-feproxyinfo"] ?? string.Empty;
			telemetry.SubstrateHeaderMsEdgeRef = webResponse.Headers["x-msedge-ref"] ?? string.Empty;
		}
	}
}
