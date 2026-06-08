using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal static class TelemetryHelper
{
	public static string UserName()
	{
		string result = string.Empty;
		try
		{
			if (HttpContext.Current.User.Identity.IsAuthenticated)
			{
				result = HttpContext.Current.User.Identity.Name;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4485253u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SyncApiTelemetry.AddCrudResponse: Failed to add crud response: ", ex);
		}
		return result;
	}

	public static string GetHeaderValue(string headerKey, NameValueCollection Headers)
	{
		if (Headers != null && !string.IsNullOrWhiteSpace(headerKey))
		{
			return Headers[headerKey];
		}
		return string.Empty;
	}

	public static string GetHeaderValue(HeaderType headerKey, Dictionary<HeaderType, string> Headers)
	{
		if (Headers != null && Headers.ContainsKey(headerKey))
		{
			return Headers[headerKey];
		}
		return string.Empty;
	}

	public static string GetQueryStringValue(QueryStringType QueryStringKey, Dictionary<QueryStringType, string> QueryStrings)
	{
		if (QueryStrings != null && QueryStrings.ContainsKey(QueryStringKey))
		{
			return QueryStrings[QueryStringKey];
		}
		return string.Empty;
	}

	public static string GetUriParameterValue(UriParameterType UriParameterKey, Dictionary<UriParameterType, string> UriParameters)
	{
		if (UriParameters != null && UriParameters.ContainsKey(UriParameterKey))
		{
			return UriParameters[UriParameterKey];
		}
		return string.Empty;
	}

	public static PCID PerfCounter(EndpointType endpointType, string knownTelReqTypeString, SyncApiTelemetry.PerfCounterStatusType statusType)
	{
		PCID pCID = null;
		bool flag = false;
		if (Enum.TryParse<SyncApiTelemetry.TelemetryRequestType>(knownTelReqTypeString, out var result))
		{
			return SyncApiTelemetry.PerfCounters[result][(int)statusType];
		}
		bool flag2 = false;
		string value = endpointType.ToString() + "NotSupported";
		if (Enum.TryParse<SyncApiTelemetry.TelemetryRequestType>(value, out var result2))
		{
			return SyncApiTelemetry.PerfCounters[result2][(int)statusType];
		}
		return SyncApiTelemetry.PerfCounters[SyncApiTelemetry.TelemetryRequestType.NoneNotSupported][(int)statusType];
	}
}
