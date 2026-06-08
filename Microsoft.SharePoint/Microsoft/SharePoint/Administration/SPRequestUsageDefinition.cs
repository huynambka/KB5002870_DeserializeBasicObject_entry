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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BD5 RID: 3029
	[Guid("aa365baa-417b-47ed-acae-7b649f122625")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPRequestUsageDefinition : SPUsageProvider
	{
		// Token: 0x0600815F RID: 33119 RVA: 0x003A3CE4 File Offset: 0x003A1EE4
		public SPRequestUsageDefinition()
		{
		}

		// Token: 0x06008160 RID: 33120 RVA: 0x003A3D9C File Offset: 0x003A1F9C
		public SPRequestUsageDefinition(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x1700261F RID: 9759
		// (get) Token: 0x06008161 RID: 33121 RVA: 0x003A3E49 File Offset: 0x003A2049
		public override string TableName
		{
			get
			{
				return "RequestUsage";
			}
		}

		// Token: 0x17002620 RID: 9760
		// (get) Token: 0x06008162 RID: 33122 RVA: 0x003A3E50 File Offset: 0x003A2050
		public string[] UrlTypeFilter
		{
			get
			{
				return this.m_RequestFilterUrlTypes;
			}
		}

		// Token: 0x17002621 RID: 9761
		// (get) Token: 0x06008163 RID: 33123 RVA: 0x003A3E58 File Offset: 0x003A2058
		public int[] StatusCodeFilter
		{
			get
			{
				return this.m_RequestSuccessCodeFilter;
			}
		}

		// Token: 0x17002622 RID: 9762
		// (get) Token: 0x06008164 RID: 33124 RVA: 0x003A3E60 File Offset: 0x003A2060
		public string[] UserAgentFilter
		{
			get
			{
				return this.m_RequestUserAgent;
			}
		}

		// Token: 0x17002623 RID: 9763
		// (get) Token: 0x06008165 RID: 33125 RVA: 0x003A3E68 File Offset: 0x003A2068
		public string[] UserFilter
		{
			get
			{
				return this.m_RequestUser;
			}
		}

		// Token: 0x17002624 RID: 9764
		// (get) Token: 0x06008166 RID: 33126 RVA: 0x003A3E70 File Offset: 0x003A2070
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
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
					this.m_Columns = list;
				}
				return this.m_Columns;
			}
		}

		// Token: 0x17002625 RID: 9765
		// (get) Token: 0x06008167 RID: 33127 RVA: 0x003A4718 File Offset: 0x003A2918
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPRequestUsageEntry);
			}
		}

		// Token: 0x17002626 RID: 9766
		// (get) Token: 0x06008168 RID: 33128 RVA: 0x003A4724 File Offset: 0x003A2924
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPRequestUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x17002627 RID: 9767
		// (get) Token: 0x06008169 RID: 33129 RVA: 0x003A4736 File Offset: 0x003A2936
		public static SPRequestUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPRequestUsageDefinition>();
			}
		}

		// Token: 0x0600816A RID: 33130 RVA: 0x003A4740 File Offset: 0x003A2940
		public override void ProcessData()
		{
			SPUsageApplicationProxy @default = SPUsageApplicationProxy.Default;
			if (@default == null)
			{
				return;
			}
			SPRequestUsageProcessor sprequestUsageProcessor = new SPRequestUsageProcessor(this);
			try
			{
				sprequestUsageProcessor.ProcessData(DateTime.Now);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(963082608U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Exception found during page request processing. Error: {0}.", new object[] { ex });
				throw;
			}
		}

		// Token: 0x0600816B RID: 33131 RVA: 0x003A47A8 File Offset: 0x003A29A8
		public override void OnProvisioning()
		{
			base.OnProvisioning();
			try
			{
				base.CreateIndex("IX_CorrelationID", new List<SPColumnDefinition>
				{
					new SPColumnDefinition("CorrelationID", SqlDbType.UniqueIdentifier)
				});
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(1630615650U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Exception found during Create Index. Error: {0}.", new object[] { ex });
			}
		}

		// Token: 0x0600816C RID: 33132 RVA: 0x003A4818 File Offset: 0x003A2A18
		public bool FilterRequest(int statusCode, string url, string userAgent, string user)
		{
			if (this.FilterStatusCode(statusCode))
			{
				ULS.SendTraceTag(1681220920U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "SPRequestUsageEntry is filtered. Invalid status code: '{0}'.", new object[] { statusCode });
				return true;
			}
			if (this.FilterRequestUrl(url))
			{
				ULS.SendTraceTag(1681220921U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "SPRequestUsageEntry is filtered. Invalid request url: '{0}'.", new object[] { url });
				return true;
			}
			if (this.FilterUserAgent(userAgent))
			{
				ULS.SendTraceTag(1681220961U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "SPRequestUsageEntry is filtered. Invalid user agent: '{0}'.", new object[] { userAgent });
				return true;
			}
			if (this.FilterUserLogin(user))
			{
				ULS.SendTraceTag(1681220962U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "SPRequestUsageEntry is filtered: Invalid user: '{0}'.", new object[] { user });
				return true;
			}
			return false;
		}

		// Token: 0x0600816D RID: 33133 RVA: 0x003A48E4 File Offset: 0x003A2AE4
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
			foreach (string text in this.UrlTypeFilter)
			{
				if (uri.EndsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600816E RID: 33134 RVA: 0x003A4944 File Offset: 0x003A2B44
		private bool FilterStatusCode(int statusCode)
		{
			if (statusCode < 200 || statusCode >= 300)
			{
				return true;
			}
			foreach (int num in this.StatusCodeFilter)
			{
				if (statusCode == num)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600816F RID: 33135 RVA: 0x003A4988 File Offset: 0x003A2B88
		private bool FilterUserAgent(string userAgent)
		{
			if (string.IsNullOrEmpty(userAgent))
			{
				return false;
			}
			foreach (string text in this.UserAgentFilter)
			{
				if (string.Compare(userAgent, text, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06008170 RID: 33136 RVA: 0x003A49CC File Offset: 0x003A2BCC
		private bool FilterUserLogin(string user)
		{
			if (string.IsNullOrEmpty(user))
			{
				return false;
			}
			foreach (string text in this.UserFilter)
			{
				if (string.Compare(user, text, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06008171 RID: 33137 RVA: 0x003A4A0D File Offset: 0x003A2C0D
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPRequestUsageEntry(value);
		}

		// Token: 0x040048CD RID: 18637
		private const string ProviderName = "RequestUsage";

		// Token: 0x040048CE RID: 18638
		private List<SPColumnDefinition> m_Columns;

		// Token: 0x040048CF RID: 18639
		[Persisted]
		private string[] m_RequestFilterUrlTypes = new string[] { "js", "css", "jpg", "gif", "png", "ashx", "axd", "asmx" };

		// Token: 0x040048D0 RID: 18640
		[Persisted]
		private int[] m_RequestSuccessCodeFilter = new int[] { 202, 204, 206 };

		// Token: 0x040048D1 RID: 18641
		[Persisted]
		private string[] m_RequestUserAgent = new string[] { "Mozilla/4.0 (compatible; MSIE 4.01; Windows NT; MS Search 5.0 Robot)", "Mozilla/4.0 (compatible; MSIE 4.01; Windows NT; MS Search 6.0 Robot)" };

		// Token: 0x040048D2 RID: 18642
		[Persisted]
		private string[] m_RequestUser = new string[] { "SHAREPOINT\\system" };
	}
}
