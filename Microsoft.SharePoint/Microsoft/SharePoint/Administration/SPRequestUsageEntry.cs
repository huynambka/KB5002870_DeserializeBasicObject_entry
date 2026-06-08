using System;
using System.Data;
using System.Security.Permissions;
using Cil;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BD6 RID: 3030
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPRequestUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06008172 RID: 33138 RVA: 0x003A4A15 File Offset: 0x003A2C15
		internal SPRequestUsageEntry()
		{
		}

		// Token: 0x06008173 RID: 33139 RVA: 0x003A4A20 File Offset: 0x003A2C20
		internal SPRequestUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid>("WebApplicationId", out this.m_WebApplicationId);
			info.TryGetValue<string>("ServerUrl", out this.m_ServerUrl);
			info.TryGetValue<Guid>("SiteId", out this.m_SiteId);
			info.TryGetValue<string>("SiteUrl", out this.m_SiteUrl);
			info.TryGetValue<Guid>("WebId", out this.m_WebId);
			info.TryGetValue<string>("WebUrl", out this.m_WebUrl);
			info.TryGetValue<string>("DocumentPath", out this.m_DocNameAndPath);
			info.TryGetValue<string>("ContentTypeId", out this.m_ContentTypeId, SPContentTypeId.Empty.ToString());
			info.TryGetValue<string>("QueryString", out this.m_QueryString);
			info.TryGetValue<int>("BytesConsumed", out this.m_BytesSent);
			info.TryGetValue<short>("HttpStatus", out this.m_HttpStatus);
			info.TryGetValue<string>("SessionId", out this.m_SessionId);
			info.TryGetValue<string>("ReferrerUrl", out this.m_ReferrerUrl);
			info.TryGetValue<string>("ReferrerQueryString", out this.m_ReferrerQueryString);
			info.TryGetValue<string>("Browser", out this.m_Browser);
			info.TryGetValue<string>("UserAgent", out this.m_UserAgent);
			info.TryGetValue<string>("UserAddress", out this.m_UserAddress);
			info.TryGetValue<short>("RequestCount", out this.m_Requests);
			info.TryGetValue<short>("QueryCount", out this.m_Queries);
			info.TryGetValue<long>("QueryDurationSum", out this.m_QueryDurationSum);
			info.TryGetValue<short>("ServiceCallCount", out this.m_ServiceCalls);
			info.TryGetValue<long>("OperationCount", out this.m_Operations);
			info.TryGetValue<long>("ServiceCallDurationSum", out this.m_ServiceCallDurationSum);
			info.TryGetValue<long>("Duration", out this.m_Duration);
			info.TryGetValue<string>("RequestType", out this.m_RequestType);
			info.TryGetValue<string>("Title", out this.m_Title);
			info.TryGetValue<long>("SqlLogicalReads", out this.m_SqlLogicalReads);
			info.TryGetValue<long>("CPUMCycles", out this.m_CPUMCycles);
			info.TryGetValue<long>("CPUDuration", out this.m_CPUDuration);
			info.TryGetValue<long>("DistributedCacheReads", out this.m_distributedCacheReads);
			info.TryGetValue<long>("DistributedCacheReadsDuration", out this.m_distributedCacheReadsDuration);
			info.TryGetValue<long>("DistributedCacheReadsSize", out this.m_distributedCacheReadsSize);
			info.TryGetValue<long>("DistributedCacheWrites", out this.m_distributedCacheWrites);
			info.TryGetValue<long>("DistributedCacheWritesDuration", out this.m_distributedCacheWritesDuration);
			info.TryGetValue<long>("DistributedCacheWritesSize", out this.m_distributedCacheWritesSize);
			info.TryGetValue<long>("DistributedCacheMisses", out this.m_distributedCacheMisses);
			info.TryGetValue<long>("DistributedCacheHits", out this.m_distributedCacheHits);
			info.TryGetValue<long>("DistributedCacheFailures", out this.m_distributedCacheFailures);
			info.TryGetValue<long>("DistributedCachedObjectsRequested", out this.m_distributedCachedObjectsRequested);
			info.TryGetValue<long?>("ManagedMemoryBytes", out this.m_ManagedMemoryBytes);
			info.TryGetValue<long?>("ManagedMemoryBytesLOH", out this.m_ManagedMemoryBytesLOH);
			info.TryGetValue<long?>("IisLatency", out this.m_IisLatency);
			info.TryGetValue<string>("RequestManagementRoutedServerUrl", out this.m_RequestManagementRoutedServerUrl);
			info.TryGetValue<bool>("RequestManagementThrottled", out this.m_RequestManagementThrottled);
			info.TryGetValue<long?>("RequestManagementUploadDuration", out this.m_RequestManagementUploadDuration);
			info.TryGetValue<long?>("RequestManagementResponseDuration", out this.m_RequestManagementResponseDuration);
			info.TryGetValue<long?>("RequestManagementDownloadDuration", out this.m_RequestManagementDownloadDuration);
			info.TryGetValue<string>("HeadersForwarded", out this.m_HeadersForwarded);
			info.TryGetValue<long>("ClaimsAuthenticationTime", out this.m_ClaimsAuthenticationTime);
			info.TryGetValue<string>("ClaimsAuthenticationTimeType", out this.m_ClaimsAuthenticationTimeType);
			info.TryGetValue<bool>("MUIEnabled", out this.m_MUIEnabled);
			info.TryGetValue<int>("WebCulture", out this.m_WebCulture);
			info.TryGetValue<int>("UICulture", out this.m_UICulture);
			info.TryGetValue<string>("LargeGapStartTag", out this.m_LargeGapStartTag);
			info.TryGetValue<string>("LargeGapEndTag", out this.m_LargeGapEndTag);
			info.TryGetValue<long>("LargeGapTime", out this.m_LargeGapTime);
			info.TryGetValue<bool>("SQLAzureContentDatabase", out this.m_SQLAzureContentDatabase);
			info.TryGetValue<string>("UserKey", out this.m_UserKey);
			info.TryGetValue<short?>("HealthScore", out this.m_HealthScore);
			info.TryGetValue<long>("SqlConnectionDurationSum", out this.m_SqlConnectionDurationSum);
			info.TryGetValue<long>("SqlRetries", out this.m_SqlRetries);
			info.TryGetValue<string>("ContentDatabase", out this.m_ContentDatabase);
			info.TryGetValue<string>("AppId", out this.m_AppId);
			info.TryGetValue<string>("AppTitle", out this.m_AppTitle);
			info.TryGetValue<string>("ClientTag", out this.m_ClientTag);
			info.TryGetValue<string>("TraceTags", out this.m_TraceTags);
			info.TryGetValue<short?>("ClientSvcCall", out this.m_ClientSvcCall);
			info.TryGetValue<Guid>("RequestId", out this.m_RequestId);
			info.TryGetValue<string>("SlowestQueryDatabase", out this.m_SlowestQueryDatabase);
			info.TryGetValue<long>("SlowestQueryDuration", out this.m_SlowestQueryDuration);
			info.TryGetValue<long>("SqlConnectionExceptionSum", out this.m_SqlConnectionExceptionSum);
			info.TryGetValue<long>("SqlQueryExceptionSum", out this.m_SqlQueryExceptionSum);
			info.TryGetValue<long>("SqlExceptionNumber", out this.m_SqlExceptionNumber);
			info.TryGetValue<long>("LockWaitDuration", out this.m_LockWaitDuration);
			info.TryGetValue<string>("VirtualDocumentPath", out this.m_VirtualDocNameAndPath);
			info.TryGetValue<Guid>("ClientCorrelationId", out this.m_ClientCorrelationId);
			info.TryGetValue<long?>("OriginalFileSize", out this.m_OriginalFileSize);
			info.TryGetValue<long?>("FinalFileSize", out this.m_FinalFileSize);
			info.TryGetValue<string>("UsageLimitData", out this.m_UsageLimitData);
			info.TryGetValue<string>("SlowestQueryServer", out this.m_SlowestQueryServer);
			info.TryGetValue<string>("QosFailureTags", out this.m_QosFailureTags);
			info.TryGetValue<Guid>("EdgeEventId", out this.m_EdgeEventId);
			info.TryGetValue<string>("EdgeEnvironment", out this.m_EdgeEnvironment);
			info.TryGetValue<short>("OutboundCallTotalCount", out this.m_OutboundCallTotalCount);
			info.TryGetValue<long>("OutboundCallTotalDuration", out this.m_OutboundCallTotalDuration);
			info.TryGetValue<string>("OutboundCallSlowestName", out this.m_OutboundCallSlowestName);
			info.TryGetValue<long>("OutboundCallSlowestDuration", out this.m_OutboundCallSlowestDuration);
			info.TryGetValue<string>("EventName", out this.m_EventName);
			info.TryGetValue<long?>("RoundtripMilliseconds", out this.m_RoundtripMilliseconds);
			info.TryGetValue<int>("UserPort", out this.m_UserPort);
			info.TryGetValue<int>("ReqStartCBStatus", out this.m_ReqStartMachineStatus);
			info.TryGetValue<int>("ReqEndCBStatus", out this.m_ReqEndMachineStatus);
			info.TryGetValue<byte[]>("CobaltTelemetry", out this.m_CobaltTelemetry);
			info.TryGetValue<long?>("FirstByteMilliseconds", out this.m_FirstByteMilliseconds);
			info.TryGetValue<long?>("LastByteMilliseconds", out this.m_LastByteMilliseconds);
			info.TryGetValue<long?>("ReqContentLength", out this.m_ReqContentLength);
			info.TryGetValue<int?>("CobaltClientScenarioInfo", out this.m_CobaltClientScenarioInfo);
			info.TryGetValue<string>("CobaltContentRequestResult", out this.m_CobaltContentRequestResult);
			info.TryGetValue<int>("ReqWindowScaleOption", out this.m_ReqWindowScaleOption);
			info.TryGetValue<int>("ReqPacketRetransmitCount", out this.m_ReqPacketRetransmitCount);
			info.TryGetValue<int>("ReqSmoothedRtt", out this.m_ReqSmoothedRtt);
			info.TryGetValue<string>("DocumentPathOriginalCasing", out this.m_DocNameAndPathOriginalCasing);
			info.TryGetValue<string>("RequestStatsHeaderValue", out this.m_XRequestStats);
			info.TryGetValue<string>("NAPIStatValue", out this.m_NApiStatValue);
			info.TryGetValue<long?>("ResponseLengthBytes", out this.m_ResponseLengthBytes);
			info.TryGetValue<string>("PerfStats", out this.m_PerfStats);
			info.TryGetValue<string>("EdgeRefString", out this.m_EdgeRefString);
			if (!SPKillSwitch.IsActivated(SPRequestModule.RequestUsageSyntheticKillSwitchId, "12/12/2017", "SyntheticRequestUsage"))
			{
				info.TryGetValue<string>("SyntheticRequestType", out this.m_SyntheticRequestType);
			}
			if (!SPUtility.DisableRequestUsageFileSyncLog)
			{
				info.TryGetValue<string>("FileSyncRequestValues", out this.m_FileSyncRequestValues);
				info.TryGetValue<string>("FileSyncResponseValues", out this.m_FileSyncResponseValues);
			}
			if (!SPUtility.DisableRequestUsageWopiRequestLog)
			{
				info.TryGetValue<string>("WopiRequest", out this.m_WopiRequest);
			}
		}

		// Token: 0x06008174 RID: 33140 RVA: 0x003A5239 File Offset: 0x003A3439
		internal static SPRequestUsageEntry FromDataRecord(IDataRecord dataRecord)
		{
			return new SPRequestUsageEntry(SPDiagnosticsEntry.GetKeyValuePairFromDataRecord(dataRecord));
		}

		// Token: 0x06008175 RID: 33141 RVA: 0x003A5248 File Offset: 0x003A3448
		public SPRequestUsageEntry(object[] value)
			: base(value)
		{
			int commonColumnCount = SPUsageEntry.CommonColumnCount;
			this.m_WebApplicationId = (Guid)value[commonColumnCount++];
			this.m_ServerUrl = (string)value[commonColumnCount++];
			this.m_SiteId = (Guid)value[commonColumnCount++];
			this.m_SiteUrl = (string)value[commonColumnCount++];
			this.m_WebId = (Guid)value[commonColumnCount++];
			this.m_WebUrl = (string)value[commonColumnCount++];
			this.m_DocNameAndPath = (string)value[commonColumnCount++];
			this.m_ContentTypeId = (string)value[commonColumnCount++];
			this.m_QueryString = (string)value[commonColumnCount++];
			this.m_BytesSent = (int)value[commonColumnCount++];
			this.m_HttpStatus = (short)value[commonColumnCount++];
			this.m_SessionId = (string)value[commonColumnCount++];
			this.m_ReferrerUrl = (string)value[commonColumnCount++];
			this.m_ReferrerQueryString = (string)value[commonColumnCount++];
			this.m_Browser = (string)value[commonColumnCount++];
			this.m_UserAgent = (string)value[commonColumnCount++];
			this.m_UserAddress = (string)value[commonColumnCount++];
			this.RequestCount = (short)value[commonColumnCount++];
			this.QueryCount = (short)value[commonColumnCount++];
			this.m_QueryDurationSum = (long)value[commonColumnCount++];
			this.ServiceCallCount = (short)value[commonColumnCount++];
			this.m_ServiceCallDurationSum = (long)value[commonColumnCount++];
			this.OperationCount = (long)value[commonColumnCount++];
			this.m_Duration = (long)value[commonColumnCount++];
			this.m_RequestType = (string)value[commonColumnCount++];
			this.m_Title = (string)value[commonColumnCount++];
			this.m_SqlLogicalReads = (long)value[commonColumnCount++];
			this.m_CPUMCycles = (long)value[commonColumnCount++];
			this.m_CPUDuration = (long)value[commonColumnCount++];
			this.m_distributedCacheReads = (long)value[commonColumnCount++];
			this.m_distributedCacheReadsDuration = (long)value[commonColumnCount++];
			this.m_distributedCacheReadsSize = (long)value[commonColumnCount++];
			this.m_distributedCacheWrites = (long)value[commonColumnCount++];
			this.m_distributedCacheWritesDuration = (long)value[commonColumnCount++];
			this.m_distributedCacheWritesSize = (long)value[commonColumnCount++];
			this.m_distributedCacheMisses = (long)value[commonColumnCount++];
			this.m_distributedCacheHits = (long)value[commonColumnCount++];
			this.m_distributedCacheFailures = (long)value[commonColumnCount++];
			this.m_distributedCachedObjectsRequested = (long)value[commonColumnCount++];
			this.m_ManagedMemoryBytes = (long?)value[commonColumnCount++];
			this.m_ManagedMemoryBytesLOH = (long?)value[commonColumnCount++];
			this.m_IisLatency = (long?)value[commonColumnCount++];
			this.m_RequestManagementRoutedServerUrl = (string)value[commonColumnCount++];
			this.m_RequestManagementThrottled = (bool)value[commonColumnCount++];
			this.m_RequestManagementUploadDuration = (long?)value[commonColumnCount++];
			this.m_RequestManagementResponseDuration = (long?)value[commonColumnCount++];
			this.m_RequestManagementDownloadDuration = (long?)value[commonColumnCount++];
			this.m_HeadersForwarded = (string)value[commonColumnCount++];
			this.m_ClaimsAuthenticationTime = (long)value[commonColumnCount++];
			this.m_ClaimsAuthenticationTimeType = (string)value[commonColumnCount++];
			this.m_MUIEnabled = (bool)value[commonColumnCount++];
			this.m_WebCulture = (int)value[commonColumnCount++];
			this.m_UICulture = (int)value[commonColumnCount++];
			this.m_LargeGapStartTag = (string)value[commonColumnCount++];
			this.m_LargeGapEndTag = (string)value[commonColumnCount++];
			this.m_LargeGapTime = (long)value[commonColumnCount++];
			this.m_SQLAzureContentDatabase = (bool)value[commonColumnCount++];
			this.m_UserKey = (string)value[commonColumnCount++];
			this.m_HealthScore = (short?)value[commonColumnCount++];
			this.m_SqlConnectionDurationSum = (long)value[commonColumnCount++];
			this.m_SqlRetries = (long)value[commonColumnCount++];
			this.m_ContentDatabase = (string)value[commonColumnCount++];
			this.m_AppId = (string)value[commonColumnCount++];
			this.m_AppTitle = (string)value[commonColumnCount++];
			this.m_ClientTag = (string)value[commonColumnCount++];
			this.m_TraceTags = (string)value[commonColumnCount++];
			this.m_ClientSvcCall = (short?)value[commonColumnCount++];
			this.m_RequestId = (Guid)value[commonColumnCount++];
			this.m_SlowestQueryDatabase = (string)value[commonColumnCount++];
			this.m_SlowestQueryDuration = (long)value[commonColumnCount++];
			this.m_SqlConnectionExceptionSum = (long)value[commonColumnCount++];
			this.m_SqlQueryExceptionSum = (long)value[commonColumnCount++];
			this.m_SqlExceptionNumber = (long)value[commonColumnCount++];
			this.m_LockWaitDuration = (long)value[commonColumnCount++];
			this.m_VirtualDocNameAndPath = (string)value[commonColumnCount++];
			this.m_ClientCorrelationId = (Guid)value[commonColumnCount++];
			this.m_OriginalFileSize = (long?)value[commonColumnCount++];
			this.m_FinalFileSize = (long?)value[commonColumnCount++];
			this.m_UsageLimitData = (string)value[commonColumnCount++];
			this.m_SlowestQueryServer = (string)value[commonColumnCount++];
			this.m_QosFailureTags = (string)value[commonColumnCount++];
			this.m_EdgeEventId = (Guid)value[commonColumnCount++];
			this.m_EdgeEnvironment = (string)value[commonColumnCount++];
			this.m_OutboundCallTotalCount = (short)value[commonColumnCount++];
			this.m_OutboundCallTotalDuration = (long)value[commonColumnCount++];
			this.m_OutboundCallSlowestName = (string)value[commonColumnCount++];
			this.m_OutboundCallSlowestDuration = (long)value[commonColumnCount++];
			this.m_EventName = (string)value[commonColumnCount++];
			this.m_RoundtripMilliseconds = (long?)value[commonColumnCount++];
			this.m_UserPort = (int)value[commonColumnCount++];
			this.m_ReqStartMachineStatus = (int)value[commonColumnCount++];
			this.m_ReqEndMachineStatus = (int)value[commonColumnCount++];
			this.m_CobaltTelemetry = (byte[])value[commonColumnCount++];
			this.m_FirstByteMilliseconds = (long?)value[commonColumnCount++];
			this.m_LastByteMilliseconds = (long?)value[commonColumnCount++];
			this.m_ReqContentLength = (long?)value[commonColumnCount++];
			this.m_CobaltClientScenarioInfo = (int?)value[commonColumnCount++];
			this.m_CobaltContentRequestResult = (string)value[commonColumnCount++];
			this.m_ReqWindowScaleOption = (int)value[commonColumnCount++];
			this.m_ReqPacketRetransmitCount = (int)value[commonColumnCount++];
			this.m_ReqSmoothedRtt = (int)value[commonColumnCount++];
			this.m_DocNameAndPathOriginalCasing = (string)value[commonColumnCount++];
			this.m_XRequestStats = (string)value[commonColumnCount++];
			this.m_NApiStatValue = (string)value[commonColumnCount++];
			this.m_ResponseLengthBytes = (long?)value[commonColumnCount++];
			this.m_PerfStats = (string)value[commonColumnCount++];
			this.m_EdgeRefString = (string)value[commonColumnCount++];
			if (!SPKillSwitch.IsActivated(SPRequestModule.RequestUsageSyntheticKillSwitchId, "12/12/2017", "SyntheticRequestUsage"))
			{
				this.m_SyntheticRequestType = (string)value[commonColumnCount++];
			}
			if (!SPUtility.DisableRequestUsageFileSyncLog)
			{
				this.m_FileSyncRequestValues = (string)value[commonColumnCount++];
				this.m_FileSyncResponseValues = (string)value[commonColumnCount++];
			}
			if (!SPUtility.DisableRequestUsageWopiRequestLog)
			{
				this.m_WopiRequest = (string)value[commonColumnCount++];
			}
		}

		// Token: 0x17002628 RID: 9768
		// (get) Token: 0x06008176 RID: 33142 RVA: 0x003A5A54 File Offset: 0x003A3C54
		public override Type ParentType
		{
			get
			{
				return typeof(SPRequestUsageDefinition);
			}
		}

		// Token: 0x17002629 RID: 9769
		// (get) Token: 0x06008177 RID: 33143 RVA: 0x003A5A60 File Offset: 0x003A3C60
		// (set) Token: 0x06008178 RID: 33144 RVA: 0x003A5A68 File Offset: 0x003A3C68
		public string RequestType
		{
			get
			{
				return this.m_RequestType;
			}
			set
			{
				this.m_RequestType = value;
			}
		}

		// Token: 0x1700262A RID: 9770
		// (get) Token: 0x06008179 RID: 33145 RVA: 0x003A5A71 File Offset: 0x003A3C71
		// (set) Token: 0x0600817A RID: 33146 RVA: 0x003A5A79 File Offset: 0x003A3C79
		public string Title
		{
			get
			{
				return this.m_Title;
			}
			set
			{
				this.m_Title = value;
			}
		}

		// Token: 0x1700262B RID: 9771
		// (get) Token: 0x0600817B RID: 33147 RVA: 0x003A5A82 File Offset: 0x003A3C82
		// (set) Token: 0x0600817C RID: 33148 RVA: 0x003A5A8A File Offset: 0x003A3C8A
		public Guid WebApplicationId
		{
			get
			{
				return this.m_WebApplicationId;
			}
			set
			{
				this.m_WebApplicationId = value;
			}
		}

		// Token: 0x1700262C RID: 9772
		// (get) Token: 0x0600817D RID: 33149 RVA: 0x003A5A93 File Offset: 0x003A3C93
		// (set) Token: 0x0600817E RID: 33150 RVA: 0x003A5A9B File Offset: 0x003A3C9B
		public string ServerUrl
		{
			get
			{
				return this.m_ServerUrl;
			}
			set
			{
				this.m_ServerUrl = value;
			}
		}

		// Token: 0x1700262D RID: 9773
		// (get) Token: 0x0600817F RID: 33151 RVA: 0x003A5AA4 File Offset: 0x003A3CA4
		// (set) Token: 0x06008180 RID: 33152 RVA: 0x003A5AAC File Offset: 0x003A3CAC
		public Guid SiteId
		{
			get
			{
				return this.m_SiteId;
			}
			set
			{
				this.m_SiteId = value;
			}
		}

		// Token: 0x1700262E RID: 9774
		// (get) Token: 0x06008181 RID: 33153 RVA: 0x003A5AB5 File Offset: 0x003A3CB5
		// (set) Token: 0x06008182 RID: 33154 RVA: 0x003A5ABD File Offset: 0x003A3CBD
		public string SiteUrl
		{
			get
			{
				return this.m_SiteUrl;
			}
			set
			{
				this.m_SiteUrl = value;
			}
		}

		// Token: 0x1700262F RID: 9775
		// (get) Token: 0x06008183 RID: 33155 RVA: 0x003A5AC6 File Offset: 0x003A3CC6
		// (set) Token: 0x06008184 RID: 33156 RVA: 0x003A5ACE File Offset: 0x003A3CCE
		public Guid WebId
		{
			get
			{
				return this.m_WebId;
			}
			set
			{
				this.m_WebId = value;
			}
		}

		// Token: 0x17002630 RID: 9776
		// (get) Token: 0x06008185 RID: 33157 RVA: 0x003A5AD7 File Offset: 0x003A3CD7
		// (set) Token: 0x06008186 RID: 33158 RVA: 0x003A5ADF File Offset: 0x003A3CDF
		public string WebUrl
		{
			get
			{
				return this.m_WebUrl;
			}
			set
			{
				this.m_WebUrl = value;
			}
		}

		// Token: 0x17002631 RID: 9777
		// (get) Token: 0x06008187 RID: 33159 RVA: 0x003A5AE8 File Offset: 0x003A3CE8
		// (set) Token: 0x06008188 RID: 33160 RVA: 0x003A5AF0 File Offset: 0x003A3CF0
		public string DocNameAndPath
		{
			get
			{
				return this.m_DocNameAndPathOriginalCasing;
			}
			set
			{
				this.m_DocNameAndPath = value.ToLowerInvariant();
				this.m_DocNameAndPathOriginalCasing = value;
			}
		}

		// Token: 0x17002632 RID: 9778
		// (get) Token: 0x06008189 RID: 33161 RVA: 0x003A5B05 File Offset: 0x003A3D05
		// (set) Token: 0x0600818A RID: 33162 RVA: 0x003A5B0D File Offset: 0x003A3D0D
		public string ContentTypeId
		{
			get
			{
				return this.m_ContentTypeId;
			}
			set
			{
				this.m_ContentTypeId = value;
			}
		}

		// Token: 0x17002633 RID: 9779
		// (get) Token: 0x0600818B RID: 33163 RVA: 0x003A5B16 File Offset: 0x003A3D16
		// (set) Token: 0x0600818C RID: 33164 RVA: 0x003A5B1E File Offset: 0x003A3D1E
		public string QueryString
		{
			get
			{
				return this.m_QueryString;
			}
			set
			{
				this.m_QueryString = value;
			}
		}

		// Token: 0x17002634 RID: 9780
		// (get) Token: 0x0600818D RID: 33165 RVA: 0x003A5B27 File Offset: 0x003A3D27
		// (set) Token: 0x0600818E RID: 33166 RVA: 0x003A5B2F File Offset: 0x003A3D2F
		public int BytesSent
		{
			get
			{
				return this.m_BytesSent;
			}
			set
			{
				this.m_BytesSent = value;
			}
		}

		// Token: 0x17002635 RID: 9781
		// (get) Token: 0x0600818F RID: 33167 RVA: 0x003A5B38 File Offset: 0x003A3D38
		// (set) Token: 0x06008190 RID: 33168 RVA: 0x003A5B40 File Offset: 0x003A3D40
		public short HttpStatus
		{
			get
			{
				return this.m_HttpStatus;
			}
			set
			{
				this.m_HttpStatus = value;
			}
		}

		// Token: 0x17002636 RID: 9782
		// (get) Token: 0x06008191 RID: 33169 RVA: 0x003A5B49 File Offset: 0x003A3D49
		// (set) Token: 0x06008192 RID: 33170 RVA: 0x003A5B51 File Offset: 0x003A3D51
		public string SessionId
		{
			get
			{
				return this.m_SessionId;
			}
			set
			{
				this.m_SessionId = value;
			}
		}

		// Token: 0x17002637 RID: 9783
		// (get) Token: 0x06008193 RID: 33171 RVA: 0x003A5B5A File Offset: 0x003A3D5A
		// (set) Token: 0x06008194 RID: 33172 RVA: 0x003A5B62 File Offset: 0x003A3D62
		public string ReferrerQueryString
		{
			get
			{
				return this.m_ReferrerQueryString;
			}
			set
			{
				this.m_ReferrerQueryString = value;
			}
		}

		// Token: 0x17002638 RID: 9784
		// (get) Token: 0x06008195 RID: 33173 RVA: 0x003A5B6B File Offset: 0x003A3D6B
		// (set) Token: 0x06008196 RID: 33174 RVA: 0x003A5B73 File Offset: 0x003A3D73
		public string ReferrerUrl
		{
			get
			{
				return this.m_ReferrerUrl;
			}
			set
			{
				this.m_ReferrerUrl = value;
			}
		}

		// Token: 0x17002639 RID: 9785
		// (get) Token: 0x06008197 RID: 33175 RVA: 0x003A5B7C File Offset: 0x003A3D7C
		// (set) Token: 0x06008198 RID: 33176 RVA: 0x003A5B84 File Offset: 0x003A3D84
		public string Browser
		{
			get
			{
				return this.m_Browser;
			}
			set
			{
				this.m_Browser = value;
			}
		}

		// Token: 0x1700263A RID: 9786
		// (get) Token: 0x06008199 RID: 33177 RVA: 0x003A5B8D File Offset: 0x003A3D8D
		// (set) Token: 0x0600819A RID: 33178 RVA: 0x003A5B95 File Offset: 0x003A3D95
		public string UserAgent
		{
			get
			{
				return this.m_UserAgent;
			}
			set
			{
				this.m_UserAgent = value;
			}
		}

		// Token: 0x1700263B RID: 9787
		// (get) Token: 0x0600819B RID: 33179 RVA: 0x003A5B9E File Offset: 0x003A3D9E
		// (set) Token: 0x0600819C RID: 33180 RVA: 0x003A5BA6 File Offset: 0x003A3DA6
		public string UserAddress
		{
			get
			{
				return this.m_UserAddress;
			}
			set
			{
				this.m_UserAddress = value;
			}
		}

		// Token: 0x1700263C RID: 9788
		// (get) Token: 0x0600819D RID: 33181 RVA: 0x003A5BAF File Offset: 0x003A3DAF
		// (set) Token: 0x0600819E RID: 33182 RVA: 0x003A5BB7 File Offset: 0x003A3DB7
		public int UserPort
		{
			get
			{
				return this.m_UserPort;
			}
			set
			{
				this.m_UserPort = value;
			}
		}

		// Token: 0x1700263D RID: 9789
		// (get) Token: 0x0600819F RID: 33183 RVA: 0x003A5BC0 File Offset: 0x003A3DC0
		// (set) Token: 0x060081A0 RID: 33184 RVA: 0x003A5BC8 File Offset: 0x003A3DC8
		public int RequestEndMachineStatus
		{
			get
			{
				return this.m_ReqEndMachineStatus;
			}
			set
			{
				this.m_ReqEndMachineStatus = value;
			}
		}

		// Token: 0x1700263E RID: 9790
		// (get) Token: 0x060081A1 RID: 33185 RVA: 0x003A5BD1 File Offset: 0x003A3DD1
		// (set) Token: 0x060081A2 RID: 33186 RVA: 0x003A5BD9 File Offset: 0x003A3DD9
		public int RequestStartMachineStatus
		{
			get
			{
				return this.m_ReqStartMachineStatus;
			}
			set
			{
				this.m_ReqStartMachineStatus = value;
			}
		}

		// Token: 0x1700263F RID: 9791
		// (get) Token: 0x060081A3 RID: 33187 RVA: 0x003A5BE2 File Offset: 0x003A3DE2
		// (set) Token: 0x060081A4 RID: 33188 RVA: 0x003A5BEA File Offset: 0x003A3DEA
		[LoggingField(LogProperty = true)]
		internal int WindowScaleOption
		{
			get
			{
				return this.m_ReqWindowScaleOption;
			}
			set
			{
				this.m_ReqWindowScaleOption = value;
			}
		}

		// Token: 0x17002640 RID: 9792
		// (get) Token: 0x060081A5 RID: 33189 RVA: 0x003A5BF3 File Offset: 0x003A3DF3
		// (set) Token: 0x060081A6 RID: 33190 RVA: 0x003A5BFB File Offset: 0x003A3DFB
		[LoggingField(LogProperty = true)]
		internal int PacketRetransmitCount
		{
			get
			{
				return this.m_ReqPacketRetransmitCount;
			}
			set
			{
				this.m_ReqPacketRetransmitCount = value;
			}
		}

		// Token: 0x17002641 RID: 9793
		// (get) Token: 0x060081A7 RID: 33191 RVA: 0x003A5C04 File Offset: 0x003A3E04
		// (set) Token: 0x060081A8 RID: 33192 RVA: 0x003A5C0C File Offset: 0x003A3E0C
		[LoggingField(LogProperty = true)]
		internal int SmoothedRoundTripTime
		{
			get
			{
				return this.m_ReqSmoothedRtt;
			}
			set
			{
				this.m_ReqSmoothedRtt = value;
			}
		}

		// Token: 0x17002642 RID: 9794
		// (get) Token: 0x060081A9 RID: 33193 RVA: 0x003A5C15 File Offset: 0x003A3E15
		// (set) Token: 0x060081AA RID: 33194 RVA: 0x003A5C1D File Offset: 0x003A3E1D
		[LoggingField(LogProperty = true)]
		internal string NetApiAddlStats
		{
			get
			{
				return this.m_NApiStatValue;
			}
			set
			{
				this.m_NApiStatValue = value;
				if (this.m_NApiStatValue != null && this.m_NApiStatValue.Length >= 256)
				{
					this.m_NApiStatValue = this.m_NApiStatValue.Substring(0, 256);
				}
			}
		}

		// Token: 0x17002643 RID: 9795
		// (get) Token: 0x060081AB RID: 33195 RVA: 0x003A5C57 File Offset: 0x003A3E57
		// (set) Token: 0x060081AC RID: 33196 RVA: 0x003A5C5F File Offset: 0x003A3E5F
		[LoggingField(LogProperty = true)]
		internal string EdgeRefString
		{
			get
			{
				return this.m_EdgeRefString;
			}
			set
			{
				this.m_EdgeRefString = value;
				if (this.m_EdgeRefString != null && this.m_EdgeRefString.Length >= 128)
				{
					this.m_EdgeRefString = this.m_EdgeRefString.Substring(0, 128);
				}
			}
		}

		// Token: 0x17002644 RID: 9796
		// (get) Token: 0x060081AD RID: 33197 RVA: 0x003A5C99 File Offset: 0x003A3E99
		// (set) Token: 0x060081AE RID: 33198 RVA: 0x003A5CA1 File Offset: 0x003A3EA1
		public short RequestCount
		{
			get
			{
				return this.m_Requests;
			}
			set
			{
				this.m_Requests = value;
			}
		}

		// Token: 0x17002645 RID: 9797
		// (get) Token: 0x060081AF RID: 33199 RVA: 0x003A5CAA File Offset: 0x003A3EAA
		// (set) Token: 0x060081B0 RID: 33200 RVA: 0x003A5CB2 File Offset: 0x003A3EB2
		public short QueryCount
		{
			get
			{
				return this.m_Queries;
			}
			set
			{
				this.m_Queries = value;
			}
		}

		// Token: 0x17002646 RID: 9798
		// (get) Token: 0x060081B1 RID: 33201 RVA: 0x003A5CBB File Offset: 0x003A3EBB
		// (set) Token: 0x060081B2 RID: 33202 RVA: 0x003A5CC3 File Offset: 0x003A3EC3
		public long QueryDurationSum
		{
			get
			{
				return this.m_QueryDurationSum;
			}
			set
			{
				this.m_QueryDurationSum = value;
			}
		}

		// Token: 0x17002647 RID: 9799
		// (get) Token: 0x060081B3 RID: 33203 RVA: 0x003A5CCC File Offset: 0x003A3ECC
		// (set) Token: 0x060081B4 RID: 33204 RVA: 0x003A5CD4 File Offset: 0x003A3ED4
		public short ServiceCallCount
		{
			get
			{
				return this.m_ServiceCalls;
			}
			set
			{
				this.m_ServiceCalls = value;
			}
		}

		// Token: 0x17002648 RID: 9800
		// (get) Token: 0x060081B5 RID: 33205 RVA: 0x003A5CDD File Offset: 0x003A3EDD
		// (set) Token: 0x060081B6 RID: 33206 RVA: 0x003A5CE5 File Offset: 0x003A3EE5
		public long ServiceCallDurationSum
		{
			get
			{
				return this.m_ServiceCallDurationSum;
			}
			set
			{
				this.m_ServiceCallDurationSum = value;
			}
		}

		// Token: 0x17002649 RID: 9801
		// (get) Token: 0x060081B7 RID: 33207 RVA: 0x003A5CEE File Offset: 0x003A3EEE
		// (set) Token: 0x060081B8 RID: 33208 RVA: 0x003A5CF6 File Offset: 0x003A3EF6
		public long OperationCount
		{
			get
			{
				return this.m_Operations;
			}
			set
			{
				this.m_Operations = value;
			}
		}

		// Token: 0x1700264A RID: 9802
		// (get) Token: 0x060081B9 RID: 33209 RVA: 0x003A5CFF File Offset: 0x003A3EFF
		// (set) Token: 0x060081BA RID: 33210 RVA: 0x003A5D07 File Offset: 0x003A3F07
		public long Duration
		{
			get
			{
				return this.m_Duration;
			}
			set
			{
				this.m_Duration = value;
			}
		}

		// Token: 0x1700264B RID: 9803
		// (get) Token: 0x060081BB RID: 33211 RVA: 0x003A5D10 File Offset: 0x003A3F10
		// (set) Token: 0x060081BC RID: 33212 RVA: 0x003A5D18 File Offset: 0x003A3F18
		public long SqlLogicalReads
		{
			get
			{
				return this.m_SqlLogicalReads;
			}
			set
			{
				this.m_SqlLogicalReads = value;
			}
		}

		// Token: 0x1700264C RID: 9804
		// (get) Token: 0x060081BD RID: 33213 RVA: 0x003A5D21 File Offset: 0x003A3F21
		// (set) Token: 0x060081BE RID: 33214 RVA: 0x003A5D29 File Offset: 0x003A3F29
		public long CPUMCycles
		{
			get
			{
				return this.m_CPUMCycles;
			}
			set
			{
				this.m_CPUMCycles = value;
			}
		}

		// Token: 0x1700264D RID: 9805
		// (get) Token: 0x060081BF RID: 33215 RVA: 0x003A5D32 File Offset: 0x003A3F32
		// (set) Token: 0x060081C0 RID: 33216 RVA: 0x003A5D3A File Offset: 0x003A3F3A
		public long CPUDuration
		{
			get
			{
				return this.m_CPUDuration;
			}
			set
			{
				this.m_CPUDuration = value;
			}
		}

		// Token: 0x1700264E RID: 9806
		// (get) Token: 0x060081C1 RID: 33217 RVA: 0x003A5D43 File Offset: 0x003A3F43
		// (set) Token: 0x060081C2 RID: 33218 RVA: 0x003A5D4B File Offset: 0x003A3F4B
		public long DistributedCacheReads
		{
			get
			{
				return this.m_distributedCacheReads;
			}
			set
			{
				this.m_distributedCacheReads = value;
			}
		}

		// Token: 0x1700264F RID: 9807
		// (get) Token: 0x060081C3 RID: 33219 RVA: 0x003A5D54 File Offset: 0x003A3F54
		// (set) Token: 0x060081C4 RID: 33220 RVA: 0x003A5D5C File Offset: 0x003A3F5C
		public long DistributedCacheReadsDuration
		{
			get
			{
				return this.m_distributedCacheReadsDuration;
			}
			set
			{
				this.m_distributedCacheReadsDuration = value;
			}
		}

		// Token: 0x17002650 RID: 9808
		// (get) Token: 0x060081C5 RID: 33221 RVA: 0x003A5D65 File Offset: 0x003A3F65
		// (set) Token: 0x060081C6 RID: 33222 RVA: 0x003A5D6D File Offset: 0x003A3F6D
		public long DistributedCacheWrites
		{
			get
			{
				return this.m_distributedCacheWrites;
			}
			set
			{
				this.m_distributedCacheWrites = value;
			}
		}

		// Token: 0x17002651 RID: 9809
		// (get) Token: 0x060081C7 RID: 33223 RVA: 0x003A5D76 File Offset: 0x003A3F76
		// (set) Token: 0x060081C8 RID: 33224 RVA: 0x003A5D7E File Offset: 0x003A3F7E
		public long DistributedCacheWritesDuration
		{
			get
			{
				return this.m_distributedCacheWritesDuration;
			}
			set
			{
				this.m_distributedCacheWritesDuration = value;
			}
		}

		// Token: 0x17002652 RID: 9810
		// (get) Token: 0x060081C9 RID: 33225 RVA: 0x003A5D87 File Offset: 0x003A3F87
		// (set) Token: 0x060081CA RID: 33226 RVA: 0x003A5D8F File Offset: 0x003A3F8F
		public long DistributedCacheWritesSize
		{
			get
			{
				return this.m_distributedCacheWritesSize;
			}
			set
			{
				this.m_distributedCacheWritesSize = value;
			}
		}

		// Token: 0x17002653 RID: 9811
		// (get) Token: 0x060081CB RID: 33227 RVA: 0x003A5D98 File Offset: 0x003A3F98
		// (set) Token: 0x060081CC RID: 33228 RVA: 0x003A5DA0 File Offset: 0x003A3FA0
		public long DistributedCacheReadsSize
		{
			get
			{
				return this.m_distributedCacheReadsSize;
			}
			set
			{
				this.m_distributedCacheReadsSize = value;
			}
		}

		// Token: 0x17002654 RID: 9812
		// (get) Token: 0x060081CD RID: 33229 RVA: 0x003A5DA9 File Offset: 0x003A3FA9
		// (set) Token: 0x060081CE RID: 33230 RVA: 0x003A5DB1 File Offset: 0x003A3FB1
		public long DistributedCacheMisses
		{
			get
			{
				return this.m_distributedCacheMisses;
			}
			set
			{
				this.m_distributedCacheMisses = value;
			}
		}

		// Token: 0x17002655 RID: 9813
		// (get) Token: 0x060081CF RID: 33231 RVA: 0x003A5DBA File Offset: 0x003A3FBA
		// (set) Token: 0x060081D0 RID: 33232 RVA: 0x003A5DC2 File Offset: 0x003A3FC2
		public long DistributedCacheHits
		{
			get
			{
				return this.m_distributedCacheHits;
			}
			set
			{
				this.m_distributedCacheHits = value;
			}
		}

		// Token: 0x17002656 RID: 9814
		// (get) Token: 0x060081D1 RID: 33233 RVA: 0x003A5DCB File Offset: 0x003A3FCB
		// (set) Token: 0x060081D2 RID: 33234 RVA: 0x003A5DD3 File Offset: 0x003A3FD3
		public long DistributedCacheFailures
		{
			get
			{
				return this.m_distributedCacheFailures;
			}
			set
			{
				this.m_distributedCacheFailures = value;
			}
		}

		// Token: 0x17002657 RID: 9815
		// (get) Token: 0x060081D3 RID: 33235 RVA: 0x003A5DDC File Offset: 0x003A3FDC
		// (set) Token: 0x060081D4 RID: 33236 RVA: 0x003A5DE4 File Offset: 0x003A3FE4
		public long DistributedCachedObjectsRequested
		{
			get
			{
				return this.m_distributedCachedObjectsRequested;
			}
			set
			{
				this.m_distributedCachedObjectsRequested = value;
			}
		}

		// Token: 0x17002658 RID: 9816
		// (get) Token: 0x060081D5 RID: 33237 RVA: 0x003A5DED File Offset: 0x003A3FED
		// (set) Token: 0x060081D6 RID: 33238 RVA: 0x003A5DF5 File Offset: 0x003A3FF5
		public long? ManagedMemoryBytes
		{
			get
			{
				return this.m_ManagedMemoryBytes;
			}
			set
			{
				this.m_ManagedMemoryBytes = value;
			}
		}

		// Token: 0x17002659 RID: 9817
		// (get) Token: 0x060081D7 RID: 33239 RVA: 0x003A5DFE File Offset: 0x003A3FFE
		// (set) Token: 0x060081D8 RID: 33240 RVA: 0x003A5E06 File Offset: 0x003A4006
		public long? ManagedMemoryBytesLOH
		{
			get
			{
				return this.m_ManagedMemoryBytesLOH;
			}
			set
			{
				this.m_ManagedMemoryBytesLOH = value;
			}
		}

		// Token: 0x1700265A RID: 9818
		// (get) Token: 0x060081D9 RID: 33241 RVA: 0x003A5E0F File Offset: 0x003A400F
		// (set) Token: 0x060081DA RID: 33242 RVA: 0x003A5E17 File Offset: 0x003A4017
		public long? IisLatency
		{
			get
			{
				return this.m_IisLatency;
			}
			set
			{
				this.m_IisLatency = value;
			}
		}

		// Token: 0x1700265B RID: 9819
		// (get) Token: 0x060081DB RID: 33243 RVA: 0x003A5E20 File Offset: 0x003A4020
		// (set) Token: 0x060081DC RID: 33244 RVA: 0x003A5E28 File Offset: 0x003A4028
		public string RequestManagementRoutedServerUrl
		{
			get
			{
				return this.m_RequestManagementRoutedServerUrl;
			}
			set
			{
				this.m_RequestManagementRoutedServerUrl = value;
			}
		}

		// Token: 0x1700265C RID: 9820
		// (get) Token: 0x060081DD RID: 33245 RVA: 0x003A5E31 File Offset: 0x003A4031
		// (set) Token: 0x060081DE RID: 33246 RVA: 0x003A5E39 File Offset: 0x003A4039
		public bool RequestManagementThrottled
		{
			get
			{
				return this.m_RequestManagementThrottled;
			}
			set
			{
				this.m_RequestManagementThrottled = value;
			}
		}

		// Token: 0x1700265D RID: 9821
		// (get) Token: 0x060081DF RID: 33247 RVA: 0x003A5E42 File Offset: 0x003A4042
		// (set) Token: 0x060081E0 RID: 33248 RVA: 0x003A5E4A File Offset: 0x003A404A
		public long? RequestManagementUploadDuration
		{
			get
			{
				return this.m_RequestManagementUploadDuration;
			}
			set
			{
				this.m_RequestManagementUploadDuration = value;
			}
		}

		// Token: 0x1700265E RID: 9822
		// (get) Token: 0x060081E1 RID: 33249 RVA: 0x003A5E53 File Offset: 0x003A4053
		// (set) Token: 0x060081E2 RID: 33250 RVA: 0x003A5E5B File Offset: 0x003A405B
		public long? RequestManagementResponseDuration
		{
			get
			{
				return this.m_RequestManagementResponseDuration;
			}
			set
			{
				this.m_RequestManagementResponseDuration = value;
			}
		}

		// Token: 0x1700265F RID: 9823
		// (get) Token: 0x060081E3 RID: 33251 RVA: 0x003A5E64 File Offset: 0x003A4064
		// (set) Token: 0x060081E4 RID: 33252 RVA: 0x003A5E6C File Offset: 0x003A406C
		public long? RequestManagementDownloadDuration
		{
			get
			{
				return this.m_RequestManagementDownloadDuration;
			}
			set
			{
				this.m_RequestManagementDownloadDuration = value;
			}
		}

		// Token: 0x17002660 RID: 9824
		// (get) Token: 0x060081E5 RID: 33253 RVA: 0x003A5E75 File Offset: 0x003A4075
		// (set) Token: 0x060081E6 RID: 33254 RVA: 0x003A5E7D File Offset: 0x003A407D
		public string HeadersForwarded
		{
			get
			{
				return this.m_HeadersForwarded;
			}
			set
			{
				this.m_HeadersForwarded = value;
			}
		}

		// Token: 0x17002661 RID: 9825
		// (get) Token: 0x060081E7 RID: 33255 RVA: 0x003A5E86 File Offset: 0x003A4086
		// (set) Token: 0x060081E8 RID: 33256 RVA: 0x003A5E8E File Offset: 0x003A408E
		public long ClaimsAuthenticationTime
		{
			get
			{
				return this.m_ClaimsAuthenticationTime;
			}
			set
			{
				this.m_ClaimsAuthenticationTime = value;
			}
		}

		// Token: 0x17002662 RID: 9826
		// (get) Token: 0x060081E9 RID: 33257 RVA: 0x003A5E97 File Offset: 0x003A4097
		// (set) Token: 0x060081EA RID: 33258 RVA: 0x003A5E9F File Offset: 0x003A409F
		public string ClaimsAuthenticationTimeType
		{
			get
			{
				return this.m_ClaimsAuthenticationTimeType;
			}
			set
			{
				this.m_ClaimsAuthenticationTimeType = value;
			}
		}

		// Token: 0x17002663 RID: 9827
		// (get) Token: 0x060081EB RID: 33259 RVA: 0x003A5EA8 File Offset: 0x003A40A8
		// (set) Token: 0x060081EC RID: 33260 RVA: 0x003A5EB0 File Offset: 0x003A40B0
		public bool MUIEnabled
		{
			get
			{
				return this.m_MUIEnabled;
			}
			set
			{
				this.m_MUIEnabled = value;
			}
		}

		// Token: 0x17002664 RID: 9828
		// (get) Token: 0x060081ED RID: 33261 RVA: 0x003A5EB9 File Offset: 0x003A40B9
		// (set) Token: 0x060081EE RID: 33262 RVA: 0x003A5EC1 File Offset: 0x003A40C1
		public int WebCulture
		{
			get
			{
				return this.m_WebCulture;
			}
			set
			{
				this.m_WebCulture = value;
			}
		}

		// Token: 0x17002665 RID: 9829
		// (get) Token: 0x060081EF RID: 33263 RVA: 0x003A5ECA File Offset: 0x003A40CA
		// (set) Token: 0x060081F0 RID: 33264 RVA: 0x003A5ED2 File Offset: 0x003A40D2
		public int UICulture
		{
			get
			{
				return this.m_UICulture;
			}
			set
			{
				this.m_UICulture = value;
			}
		}

		// Token: 0x17002666 RID: 9830
		// (get) Token: 0x060081F1 RID: 33265 RVA: 0x003A5EDB File Offset: 0x003A40DB
		// (set) Token: 0x060081F2 RID: 33266 RVA: 0x003A5EE3 File Offset: 0x003A40E3
		public string LargeGapStartTag
		{
			get
			{
				return this.m_LargeGapStartTag;
			}
			set
			{
				this.m_LargeGapStartTag = value;
				if (this.m_LargeGapStartTag != null && this.m_LargeGapStartTag.Length >= 16)
				{
					this.m_LargeGapStartTag = this.m_LargeGapStartTag.Substring(0, 16);
				}
			}
		}

		// Token: 0x17002667 RID: 9831
		// (get) Token: 0x060081F3 RID: 33267 RVA: 0x003A5F17 File Offset: 0x003A4117
		// (set) Token: 0x060081F4 RID: 33268 RVA: 0x003A5F1F File Offset: 0x003A411F
		public string LargeGapEndTag
		{
			get
			{
				return this.m_LargeGapEndTag;
			}
			set
			{
				this.m_LargeGapEndTag = value;
				if (this.m_LargeGapEndTag != null && this.m_LargeGapEndTag.Length >= 16)
				{
					this.m_LargeGapEndTag = this.m_LargeGapEndTag.Substring(0, 16);
				}
			}
		}

		// Token: 0x17002668 RID: 9832
		// (get) Token: 0x060081F5 RID: 33269 RVA: 0x003A5F53 File Offset: 0x003A4153
		// (set) Token: 0x060081F6 RID: 33270 RVA: 0x003A5F5B File Offset: 0x003A415B
		public long LargeGapTime
		{
			get
			{
				return this.m_LargeGapTime;
			}
			set
			{
				this.m_LargeGapTime = value;
			}
		}

		// Token: 0x17002669 RID: 9833
		// (get) Token: 0x060081F7 RID: 33271 RVA: 0x003A5F64 File Offset: 0x003A4164
		// (set) Token: 0x060081F8 RID: 33272 RVA: 0x003A5F6C File Offset: 0x003A416C
		public bool SQLAzureContentDatabase
		{
			get
			{
				return this.m_SQLAzureContentDatabase;
			}
			set
			{
				this.m_SQLAzureContentDatabase = value;
			}
		}

		// Token: 0x1700266A RID: 9834
		// (get) Token: 0x060081F9 RID: 33273 RVA: 0x003A5F75 File Offset: 0x003A4175
		// (set) Token: 0x060081FA RID: 33274 RVA: 0x003A5F7D File Offset: 0x003A417D
		public string UserKey
		{
			get
			{
				return this.m_UserKey;
			}
			set
			{
				this.m_UserKey = value;
				if (this.m_UserKey != null && this.m_UserKey.Length >= 300)
				{
					this.m_UserKey = this.m_UserKey.Substring(0, 300);
				}
			}
		}

		// Token: 0x1700266B RID: 9835
		// (get) Token: 0x060081FB RID: 33275 RVA: 0x003A5FB7 File Offset: 0x003A41B7
		// (set) Token: 0x060081FC RID: 33276 RVA: 0x003A5FBF File Offset: 0x003A41BF
		public short? HealthScore
		{
			get
			{
				return this.m_HealthScore;
			}
			set
			{
				this.m_HealthScore = value;
			}
		}

		// Token: 0x1700266C RID: 9836
		// (get) Token: 0x060081FD RID: 33277 RVA: 0x003A5FC8 File Offset: 0x003A41C8
		// (set) Token: 0x060081FE RID: 33278 RVA: 0x003A5FD0 File Offset: 0x003A41D0
		public long SqlConnectionDurationSum
		{
			get
			{
				return this.m_SqlConnectionDurationSum;
			}
			set
			{
				this.m_SqlConnectionDurationSum = value;
			}
		}

		// Token: 0x1700266D RID: 9837
		// (get) Token: 0x060081FF RID: 33279 RVA: 0x003A5FD9 File Offset: 0x003A41D9
		// (set) Token: 0x06008200 RID: 33280 RVA: 0x003A5FE1 File Offset: 0x003A41E1
		public long SqlConnectionExceptionSum
		{
			get
			{
				return this.m_SqlConnectionExceptionSum;
			}
			set
			{
				this.m_SqlConnectionExceptionSum = value;
			}
		}

		// Token: 0x1700266E RID: 9838
		// (get) Token: 0x06008201 RID: 33281 RVA: 0x003A5FEA File Offset: 0x003A41EA
		// (set) Token: 0x06008202 RID: 33282 RVA: 0x003A5FF2 File Offset: 0x003A41F2
		public long SqlQueryExceptionSum
		{
			get
			{
				return this.m_SqlQueryExceptionSum;
			}
			set
			{
				this.m_SqlQueryExceptionSum = value;
			}
		}

		// Token: 0x1700266F RID: 9839
		// (get) Token: 0x06008203 RID: 33283 RVA: 0x003A5FFB File Offset: 0x003A41FB
		// (set) Token: 0x06008204 RID: 33284 RVA: 0x003A6003 File Offset: 0x003A4203
		public long SqlExceptionNumber
		{
			get
			{
				return this.m_SqlExceptionNumber;
			}
			set
			{
				this.m_SqlExceptionNumber = value;
			}
		}

		// Token: 0x17002670 RID: 9840
		// (get) Token: 0x06008205 RID: 33285 RVA: 0x003A600C File Offset: 0x003A420C
		// (set) Token: 0x06008206 RID: 33286 RVA: 0x003A6014 File Offset: 0x003A4214
		public long SqlRetries
		{
			get
			{
				return this.m_SqlRetries;
			}
			set
			{
				this.m_SqlRetries = value;
			}
		}

		// Token: 0x17002671 RID: 9841
		// (get) Token: 0x06008207 RID: 33287 RVA: 0x003A601D File Offset: 0x003A421D
		// (set) Token: 0x06008208 RID: 33288 RVA: 0x003A6025 File Offset: 0x003A4225
		public string ContentDatabase
		{
			get
			{
				return this.m_ContentDatabase;
			}
			set
			{
				this.m_ContentDatabase = value;
				if (this.m_ContentDatabase != null && this.m_ContentDatabase.Length >= 128)
				{
					this.m_ContentDatabase = this.m_ContentDatabase.Substring(0, 128);
				}
			}
		}

		// Token: 0x17002672 RID: 9842
		// (get) Token: 0x06008209 RID: 33289 RVA: 0x003A605F File Offset: 0x003A425F
		// (set) Token: 0x0600820A RID: 33290 RVA: 0x003A6067 File Offset: 0x003A4267
		public string AppId
		{
			get
			{
				return this.m_AppId;
			}
			set
			{
				this.m_AppId = value;
				if (this.m_AppId != null && this.m_AppId.Length >= 256)
				{
					this.m_AppId = this.m_AppId.Substring(0, 256);
				}
			}
		}

		// Token: 0x17002673 RID: 9843
		// (get) Token: 0x0600820B RID: 33291 RVA: 0x003A60A1 File Offset: 0x003A42A1
		// (set) Token: 0x0600820C RID: 33292 RVA: 0x003A60A9 File Offset: 0x003A42A9
		public string AppTitle
		{
			get
			{
				return this.m_AppTitle;
			}
			set
			{
				this.m_AppTitle = value;
				if (this.m_AppTitle != null && this.m_AppTitle.Length >= 256)
				{
					this.m_AppTitle = this.m_AppTitle.Substring(0, 256);
				}
			}
		}

		// Token: 0x17002674 RID: 9844
		// (get) Token: 0x0600820D RID: 33293 RVA: 0x003A60E3 File Offset: 0x003A42E3
		// (set) Token: 0x0600820E RID: 33294 RVA: 0x003A60EB File Offset: 0x003A42EB
		public string ClientTag
		{
			get
			{
				return this.m_ClientTag;
			}
			set
			{
				this.m_ClientTag = value;
				if (this.m_ClientTag != null && this.m_ClientTag.Length >= 32)
				{
					this.m_ClientTag = this.m_ClientTag.Substring(0, 32);
				}
			}
		}

		// Token: 0x17002675 RID: 9845
		// (get) Token: 0x0600820F RID: 33295 RVA: 0x003A611F File Offset: 0x003A431F
		// (set) Token: 0x06008210 RID: 33296 RVA: 0x003A6127 File Offset: 0x003A4327
		public string TraceTags
		{
			get
			{
				return this.m_TraceTags;
			}
			set
			{
				this.m_TraceTags = value;
				if (this.m_TraceTags != null && this.m_TraceTags.Length >= 3800)
				{
					this.m_TraceTags = this.m_TraceTags.Substring(0, 3800);
				}
			}
		}

		// Token: 0x17002676 RID: 9846
		// (get) Token: 0x06008211 RID: 33297 RVA: 0x003A6161 File Offset: 0x003A4361
		// (set) Token: 0x06008212 RID: 33298 RVA: 0x003A6169 File Offset: 0x003A4369
		public short? ClientSvcCall
		{
			get
			{
				return this.m_ClientSvcCall;
			}
			set
			{
				this.m_ClientSvcCall = value;
			}
		}

		// Token: 0x17002677 RID: 9847
		// (get) Token: 0x06008213 RID: 33299 RVA: 0x003A6172 File Offset: 0x003A4372
		// (set) Token: 0x06008214 RID: 33300 RVA: 0x003A617A File Offset: 0x003A437A
		public Guid RequestId
		{
			get
			{
				return this.m_RequestId;
			}
			set
			{
				this.m_RequestId = value;
			}
		}

		// Token: 0x17002678 RID: 9848
		// (get) Token: 0x06008215 RID: 33301 RVA: 0x003A6183 File Offset: 0x003A4383
		// (set) Token: 0x06008216 RID: 33302 RVA: 0x003A618B File Offset: 0x003A438B
		public Guid EdgeEventId
		{
			get
			{
				return this.m_EdgeEventId;
			}
			set
			{
				this.m_EdgeEventId = value;
			}
		}

		// Token: 0x17002679 RID: 9849
		// (get) Token: 0x06008217 RID: 33303 RVA: 0x003A6194 File Offset: 0x003A4394
		// (set) Token: 0x06008218 RID: 33304 RVA: 0x003A619C File Offset: 0x003A439C
		public string EdgeEnvironment
		{
			get
			{
				return this.m_EdgeEnvironment;
			}
			set
			{
				this.m_EdgeEnvironment = value;
				if (this.m_EdgeEnvironment != null && this.m_EdgeEnvironment.Length >= 128)
				{
					this.m_EdgeEnvironment = this.m_EdgeEnvironment.Substring(0, 128);
				}
			}
		}

		// Token: 0x1700267A RID: 9850
		// (get) Token: 0x06008219 RID: 33305 RVA: 0x003A61D6 File Offset: 0x003A43D6
		// (set) Token: 0x0600821A RID: 33306 RVA: 0x003A61DE File Offset: 0x003A43DE
		public string SlowestQueryDatabase
		{
			get
			{
				return this.m_SlowestQueryDatabase;
			}
			set
			{
				this.m_SlowestQueryDatabase = value;
				if (this.m_SlowestQueryDatabase != null && this.m_SlowestQueryDatabase.Length >= 128)
				{
					this.m_SlowestQueryDatabase = this.m_SlowestQueryDatabase.Substring(0, 128);
				}
			}
		}

		// Token: 0x1700267B RID: 9851
		// (get) Token: 0x0600821B RID: 33307 RVA: 0x003A6218 File Offset: 0x003A4418
		// (set) Token: 0x0600821C RID: 33308 RVA: 0x003A6220 File Offset: 0x003A4420
		public string SlowestQueryServer
		{
			get
			{
				return this.m_SlowestQueryServer;
			}
			set
			{
				this.m_SlowestQueryServer = value;
				if (this.m_SlowestQueryServer != null && this.m_SlowestQueryServer.Length >= 128)
				{
					this.m_SlowestQueryServer = this.m_SlowestQueryServer.Substring(0, 128);
				}
			}
		}

		// Token: 0x1700267C RID: 9852
		// (get) Token: 0x0600821D RID: 33309 RVA: 0x003A625A File Offset: 0x003A445A
		// (set) Token: 0x0600821E RID: 33310 RVA: 0x003A6262 File Offset: 0x003A4462
		public long SlowestQueryDuration
		{
			get
			{
				return this.m_SlowestQueryDuration;
			}
			set
			{
				this.m_SlowestQueryDuration = value;
			}
		}

		// Token: 0x1700267D RID: 9853
		// (get) Token: 0x0600821F RID: 33311 RVA: 0x003A626B File Offset: 0x003A446B
		// (set) Token: 0x06008220 RID: 33312 RVA: 0x003A6273 File Offset: 0x003A4473
		public long LockWaitDuration
		{
			get
			{
				return this.m_LockWaitDuration;
			}
			set
			{
				this.m_LockWaitDuration = value;
			}
		}

		// Token: 0x1700267E RID: 9854
		// (get) Token: 0x06008221 RID: 33313 RVA: 0x003A627C File Offset: 0x003A447C
		// (set) Token: 0x06008222 RID: 33314 RVA: 0x003A6284 File Offset: 0x003A4484
		public int? CobaltClientScenarioInfo
		{
			get
			{
				return this.m_CobaltClientScenarioInfo;
			}
			set
			{
				this.m_CobaltClientScenarioInfo = value;
			}
		}

		// Token: 0x1700267F RID: 9855
		// (get) Token: 0x06008223 RID: 33315 RVA: 0x003A628D File Offset: 0x003A448D
		// (set) Token: 0x06008224 RID: 33316 RVA: 0x003A6295 File Offset: 0x003A4495
		public string CobaltContentRequestResult
		{
			get
			{
				return this.m_CobaltContentRequestResult;
			}
			set
			{
				this.m_CobaltContentRequestResult = value;
			}
		}

		// Token: 0x17002680 RID: 9856
		// (get) Token: 0x06008225 RID: 33317 RVA: 0x003A629E File Offset: 0x003A449E
		// (set) Token: 0x06008226 RID: 33318 RVA: 0x003A62A6 File Offset: 0x003A44A6
		public short OutboundCallTotalCount
		{
			get
			{
				return this.m_OutboundCallTotalCount;
			}
			set
			{
				this.m_OutboundCallTotalCount = value;
			}
		}

		// Token: 0x17002681 RID: 9857
		// (get) Token: 0x06008227 RID: 33319 RVA: 0x003A62AF File Offset: 0x003A44AF
		// (set) Token: 0x06008228 RID: 33320 RVA: 0x003A62B7 File Offset: 0x003A44B7
		public long OutboundCallTotalDuration
		{
			get
			{
				return this.m_OutboundCallTotalDuration;
			}
			set
			{
				this.m_OutboundCallTotalDuration = value;
			}
		}

		// Token: 0x17002682 RID: 9858
		// (get) Token: 0x06008229 RID: 33321 RVA: 0x003A62C0 File Offset: 0x003A44C0
		// (set) Token: 0x0600822A RID: 33322 RVA: 0x003A62C8 File Offset: 0x003A44C8
		[LoggingField(LogProperty = true)]
		internal string OutboundCallSlowestName
		{
			get
			{
				return this.m_OutboundCallSlowestName;
			}
			set
			{
				this.m_OutboundCallSlowestName = value;
				if (this.m_OutboundCallSlowestName != null && this.m_OutboundCallSlowestName.Length >= 128)
				{
					this.m_OutboundCallSlowestName = this.m_OutboundCallSlowestName.Substring(0, 128);
				}
			}
		}

		// Token: 0x17002683 RID: 9859
		// (get) Token: 0x0600822B RID: 33323 RVA: 0x003A6302 File Offset: 0x003A4502
		// (set) Token: 0x0600822C RID: 33324 RVA: 0x003A630A File Offset: 0x003A450A
		[LoggingField(LogProperty = true)]
		internal long OutboundCallSlowestDuration
		{
			get
			{
				return this.m_OutboundCallSlowestDuration;
			}
			set
			{
				this.m_OutboundCallSlowestDuration = value;
			}
		}

		// Token: 0x17002684 RID: 9860
		// (get) Token: 0x0600822D RID: 33325 RVA: 0x003A6313 File Offset: 0x003A4513
		// (set) Token: 0x0600822E RID: 33326 RVA: 0x003A631B File Offset: 0x003A451B
		[LoggingField(LogProperty = true)]
		internal string UsageLimitData
		{
			get
			{
				return this.m_UsageLimitData;
			}
			set
			{
				this.m_UsageLimitData = value;
			}
		}

		// Token: 0x17002685 RID: 9861
		// (get) Token: 0x0600822F RID: 33327 RVA: 0x003A6324 File Offset: 0x003A4524
		// (set) Token: 0x06008230 RID: 33328 RVA: 0x003A632C File Offset: 0x003A452C
		public string VirtualDocNameAndPath
		{
			get
			{
				return this.m_VirtualDocNameAndPath;
			}
			set
			{
				this.m_VirtualDocNameAndPath = value;
			}
		}

		// Token: 0x17002686 RID: 9862
		// (get) Token: 0x06008231 RID: 33329 RVA: 0x003A6335 File Offset: 0x003A4535
		// (set) Token: 0x06008232 RID: 33330 RVA: 0x003A633D File Offset: 0x003A453D
		public Guid ClientCorrelationId
		{
			get
			{
				return this.m_ClientCorrelationId;
			}
			set
			{
				this.m_ClientCorrelationId = value;
			}
		}

		// Token: 0x17002687 RID: 9863
		// (get) Token: 0x06008233 RID: 33331 RVA: 0x003A6346 File Offset: 0x003A4546
		// (set) Token: 0x06008234 RID: 33332 RVA: 0x003A634E File Offset: 0x003A454E
		public long? OriginalFileSize
		{
			get
			{
				return this.m_OriginalFileSize;
			}
			set
			{
				this.m_OriginalFileSize = value;
			}
		}

		// Token: 0x17002688 RID: 9864
		// (get) Token: 0x06008235 RID: 33333 RVA: 0x003A6357 File Offset: 0x003A4557
		// (set) Token: 0x06008236 RID: 33334 RVA: 0x003A635F File Offset: 0x003A455F
		public long? FinalFileSize
		{
			get
			{
				return this.m_FinalFileSize;
			}
			set
			{
				this.m_FinalFileSize = value;
			}
		}

		// Token: 0x17002689 RID: 9865
		// (get) Token: 0x06008237 RID: 33335 RVA: 0x003A6368 File Offset: 0x003A4568
		// (set) Token: 0x06008238 RID: 33336 RVA: 0x003A6370 File Offset: 0x003A4570
		public string EventName
		{
			get
			{
				return this.m_EventName;
			}
			set
			{
				this.m_EventName = value;
			}
		}

		// Token: 0x1700268A RID: 9866
		// (get) Token: 0x06008239 RID: 33337 RVA: 0x003A6379 File Offset: 0x003A4579
		// (set) Token: 0x0600823A RID: 33338 RVA: 0x003A6381 File Offset: 0x003A4581
		public long? RoundtripMilliseconds
		{
			get
			{
				return this.m_RoundtripMilliseconds;
			}
			set
			{
				this.m_RoundtripMilliseconds = value;
			}
		}

		// Token: 0x1700268B RID: 9867
		// (get) Token: 0x0600823B RID: 33339 RVA: 0x003A638A File Offset: 0x003A458A
		// (set) Token: 0x0600823C RID: 33340 RVA: 0x003A639C File Offset: 0x003A459C
		public byte[] CobaltTelemetry
		{
			get
			{
				return this.m_CobaltTelemetry;
			}
			set
			{
				if (value == null)
				{
					this.m_CobaltTelemetry = null;
					return;
				}
				if (value.Length <= 512)
				{
					this.m_CobaltTelemetry = value;
					return;
				}
				ULS.SendTraceTag(17159123U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, string.Format("The given CobaltTelemetry serialized size ({0} bytes) exceeds RequestUsage max size of {1} bytes. Omitting from RequestUsage.", value.Length, 512));
				this.m_CobaltTelemetry = new byte[] { 11, 22, 254, 237 };
			}
		}

		// Token: 0x1700268C RID: 9868
		// (get) Token: 0x0600823D RID: 33341 RVA: 0x003A640A File Offset: 0x003A460A
		public string CobaltTelemetryAsBase64
		{
			get
			{
				if (this.m_CobaltTelemetry == null)
				{
					return null;
				}
				return Convert.ToBase64String(this.m_CobaltTelemetry);
			}
		}

		// Token: 0x1700268D RID: 9869
		// (get) Token: 0x0600823E RID: 33342 RVA: 0x003A6421 File Offset: 0x003A4621
		// (set) Token: 0x0600823F RID: 33343 RVA: 0x003A6429 File Offset: 0x003A4629
		public string QosFailureTags
		{
			get
			{
				return this.m_QosFailureTags;
			}
			set
			{
				this.m_QosFailureTags = value;
				if (this.m_QosFailureTags != null && this.m_QosFailureTags.Length >= 3800)
				{
					this.m_QosFailureTags = this.m_QosFailureTags.Substring(0, 3800);
				}
			}
		}

		// Token: 0x1700268E RID: 9870
		// (get) Token: 0x06008240 RID: 33344 RVA: 0x003A6463 File Offset: 0x003A4663
		// (set) Token: 0x06008241 RID: 33345 RVA: 0x003A646B File Offset: 0x003A466B
		public long? FirstByteMilliseconds
		{
			get
			{
				return this.m_FirstByteMilliseconds;
			}
			set
			{
				this.m_FirstByteMilliseconds = value;
			}
		}

		// Token: 0x1700268F RID: 9871
		// (get) Token: 0x06008242 RID: 33346 RVA: 0x003A6474 File Offset: 0x003A4674
		// (set) Token: 0x06008243 RID: 33347 RVA: 0x003A647C File Offset: 0x003A467C
		public long? LastByteMilliseconds
		{
			get
			{
				return this.m_LastByteMilliseconds;
			}
			set
			{
				this.m_LastByteMilliseconds = value;
			}
		}

		// Token: 0x17002690 RID: 9872
		// (get) Token: 0x06008244 RID: 33348 RVA: 0x003A6485 File Offset: 0x003A4685
		// (set) Token: 0x06008245 RID: 33349 RVA: 0x003A648D File Offset: 0x003A468D
		public long? ReqContentLength
		{
			get
			{
				return this.m_ReqContentLength;
			}
			set
			{
				this.m_ReqContentLength = value;
			}
		}

		// Token: 0x17002691 RID: 9873
		// (get) Token: 0x06008246 RID: 33350 RVA: 0x003A6496 File Offset: 0x003A4696
		// (set) Token: 0x06008247 RID: 33351 RVA: 0x003A649E File Offset: 0x003A469E
		[LoggingField(LogProperty = true)]
		internal string RequestStatsHeaderValue
		{
			get
			{
				return this.m_XRequestStats;
			}
			set
			{
				this.m_XRequestStats = value;
				if (this.m_XRequestStats != null && this.m_XRequestStats.Length >= 255)
				{
					this.m_XRequestStats = this.m_XRequestStats.Substring(0, 255);
				}
			}
		}

		// Token: 0x17002692 RID: 9874
		// (get) Token: 0x06008248 RID: 33352 RVA: 0x003A64D8 File Offset: 0x003A46D8
		// (set) Token: 0x06008249 RID: 33353 RVA: 0x003A64E0 File Offset: 0x003A46E0
		[LoggingField(LogProperty = true)]
		internal long? ResponseLengthBytes
		{
			get
			{
				return this.m_ResponseLengthBytes;
			}
			set
			{
				this.m_ResponseLengthBytes = value;
			}
		}

		// Token: 0x17002693 RID: 9875
		// (get) Token: 0x0600824A RID: 33354 RVA: 0x003A64E9 File Offset: 0x003A46E9
		// (set) Token: 0x0600824B RID: 33355 RVA: 0x003A64F1 File Offset: 0x003A46F1
		[LoggingField(LogProperty = true)]
		internal string PerfStats
		{
			get
			{
				return this.m_PerfStats;
			}
			set
			{
				this.m_PerfStats = value;
				if (this.m_PerfStats != null && this.m_PerfStats.Length >= 512)
				{
					this.m_PerfStats = this.m_PerfStats.Substring(0, 512);
				}
			}
		}

		// Token: 0x17002694 RID: 9876
		// (get) Token: 0x0600824C RID: 33356 RVA: 0x003A652B File Offset: 0x003A472B
		// (set) Token: 0x0600824D RID: 33357 RVA: 0x003A6533 File Offset: 0x003A4733
		[LoggingField(LogProperty = true)]
		internal string FileSyncRequestValues
		{
			get
			{
				return this.m_FileSyncRequestValues;
			}
			set
			{
				this.m_FileSyncRequestValues = value;
			}
		}

		// Token: 0x17002695 RID: 9877
		// (get) Token: 0x0600824E RID: 33358 RVA: 0x003A653C File Offset: 0x003A473C
		// (set) Token: 0x0600824F RID: 33359 RVA: 0x003A6544 File Offset: 0x003A4744
		[LoggingField(LogProperty = true)]
		internal string FileSyncResponseValues
		{
			get
			{
				return this.m_FileSyncResponseValues;
			}
			set
			{
				this.m_FileSyncResponseValues = value;
			}
		}

		// Token: 0x17002696 RID: 9878
		// (get) Token: 0x06008250 RID: 33360 RVA: 0x003A654D File Offset: 0x003A474D
		// (set) Token: 0x06008251 RID: 33361 RVA: 0x003A6555 File Offset: 0x003A4755
		[LoggingField(LogProperty = true)]
		internal string WopiRequest
		{
			get
			{
				return this.m_WopiRequest;
			}
			set
			{
				this.m_WopiRequest = value;
			}
		}

		// Token: 0x17002697 RID: 9879
		// (get) Token: 0x06008252 RID: 33362 RVA: 0x003A655E File Offset: 0x003A475E
		// (set) Token: 0x06008253 RID: 33363 RVA: 0x003A6566 File Offset: 0x003A4766
		[LoggingField(LogProperty = true)]
		internal string SyntheticRequestType
		{
			get
			{
				return this.m_SyntheticRequestType;
			}
			set
			{
				this.m_SyntheticRequestType = value;
			}
		}

		// Token: 0x06008254 RID: 33364 RVA: 0x003A6570 File Offset: 0x003A4770
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			base.GetBaseObjectData(info);
			info.AddValue("WebApplicationId", this.m_WebApplicationId);
			info.AddValue("ServerUrl", this.m_ServerUrl);
			info.AddValue("SiteId", this.m_SiteId);
			info.AddValue("SiteUrl", this.m_SiteUrl);
			info.AddValue("WebId", this.m_WebId);
			info.AddValue("WebUrl", this.m_WebUrl);
			info.AddValue("DocumentPath", this.m_DocNameAndPath);
			info.AddValue("ContentTypeId", this.m_ContentTypeId);
			info.AddValue("QueryString", this.m_QueryString);
			info.AddValue("BytesConsumed", this.m_BytesSent);
			info.AddValue("HttpStatus", this.m_HttpStatus);
			info.AddValue("SessionId", this.m_SessionId);
			info.AddValue("ReferrerUrl", this.m_ReferrerUrl);
			info.AddValue("ReferrerQueryString", this.m_ReferrerQueryString);
			info.AddValue("Browser", this.m_Browser);
			info.AddValue("UserAgent", this.m_UserAgent);
			info.AddValue("UserAddress", this.m_UserAddress);
			info.AddValue("RequestCount", this.m_Requests);
			info.AddValue("QueryCount", this.m_Queries);
			info.AddValue("QueryDurationSum", this.m_QueryDurationSum);
			info.AddValue("ServiceCallCount", this.m_ServiceCalls);
			info.AddValue("ServiceCallDurationSum", this.m_ServiceCallDurationSum);
			info.AddValue("OperationCount", this.m_Operations);
			info.AddValue("Duration", this.m_Duration);
			info.AddValue("RequestType", this.m_RequestType);
			info.AddValue("Title", this.m_Title);
			info.AddValue("SqlLogicalReads", this.m_SqlLogicalReads);
			info.AddValue("CPUMCycles", this.m_CPUMCycles);
			info.AddValue("CPUDuration", this.m_CPUDuration);
			info.AddValue("DistributedCacheReads", this.m_distributedCacheReads);
			info.AddValue("DistributedCacheReadsDuration", this.m_distributedCacheReadsDuration);
			info.AddValue("DistributedCacheWrites", this.m_distributedCacheWrites);
			info.AddValue("DistributedCacheWritesDuration", this.m_distributedCacheWritesDuration);
			info.AddValue("DistributedCacheReadsSize", this.m_distributedCacheReadsSize);
			info.AddValue("DistributedCacheWritesSize", this.m_distributedCacheWritesSize);
			info.AddValue("DistributedCacheMisses", this.m_distributedCacheMisses);
			info.AddValue("DistributedCacheHits", this.m_distributedCacheHits);
			info.AddValue("DistributedCacheFailures", this.m_distributedCacheFailures);
			info.AddValue("DistributedCachedObjectsRequested", this.m_distributedCachedObjectsRequested);
			info.AddValue("ManagedMemoryBytes", this.m_ManagedMemoryBytes);
			info.AddValue("ManagedMemoryBytesLOH", this.m_ManagedMemoryBytesLOH);
			info.AddValue("IisLatency", this.m_IisLatency);
			info.AddValue("RequestManagementRoutedServerUrl", this.m_RequestManagementRoutedServerUrl);
			info.AddValue("RequestManagementThrottled", this.m_RequestManagementThrottled);
			info.AddValue("RequestManagementUploadDuration", this.m_RequestManagementUploadDuration);
			info.AddValue("RequestManagementResponseDuration", this.m_RequestManagementResponseDuration);
			info.AddValue("RequestManagementDownloadDuration", this.m_RequestManagementDownloadDuration);
			info.AddValue("HeadersForwarded", this.m_HeadersForwarded);
			info.AddValue("ClaimsAuthenticationTime", this.m_ClaimsAuthenticationTime);
			info.AddValue("ClaimsAuthenticationTimeType", this.m_ClaimsAuthenticationTimeType);
			info.AddValue("MUIEnabled", this.m_MUIEnabled);
			info.AddValue("WebCulture", this.m_WebCulture);
			info.AddValue("UICulture", this.m_UICulture);
			info.AddValue("LargeGapStartTag", this.m_LargeGapStartTag);
			info.AddValue("LargeGapEndTag", this.m_LargeGapEndTag);
			info.AddValue("LargeGapTime", this.m_LargeGapTime);
			info.AddValue("SQLAzureContentDatabase", this.m_SQLAzureContentDatabase);
			info.AddValue("UserKey", this.m_UserKey);
			info.AddValue("HealthScore", this.m_HealthScore);
			info.AddValue("SqlConnectionDurationSum", this.m_SqlConnectionDurationSum);
			info.AddValue("SqlRetries", this.m_SqlRetries);
			info.AddValue("ContentDatabase", this.m_ContentDatabase);
			info.AddValue("AppId", this.m_AppId);
			info.AddValue("AppTitle", this.m_AppTitle);
			info.AddValue("ClientTag", this.m_ClientTag);
			info.AddValue("TraceTags", this.m_TraceTags);
			info.AddValue("ClientSvcCall", this.m_ClientSvcCall);
			info.AddValue("RequestId", this.m_RequestId);
			info.AddValue("SlowestQueryDatabase", this.m_SlowestQueryDatabase);
			info.AddValue("SlowestQueryDuration", this.m_SlowestQueryDuration);
			info.AddValue("SqlConnectionExceptionSum", this.m_SqlConnectionExceptionSum);
			info.AddValue("SqlQueryExceptionSum", this.m_SqlQueryExceptionSum);
			info.AddValue("SqlExceptionNumber", this.m_SqlExceptionNumber);
			info.AddValue("LockWaitDuration", this.m_LockWaitDuration);
			info.AddValue("VirtualDocumentPath", this.m_VirtualDocNameAndPath);
			info.AddValue("ClientCorrelationId", this.m_ClientCorrelationId);
			info.AddValue("OriginalFileSize", this.m_OriginalFileSize);
			info.AddValue("FinalFileSize", this.m_FinalFileSize);
			info.AddValue("UsageLimitData", this.m_UsageLimitData);
			info.AddValue("SlowestQueryServer", this.m_SlowestQueryServer);
			info.AddValue("QosFailureTags", this.m_QosFailureTags);
			info.AddValue("EdgeEventId", this.m_EdgeEventId);
			info.AddValue("EdgeEnvironment", this.m_EdgeEnvironment);
			info.AddValue("OutboundCallTotalCount", this.m_OutboundCallTotalCount);
			info.AddValue("OutboundCallTotalDuration", this.m_OutboundCallTotalDuration);
			info.AddValue("OutboundCallSlowestName", this.m_OutboundCallSlowestName);
			info.AddValue("OutboundCallSlowestDuration", this.m_OutboundCallSlowestDuration);
			info.AddValue("EventName", this.m_EventName);
			info.AddValue("RoundtripMilliseconds", this.m_RoundtripMilliseconds);
			info.AddValue("UserPort", this.m_UserPort);
			info.AddValue("ReqStartCBStatus", this.m_ReqStartMachineStatus);
			info.AddValue("ReqEndCBStatus", this.m_ReqEndMachineStatus);
			info.AddValue("CobaltTelemetry", this.m_CobaltTelemetry);
			info.AddValue("FirstByteMilliseconds", this.m_FirstByteMilliseconds);
			info.AddValue("LastByteMilliseconds", this.m_LastByteMilliseconds);
			info.AddValue("ReqContentLength", this.m_ReqContentLength);
			info.AddValue("CobaltClientScenarioInfo", this.m_CobaltClientScenarioInfo);
			info.AddValue("CobaltContentRequestResult", this.m_CobaltContentRequestResult);
			info.AddValue("ReqWindowScaleOption", this.m_ReqWindowScaleOption);
			info.AddValue("ReqPacketRetransmitCount", this.m_ReqPacketRetransmitCount);
			info.AddValue("ReqSmoothedRtt", this.m_ReqSmoothedRtt);
			info.AddValue("DocumentPathOriginalCasing", this.m_DocNameAndPathOriginalCasing);
			info.AddValue("RequestStatsHeaderValue", this.m_XRequestStats);
			info.AddValue("NAPIStatValue", this.m_NApiStatValue);
			info.AddValue("ResponseLengthBytes", this.m_ResponseLengthBytes);
			info.AddValue("PerfStats", this.m_PerfStats);
			info.AddValue("EdgeRefString", this.m_EdgeRefString);
			if (!SPKillSwitch.IsActivated(SPRequestModule.RequestUsageSyntheticKillSwitchId, "12/12/2017", "SyntheticRequestUsage"))
			{
				info.AddValue("SyntheticRequestType", this.m_SyntheticRequestType);
			}
			if (!SPUtility.DisableRequestUsageFileSyncLog)
			{
				info.AddValue("FileSyncRequestValues", this.m_FileSyncRequestValues);
				info.AddValue("FileSyncResponseValues", this.m_FileSyncResponseValues);
			}
			if (!SPUtility.DisableRequestUsageWopiRequestLog)
			{
				info.AddValue("WopiRequest", this.m_WopiRequest);
			}
		}

		// Token: 0x040048D3 RID: 18643
		private Guid m_WebApplicationId;

		// Token: 0x040048D4 RID: 18644
		private string m_ServerUrl;

		// Token: 0x040048D5 RID: 18645
		private Guid m_SiteId;

		// Token: 0x040048D6 RID: 18646
		private string m_SiteUrl;

		// Token: 0x040048D7 RID: 18647
		private Guid m_WebId;

		// Token: 0x040048D8 RID: 18648
		private string m_WebUrl;

		// Token: 0x040048D9 RID: 18649
		private string m_DocNameAndPath;

		// Token: 0x040048DA RID: 18650
		private string m_ContentTypeId;

		// Token: 0x040048DB RID: 18651
		private string m_QueryString;

		// Token: 0x040048DC RID: 18652
		private int m_BytesSent;

		// Token: 0x040048DD RID: 18653
		private short m_HttpStatus;

		// Token: 0x040048DE RID: 18654
		private string m_SessionId;

		// Token: 0x040048DF RID: 18655
		private string m_ReferrerUrl;

		// Token: 0x040048E0 RID: 18656
		private string m_ReferrerQueryString;

		// Token: 0x040048E1 RID: 18657
		private string m_Browser;

		// Token: 0x040048E2 RID: 18658
		private string m_UserAgent;

		// Token: 0x040048E3 RID: 18659
		private string m_UserAddress;

		// Token: 0x040048E4 RID: 18660
		private int m_UserPort;

		// Token: 0x040048E5 RID: 18661
		private int m_ReqStartMachineStatus;

		// Token: 0x040048E6 RID: 18662
		private int m_ReqEndMachineStatus;

		// Token: 0x040048E7 RID: 18663
		private short m_Requests;

		// Token: 0x040048E8 RID: 18664
		private short m_Queries;

		// Token: 0x040048E9 RID: 18665
		private long m_QueryDurationSum;

		// Token: 0x040048EA RID: 18666
		private short m_ServiceCalls;

		// Token: 0x040048EB RID: 18667
		private long m_Operations;

		// Token: 0x040048EC RID: 18668
		private long m_ServiceCallDurationSum;

		// Token: 0x040048ED RID: 18669
		private long m_Duration;

		// Token: 0x040048EE RID: 18670
		private string m_RequestType;

		// Token: 0x040048EF RID: 18671
		private string m_Title;

		// Token: 0x040048F0 RID: 18672
		private long m_SqlLogicalReads;

		// Token: 0x040048F1 RID: 18673
		private long m_CPUMCycles;

		// Token: 0x040048F2 RID: 18674
		private long m_CPUDuration;

		// Token: 0x040048F3 RID: 18675
		private long m_distributedCacheReads;

		// Token: 0x040048F4 RID: 18676
		private long m_distributedCacheReadsDuration;

		// Token: 0x040048F5 RID: 18677
		private long m_distributedCacheWrites;

		// Token: 0x040048F6 RID: 18678
		private long m_distributedCacheWritesDuration;

		// Token: 0x040048F7 RID: 18679
		private long m_distributedCacheMisses;

		// Token: 0x040048F8 RID: 18680
		private long m_distributedCacheReadsSize;

		// Token: 0x040048F9 RID: 18681
		private long m_distributedCacheWritesSize;

		// Token: 0x040048FA RID: 18682
		private long m_distributedCacheHits;

		// Token: 0x040048FB RID: 18683
		private long m_distributedCacheFailures;

		// Token: 0x040048FC RID: 18684
		private long m_distributedCachedObjectsRequested;

		// Token: 0x040048FD RID: 18685
		private long? m_ManagedMemoryBytes;

		// Token: 0x040048FE RID: 18686
		private long? m_ManagedMemoryBytesLOH;

		// Token: 0x040048FF RID: 18687
		private long? m_IisLatency;

		// Token: 0x04004900 RID: 18688
		private string m_RequestManagementRoutedServerUrl;

		// Token: 0x04004901 RID: 18689
		private bool m_RequestManagementThrottled;

		// Token: 0x04004902 RID: 18690
		private long? m_RequestManagementUploadDuration;

		// Token: 0x04004903 RID: 18691
		private long? m_RequestManagementResponseDuration;

		// Token: 0x04004904 RID: 18692
		private long? m_RequestManagementDownloadDuration;

		// Token: 0x04004905 RID: 18693
		private string m_HeadersForwarded;

		// Token: 0x04004906 RID: 18694
		private long m_ClaimsAuthenticationTime;

		// Token: 0x04004907 RID: 18695
		private string m_ClaimsAuthenticationTimeType;

		// Token: 0x04004908 RID: 18696
		private bool m_MUIEnabled;

		// Token: 0x04004909 RID: 18697
		private int m_WebCulture;

		// Token: 0x0400490A RID: 18698
		private int m_UICulture;

		// Token: 0x0400490B RID: 18699
		private string m_LargeGapStartTag;

		// Token: 0x0400490C RID: 18700
		private string m_LargeGapEndTag;

		// Token: 0x0400490D RID: 18701
		private long m_LargeGapTime;

		// Token: 0x0400490E RID: 18702
		private bool m_SQLAzureContentDatabase;

		// Token: 0x0400490F RID: 18703
		private string m_UserKey;

		// Token: 0x04004910 RID: 18704
		private short? m_HealthScore;

		// Token: 0x04004911 RID: 18705
		private long m_SqlConnectionDurationSum;

		// Token: 0x04004912 RID: 18706
		private long m_SqlRetries;

		// Token: 0x04004913 RID: 18707
		private string m_ContentDatabase;

		// Token: 0x04004914 RID: 18708
		private string m_AppId;

		// Token: 0x04004915 RID: 18709
		private string m_AppTitle;

		// Token: 0x04004916 RID: 18710
		private string m_ClientTag;

		// Token: 0x04004917 RID: 18711
		private string m_TraceTags;

		// Token: 0x04004918 RID: 18712
		private short? m_ClientSvcCall;

		// Token: 0x04004919 RID: 18713
		private Guid m_RequestId;

		// Token: 0x0400491A RID: 18714
		private string m_SlowestQueryDatabase;

		// Token: 0x0400491B RID: 18715
		private long m_SlowestQueryDuration;

		// Token: 0x0400491C RID: 18716
		private long m_SqlConnectionExceptionSum;

		// Token: 0x0400491D RID: 18717
		private long m_SqlQueryExceptionSum;

		// Token: 0x0400491E RID: 18718
		private long m_SqlExceptionNumber;

		// Token: 0x0400491F RID: 18719
		private long m_LockWaitDuration;

		// Token: 0x04004920 RID: 18720
		private string m_VirtualDocNameAndPath;

		// Token: 0x04004921 RID: 18721
		private Guid m_ClientCorrelationId;

		// Token: 0x04004922 RID: 18722
		private long? m_OriginalFileSize;

		// Token: 0x04004923 RID: 18723
		private long? m_FinalFileSize;

		// Token: 0x04004924 RID: 18724
		private string m_UsageLimitData;

		// Token: 0x04004925 RID: 18725
		private string m_SlowestQueryServer;

		// Token: 0x04004926 RID: 18726
		private string m_QosFailureTags;

		// Token: 0x04004927 RID: 18727
		private Guid m_EdgeEventId;

		// Token: 0x04004928 RID: 18728
		private string m_EdgeEnvironment;

		// Token: 0x04004929 RID: 18729
		private short m_OutboundCallTotalCount;

		// Token: 0x0400492A RID: 18730
		private long m_OutboundCallTotalDuration;

		// Token: 0x0400492B RID: 18731
		private string m_OutboundCallSlowestName;

		// Token: 0x0400492C RID: 18732
		private long m_OutboundCallSlowestDuration;

		// Token: 0x0400492D RID: 18733
		private string m_EventName;

		// Token: 0x0400492E RID: 18734
		private long? m_RoundtripMilliseconds;

		// Token: 0x0400492F RID: 18735
		private byte[] m_CobaltTelemetry;

		// Token: 0x04004930 RID: 18736
		private long? m_FirstByteMilliseconds;

		// Token: 0x04004931 RID: 18737
		private long? m_LastByteMilliseconds;

		// Token: 0x04004932 RID: 18738
		private long? m_ReqContentLength;

		// Token: 0x04004933 RID: 18739
		private int? m_CobaltClientScenarioInfo;

		// Token: 0x04004934 RID: 18740
		private string m_CobaltContentRequestResult;

		// Token: 0x04004935 RID: 18741
		private int m_ReqWindowScaleOption;

		// Token: 0x04004936 RID: 18742
		private int m_ReqPacketRetransmitCount;

		// Token: 0x04004937 RID: 18743
		private int m_ReqSmoothedRtt;

		// Token: 0x04004938 RID: 18744
		private string m_DocNameAndPathOriginalCasing;

		// Token: 0x04004939 RID: 18745
		private string m_XRequestStats;

		// Token: 0x0400493A RID: 18746
		private string m_NApiStatValue;

		// Token: 0x0400493B RID: 18747
		private long? m_ResponseLengthBytes;

		// Token: 0x0400493C RID: 18748
		private string m_PerfStats;

		// Token: 0x0400493D RID: 18749
		private string m_EdgeRefString;

		// Token: 0x0400493E RID: 18750
		private string m_SyntheticRequestType;

		// Token: 0x0400493F RID: 18751
		private string m_FileSyncRequestValues;

		// Token: 0x04004940 RID: 18752
		private string m_FileSyncResponseValues;

		// Token: 0x04004941 RID: 18753
		private string m_WopiRequest;
	}
}
