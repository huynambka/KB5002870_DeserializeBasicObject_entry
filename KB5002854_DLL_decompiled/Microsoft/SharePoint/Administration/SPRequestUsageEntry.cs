using System;
using System.Data;
using System.Security.Permissions;
using Cil;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRequestUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid m_WebApplicationId;

	private string m_ServerUrl;

	private Guid m_SiteId;

	private string m_SiteUrl;

	private Guid m_WebId;

	private string m_WebUrl;

	private string m_DocNameAndPath;

	private string m_ContentTypeId;

	private string m_QueryString;

	private int m_BytesSent;

	private short m_HttpStatus;

	private string m_SessionId;

	private string m_ReferrerUrl;

	private string m_ReferrerQueryString;

	private string m_Browser;

	private string m_UserAgent;

	private string m_UserAddress;

	private int m_UserPort;

	private int m_ReqStartMachineStatus;

	private int m_ReqEndMachineStatus;

	private short m_Requests;

	private short m_Queries;

	private long m_QueryDurationSum;

	private short m_ServiceCalls;

	private long m_Operations;

	private long m_ServiceCallDurationSum;

	private long m_Duration;

	private string m_RequestType;

	private string m_Title;

	private long m_SqlLogicalReads;

	private long m_CPUMCycles;

	private long m_CPUDuration;

	private long m_distributedCacheReads;

	private long m_distributedCacheReadsDuration;

	private long m_distributedCacheWrites;

	private long m_distributedCacheWritesDuration;

	private long m_distributedCacheMisses;

	private long m_distributedCacheReadsSize;

	private long m_distributedCacheWritesSize;

	private long m_distributedCacheHits;

	private long m_distributedCacheFailures;

	private long m_distributedCachedObjectsRequested;

	private long? m_ManagedMemoryBytes;

	private long? m_ManagedMemoryBytesLOH;

	private long? m_IisLatency;

	private string m_RequestManagementRoutedServerUrl;

	private bool m_RequestManagementThrottled;

	private long? m_RequestManagementUploadDuration;

	private long? m_RequestManagementResponseDuration;

	private long? m_RequestManagementDownloadDuration;

	private string m_HeadersForwarded;

	private long m_ClaimsAuthenticationTime;

	private string m_ClaimsAuthenticationTimeType;

	private bool m_MUIEnabled;

	private int m_WebCulture;

	private int m_UICulture;

	private string m_LargeGapStartTag;

	private string m_LargeGapEndTag;

	private long m_LargeGapTime;

	private bool m_SQLAzureContentDatabase;

	private string m_UserKey;

	private short? m_HealthScore;

	private long m_SqlConnectionDurationSum;

	private long m_SqlRetries;

	private string m_ContentDatabase;

	private string m_AppId;

	private string m_AppTitle;

	private string m_ClientTag;

	private string m_TraceTags;

	private short? m_ClientSvcCall;

	private Guid m_RequestId;

	private string m_SlowestQueryDatabase;

	private long m_SlowestQueryDuration;

	private long m_SqlConnectionExceptionSum;

	private long m_SqlQueryExceptionSum;

	private long m_SqlExceptionNumber;

	private long m_LockWaitDuration;

	private string m_VirtualDocNameAndPath;

	private Guid m_ClientCorrelationId;

	private long? m_OriginalFileSize;

	private long? m_FinalFileSize;

	private string m_UsageLimitData;

	private string m_SlowestQueryServer;

	private string m_QosFailureTags;

	private Guid m_EdgeEventId;

	private string m_EdgeEnvironment;

	private short m_OutboundCallTotalCount;

	private long m_OutboundCallTotalDuration;

	private string m_OutboundCallSlowestName;

	private long m_OutboundCallSlowestDuration;

	private string m_EventName;

	private long? m_RoundtripMilliseconds;

	private byte[] m_CobaltTelemetry;

	private long? m_FirstByteMilliseconds;

	private long? m_LastByteMilliseconds;

	private long? m_ReqContentLength;

	private int? m_CobaltClientScenarioInfo;

	private string m_CobaltContentRequestResult;

	private int m_ReqWindowScaleOption;

	private int m_ReqPacketRetransmitCount;

	private int m_ReqSmoothedRtt;

	private string m_DocNameAndPathOriginalCasing;

	private string m_XRequestStats;

	private string m_NApiStatValue;

	private long? m_ResponseLengthBytes;

	private string m_PerfStats;

	private string m_EdgeRefString;

	private string m_SyntheticRequestType;

	private string m_FileSyncRequestValues;

	private string m_FileSyncResponseValues;

	private string m_WopiRequest;

	public override Type ParentType => typeof(SPRequestUsageDefinition);

	public string RequestType
	{
		get
		{
			return m_RequestType;
		}
		set
		{
			m_RequestType = value;
		}
	}

	public string Title
	{
		get
		{
			return m_Title;
		}
		set
		{
			m_Title = value;
		}
	}

	public Guid WebApplicationId
	{
		get
		{
			return m_WebApplicationId;
		}
		set
		{
			m_WebApplicationId = value;
		}
	}

	public string ServerUrl
	{
		get
		{
			return m_ServerUrl;
		}
		set
		{
			m_ServerUrl = value;
		}
	}

	public Guid SiteId
	{
		get
		{
			return m_SiteId;
		}
		set
		{
			m_SiteId = value;
		}
	}

	public string SiteUrl
	{
		get
		{
			return m_SiteUrl;
		}
		set
		{
			m_SiteUrl = value;
		}
	}

	public Guid WebId
	{
		get
		{
			return m_WebId;
		}
		set
		{
			m_WebId = value;
		}
	}

	public string WebUrl
	{
		get
		{
			return m_WebUrl;
		}
		set
		{
			m_WebUrl = value;
		}
	}

	public string DocNameAndPath
	{
		get
		{
			return m_DocNameAndPathOriginalCasing;
		}
		set
		{
			m_DocNameAndPath = value.ToLowerInvariant();
			m_DocNameAndPathOriginalCasing = value;
		}
	}

	public string ContentTypeId
	{
		get
		{
			return m_ContentTypeId;
		}
		set
		{
			m_ContentTypeId = value;
		}
	}

	public string QueryString
	{
		get
		{
			return m_QueryString;
		}
		set
		{
			m_QueryString = value;
		}
	}

	public int BytesSent
	{
		get
		{
			return m_BytesSent;
		}
		set
		{
			m_BytesSent = value;
		}
	}

	public short HttpStatus
	{
		get
		{
			return m_HttpStatus;
		}
		set
		{
			m_HttpStatus = value;
		}
	}

	public string SessionId
	{
		get
		{
			return m_SessionId;
		}
		set
		{
			m_SessionId = value;
		}
	}

	public string ReferrerQueryString
	{
		get
		{
			return m_ReferrerQueryString;
		}
		set
		{
			m_ReferrerQueryString = value;
		}
	}

	public string ReferrerUrl
	{
		get
		{
			return m_ReferrerUrl;
		}
		set
		{
			m_ReferrerUrl = value;
		}
	}

	public string Browser
	{
		get
		{
			return m_Browser;
		}
		set
		{
			m_Browser = value;
		}
	}

	public string UserAgent
	{
		get
		{
			return m_UserAgent;
		}
		set
		{
			m_UserAgent = value;
		}
	}

	public string UserAddress
	{
		get
		{
			return m_UserAddress;
		}
		set
		{
			m_UserAddress = value;
		}
	}

	public int UserPort
	{
		get
		{
			return m_UserPort;
		}
		set
		{
			m_UserPort = value;
		}
	}

	public int RequestEndMachineStatus
	{
		get
		{
			return m_ReqEndMachineStatus;
		}
		set
		{
			m_ReqEndMachineStatus = value;
		}
	}

	public int RequestStartMachineStatus
	{
		get
		{
			return m_ReqStartMachineStatus;
		}
		set
		{
			m_ReqStartMachineStatus = value;
		}
	}

	[LoggingField(LogProperty = true)]
	internal int WindowScaleOption
	{
		get
		{
			return m_ReqWindowScaleOption;
		}
		set
		{
			m_ReqWindowScaleOption = value;
		}
	}

	[LoggingField(LogProperty = true)]
	internal int PacketRetransmitCount
	{
		get
		{
			return m_ReqPacketRetransmitCount;
		}
		set
		{
			m_ReqPacketRetransmitCount = value;
		}
	}

	[LoggingField(LogProperty = true)]
	internal int SmoothedRoundTripTime
	{
		get
		{
			return m_ReqSmoothedRtt;
		}
		set
		{
			m_ReqSmoothedRtt = value;
		}
	}

	[LoggingField(LogProperty = true)]
	internal string NetApiAddlStats
	{
		get
		{
			return m_NApiStatValue;
		}
		set
		{
			m_NApiStatValue = value;
			if (m_NApiStatValue != null && m_NApiStatValue.Length >= 256)
			{
				m_NApiStatValue = m_NApiStatValue.Substring(0, 256);
			}
		}
	}

	[LoggingField(LogProperty = true)]
	internal string EdgeRefString
	{
		get
		{
			return m_EdgeRefString;
		}
		set
		{
			m_EdgeRefString = value;
			if (m_EdgeRefString != null && m_EdgeRefString.Length >= 128)
			{
				m_EdgeRefString = m_EdgeRefString.Substring(0, 128);
			}
		}
	}

	public short RequestCount
	{
		get
		{
			return m_Requests;
		}
		set
		{
			m_Requests = value;
		}
	}

	public short QueryCount
	{
		get
		{
			return m_Queries;
		}
		set
		{
			m_Queries = value;
		}
	}

	public long QueryDurationSum
	{
		get
		{
			return m_QueryDurationSum;
		}
		set
		{
			m_QueryDurationSum = value;
		}
	}

	public short ServiceCallCount
	{
		get
		{
			return m_ServiceCalls;
		}
		set
		{
			m_ServiceCalls = value;
		}
	}

	public long ServiceCallDurationSum
	{
		get
		{
			return m_ServiceCallDurationSum;
		}
		set
		{
			m_ServiceCallDurationSum = value;
		}
	}

	public long OperationCount
	{
		get
		{
			return m_Operations;
		}
		set
		{
			m_Operations = value;
		}
	}

	public long Duration
	{
		get
		{
			return m_Duration;
		}
		set
		{
			m_Duration = value;
		}
	}

	public long SqlLogicalReads
	{
		get
		{
			return m_SqlLogicalReads;
		}
		set
		{
			m_SqlLogicalReads = value;
		}
	}

	public long CPUMCycles
	{
		get
		{
			return m_CPUMCycles;
		}
		set
		{
			m_CPUMCycles = value;
		}
	}

	public long CPUDuration
	{
		get
		{
			return m_CPUDuration;
		}
		set
		{
			m_CPUDuration = value;
		}
	}

	public long DistributedCacheReads
	{
		get
		{
			return m_distributedCacheReads;
		}
		set
		{
			m_distributedCacheReads = value;
		}
	}

	public long DistributedCacheReadsDuration
	{
		get
		{
			return m_distributedCacheReadsDuration;
		}
		set
		{
			m_distributedCacheReadsDuration = value;
		}
	}

	public long DistributedCacheWrites
	{
		get
		{
			return m_distributedCacheWrites;
		}
		set
		{
			m_distributedCacheWrites = value;
		}
	}

	public long DistributedCacheWritesDuration
	{
		get
		{
			return m_distributedCacheWritesDuration;
		}
		set
		{
			m_distributedCacheWritesDuration = value;
		}
	}

	public long DistributedCacheWritesSize
	{
		get
		{
			return m_distributedCacheWritesSize;
		}
		set
		{
			m_distributedCacheWritesSize = value;
		}
	}

	public long DistributedCacheReadsSize
	{
		get
		{
			return m_distributedCacheReadsSize;
		}
		set
		{
			m_distributedCacheReadsSize = value;
		}
	}

	public long DistributedCacheMisses
	{
		get
		{
			return m_distributedCacheMisses;
		}
		set
		{
			m_distributedCacheMisses = value;
		}
	}

	public long DistributedCacheHits
	{
		get
		{
			return m_distributedCacheHits;
		}
		set
		{
			m_distributedCacheHits = value;
		}
	}

	public long DistributedCacheFailures
	{
		get
		{
			return m_distributedCacheFailures;
		}
		set
		{
			m_distributedCacheFailures = value;
		}
	}

	public long DistributedCachedObjectsRequested
	{
		get
		{
			return m_distributedCachedObjectsRequested;
		}
		set
		{
			m_distributedCachedObjectsRequested = value;
		}
	}

	public long? ManagedMemoryBytes
	{
		get
		{
			return m_ManagedMemoryBytes;
		}
		set
		{
			m_ManagedMemoryBytes = value;
		}
	}

	public long? ManagedMemoryBytesLOH
	{
		get
		{
			return m_ManagedMemoryBytesLOH;
		}
		set
		{
			m_ManagedMemoryBytesLOH = value;
		}
	}

	public long? IisLatency
	{
		get
		{
			return m_IisLatency;
		}
		set
		{
			m_IisLatency = value;
		}
	}

	public string RequestManagementRoutedServerUrl
	{
		get
		{
			return m_RequestManagementRoutedServerUrl;
		}
		set
		{
			m_RequestManagementRoutedServerUrl = value;
		}
	}

	public bool RequestManagementThrottled
	{
		get
		{
			return m_RequestManagementThrottled;
		}
		set
		{
			m_RequestManagementThrottled = value;
		}
	}

	public long? RequestManagementUploadDuration
	{
		get
		{
			return m_RequestManagementUploadDuration;
		}
		set
		{
			m_RequestManagementUploadDuration = value;
		}
	}

	public long? RequestManagementResponseDuration
	{
		get
		{
			return m_RequestManagementResponseDuration;
		}
		set
		{
			m_RequestManagementResponseDuration = value;
		}
	}

	public long? RequestManagementDownloadDuration
	{
		get
		{
			return m_RequestManagementDownloadDuration;
		}
		set
		{
			m_RequestManagementDownloadDuration = value;
		}
	}

	public string HeadersForwarded
	{
		get
		{
			return m_HeadersForwarded;
		}
		set
		{
			m_HeadersForwarded = value;
		}
	}

	public long ClaimsAuthenticationTime
	{
		get
		{
			return m_ClaimsAuthenticationTime;
		}
		set
		{
			m_ClaimsAuthenticationTime = value;
		}
	}

	public string ClaimsAuthenticationTimeType
	{
		get
		{
			return m_ClaimsAuthenticationTimeType;
		}
		set
		{
			m_ClaimsAuthenticationTimeType = value;
		}
	}

	public bool MUIEnabled
	{
		get
		{
			return m_MUIEnabled;
		}
		set
		{
			m_MUIEnabled = value;
		}
	}

	public int WebCulture
	{
		get
		{
			return m_WebCulture;
		}
		set
		{
			m_WebCulture = value;
		}
	}

	public int UICulture
	{
		get
		{
			return m_UICulture;
		}
		set
		{
			m_UICulture = value;
		}
	}

	public string LargeGapStartTag
	{
		get
		{
			return m_LargeGapStartTag;
		}
		set
		{
			m_LargeGapStartTag = value;
			if (m_LargeGapStartTag != null && m_LargeGapStartTag.Length >= 16)
			{
				m_LargeGapStartTag = m_LargeGapStartTag.Substring(0, 16);
			}
		}
	}

	public string LargeGapEndTag
	{
		get
		{
			return m_LargeGapEndTag;
		}
		set
		{
			m_LargeGapEndTag = value;
			if (m_LargeGapEndTag != null && m_LargeGapEndTag.Length >= 16)
			{
				m_LargeGapEndTag = m_LargeGapEndTag.Substring(0, 16);
			}
		}
	}

	public long LargeGapTime
	{
		get
		{
			return m_LargeGapTime;
		}
		set
		{
			m_LargeGapTime = value;
		}
	}

	public bool SQLAzureContentDatabase
	{
		get
		{
			return m_SQLAzureContentDatabase;
		}
		set
		{
			m_SQLAzureContentDatabase = value;
		}
	}

	public string UserKey
	{
		get
		{
			return m_UserKey;
		}
		set
		{
			m_UserKey = value;
			if (m_UserKey != null && m_UserKey.Length >= 300)
			{
				m_UserKey = m_UserKey.Substring(0, 300);
			}
		}
	}

	public short? HealthScore
	{
		get
		{
			return m_HealthScore;
		}
		set
		{
			m_HealthScore = value;
		}
	}

	public long SqlConnectionDurationSum
	{
		get
		{
			return m_SqlConnectionDurationSum;
		}
		set
		{
			m_SqlConnectionDurationSum = value;
		}
	}

	public long SqlConnectionExceptionSum
	{
		get
		{
			return m_SqlConnectionExceptionSum;
		}
		set
		{
			m_SqlConnectionExceptionSum = value;
		}
	}

	public long SqlQueryExceptionSum
	{
		get
		{
			return m_SqlQueryExceptionSum;
		}
		set
		{
			m_SqlQueryExceptionSum = value;
		}
	}

	public long SqlExceptionNumber
	{
		get
		{
			return m_SqlExceptionNumber;
		}
		set
		{
			m_SqlExceptionNumber = value;
		}
	}

	public long SqlRetries
	{
		get
		{
			return m_SqlRetries;
		}
		set
		{
			m_SqlRetries = value;
		}
	}

	public string ContentDatabase
	{
		get
		{
			return m_ContentDatabase;
		}
		set
		{
			m_ContentDatabase = value;
			if (m_ContentDatabase != null && m_ContentDatabase.Length >= 128)
			{
				m_ContentDatabase = m_ContentDatabase.Substring(0, 128);
			}
		}
	}

	public string AppId
	{
		get
		{
			return m_AppId;
		}
		set
		{
			m_AppId = value;
			if (m_AppId != null && m_AppId.Length >= 256)
			{
				m_AppId = m_AppId.Substring(0, 256);
			}
		}
	}

	public string AppTitle
	{
		get
		{
			return m_AppTitle;
		}
		set
		{
			m_AppTitle = value;
			if (m_AppTitle != null && m_AppTitle.Length >= 256)
			{
				m_AppTitle = m_AppTitle.Substring(0, 256);
			}
		}
	}

	public string ClientTag
	{
		get
		{
			return m_ClientTag;
		}
		set
		{
			m_ClientTag = value;
			if (m_ClientTag != null && m_ClientTag.Length >= 32)
			{
				m_ClientTag = m_ClientTag.Substring(0, 32);
			}
		}
	}

	public string TraceTags
	{
		get
		{
			return m_TraceTags;
		}
		set
		{
			m_TraceTags = value;
			if (m_TraceTags != null && m_TraceTags.Length >= 3800)
			{
				m_TraceTags = m_TraceTags.Substring(0, 3800);
			}
		}
	}

	public short? ClientSvcCall
	{
		get
		{
			return m_ClientSvcCall;
		}
		set
		{
			m_ClientSvcCall = value;
		}
	}

	public Guid RequestId
	{
		get
		{
			return m_RequestId;
		}
		set
		{
			m_RequestId = value;
		}
	}

	public Guid EdgeEventId
	{
		get
		{
			return m_EdgeEventId;
		}
		set
		{
			m_EdgeEventId = value;
		}
	}

	public string EdgeEnvironment
	{
		get
		{
			return m_EdgeEnvironment;
		}
		set
		{
			m_EdgeEnvironment = value;
			if (m_EdgeEnvironment != null && m_EdgeEnvironment.Length >= 128)
			{
				m_EdgeEnvironment = m_EdgeEnvironment.Substring(0, 128);
			}
		}
	}

	public string SlowestQueryDatabase
	{
		get
		{
			return m_SlowestQueryDatabase;
		}
		set
		{
			m_SlowestQueryDatabase = value;
			if (m_SlowestQueryDatabase != null && m_SlowestQueryDatabase.Length >= 128)
			{
				m_SlowestQueryDatabase = m_SlowestQueryDatabase.Substring(0, 128);
			}
		}
	}

	public string SlowestQueryServer
	{
		get
		{
			return m_SlowestQueryServer;
		}
		set
		{
			m_SlowestQueryServer = value;
			if (m_SlowestQueryServer != null && m_SlowestQueryServer.Length >= 128)
			{
				m_SlowestQueryServer = m_SlowestQueryServer.Substring(0, 128);
			}
		}
	}

	public long SlowestQueryDuration
	{
		get
		{
			return m_SlowestQueryDuration;
		}
		set
		{
			m_SlowestQueryDuration = value;
		}
	}

	public long LockWaitDuration
	{
		get
		{
			return m_LockWaitDuration;
		}
		set
		{
			m_LockWaitDuration = value;
		}
	}

	public int? CobaltClientScenarioInfo
	{
		get
		{
			return m_CobaltClientScenarioInfo;
		}
		set
		{
			m_CobaltClientScenarioInfo = value;
		}
	}

	public string CobaltContentRequestResult
	{
		get
		{
			return m_CobaltContentRequestResult;
		}
		set
		{
			m_CobaltContentRequestResult = value;
		}
	}

	public short OutboundCallTotalCount
	{
		get
		{
			return m_OutboundCallTotalCount;
		}
		set
		{
			m_OutboundCallTotalCount = value;
		}
	}

	public long OutboundCallTotalDuration
	{
		get
		{
			return m_OutboundCallTotalDuration;
		}
		set
		{
			m_OutboundCallTotalDuration = value;
		}
	}

	[LoggingField(LogProperty = true)]
	internal string OutboundCallSlowestName
	{
		get
		{
			return m_OutboundCallSlowestName;
		}
		set
		{
			m_OutboundCallSlowestName = value;
			if (m_OutboundCallSlowestName != null && m_OutboundCallSlowestName.Length >= 128)
			{
				m_OutboundCallSlowestName = m_OutboundCallSlowestName.Substring(0, 128);
			}
		}
	}

	[LoggingField(LogProperty = true)]
	internal long OutboundCallSlowestDuration
	{
		get
		{
			return m_OutboundCallSlowestDuration;
		}
		set
		{
			m_OutboundCallSlowestDuration = value;
		}
	}

	[LoggingField(LogProperty = true)]
	internal string UsageLimitData
	{
		get
		{
			return m_UsageLimitData;
		}
		set
		{
			m_UsageLimitData = value;
		}
	}

	public string VirtualDocNameAndPath
	{
		get
		{
			return m_VirtualDocNameAndPath;
		}
		set
		{
			m_VirtualDocNameAndPath = value;
		}
	}

	public Guid ClientCorrelationId
	{
		get
		{
			return m_ClientCorrelationId;
		}
		set
		{
			m_ClientCorrelationId = value;
		}
	}

	public long? OriginalFileSize
	{
		get
		{
			return m_OriginalFileSize;
		}
		set
		{
			m_OriginalFileSize = value;
		}
	}

	public long? FinalFileSize
	{
		get
		{
			return m_FinalFileSize;
		}
		set
		{
			m_FinalFileSize = value;
		}
	}

	public string EventName
	{
		get
		{
			return m_EventName;
		}
		set
		{
			m_EventName = value;
		}
	}

	public long? RoundtripMilliseconds
	{
		get
		{
			return m_RoundtripMilliseconds;
		}
		set
		{
			m_RoundtripMilliseconds = value;
		}
	}

	public byte[] CobaltTelemetry
	{
		get
		{
			return m_CobaltTelemetry;
		}
		set
		{
			if (value != null)
			{
				if (value.Length <= 512)
				{
					m_CobaltTelemetry = value;
					return;
				}
				ULS.SendTraceTag(17159123u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, $"The given CobaltTelemetry serialized size ({value.Length} bytes) exceeds RequestUsage max size of {512} bytes. Omitting from RequestUsage.");
				m_CobaltTelemetry = new byte[4] { 11, 22, 254, 237 };
			}
			else
			{
				m_CobaltTelemetry = null;
			}
		}
	}

	public string CobaltTelemetryAsBase64
	{
		get
		{
			if (m_CobaltTelemetry == null)
			{
				return null;
			}
			return Convert.ToBase64String(m_CobaltTelemetry);
		}
	}

	public string QosFailureTags
	{
		get
		{
			return m_QosFailureTags;
		}
		set
		{
			m_QosFailureTags = value;
			if (m_QosFailureTags != null && m_QosFailureTags.Length >= 3800)
			{
				m_QosFailureTags = m_QosFailureTags.Substring(0, 3800);
			}
		}
	}

	public long? FirstByteMilliseconds
	{
		get
		{
			return m_FirstByteMilliseconds;
		}
		set
		{
			m_FirstByteMilliseconds = value;
		}
	}

	public long? LastByteMilliseconds
	{
		get
		{
			return m_LastByteMilliseconds;
		}
		set
		{
			m_LastByteMilliseconds = value;
		}
	}

	public long? ReqContentLength
	{
		get
		{
			return m_ReqContentLength;
		}
		set
		{
			m_ReqContentLength = value;
		}
	}

	[LoggingField(LogProperty = true)]
	internal string RequestStatsHeaderValue
	{
		get
		{
			return m_XRequestStats;
		}
		set
		{
			m_XRequestStats = value;
			if (m_XRequestStats != null && m_XRequestStats.Length >= 255)
			{
				m_XRequestStats = m_XRequestStats.Substring(0, 255);
			}
		}
	}

	[LoggingField(LogProperty = true)]
	internal long? ResponseLengthBytes
	{
		get
		{
			return m_ResponseLengthBytes;
		}
		set
		{
			m_ResponseLengthBytes = value;
		}
	}

	[LoggingField(LogProperty = true)]
	internal string PerfStats
	{
		get
		{
			return m_PerfStats;
		}
		set
		{
			m_PerfStats = value;
			if (m_PerfStats != null && m_PerfStats.Length >= 512)
			{
				m_PerfStats = m_PerfStats.Substring(0, 512);
			}
		}
	}

	[LoggingField(LogProperty = true)]
	internal string FileSyncRequestValues
	{
		get
		{
			return m_FileSyncRequestValues;
		}
		set
		{
			m_FileSyncRequestValues = value;
		}
	}

	[LoggingField(LogProperty = true)]
	internal string FileSyncResponseValues
	{
		get
		{
			return m_FileSyncResponseValues;
		}
		set
		{
			m_FileSyncResponseValues = value;
		}
	}

	[LoggingField(LogProperty = true)]
	internal string WopiRequest
	{
		get
		{
			return m_WopiRequest;
		}
		set
		{
			m_WopiRequest = value;
		}
	}

	[LoggingField(LogProperty = true)]
	internal string SyntheticRequestType
	{
		get
		{
			return m_SyntheticRequestType;
		}
		set
		{
			m_SyntheticRequestType = value;
		}
	}

	internal SPRequestUsageEntry()
	{
	}

	internal SPRequestUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid>("WebApplicationId", out m_WebApplicationId);
		info.TryGetValue<string>("ServerUrl", out m_ServerUrl);
		info.TryGetValue<Guid>("SiteId", out m_SiteId);
		info.TryGetValue<string>("SiteUrl", out m_SiteUrl);
		info.TryGetValue<Guid>("WebId", out m_WebId);
		info.TryGetValue<string>("WebUrl", out m_WebUrl);
		info.TryGetValue<string>("DocumentPath", out m_DocNameAndPath);
		info.TryGetValue("ContentTypeId", out m_ContentTypeId, SPContentTypeId.Empty.ToString());
		info.TryGetValue<string>("QueryString", out m_QueryString);
		info.TryGetValue<int>("BytesConsumed", out m_BytesSent);
		info.TryGetValue<short>("HttpStatus", out m_HttpStatus);
		info.TryGetValue<string>("SessionId", out m_SessionId);
		info.TryGetValue<string>("ReferrerUrl", out m_ReferrerUrl);
		info.TryGetValue<string>("ReferrerQueryString", out m_ReferrerQueryString);
		info.TryGetValue<string>("Browser", out m_Browser);
		info.TryGetValue<string>("UserAgent", out m_UserAgent);
		info.TryGetValue<string>("UserAddress", out m_UserAddress);
		info.TryGetValue<short>("RequestCount", out m_Requests);
		info.TryGetValue<short>("QueryCount", out m_Queries);
		info.TryGetValue<long>("QueryDurationSum", out m_QueryDurationSum);
		info.TryGetValue<short>("ServiceCallCount", out m_ServiceCalls);
		info.TryGetValue<long>("OperationCount", out m_Operations);
		info.TryGetValue<long>("ServiceCallDurationSum", out m_ServiceCallDurationSum);
		info.TryGetValue<long>("Duration", out m_Duration);
		info.TryGetValue<string>("RequestType", out m_RequestType);
		info.TryGetValue<string>("Title", out m_Title);
		info.TryGetValue<long>("SqlLogicalReads", out m_SqlLogicalReads);
		info.TryGetValue<long>("CPUMCycles", out m_CPUMCycles);
		info.TryGetValue<long>("CPUDuration", out m_CPUDuration);
		info.TryGetValue<long>("DistributedCacheReads", out m_distributedCacheReads);
		info.TryGetValue<long>("DistributedCacheReadsDuration", out m_distributedCacheReadsDuration);
		info.TryGetValue<long>("DistributedCacheReadsSize", out m_distributedCacheReadsSize);
		info.TryGetValue<long>("DistributedCacheWrites", out m_distributedCacheWrites);
		info.TryGetValue<long>("DistributedCacheWritesDuration", out m_distributedCacheWritesDuration);
		info.TryGetValue<long>("DistributedCacheWritesSize", out m_distributedCacheWritesSize);
		info.TryGetValue<long>("DistributedCacheMisses", out m_distributedCacheMisses);
		info.TryGetValue<long>("DistributedCacheHits", out m_distributedCacheHits);
		info.TryGetValue<long>("DistributedCacheFailures", out m_distributedCacheFailures);
		info.TryGetValue<long>("DistributedCachedObjectsRequested", out m_distributedCachedObjectsRequested);
		info.TryGetValue<long?>("ManagedMemoryBytes", out m_ManagedMemoryBytes);
		info.TryGetValue<long?>("ManagedMemoryBytesLOH", out m_ManagedMemoryBytesLOH);
		info.TryGetValue<long?>("IisLatency", out m_IisLatency);
		info.TryGetValue<string>("RequestManagementRoutedServerUrl", out m_RequestManagementRoutedServerUrl);
		info.TryGetValue<bool>("RequestManagementThrottled", out m_RequestManagementThrottled);
		info.TryGetValue<long?>("RequestManagementUploadDuration", out m_RequestManagementUploadDuration);
		info.TryGetValue<long?>("RequestManagementResponseDuration", out m_RequestManagementResponseDuration);
		info.TryGetValue<long?>("RequestManagementDownloadDuration", out m_RequestManagementDownloadDuration);
		info.TryGetValue<string>("HeadersForwarded", out m_HeadersForwarded);
		info.TryGetValue<long>("ClaimsAuthenticationTime", out m_ClaimsAuthenticationTime);
		info.TryGetValue<string>("ClaimsAuthenticationTimeType", out m_ClaimsAuthenticationTimeType);
		info.TryGetValue<bool>("MUIEnabled", out m_MUIEnabled);
		info.TryGetValue<int>("WebCulture", out m_WebCulture);
		info.TryGetValue<int>("UICulture", out m_UICulture);
		info.TryGetValue<string>("LargeGapStartTag", out m_LargeGapStartTag);
		info.TryGetValue<string>("LargeGapEndTag", out m_LargeGapEndTag);
		info.TryGetValue<long>("LargeGapTime", out m_LargeGapTime);
		info.TryGetValue<bool>("SQLAzureContentDatabase", out m_SQLAzureContentDatabase);
		info.TryGetValue<string>("UserKey", out m_UserKey);
		info.TryGetValue<short?>("HealthScore", out m_HealthScore);
		info.TryGetValue<long>("SqlConnectionDurationSum", out m_SqlConnectionDurationSum);
		info.TryGetValue<long>("SqlRetries", out m_SqlRetries);
		info.TryGetValue<string>("ContentDatabase", out m_ContentDatabase);
		info.TryGetValue<string>("AppId", out m_AppId);
		info.TryGetValue<string>("AppTitle", out m_AppTitle);
		info.TryGetValue<string>("ClientTag", out m_ClientTag);
		info.TryGetValue<string>("TraceTags", out m_TraceTags);
		info.TryGetValue<short?>("ClientSvcCall", out m_ClientSvcCall);
		info.TryGetValue<Guid>("RequestId", out m_RequestId);
		info.TryGetValue<string>("SlowestQueryDatabase", out m_SlowestQueryDatabase);
		info.TryGetValue<long>("SlowestQueryDuration", out m_SlowestQueryDuration);
		info.TryGetValue<long>("SqlConnectionExceptionSum", out m_SqlConnectionExceptionSum);
		info.TryGetValue<long>("SqlQueryExceptionSum", out m_SqlQueryExceptionSum);
		info.TryGetValue<long>("SqlExceptionNumber", out m_SqlExceptionNumber);
		info.TryGetValue<long>("LockWaitDuration", out m_LockWaitDuration);
		info.TryGetValue<string>("VirtualDocumentPath", out m_VirtualDocNameAndPath);
		info.TryGetValue<Guid>("ClientCorrelationId", out m_ClientCorrelationId);
		info.TryGetValue<long?>("OriginalFileSize", out m_OriginalFileSize);
		info.TryGetValue<long?>("FinalFileSize", out m_FinalFileSize);
		info.TryGetValue<string>("UsageLimitData", out m_UsageLimitData);
		info.TryGetValue<string>("SlowestQueryServer", out m_SlowestQueryServer);
		info.TryGetValue<string>("QosFailureTags", out m_QosFailureTags);
		info.TryGetValue<Guid>("EdgeEventId", out m_EdgeEventId);
		info.TryGetValue<string>("EdgeEnvironment", out m_EdgeEnvironment);
		info.TryGetValue<short>("OutboundCallTotalCount", out m_OutboundCallTotalCount);
		info.TryGetValue<long>("OutboundCallTotalDuration", out m_OutboundCallTotalDuration);
		info.TryGetValue<string>("OutboundCallSlowestName", out m_OutboundCallSlowestName);
		info.TryGetValue<long>("OutboundCallSlowestDuration", out m_OutboundCallSlowestDuration);
		info.TryGetValue<string>("EventName", out m_EventName);
		info.TryGetValue<long?>("RoundtripMilliseconds", out m_RoundtripMilliseconds);
		info.TryGetValue<int>("UserPort", out m_UserPort);
		info.TryGetValue<int>("ReqStartCBStatus", out m_ReqStartMachineStatus);
		info.TryGetValue<int>("ReqEndCBStatus", out m_ReqEndMachineStatus);
		info.TryGetValue<byte[]>("CobaltTelemetry", out m_CobaltTelemetry);
		info.TryGetValue<long?>("FirstByteMilliseconds", out m_FirstByteMilliseconds);
		info.TryGetValue<long?>("LastByteMilliseconds", out m_LastByteMilliseconds);
		info.TryGetValue<long?>("ReqContentLength", out m_ReqContentLength);
		info.TryGetValue<int?>("CobaltClientScenarioInfo", out m_CobaltClientScenarioInfo);
		info.TryGetValue<string>("CobaltContentRequestResult", out m_CobaltContentRequestResult);
		info.TryGetValue<int>("ReqWindowScaleOption", out m_ReqWindowScaleOption);
		info.TryGetValue<int>("ReqPacketRetransmitCount", out m_ReqPacketRetransmitCount);
		info.TryGetValue<int>("ReqSmoothedRtt", out m_ReqSmoothedRtt);
		info.TryGetValue<string>("DocumentPathOriginalCasing", out m_DocNameAndPathOriginalCasing);
		info.TryGetValue<string>("RequestStatsHeaderValue", out m_XRequestStats);
		info.TryGetValue<string>("NAPIStatValue", out m_NApiStatValue);
		info.TryGetValue<long?>("ResponseLengthBytes", out m_ResponseLengthBytes);
		info.TryGetValue<string>("PerfStats", out m_PerfStats);
		info.TryGetValue<string>("EdgeRefString", out m_EdgeRefString);
		if (!SPKillSwitch.IsActivated(SPRequestModule.RequestUsageSyntheticKillSwitchId, "12/12/2017", "SyntheticRequestUsage"))
		{
			info.TryGetValue<string>("SyntheticRequestType", out m_SyntheticRequestType);
		}
		if (!SPUtility.DisableRequestUsageFileSyncLog)
		{
			info.TryGetValue<string>("FileSyncRequestValues", out m_FileSyncRequestValues);
			info.TryGetValue<string>("FileSyncResponseValues", out m_FileSyncResponseValues);
		}
		if (!SPUtility.DisableRequestUsageWopiRequestLog)
		{
			info.TryGetValue<string>("WopiRequest", out m_WopiRequest);
		}
	}

	internal static SPRequestUsageEntry FromDataRecord(IDataRecord dataRecord)
	{
		return new SPRequestUsageEntry(SPDiagnosticsEntry.GetKeyValuePairFromDataRecord(dataRecord));
	}

	public SPRequestUsageEntry(object[] value)
		: base(value)
	{
		int commonColumnCount = SPUsageEntry.CommonColumnCount;
		m_WebApplicationId = (Guid)value[commonColumnCount++];
		m_ServerUrl = (string)value[commonColumnCount++];
		m_SiteId = (Guid)value[commonColumnCount++];
		m_SiteUrl = (string)value[commonColumnCount++];
		m_WebId = (Guid)value[commonColumnCount++];
		m_WebUrl = (string)value[commonColumnCount++];
		m_DocNameAndPath = (string)value[commonColumnCount++];
		m_ContentTypeId = (string)value[commonColumnCount++];
		m_QueryString = (string)value[commonColumnCount++];
		m_BytesSent = (int)value[commonColumnCount++];
		m_HttpStatus = (short)value[commonColumnCount++];
		m_SessionId = (string)value[commonColumnCount++];
		m_ReferrerUrl = (string)value[commonColumnCount++];
		m_ReferrerQueryString = (string)value[commonColumnCount++];
		m_Browser = (string)value[commonColumnCount++];
		m_UserAgent = (string)value[commonColumnCount++];
		m_UserAddress = (string)value[commonColumnCount++];
		RequestCount = (short)value[commonColumnCount++];
		QueryCount = (short)value[commonColumnCount++];
		m_QueryDurationSum = (long)value[commonColumnCount++];
		ServiceCallCount = (short)value[commonColumnCount++];
		m_ServiceCallDurationSum = (long)value[commonColumnCount++];
		OperationCount = (long)value[commonColumnCount++];
		m_Duration = (long)value[commonColumnCount++];
		m_RequestType = (string)value[commonColumnCount++];
		m_Title = (string)value[commonColumnCount++];
		m_SqlLogicalReads = (long)value[commonColumnCount++];
		m_CPUMCycles = (long)value[commonColumnCount++];
		m_CPUDuration = (long)value[commonColumnCount++];
		m_distributedCacheReads = (long)value[commonColumnCount++];
		m_distributedCacheReadsDuration = (long)value[commonColumnCount++];
		m_distributedCacheReadsSize = (long)value[commonColumnCount++];
		m_distributedCacheWrites = (long)value[commonColumnCount++];
		m_distributedCacheWritesDuration = (long)value[commonColumnCount++];
		m_distributedCacheWritesSize = (long)value[commonColumnCount++];
		m_distributedCacheMisses = (long)value[commonColumnCount++];
		m_distributedCacheHits = (long)value[commonColumnCount++];
		m_distributedCacheFailures = (long)value[commonColumnCount++];
		m_distributedCachedObjectsRequested = (long)value[commonColumnCount++];
		m_ManagedMemoryBytes = (long?)value[commonColumnCount++];
		m_ManagedMemoryBytesLOH = (long?)value[commonColumnCount++];
		m_IisLatency = (long?)value[commonColumnCount++];
		m_RequestManagementRoutedServerUrl = (string)value[commonColumnCount++];
		m_RequestManagementThrottled = (bool)value[commonColumnCount++];
		m_RequestManagementUploadDuration = (long?)value[commonColumnCount++];
		m_RequestManagementResponseDuration = (long?)value[commonColumnCount++];
		m_RequestManagementDownloadDuration = (long?)value[commonColumnCount++];
		m_HeadersForwarded = (string)value[commonColumnCount++];
		m_ClaimsAuthenticationTime = (long)value[commonColumnCount++];
		m_ClaimsAuthenticationTimeType = (string)value[commonColumnCount++];
		m_MUIEnabled = (bool)value[commonColumnCount++];
		m_WebCulture = (int)value[commonColumnCount++];
		m_UICulture = (int)value[commonColumnCount++];
		m_LargeGapStartTag = (string)value[commonColumnCount++];
		m_LargeGapEndTag = (string)value[commonColumnCount++];
		m_LargeGapTime = (long)value[commonColumnCount++];
		m_SQLAzureContentDatabase = (bool)value[commonColumnCount++];
		m_UserKey = (string)value[commonColumnCount++];
		m_HealthScore = (short?)value[commonColumnCount++];
		m_SqlConnectionDurationSum = (long)value[commonColumnCount++];
		m_SqlRetries = (long)value[commonColumnCount++];
		m_ContentDatabase = (string)value[commonColumnCount++];
		m_AppId = (string)value[commonColumnCount++];
		m_AppTitle = (string)value[commonColumnCount++];
		m_ClientTag = (string)value[commonColumnCount++];
		m_TraceTags = (string)value[commonColumnCount++];
		m_ClientSvcCall = (short?)value[commonColumnCount++];
		m_RequestId = (Guid)value[commonColumnCount++];
		m_SlowestQueryDatabase = (string)value[commonColumnCount++];
		m_SlowestQueryDuration = (long)value[commonColumnCount++];
		m_SqlConnectionExceptionSum = (long)value[commonColumnCount++];
		m_SqlQueryExceptionSum = (long)value[commonColumnCount++];
		m_SqlExceptionNumber = (long)value[commonColumnCount++];
		m_LockWaitDuration = (long)value[commonColumnCount++];
		m_VirtualDocNameAndPath = (string)value[commonColumnCount++];
		m_ClientCorrelationId = (Guid)value[commonColumnCount++];
		m_OriginalFileSize = (long?)value[commonColumnCount++];
		m_FinalFileSize = (long?)value[commonColumnCount++];
		m_UsageLimitData = (string)value[commonColumnCount++];
		m_SlowestQueryServer = (string)value[commonColumnCount++];
		m_QosFailureTags = (string)value[commonColumnCount++];
		m_EdgeEventId = (Guid)value[commonColumnCount++];
		m_EdgeEnvironment = (string)value[commonColumnCount++];
		m_OutboundCallTotalCount = (short)value[commonColumnCount++];
		m_OutboundCallTotalDuration = (long)value[commonColumnCount++];
		m_OutboundCallSlowestName = (string)value[commonColumnCount++];
		m_OutboundCallSlowestDuration = (long)value[commonColumnCount++];
		m_EventName = (string)value[commonColumnCount++];
		m_RoundtripMilliseconds = (long?)value[commonColumnCount++];
		m_UserPort = (int)value[commonColumnCount++];
		m_ReqStartMachineStatus = (int)value[commonColumnCount++];
		m_ReqEndMachineStatus = (int)value[commonColumnCount++];
		m_CobaltTelemetry = (byte[])value[commonColumnCount++];
		m_FirstByteMilliseconds = (long?)value[commonColumnCount++];
		m_LastByteMilliseconds = (long?)value[commonColumnCount++];
		m_ReqContentLength = (long?)value[commonColumnCount++];
		m_CobaltClientScenarioInfo = (int?)value[commonColumnCount++];
		m_CobaltContentRequestResult = (string)value[commonColumnCount++];
		m_ReqWindowScaleOption = (int)value[commonColumnCount++];
		m_ReqPacketRetransmitCount = (int)value[commonColumnCount++];
		m_ReqSmoothedRtt = (int)value[commonColumnCount++];
		m_DocNameAndPathOriginalCasing = (string)value[commonColumnCount++];
		m_XRequestStats = (string)value[commonColumnCount++];
		m_NApiStatValue = (string)value[commonColumnCount++];
		m_ResponseLengthBytes = (long?)value[commonColumnCount++];
		m_PerfStats = (string)value[commonColumnCount++];
		m_EdgeRefString = (string)value[commonColumnCount++];
		if (!SPKillSwitch.IsActivated(SPRequestModule.RequestUsageSyntheticKillSwitchId, "12/12/2017", "SyntheticRequestUsage"))
		{
			m_SyntheticRequestType = (string)value[commonColumnCount++];
		}
		if (!SPUtility.DisableRequestUsageFileSyncLog)
		{
			m_FileSyncRequestValues = (string)value[commonColumnCount++];
			m_FileSyncResponseValues = (string)value[commonColumnCount++];
		}
		if (!SPUtility.DisableRequestUsageWopiRequestLog)
		{
			m_WopiRequest = (string)value[commonColumnCount++];
		}
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		GetBaseObjectData(info);
		info.AddValue("WebApplicationId", m_WebApplicationId);
		info.AddValue("ServerUrl", m_ServerUrl);
		info.AddValue("SiteId", m_SiteId);
		info.AddValue("SiteUrl", m_SiteUrl);
		info.AddValue("WebId", m_WebId);
		info.AddValue("WebUrl", m_WebUrl);
		info.AddValue("DocumentPath", m_DocNameAndPath);
		info.AddValue("ContentTypeId", m_ContentTypeId);
		info.AddValue("QueryString", m_QueryString);
		info.AddValue("BytesConsumed", m_BytesSent);
		info.AddValue("HttpStatus", m_HttpStatus);
		info.AddValue("SessionId", m_SessionId);
		info.AddValue("ReferrerUrl", m_ReferrerUrl);
		info.AddValue("ReferrerQueryString", m_ReferrerQueryString);
		info.AddValue("Browser", m_Browser);
		info.AddValue("UserAgent", m_UserAgent);
		info.AddValue("UserAddress", m_UserAddress);
		info.AddValue("RequestCount", m_Requests);
		info.AddValue("QueryCount", m_Queries);
		info.AddValue("QueryDurationSum", m_QueryDurationSum);
		info.AddValue("ServiceCallCount", m_ServiceCalls);
		info.AddValue("ServiceCallDurationSum", m_ServiceCallDurationSum);
		info.AddValue("OperationCount", m_Operations);
		info.AddValue("Duration", m_Duration);
		info.AddValue("RequestType", m_RequestType);
		info.AddValue("Title", m_Title);
		info.AddValue("SqlLogicalReads", m_SqlLogicalReads);
		info.AddValue("CPUMCycles", m_CPUMCycles);
		info.AddValue("CPUDuration", m_CPUDuration);
		info.AddValue("DistributedCacheReads", m_distributedCacheReads);
		info.AddValue("DistributedCacheReadsDuration", m_distributedCacheReadsDuration);
		info.AddValue("DistributedCacheWrites", m_distributedCacheWrites);
		info.AddValue("DistributedCacheWritesDuration", m_distributedCacheWritesDuration);
		info.AddValue("DistributedCacheReadsSize", m_distributedCacheReadsSize);
		info.AddValue("DistributedCacheWritesSize", m_distributedCacheWritesSize);
		info.AddValue("DistributedCacheMisses", m_distributedCacheMisses);
		info.AddValue("DistributedCacheHits", m_distributedCacheHits);
		info.AddValue("DistributedCacheFailures", m_distributedCacheFailures);
		info.AddValue("DistributedCachedObjectsRequested", m_distributedCachedObjectsRequested);
		info.AddValue("ManagedMemoryBytes", m_ManagedMemoryBytes);
		info.AddValue("ManagedMemoryBytesLOH", m_ManagedMemoryBytesLOH);
		info.AddValue("IisLatency", m_IisLatency);
		info.AddValue("RequestManagementRoutedServerUrl", m_RequestManagementRoutedServerUrl);
		info.AddValue("RequestManagementThrottled", m_RequestManagementThrottled);
		info.AddValue("RequestManagementUploadDuration", m_RequestManagementUploadDuration);
		info.AddValue("RequestManagementResponseDuration", m_RequestManagementResponseDuration);
		info.AddValue("RequestManagementDownloadDuration", m_RequestManagementDownloadDuration);
		info.AddValue("HeadersForwarded", m_HeadersForwarded);
		info.AddValue("ClaimsAuthenticationTime", m_ClaimsAuthenticationTime);
		info.AddValue("ClaimsAuthenticationTimeType", m_ClaimsAuthenticationTimeType);
		info.AddValue("MUIEnabled", m_MUIEnabled);
		info.AddValue("WebCulture", m_WebCulture);
		info.AddValue("UICulture", m_UICulture);
		info.AddValue("LargeGapStartTag", m_LargeGapStartTag);
		info.AddValue("LargeGapEndTag", m_LargeGapEndTag);
		info.AddValue("LargeGapTime", m_LargeGapTime);
		info.AddValue("SQLAzureContentDatabase", m_SQLAzureContentDatabase);
		info.AddValue("UserKey", m_UserKey);
		info.AddValue("HealthScore", m_HealthScore);
		info.AddValue("SqlConnectionDurationSum", m_SqlConnectionDurationSum);
		info.AddValue("SqlRetries", m_SqlRetries);
		info.AddValue("ContentDatabase", m_ContentDatabase);
		info.AddValue("AppId", m_AppId);
		info.AddValue("AppTitle", m_AppTitle);
		info.AddValue("ClientTag", m_ClientTag);
		info.AddValue("TraceTags", m_TraceTags);
		info.AddValue("ClientSvcCall", m_ClientSvcCall);
		info.AddValue("RequestId", m_RequestId);
		info.AddValue("SlowestQueryDatabase", m_SlowestQueryDatabase);
		info.AddValue("SlowestQueryDuration", m_SlowestQueryDuration);
		info.AddValue("SqlConnectionExceptionSum", m_SqlConnectionExceptionSum);
		info.AddValue("SqlQueryExceptionSum", m_SqlQueryExceptionSum);
		info.AddValue("SqlExceptionNumber", m_SqlExceptionNumber);
		info.AddValue("LockWaitDuration", m_LockWaitDuration);
		info.AddValue("VirtualDocumentPath", m_VirtualDocNameAndPath);
		info.AddValue("ClientCorrelationId", m_ClientCorrelationId);
		info.AddValue("OriginalFileSize", m_OriginalFileSize);
		info.AddValue("FinalFileSize", m_FinalFileSize);
		info.AddValue("UsageLimitData", m_UsageLimitData);
		info.AddValue("SlowestQueryServer", m_SlowestQueryServer);
		info.AddValue("QosFailureTags", m_QosFailureTags);
		info.AddValue("EdgeEventId", m_EdgeEventId);
		info.AddValue("EdgeEnvironment", m_EdgeEnvironment);
		info.AddValue("OutboundCallTotalCount", m_OutboundCallTotalCount);
		info.AddValue("OutboundCallTotalDuration", m_OutboundCallTotalDuration);
		info.AddValue("OutboundCallSlowestName", m_OutboundCallSlowestName);
		info.AddValue("OutboundCallSlowestDuration", m_OutboundCallSlowestDuration);
		info.AddValue("EventName", m_EventName);
		info.AddValue("RoundtripMilliseconds", m_RoundtripMilliseconds);
		info.AddValue("UserPort", m_UserPort);
		info.AddValue("ReqStartCBStatus", m_ReqStartMachineStatus);
		info.AddValue("ReqEndCBStatus", m_ReqEndMachineStatus);
		info.AddValue("CobaltTelemetry", m_CobaltTelemetry);
		info.AddValue("FirstByteMilliseconds", m_FirstByteMilliseconds);
		info.AddValue("LastByteMilliseconds", m_LastByteMilliseconds);
		info.AddValue("ReqContentLength", m_ReqContentLength);
		info.AddValue("CobaltClientScenarioInfo", m_CobaltClientScenarioInfo);
		info.AddValue("CobaltContentRequestResult", m_CobaltContentRequestResult);
		info.AddValue("ReqWindowScaleOption", m_ReqWindowScaleOption);
		info.AddValue("ReqPacketRetransmitCount", m_ReqPacketRetransmitCount);
		info.AddValue("ReqSmoothedRtt", m_ReqSmoothedRtt);
		info.AddValue("DocumentPathOriginalCasing", m_DocNameAndPathOriginalCasing);
		info.AddValue("RequestStatsHeaderValue", m_XRequestStats);
		info.AddValue("NAPIStatValue", m_NApiStatValue);
		info.AddValue("ResponseLengthBytes", m_ResponseLengthBytes);
		info.AddValue("PerfStats", m_PerfStats);
		info.AddValue("EdgeRefString", m_EdgeRefString);
		if (!SPKillSwitch.IsActivated(SPRequestModule.RequestUsageSyntheticKillSwitchId, "12/12/2017", "SyntheticRequestUsage"))
		{
			info.AddValue("SyntheticRequestType", m_SyntheticRequestType);
		}
		if (!SPUtility.DisableRequestUsageFileSyncLog)
		{
			info.AddValue("FileSyncRequestValues", m_FileSyncRequestValues);
			info.AddValue("FileSyncResponseValues", m_FileSyncResponseValues);
		}
		if (!SPUtility.DisableRequestUsageWopiRequestLog)
		{
			info.AddValue("WopiRequest", m_WopiRequest);
		}
	}
}
