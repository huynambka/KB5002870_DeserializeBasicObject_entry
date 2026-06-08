using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("aa365baa-417b-47ed-acae-7b649f122625")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRequestUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "RequestUsage";

	private List<SPColumnDefinition> m_Columns;

	[Persisted]
	private string[] m_RequestFilterUrlTypes = new string[8] { "js", "css", "jpg", "gif", "png", "ashx", "axd", "asmx" };

	[Persisted]
	private int[] m_RequestSuccessCodeFilter = new int[3] { 202, 204, 206 };

	[Persisted]
	private string[] m_RequestUserAgent = new string[2] { "Mozilla/4.0 (compatible; MSIE 4.01; Windows NT; MS Search 5.0 Robot)", "Mozilla/4.0 (compatible; MSIE 4.01; Windows NT; MS Search 6.0 Robot)" };

	[Persisted]
	private string[] m_RequestUser = new string[1] { "SHAREPOINT\\system" };

	public override string TableName => "RequestUsage";

	public string[] UrlTypeFilter => m_RequestFilterUrlTypes;

	public int[] StatusCodeFilter => m_RequestSuccessCodeFilter;

	public string[] UserAgentFilter => m_RequestUserAgent;

	public string[] UserFilter => m_RequestUser;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("WebApplicationId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("ServerUrl", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("SiteUrl", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("WebUrl", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("DocumentPath", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("ContentTypeId", SqlDbType.NVarChar, 1024));
				list.Add(new SPColumnDefinition("QueryString", SqlDbType.NVarChar, 512));
				list.Add(new SPColumnDefinition("BytesConsumed", SqlDbType.Int));
				list.Add(new SPColumnDefinition("HttpStatus", SqlDbType.SmallInt));
				list.Add(new SPColumnDefinition("SessionId", SqlDbType.NVarChar, 64));
				list.Add(new SPColumnDefinition("ReferrerUrl", SqlDbType.NVarChar, 260));
				list.Add(new SPColumnDefinition("ReferrerQueryString", SqlDbType.NVarChar, 512));
				list.Add(new SPColumnDefinition("Browser", SqlDbType.NVarChar, 128));
				list.Add(new SPColumnDefinition("UserAgent", SqlDbType.NVarChar, 512));
				list.Add(new SPColumnDefinition("UserAddress", SqlDbType.NVarChar, 46));
				list.Add(new SPColumnDefinition("RequestCount", SqlDbType.SmallInt));
				list.Add(new SPColumnDefinition("QueryCount", SqlDbType.SmallInt));
				list.Add(new SPColumnDefinition("QueryDurationSum", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ServiceCallCount", SqlDbType.SmallInt));
				list.Add(new SPColumnDefinition("ServiceCallDurationSum", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("OperationCount", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("Duration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("RequestType", SqlDbType.NVarChar, 16));
				list.Add(new SPColumnDefinition("Title", SqlDbType.NVarChar, 128));
				list.Add(new SPColumnDefinition("SqlLogicalReads", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("CPUMCycles", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("CPUDuration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheReads", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheReadsDuration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheReadsSize", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheWrites", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheWritesDuration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheWritesSize", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheMisses", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheHits", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheFailures", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCachedObjectsRequested", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ManagedMemoryBytes", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ManagedMemoryBytesLOH", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("IisLatency", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("RequestManagementRoutedServerUrl", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("RequestManagementThrottled", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("RequestManagementUploadDuration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("RequestManagementResponseDuration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("RequestManagementDownloadDuration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("HeadersForwarded", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("ClaimsAuthenticationTime", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ClaimsAuthenticationTimeType", SqlDbType.NVarChar, 60));
				list.Add(new SPColumnDefinition("MUIEnabled", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("WebCulture", SqlDbType.Int));
				list.Add(new SPColumnDefinition("UICulture", SqlDbType.Int));
				list.Add(new SPColumnDefinition("LargeGapStartTag", SqlDbType.NVarChar, 16));
				list.Add(new SPColumnDefinition("LargeGapEndTag", SqlDbType.NVarChar, 16));
				list.Add(new SPColumnDefinition("LargeGapTime", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("SQLAzureContentDatabase", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("UserKey", SqlDbType.NVarChar, 300));
				list.Add(new SPColumnDefinition("HealthScore", SqlDbType.SmallInt));
				list.Add(new SPColumnDefinition("SqlConnectionDurationSum", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("SqlRetries", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ContentDatabase", SqlDbType.NVarChar, 128));
				list.Add(new SPColumnDefinition("AppId", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("AppTitle", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("ClientTag", SqlDbType.NVarChar, 32));
				list.Add(new SPColumnDefinition("TraceTags", SqlDbType.NVarChar, 3800));
				list.Add(new SPColumnDefinition("ClientSvcCall", SqlDbType.SmallInt));
				list.Add(new SPColumnDefinition("RequestId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("SlowestQueryDatabase", SqlDbType.NVarChar, 128));
				list.Add(new SPColumnDefinition("SlowestQueryDuration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("SqlConnectionExceptionSum", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("SqlQueryExceptionSum", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("SqlExceptionNumber", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("LockWaitDuration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("VirtualDocumentPath", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("ClientCorrelationId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("OriginalFileSize", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("FinalFileSize", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("UsageLimitData", SqlDbType.NVarChar, 128));
				list.Add(new SPColumnDefinition("SlowestQueryServer", SqlDbType.NVarChar, 128));
				list.Add(new SPColumnDefinition("QosFailureTags", SqlDbType.NVarChar, 3800));
				list.Add(new SPColumnDefinition("EdgeEventId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("EdgeEnvironment", SqlDbType.NVarChar, 128));
				list.Add(new SPColumnDefinition("OutboundCallTotalCount", SqlDbType.SmallInt));
				list.Add(new SPColumnDefinition("OutboundCallTotalDuration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("OutboundCallSlowestName", SqlDbType.NVarChar, 128));
				list.Add(new SPColumnDefinition("OutboundCallSlowestDuration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("EventName", SqlDbType.NVarChar, 3800));
				list.Add(new SPColumnDefinition("RoundtripMilliseconds", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("UserPort", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ReqStartCBStatus", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ReqEndCBStatus", SqlDbType.Int));
				list.Add(new SPColumnDefinition("CobaltTelemetry", SqlDbType.VarBinary, 512));
				list.Add(new SPColumnDefinition("FirstByteMilliseconds", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("LastByteMilliseconds", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ReqContentLength", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("CobaltClientScenarioInfo", SqlDbType.Int));
				list.Add(new SPColumnDefinition("CobaltContentRequestResult", SqlDbType.NVarChar, 3800));
				list.Add(new SPColumnDefinition("ReqWindowScaleOption", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ReqPacketRetransmitCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ReqSmoothedRtt", SqlDbType.Int));
				list.Add(new SPColumnDefinition("DocumentPathOriginalCasing", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("RequestStatsHeaderValue", SqlDbType.NVarChar, 255));
				list.Add(new SPColumnDefinition("NAPIStatValue", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("ResponseLengthBytes", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("PerfStats", SqlDbType.NVarChar, 512));
				list.Add(new SPColumnDefinition("EdgeRefString", SqlDbType.NVarChar, 128));
				if (!SPKillSwitch.IsActivated(SPRequestModule.RequestUsageSyntheticKillSwitchId, "12/12/2017", "SyntheticRequestUsage"))
				{
					list.Add(new SPColumnDefinition("SyntheticRequestType", SqlDbType.NVarChar, 40));
				}
				if (!SPUtility.DisableRequestUsageFileSyncLog)
				{
					list.Add(new SPColumnDefinition("FileSyncRequestValues", SqlDbType.NVarChar, 256));
					list.Add(new SPColumnDefinition("FileSyncResponseValues", SqlDbType.NVarChar, 256));
				}
				if (!SPUtility.DisableRequestUsageWopiRequestLog)
				{
					list.Add(new SPColumnDefinition("WopiRequest", SqlDbType.NVarChar, 32));
				}
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPRequestUsageEntry);

	public override string Description => SPResource.GetString("SPRequestUsageDefinitionDescription");

	public static SPRequestUsageDefinition Local => SPUsageDefinition.GetLocal<SPRequestUsageDefinition>();

	public SPRequestUsageDefinition()
	{
	}

	public SPRequestUsageDefinition(SPFarm farm)
		: base(farm)
	{
	}

	public override void ProcessData()
	{
		SPUsageApplicationProxy sPUsageApplicationProxy = SPUsageApplicationProxy.Default;
		if (sPUsageApplicationProxy == null)
		{
			return;
		}
		SPRequestUsageProcessor sPRequestUsageProcessor = new SPRequestUsageProcessor(this);
		try
		{
			sPRequestUsageProcessor.ProcessData(DateTime.Now);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(963082608u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Exception found during page request processing. Error: {0}.", ex);
			throw;
		}
	}

	public override void OnProvisioning()
	{
		base.OnProvisioning();
		try
		{
			List<SPColumnDefinition> list = new List<SPColumnDefinition>();
			list.Add(new SPColumnDefinition("CorrelationID", SqlDbType.UniqueIdentifier));
			CreateIndex("IX_CorrelationID", list);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(1630615650u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Exception found during Create Index. Error: {0}.", ex);
		}
	}

	public bool FilterRequest(int statusCode, string url, string userAgent, string user)
	{
		if (FilterStatusCode(statusCode))
		{
			ULS.SendTraceTag(1681220920u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "SPRequestUsageEntry is filtered. Invalid status code: '{0}'.", statusCode);
			return true;
		}
		if (FilterRequestUrl(url))
		{
			ULS.SendTraceTag(1681220921u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "SPRequestUsageEntry is filtered. Invalid request url: '{0}'.", url);
			return true;
		}
		if (FilterUserAgent(userAgent))
		{
			ULS.SendTraceTag(1681220961u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "SPRequestUsageEntry is filtered. Invalid user agent: '{0}'.", userAgent);
			return true;
		}
		if (FilterUserLogin(user))
		{
			ULS.SendTraceTag(1681220962u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "SPRequestUsageEntry is filtered: Invalid user: '{0}'.", user);
			return true;
		}
		return false;
	}

	private bool FilterRequestUrl(string uri)
	{
		if (string.IsNullOrEmpty(uri))
		{
			return false;
		}
		if (uri.Contains("/_vti_bin/") || uri.Contains("/_vti_adm/"))
		{
			return true;
		}
		string[] urlTypeFilter = UrlTypeFilter;
		foreach (string value in urlTypeFilter)
		{
			if (uri.EndsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private bool FilterStatusCode(int statusCode)
	{
		if (statusCode < 200 || statusCode >= 300)
		{
			return true;
		}
		int[] statusCodeFilter = StatusCodeFilter;
		foreach (int num in statusCodeFilter)
		{
			if (statusCode == num)
			{
				return true;
			}
		}
		return false;
	}

	private bool FilterUserAgent(string userAgent)
	{
		if (string.IsNullOrEmpty(userAgent))
		{
			return false;
		}
		string[] userAgentFilter = UserAgentFilter;
		foreach (string strB in userAgentFilter)
		{
			if (string.Compare(userAgent, strB, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private bool FilterUserLogin(string user)
	{
		if (string.IsNullOrEmpty(user))
		{
			return false;
		}
		string[] userFilter = UserFilter;
		foreach (string strB in userFilter)
		{
			if (string.Compare(user, strB, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPRequestUsageEntry(value);
	}
}
