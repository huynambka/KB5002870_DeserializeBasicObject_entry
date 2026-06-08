using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033DA RID: 13274
	internal static class TelemetryHelper
	{
		// Token: 0x0601F07F RID: 127103 RVA: 0x00AAF918 File Offset: 0x00AADB18
		public static string UserName()
		{
			string text = string.Empty;
			try
			{
				if (HttpContext.Current.User.Identity.IsAuthenticated)
				{
					text = HttpContext.Current.User.Identity.Name;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4485253U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SyncApiTelemetry.AddCrudResponse: Failed to add crud response: ", new object[] { ex });
			}
			return text;
		}

		// Token: 0x0601F080 RID: 127104 RVA: 0x00AAF990 File Offset: 0x00AADB90
		public static string GetHeaderValue(string headerKey, NameValueCollection Headers)
		{
			if (Headers != null && !string.IsNullOrWhiteSpace(headerKey))
			{
				return Headers[headerKey];
			}
			return string.Empty;
		}

		// Token: 0x0601F081 RID: 127105 RVA: 0x00AAF9AA File Offset: 0x00AADBAA
		public static string GetHeaderValue(HeaderType headerKey, Dictionary<HeaderType, string> Headers)
		{
			if (Headers != null && Headers.ContainsKey(headerKey))
			{
				return Headers[headerKey];
			}
			return string.Empty;
		}

		// Token: 0x0601F082 RID: 127106 RVA: 0x00AAF9C5 File Offset: 0x00AADBC5
		public static string GetQueryStringValue(QueryStringType QueryStringKey, Dictionary<QueryStringType, string> QueryStrings)
		{
			if (QueryStrings != null && QueryStrings.ContainsKey(QueryStringKey))
			{
				return QueryStrings[QueryStringKey];
			}
			return string.Empty;
		}

		// Token: 0x0601F083 RID: 127107 RVA: 0x00AAF9E0 File Offset: 0x00AADBE0
		public static string GetUriParameterValue(UriParameterType UriParameterKey, Dictionary<UriParameterType, string> UriParameters)
		{
			if (UriParameters != null && UriParameters.ContainsKey(UriParameterKey))
			{
				return UriParameters[UriParameterKey];
			}
			return string.Empty;
		}

		// Token: 0x0601F084 RID: 127108 RVA: 0x00AAF9FC File Offset: 0x00AADBFC
		public static PCID PerfCounter(EndpointType endpointType, string knownTelReqTypeString, SyncApiTelemetry.PerfCounterStatusType statusType)
		{
			SyncApiTelemetry.TelemetryRequestType telemetryRequestType;
			bool flag = Enum.TryParse<SyncApiTelemetry.TelemetryRequestType>(knownTelReqTypeString, out telemetryRequestType);
			PCID pcid;
			if (flag)
			{
				pcid = SyncApiTelemetry.PerfCounters[telemetryRequestType][(int)statusType];
			}
			else
			{
				string text = endpointType.ToString() + "NotSupported";
				SyncApiTelemetry.TelemetryRequestType telemetryRequestType2;
				bool flag2 = Enum.TryParse<SyncApiTelemetry.TelemetryRequestType>(text, out telemetryRequestType2);
				if (flag2)
				{
					pcid = SyncApiTelemetry.PerfCounters[telemetryRequestType2][(int)statusType];
				}
				else
				{
					pcid = SyncApiTelemetry.PerfCounters[SyncApiTelemetry.TelemetryRequestType.NoneNotSupported][(int)statusType];
				}
			}
			return pcid;
		}
	}
}
