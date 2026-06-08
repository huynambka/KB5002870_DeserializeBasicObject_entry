using System;
using System.Net;
using Microsoft.Office.Server.Diagnostics;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class SubstrateExecutorHelper
{
	internal static void ReadExceptionResponseAndDispose(SearchRequestConfig config, Exception exception)
	{
		if (!(exception is WebException))
		{
			return;
		}
		WebException ex = exception as WebException;
		if (ex.Response != null)
		{
			using (ex.Response)
			{
				ExtractHeaders(ex.Response, config.Telemetry);
			}
		}
	}

	internal static void ExtractHeaders(WebResponse httpWebResponse, LogEvent telemetry)
	{
		long result = 0L;
		if (!string.IsNullOrWhiteSpace(httpWebResponse.Headers["X-End2EndLatencyMs"]))
		{
			long.TryParse(httpWebResponse.Headers["X-End2EndLatencyMs"], out result);
		}
		telemetry.MultiGeoHeaderEnd2EndLatency = result;
	}

	internal static void SanitzeErrorToken(JToken errorToken)
	{
		try
		{
			if (errorToken[(object)"message"] != null)
			{
				errorToken[(object)"message"] = JToken.op_Implicit("");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25211160u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "3S Request : Scrubbing failed. {0} : {1}", ex.GetType(), ex.ToString());
		}
	}
}
