using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Cil.Context;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Diagnostics.Eventing;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRequestUsageMonitoredScope : SPResourceBudget
{
	internal sealed class DevDashboardUserSettings
	{
		public DateTime TimeStamp;

		public bool AlwaysEnabledDevDashboard;

		public Guid CorrelationId;

		public DevDashboardUserSettings(DateTime timeStamp, bool alwaysEnabledDevDashboard)
			: this(timeStamp, alwaysEnabledDevDashboard, Guid.Empty)
		{
		}

		public DevDashboardUserSettings(DateTime timeStamp, bool alwaysEnabledDevDashboard, Guid correlationId)
		{
			TimeStamp = timeStamp;
			AlwaysEnabledDevDashboard = alwaysEnabledDevDashboard;
			CorrelationId = correlationId;
		}
	}

	internal const string SPResponseGuidHeader = "SPResponseGuid";

	internal const string SPRequestGuidHeader = "SPRequestGuid";

	internal const string SPIisTimeStampHeader = "SPIisTimeStamp";

	internal const string SPRequestDurationHeader = "SPRequestDuration";

	internal const string SPIisLatencyHeader = "SPIisLatency";

	internal const string SPParentScopeId = "SPParentScopeId";

	internal const string SPRequestManagementGuidHeader = "SPRequestManagementGuid";

	internal const string SPWFRequestorIdHeader = "client-request-id";

	internal const string SPWFRecursionIdHeader = "X-MS-WF-RequestorId";

	internal const string SPGatewayHeader = "x-ms-gateway-serviceRoot";

	internal const string SPWOPIRequestIdHeader = "X-WOPI-CorrelationID";

	internal const string SPDebugHeader = "SPDebug";

	internal const string SPCorrelationVectorHeader = "MS-CV";

	private static readonly Guid UseInitializeMethodKillSwitch = new Guid("97DC7F69-4BFC-4FAD-8B5A-B629FAC23210");

	internal static bool s_FirstBrowseHasOccured = false;

	private SPRequestUsageEntry m_UsageEntry;

	private Guid m_SessionGuid = Guid.Empty;

	private bool m_IsFirstBrowse;

	private long m_IisLatency = -1L;

	private string m_UsageLimitData;

	private bool m_HasPageViewedAuditSuppressed;

	internal string m_RequestUserAgent;

	internal string m_RequestClientIP;

	private SPActivityNative m_activityInfo;

	private ActivityResource m_activityResourceInfo;

	private bool m_hasStoredActivityBeenMergedToAudit;

	private string[] m_RequestFilterUrlTypes = new string[6] { "js", "css", "jpg", "gif", "png", "axd" };

	private string[] m_requestedGuidHeaders = new string[4] { "SPResponseGuid", "client-request-id", "client-request-id", "X-WOPI-CorrelationID" };

	private static ConcurrentDictionary<string, DevDashboardUserSettings> s_DevDashboardUsers = new ConcurrentDictionary<string, DevDashboardUserSettings>();

	private Stack<Guid> m_SavedCorrelationIds;

	internal static SPRequestUsageMonitoredScope Local
	{
		get
		{
			SPRequestUsageMonitoredScope result = null;
			SPMonitoredScope sPMonitoredScope = SPMonitoredScope.Current;
			if (sPMonitoredScope == null)
			{
				result = null;
			}
			else
			{
				while (sPMonitoredScope != null)
				{
					if (sPMonitoredScope is SPRequestUsageMonitoredScope)
					{
						result = sPMonitoredScope as SPRequestUsageMonitoredScope;
						break;
					}
					sPMonitoredScope = sPMonitoredScope.Parent;
				}
			}
			return result;
		}
	}

	internal bool FirstBrowseHasOccured
	{
		get
		{
			if (s_FirstBrowseHasOccured)
			{
				return !m_IsFirstBrowse;
			}
			return false;
		}
	}

	internal SPRequestUsageEntry UsageEntry => m_UsageEntry;

	internal bool HasPageViewedAuditSuppressed => m_HasPageViewedAuditSuppressed;

	internal bool HasRecordableActivity
	{
		get
		{
			if (m_activityInfo != null)
			{
				return m_activityInfo.HaveRecordableActivity;
			}
			return false;
		}
	}

	internal ISPActivity ActivityInfo => m_activityInfo;

	internal ActivityResource ActivityResourceInfo => m_activityResourceInfo;

	internal bool HasStoredActivityBeenMergedToAudit => m_hasStoredActivityBeenMergedToAudit;

	internal long IisLatency => m_IisLatency;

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

	internal string UserAddress
	{
		get
		{
			ISPPerformanceMonitor monitor = GetMonitor<SPUserAddressMonitor>();
			if (monitor.Value == null)
			{
				return string.Empty;
			}
			return monitor.Value.ToString();
		}
	}

	internal static ISPScopedPerformanceMonitor[] CreatePerformanceMonitors()
	{
		return new ISPScopedPerformanceMonitor[19]
		{
			new SPRequestUsageCounter(100),
			new SPSqlQueryCounter(1000),
			new SPExecutionTimeCounter(2147483647u),
			new SPCurrentUsernameMonitor(),
			new SPWebPartEventTimeCounter(),
			new SPServiceCallCounter(int.MaxValue),
			new SPFileLevelMonitor(),
			new SPCurrentOperationCounter(),
			new SPCriticalTraceCounter(),
			new SPUserAddressMonitor(),
			new SPCPUCycleCounter(),
			new SPClaimsCounter(),
			new SPDistributedCacheCounter(1000),
			new SPRequestManagementCounter(),
			new SPAppRequestMonitor(),
			new SPULSLargeGapCounter(),
			new SPLockWaitCounter(),
			new SPQosFailureTagMonitor(),
			new SPOutboundCallCounter()
		};
	}

	internal SPRequestUsageMonitoredScope(string name)
		: this(clearCorrelationId: true, name)
	{
	}

	public SPRequestUsageMonitoredScope(ServiceCallHeaderInfo serviceContext, string name)
		: base(ensureRootScope: false, name, TraceSeverity.Medium, CreatePerformanceMonitors())
	{
		if (serviceContext != null)
		{
			if (serviceContext.CorrelationId != Guid.Empty && serviceContext.CorrelationId != ULS.CorrelationGetVisibleID())
			{
				m_SavedCorrelationIds = SPMonitoredScope.SaveAndClearCorrelationIdOnThread();
				ULS.CorrelationStart(serviceContext.CorrelationId);
				base.Id = serviceContext.CorrelationId;
			}
			SetCorrelationVector(serviceContext.CorrelationVector);
			if (serviceContext.ScopeId != -1)
			{
				base.ParentScopeId = serviceContext.ScopeId;
			}
			if (serviceContext.DeveloperDashboardIsEnabled)
			{
				base.IsDeveloperDashboardEnabled = true;
				DeveloperDashboard.IsEnabled = true;
				ULS.TraceLevelOverrideStart(ULSTraceLevel.VerboseEx);
				SPDiagnosticsEventProvider.Local.LogMonitoredScopeStart(this);
			}
			else if (serviceContext.ULSTraceOverrideLevel != 10)
			{
				ULS.TraceLevelOverrideStart((ULSTraceLevel)serviceContext.ULSTraceOverrideLevel);
			}
		}
	}

	internal SPRequestUsageMonitoredScope(bool clearCorrelationId, string name)
		: base(clearCorrelationId, name, TraceSeverity.Medium, CreatePerformanceMonitors())
	{
		if (!SPKillSwitch.IsActivated(UseInitializeMethodKillSwitch, "10/06/2017", "Use new version of IsOn with default value input."))
		{
			Initialize();
			return;
		}
		long currentValue = (long)HighResolutionTimer.CurrentValue;
		DeveloperDashboard.Initialize();
		HttpRequest httpRequest = null;
		HttpResponse httpResponse = null;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			httpRequest = current.Request;
			httpResponse = current.Response;
		}
		if (httpRequest != null && httpRequest.Headers["SPDebug"] != null && !CorrelationId.IsDebugCorrelationId(base.Id))
		{
			base.Id = SPMonitoredScope.CreateUlsCorrelationId(markDebug: true);
			ULS.SendTraceTag(2762754u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "Header {0} found. Created a debugable correlation id {1}", "SPDebug", base.Id);
		}
		if (httpRequest != null && !string.IsNullOrEmpty(httpRequest.Headers["SPRequestManagementGuid"]) && Guid.TryParse(httpRequest.Headers["SPRequestManagementGuid"], out var result))
		{
			base.Id = result;
		}
		if (httpRequest != null && !string.IsNullOrEmpty(httpRequest.Headers["X-MS-WF-RequestorId"]) && Guid.TryParse(httpRequest.Headers["X-MS-WF-RequestorId"], out result))
		{
			SPAppRequestMonitor monitor = GetMonitor<SPAppRequestMonitor>();
			if (monitor != null)
			{
				monitor["X-MS-WF-RequestorId"] = result;
			}
		}
		if (httpRequest != null && httpResponse != null)
		{
			HttpCookie httpCookie = httpRequest.Cookies.Get("SPSessionGuid");
			if (httpCookie != null)
			{
				try
				{
					m_SessionGuid = new Guid(httpCookie.Value);
					if (m_SessionGuid != Guid.Empty)
					{
						base.Id = m_SessionGuid;
					}
				}
				catch (FormatException)
				{
				}
				catch (OverflowException)
				{
				}
			}
			else
			{
				Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(httpRequest, "CorrelationId");
				if (guid.HasValue)
				{
					m_SessionGuid = guid.Value;
					base.Id = m_SessionGuid;
				}
			}
		}
		if (base.ParentScopeId == -1 && httpRequest != null)
		{
			long result2 = base.ParentScopeId;
			string text = httpRequest.Headers["SPParentScopeId"];
			if (text != null && long.TryParse(text, out result2))
			{
				base.ParentScopeId = result2;
			}
		}
		if (httpRequest != null)
		{
			string text2 = null;
			string text3 = null;
			for (int i = 0; i < m_requestedGuidHeaders.Length; i++)
			{
				text2 = httpRequest.Headers.Get(m_requestedGuidHeaders[i]);
				if (!string.IsNullOrEmpty(text2))
				{
					text3 = m_requestedGuidHeaders[i];
					break;
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				try
				{
					base.Id = new Guid(text2);
					ULS.SendTraceTag(2446609u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "{0} forced correlation switch: {1}", text3, base.Id);
					base.Vector = SPMonitoredScope.GenerateCorrelationVector(base.Id);
				}
				catch (Exception ex3)
				{
					if (!(ex3 is FormatException) && !(ex3 is OverflowException))
					{
						ULS.SendTraceTag(2446611u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Unexpected, "{0} asks correlation switch to {1} but unexpected exception happened. [Exception: {2}]", text3, base.Id, ex3.ToString());
						throw;
					}
					ULS.SendTraceTag(2446610u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.High, "{0} asks correlation switch to {1} but failed. [Exception: {2}]", text3, base.Id, ex3.ToString());
				}
			}
			SetCorrelationVector(httpRequest.Headers["MS-CV"]);
		}
		string value = httpRequest?.Headers.Get("client-request-id");
		string text4 = null;
		if (!string.IsNullOrEmpty(value) && (text4 = httpRequest.Headers.Get("return-client-request-id")) != null)
		{
			try
			{
				if (Convert.ToBoolean(text4, CultureInfo.InvariantCulture))
				{
					current.Items["client-request-id"] = value;
				}
				ULS.SendTraceTag(2185302u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "return-client-request-id header specified: {0}", text4);
			}
			catch (FormatException)
			{
			}
		}
		if (httpRequest != null)
		{
			try
			{
				string[] array = httpRequest.Headers.Get("SPIisTimeStamp").Split(':');
				if (array.Length == 2)
				{
					string text5 = array[1];
					long num = ((text5 != null) ? long.Parse(text5, CultureInfo.InvariantCulture) : 0);
					if (text5 != null)
					{
						m_IisLatency = (currentValue - num) * 1000 / (long)HighResolutionTimer.Frequency;
					}
				}
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
		}
		if (base.Parent == null)
		{
			ULS.CorrelationStart(base.Id);
			ULS.CorrelationAdd("Name", base.Name);
			AddMonitor(new SPCorrelationIdMonitor(base.Id));
		}
		base.IsDeveloperDashboardEnabled = DeveloperDashboard.IsEnabled;
		if (base.IsDeveloperDashboardEnabled)
		{
			SPDiagnosticsEventProvider.Local.LogMonitoredScopeStart(this);
		}
		if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PerfNetworkTelemetry, null, null) && current != null && current.Items["PerfNetInfo"] != null)
		{
			HttpOutputInspectionStream httpOutputInspectionStream = (HttpOutputInspectionStream)current.Response.Filter;
			ULS.SendTraceTag(8406222u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "Output: FirstBytesMilliseconds[{0}ms] LastBytesMilliseconds[{1}ms] Request.ContentLength[{2}]", httpOutputInspectionStream.FirstBytesMilliseconds, httpOutputInspectionStream.LastBytesMilliseconds, current.Request.ContentLength);
		}
		m_IsFirstBrowse = !s_FirstBrowseHasOccured;
	}

	internal SPRequestUsageMonitoredScope(bool clearCorrelationId, string name, bool defaultDeveloperDashboardState)
		: base(clearCorrelationId, name, TraceSeverity.Medium, CreatePerformanceMonitors())
	{
		Initialize(defaultDeveloperDashboardState);
	}

	protected override bool PreviouslyEnteredScope(string scopeName)
	{
		return !m_IsFirstBrowse;
	}

	protected override void OnDisposing()
	{
		try
		{
			base.OnDisposing();
			SPDiagnosticsEventProvider.Local.LogMonitoredScopeEnd(this);
			ReportTalliedValues();
			if (m_UsageEntry == null)
			{
				return;
			}
			if (string.IsNullOrEmpty(m_UsageEntry.User))
			{
				m_UsageEntry.User = SPUtility.GetCurrentThreadUserLogin();
				if (string.IsNullOrEmpty(m_UsageEntry.User))
				{
					SPRequestUsageEntry usageEntry = m_UsageEntry;
					if (usageEntry != null && !FilterRequestUrl(usageEntry.DocNameAndPath))
					{
						m_UsageEntry.User = Environment.UserDomainName.ToLowerInvariant() + "\\" + Environment.UserName.ToLowerInvariant();
					}
				}
			}
			else
			{
				m_UsageEntry.User = m_UsageEntry.User.ToLowerInvariant();
			}
			CollectMonitorInfo();
			m_UsageEntry.IisLatency = m_IisLatency;
			m_UsageEntry.UsageLimitData = m_UsageLimitData;
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				m_UsageEntry.HeadersForwarded = current.Request.Headers["X-FD-ClientIP"];
				if (string.IsNullOrEmpty(m_UsageEntry.HeadersForwarded))
				{
					m_UsageEntry.HeadersForwarded = current.Request.Headers["x-forwarded-for"];
				}
			}
			else
			{
				m_UsageEntry.HeadersForwarded = "";
			}
			SPRequestsProfiler.Local.RequestUsageLogged();
			SPUsageManager local = SPUsageManager.Local;
			if (local != null)
			{
				m_UsageEntry.CorrelationId = base.Id;
				bool flag = local.LogUsage(m_UsageEntry);
				if (local.LoggingEnabled && !flag)
				{
					ULS.SendTraceTag(5017608u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Log RequestUsage Failed");
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1735668086u, ULSCat.msoulscat_WSS_Usage, ex, "Usage entry dropped due to exception.");
		}
		finally
		{
			if (m_CPUCycleCounter != null)
			{
				m_CPUCycleCounter.Dispose();
				m_CPUCycleCounter.OwnerScope = null;
			}
			if (m_MemoryCounter != null)
			{
				m_MemoryCounter.Dispose();
				m_MemoryCounter.OwnerScope = null;
			}
			if (ULS.CorrelationGet() != Guid.Empty && base.Parent == null)
			{
				ULS.CorrelationEnd();
			}
			ULS.TraceLevelOverrideStop();
			DeveloperDashboard.IsEnabled = false;
			SPMonitoredScope.ClearCorrelationIds();
		}
	}

	private void ReportTalliedValues()
	{
		try
		{
			SPCPUCycleCounter monitor = GetMonitor<SPCPUCycleCounter>();
			if (monitor != null)
			{
				SPAggregateResourceTally.ChargeCurrentWithTruncation(SPResourceKind.FrontEndCPU, (long)monitor.ValueInMS);
			}
			if (SPAnonymousResourceTallyCache.IsAnonymousPageViewRequest(HttpContext.Current))
			{
				SPAggregateResourceTally.ChargeCurrent(SPResourceKind.AnonymousPageViews, 1);
			}
			if (!SPKillSwitch.IsActivated(SPRequestModule.AnonymousRequestCountThrottlingHandlerKillSwitchId, "5/5/2017", "AnonymousRequestCountThrottlingHandler") && SPAnonymousResourceTallyCache.IsAnonymousRequest(HttpContext.Current))
			{
				SPAggregateResourceTally.ChargeCurrent(SPResourceKind.AnonymousRequests, 1);
			}
			if (m_UsageEntry != null && m_UsageEntry.ReqContentLength.HasValue)
			{
				SPAggregateResourceTally.ChargeCurrentWithTruncation(SPResourceKind.NetworkIngressKB, (long)Math.Floor((double)m_UsageEntry.ReqContentLength.Value / 1024.0));
			}
			if (m_UsageEntry != null && m_UsageEntry.ResponseLengthBytes.HasValue)
			{
				if (SPKillSwitch.IsActivated(SPRequestModule.AnonymousEgressSigninPageIgnoreThrottlingKillSwitchId, "2/20/2018", "AnonymousEgressSigninPageIgnoreThrottling"))
				{
					SPAggregateResourceTally.ChargeCurrentWithTruncation(SPResourceKind.NetworkEgressKB, (long)Math.Floor((double)m_UsageEntry.ResponseLengthBytes.Value / 1024.0));
				}
				else if (!SPAnonymousResourceTallyCache.IsSigninPage(HttpContext.Current))
				{
					SPAggregateResourceTally.ChargeCurrentWithTruncation(SPResourceKind.NetworkEgressKB, (long)Math.Floor((double)m_UsageEntry.ResponseLengthBytes.Value / 1024.0));
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8197026u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure encountered in ReportTalliedValues(), Exception: {0}", ex);
		}
	}

	private void SetCorrelationVector(string correlationVector)
	{
		if (string.IsNullOrEmpty(correlationVector))
		{
			ULS.SendTraceTag(24928600u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Verbose, "Ignoring null or empty correlation vector");
			return;
		}
		try
		{
			CorrelationVector vector = default(CorrelationVector);
			if (CorrelationVector.TryParse(correlationVector, ref vector))
			{
				base.Vector = vector;
				ULS.SendTraceTag(24928601u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Verbose, "Set correlation vector to: {0}", correlationVector);
			}
			else
			{
				ULS.SendTraceTag(24928602u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Unexpected, "Received invalid correlation vector: {0}", correlationVector);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24928603u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Unexpected, "Exception thrown while parsing correlation vector \"{0}\": {1}", correlationVector, ex);
		}
	}

	private void CollectMonitorInfo()
	{
		ISPScopedPerformanceMonitor iSPScopedPerformanceMonitor = null;
		iSPScopedPerformanceMonitor = GetMonitor<SPExecutionTimeCounter>();
		m_UsageEntry.Duration = Convert.ToInt64(iSPScopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
		if (SPGlobal.IsSPO && m_UsageEntry.HttpStatus < SPEdgeHeaderManagerSettings.HttpStatusLogLevel && m_UsageEntry.Duration < SPEdgeHeaderManagerSettings.DurationMSLogLevel)
		{
			m_UsageEntry.EdgeRefString = string.Empty;
		}
		iSPScopedPerformanceMonitor = GetMonitor<SPRequestUsageCounter>();
		m_UsageEntry.RequestCount = ConvertUsageEntryFieldToInt16(iSPScopedPerformanceMonitor.Value, "RequestCount");
		SPSqlQueryCounter monitor = GetMonitor<SPSqlQueryCounter>();
		m_UsageEntry.QueryCount = ConvertUsageEntryFieldToInt16(monitor.Value, "QueryCount");
		m_UsageEntry.QueryDurationSum = Convert.ToInt64(monitor.TotalDuration);
		m_UsageEntry.SqlConnectionDurationSum = Convert.ToInt64(monitor.TotalConnectionDuration);
		m_UsageEntry.SqlConnectionExceptionSum = Convert.ToInt64(monitor.TotalConnectionExceptions);
		m_UsageEntry.SqlQueryExceptionSum = Convert.ToInt64(monitor.TotalQueryExceptions);
		m_UsageEntry.SqlExceptionNumber = Convert.ToInt64(monitor.LastExceptionNumber);
		m_UsageEntry.SqlRetries = Convert.ToInt64(monitor.TotalRetries);
		m_UsageEntry.SqlLogicalReads = 0L;
		m_UsageEntry.SlowestQueryDatabase = monitor.SlowestQueryDatabase;
		m_UsageEntry.SlowestQueryServer = monitor.SlowestQueryServer;
		m_UsageEntry.SlowestQueryDuration = monitor.SlowestQueryDuration;
		foreach (SqlQueryData sqlQuery in monitor.SqlQueries)
		{
			m_UsageEntry.SqlLogicalReads += sqlQuery.NumLogicalReads;
		}
		iSPScopedPerformanceMonitor = GetMonitor<SPCurrentOperationCounter>();
		m_UsageEntry.OperationCount = Convert.ToInt64(iSPScopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
		iSPScopedPerformanceMonitor = GetMonitor<SPServiceCallCounter>();
		m_UsageEntry.ServiceCallCount = ConvertUsageEntryFieldToInt16(iSPScopedPerformanceMonitor.Value, "ServiceCallCount");
		m_UsageEntry.ServiceCallDurationSum = Convert.ToInt64((iSPScopedPerformanceMonitor as SPServiceCallCounter).TotalDuration);
		iSPScopedPerformanceMonitor = GetMonitor<SPLockWaitCounter>();
		m_UsageEntry.LockWaitDuration = Convert.ToInt64((iSPScopedPerformanceMonitor as SPLockWaitCounter).TotalDuration);
		SPCPUCycleCounter monitor2 = GetMonitor<SPCPUCycleCounter>();
		m_UsageEntry.CPUMCycles = Convert.ToInt64(monitor2.Value, CultureInfo.InvariantCulture) >> 20;
		m_UsageEntry.CPUDuration = Convert.ToInt64(monitor2.ValueInMS, CultureInfo.InvariantCulture);
		iSPScopedPerformanceMonitor = GetMonitor<SPDistributedCacheCounter>();
		if (iSPScopedPerformanceMonitor != null)
		{
			SPDistributedCacheCounter sPDistributedCacheCounter = iSPScopedPerformanceMonitor as SPDistributedCacheCounter;
			m_UsageEntry.DistributedCacheReads = Convert.ToInt64(sPDistributedCacheCounter.TotalReads, CultureInfo.InvariantCulture);
			m_UsageEntry.DistributedCacheReadsDuration = Convert.ToInt64(sPDistributedCacheCounter.TotalReadDuration, CultureInfo.InvariantCulture);
			m_UsageEntry.DistributedCacheWrites = Convert.ToInt64(sPDistributedCacheCounter.TotalWrites, CultureInfo.InvariantCulture);
			m_UsageEntry.DistributedCacheWritesDuration = Convert.ToInt64(sPDistributedCacheCounter.TotalWriteDuration, CultureInfo.InvariantCulture);
			m_UsageEntry.DistributedCacheReadsSize = Convert.ToInt64(sPDistributedCacheCounter.TotalReadSize, CultureInfo.InvariantCulture);
			m_UsageEntry.DistributedCacheWritesSize = Convert.ToInt64(sPDistributedCacheCounter.TotalWriteSize, CultureInfo.InvariantCulture);
			m_UsageEntry.DistributedCacheMisses = Convert.ToInt64(sPDistributedCacheCounter.TotalMisses, CultureInfo.InvariantCulture);
			m_UsageEntry.DistributedCacheHits = Convert.ToInt64(sPDistributedCacheCounter.TotalHits, CultureInfo.InvariantCulture);
			m_UsageEntry.DistributedCacheFailures = Convert.ToInt64(sPDistributedCacheCounter.TotalFailures, CultureInfo.InvariantCulture);
			m_UsageEntry.DistributedCachedObjectsRequested = Convert.ToInt64(sPDistributedCacheCounter.TotalObjectsRequested, CultureInfo.InvariantCulture);
		}
		iSPScopedPerformanceMonitor = GetMonitor<SPRequestManagementCounter>();
		if (iSPScopedPerformanceMonitor != null)
		{
			SPRequestManagementCounter sPRequestManagementCounter = iSPScopedPerformanceMonitor as SPRequestManagementCounter;
			m_UsageEntry.RequestManagementRoutedServerUrl = sPRequestManagementCounter.RequestManagementRoutedServerUrl;
			m_UsageEntry.RequestManagementThrottled = sPRequestManagementCounter.RequestManagementThrottled;
			m_UsageEntry.RequestManagementUploadDuration = sPRequestManagementCounter.RequestManagementUploadDuration;
			m_UsageEntry.RequestManagementResponseDuration = sPRequestManagementCounter.RequestManagementResponseDuration;
			m_UsageEntry.RequestManagementDownloadDuration = sPRequestManagementCounter.RequestManagementDownloadDuration;
		}
		iSPScopedPerformanceMonitor = GetMonitor<SPULSLargeGapCounter>();
		if (iSPScopedPerformanceMonitor != null)
		{
			SPULSLargeGapCounter sPULSLargeGapCounter = iSPScopedPerformanceMonitor as SPULSLargeGapCounter;
			sPULSLargeGapCounter.UpdateFromContext();
			m_UsageEntry.LargeGapStartTag = sPULSLargeGapCounter.LargestGapStartTag;
			m_UsageEntry.LargeGapEndTag = sPULSLargeGapCounter.LargestGapEndTag;
			m_UsageEntry.LargeGapTime = sPULSLargeGapCounter.LargestGapTime;
		}
		SPMemoryCounter monitor3 = GetMonitor<SPMemoryCounter>();
		if (monitor3 != null)
		{
			m_UsageEntry.ManagedMemoryBytes = Convert.ToInt64(monitor3.ManagedBytes, CultureInfo.InvariantCulture);
			m_UsageEntry.ManagedMemoryBytesLOH = Convert.ToInt64(monitor3.ManagedBytesLOH, CultureInfo.InvariantCulture);
		}
		SPClaimsCounter monitor4 = GetMonitor<SPClaimsCounter>();
		if (monitor4 == null)
		{
			ULS.SendTraceTag(2160788u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Missing SPClaimsCounter counter.");
		}
		else
		{
			m_UsageEntry.ClaimsAuthenticationTime = Convert.ToInt32(monitor4.ClaimsAuthenticationTime, CultureInfo.InvariantCulture);
			m_UsageEntry.ClaimsAuthenticationTimeType = monitor4.ClaimsAuthenticationTimeTypeString;
		}
		SPQosFailureTagMonitor monitor5 = GetMonitor<SPQosFailureTagMonitor>();
		if (monitor5 != null && monitor5.QosFailureTags != null)
		{
			m_UsageEntry.QosFailureTags = monitor5.QosFailureTags.ToString();
		}
		SPOutboundCallCounter monitor6 = GetMonitor<SPOutboundCallCounter>();
		if (monitor6 != null && monitor6.Enabled)
		{
			m_UsageEntry.OutboundCallTotalCount = ConvertUsageEntryFieldToInt16(monitor6.Value, "OutboundCallTotalCount");
			m_UsageEntry.OutboundCallTotalDuration = Convert.ToInt64(monitor6.TotalDuration);
			m_UsageEntry.OutboundCallSlowestName = monitor6.SlowestCallName;
			m_UsageEntry.OutboundCallSlowestDuration = Convert.ToInt64(monitor6.SlowestCallDuration);
		}
		SPUserAddressMonitor monitor7 = GetMonitor<SPUserAddressMonitor>();
		if (monitor7 != null)
		{
			m_UsageEntry.UserAddress = monitor7.Value.ToString();
			m_UsageEntry.UserPort = monitor7.Port;
		}
	}

	private static short ConvertUsageEntryFieldToInt16(object value, string name)
	{
		long num = Convert.ToInt64(value, CultureInfo.InvariantCulture);
		if (num <= 32767)
		{
			return (short)num;
		}
		ULS.SendTraceTag(1735668087u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Overflow in conversion to Int16, SPRequestUsageEntry.{0}. Real Value is {1}", name, num);
		return short.MaxValue;
	}

	internal void CollectUsageData(SPRequestUsageEntry requestEntry)
	{
		m_UsageEntry = requestEntry;
	}

	internal static void CheckDevDashboardForUser(HttpContext context)
	{
		if (context.Request != null && context.Request.Path != null && context.Request.Path.StartsWith("/_vti_bin/diagnosticsdata.svc", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		string currentUserName = SPCurrentUsernameMonitor.GetCurrentUserName();
		if (string.IsNullOrEmpty(currentUserName) || !ShouldUseUserSpecificSettings(currentUserName, out var userSettings))
		{
			return;
		}
		bool flag = userSettings.AlwaysEnabledDevDashboard && !DeveloperDashboard.IsEnabled;
		SPMonitoredScope sPMonitoredScope = SPMonitoredScope.Current;
		bool flag2 = userSettings.CorrelationId != Guid.Empty && sPMonitoredScope.Id != userSettings.CorrelationId;
		ULS.SendTraceTag(532578u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "We have a user specific setting. Enable DevDashboar = {0} ;Reset Correlation id = {1}", flag, flag2);
		if (flag)
		{
			DeveloperDashboard.IsEnabled = true;
			ULS.TraceLevelOverrideStart(ULSTraceLevel.VerboseEx);
		}
		if (!flag && !flag2)
		{
			return;
		}
		Stack<SPMonitoredScope> stack = new Stack<SPMonitoredScope>();
		while (sPMonitoredScope != null)
		{
			if (userSettings.CorrelationId != Guid.Empty && sPMonitoredScope.Id != userSettings.CorrelationId)
			{
				if (!flag)
				{
					SPDiagnosticsEventProvider.Local.LogMonitoredScopeEnd(sPMonitoredScope);
				}
				sPMonitoredScope.Id = userSettings.CorrelationId;
			}
			if (flag)
			{
				sPMonitoredScope.IsDeveloperDashboardEnabled = true;
			}
			stack.Push(sPMonitoredScope);
			sPMonitoredScope = sPMonitoredScope.Parent;
		}
		if (flag2)
		{
			int num = 100;
			Stack<Guid> stack2 = new Stack<Guid>();
			while (num > 0)
			{
				Guid guid = ULS.CorrelationGet();
				if (guid == Guid.Empty)
				{
					break;
				}
				stack2.Push(guid);
				ULS.CorrelationEnd();
				num--;
			}
			ULS.CorrelationStart(userSettings.CorrelationId);
			stack2.Pop();
			while (stack2.Count > 0)
			{
				ULS.CorrelationStart(stack2.Pop());
			}
		}
		while (stack.Count > 0)
		{
			SPDiagnosticsEventProvider.Local.LogMonitoredScopeStart(stack.Pop());
		}
	}

	internal static bool ShouldUseUserSpecificSettings(string user, out DevDashboardUserSettings userSettings)
	{
		userSettings = null;
		if (s_DevDashboardUsers.Count == 0)
		{
			return false;
		}
		ULS.SendTraceTag(1445956u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Check user {0} for devdashboard settings", user);
		bool result = false;
		if (s_DevDashboardUsers.TryGetValue(user, out userSettings))
		{
			if (userSettings.CorrelationId == Guid.Empty && userSettings.TimeStamp.AddMinutes(3.0) < DateTime.UtcNow)
			{
				s_DevDashboardUsers.TryRemove(user, out userSettings);
			}
			else if (userSettings.CorrelationId != Guid.Empty && userSettings.TimeStamp.AddMinutes(60.0) < DateTime.UtcNow)
			{
				s_DevDashboardUsers.TryRemove(user, out userSettings);
			}
			else
			{
				result = true;
			}
		}
		return result;
	}

	internal static void LogDevDashboardUser(string user)
	{
		DateTime utcNow = DateTime.UtcNow;
		if (!s_DevDashboardUsers.TryGetValue(user, out var value))
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, DevDashboardUserSettings> s_DevDashboardUser in s_DevDashboardUsers)
			{
				if (s_DevDashboardUser.Value.TimeStamp.AddMinutes(3.0) < utcNow)
				{
					list.Add(s_DevDashboardUser.Key);
				}
			}
			foreach (string item in list)
			{
				s_DevDashboardUsers.TryRemove(item, out var _);
			}
			value = new DevDashboardUserSettings(utcNow, alwaysEnabledDevDashboard: true);
			s_DevDashboardUsers[user] = value;
		}
		else
		{
			value.AlwaysEnabledDevDashboard = true;
		}
	}

	internal static void SetUserSpecificCorrelationid(string user, Guid correlationId, bool enableDevDashboard)
	{
		DateTime utcNow = DateTime.UtcNow;
		ULS.SendTraceTag(1445957u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Add a user specific setting. User = {0} Correlation id = {1} Enable devdashboard ={2}", user, correlationId, enableDevDashboard);
		DevDashboardUserSettings value;
		if (correlationId == Guid.Empty)
		{
			s_DevDashboardUsers.TryRemove(user, out value);
			return;
		}
		if (!s_DevDashboardUsers.TryGetValue(user, out value))
		{
			value = new DevDashboardUserSettings(utcNow, alwaysEnabledDevDashboard: false, correlationId);
			s_DevDashboardUsers[user] = value;
		}
		else
		{
			value.CorrelationId = correlationId;
		}
		value.AlwaysEnabledDevDashboard = enableDevDashboard;
	}

	internal static bool TryGetUserSpecificCorrelationId(string user, out Guid correlationId)
	{
		correlationId = Guid.Empty;
		if (s_DevDashboardUsers.TryGetValue(user, out var value))
		{
			correlationId = value.CorrelationId;
		}
		return correlationId != Guid.Empty;
	}

	internal void SuppressPageViewedAudit()
	{
		m_HasPageViewedAuditSuppressed = true;
	}

	internal void SetActivityInfo(SPActivityNative activity, ActivityResource resource)
	{
		if (activity != null && activity.HaveRecordableActivity)
		{
			if (m_activityInfo == null)
			{
				m_activityInfo = activity;
				ULS.SendTraceTag(25003722u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPRequestUsage.SetActivityInfo has stored the supplied activity object.");
			}
			else
			{
				ULS.SendTraceTag(25003723u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPRequestUsage.SetActivityInfo was called with an activity object, but one has already been set.");
			}
			if (m_activityResourceInfo == null)
			{
				m_activityResourceInfo = resource;
				ULS.SendTraceTag(25003724u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPRequestUsage.SetActivityInfo has stored the supplied resource object.");
			}
			else
			{
				ULS.SendTraceTag(25003725u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPRequestUsage.SetActivityInfo was called with an activity object, but its resource has already been set.");
			}
		}
		else
		{
			ULS.SendTraceTag(25003726u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPRequestUsage.SetActivityInfo was called with a null or non-recordable activity.");
		}
	}

	internal void RecordActivityMergedToAudit()
	{
		m_hasStoredActivityBeenMergedToAudit = true;
	}

	private bool FilterRequestUrl(string uri)
	{
		bool result = false;
		if (string.IsNullOrEmpty(uri))
		{
			return result;
		}
		string[] requestFilterUrlTypes = m_RequestFilterUrlTypes;
		foreach (string value in requestFilterUrlTypes)
		{
			if (uri.EndsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void Initialize(bool defaultDeveloperDashboardState)
	{
		long currentValue = (long)HighResolutionTimer.CurrentValue;
		DeveloperDashboard.Initialize(defaultDeveloperDashboardState);
		Initialize(currentValue);
	}

	private void Initialize()
	{
		long currentValue = (long)HighResolutionTimer.CurrentValue;
		DeveloperDashboard.Initialize();
		Initialize(currentValue);
	}

	private void Initialize(long timerValue)
	{
		HttpRequest httpRequest = null;
		HttpResponse httpResponse = null;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			httpRequest = current.Request;
			httpResponse = current.Response;
		}
		if (httpRequest != null && httpRequest.Headers["SPDebug"] != null && !CorrelationId.IsDebugCorrelationId(base.Id))
		{
			base.Id = SPMonitoredScope.CreateUlsCorrelationId(markDebug: true);
			ULS.SendTraceTag(25031326u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "Header {0} found. Created a debugable correlation id {1}", "SPDebug", base.Id);
		}
		if (httpRequest != null && !string.IsNullOrEmpty(httpRequest.Headers["SPRequestManagementGuid"]) && Guid.TryParse(httpRequest.Headers["SPRequestManagementGuid"], out var result))
		{
			base.Id = result;
		}
		if (httpRequest != null && !string.IsNullOrEmpty(httpRequest.Headers["X-MS-WF-RequestorId"]) && Guid.TryParse(httpRequest.Headers["X-MS-WF-RequestorId"], out result))
		{
			SPAppRequestMonitor monitor = GetMonitor<SPAppRequestMonitor>();
			if (monitor != null)
			{
				monitor["X-MS-WF-RequestorId"] = result;
			}
		}
		if (httpRequest != null && httpResponse != null)
		{
			HttpCookie httpCookie = httpRequest.Cookies.Get("SPSessionGuid");
			if (httpCookie != null)
			{
				try
				{
					m_SessionGuid = new Guid(httpCookie.Value);
					if (m_SessionGuid != Guid.Empty)
					{
						base.Id = m_SessionGuid;
					}
				}
				catch (FormatException)
				{
				}
				catch (OverflowException)
				{
				}
			}
			else
			{
				Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(httpRequest, "CorrelationId");
				if (guid.HasValue)
				{
					m_SessionGuid = guid.Value;
					base.Id = m_SessionGuid;
				}
			}
		}
		if (base.ParentScopeId == -1 && httpRequest != null)
		{
			long result2 = base.ParentScopeId;
			string text = httpRequest.Headers["SPParentScopeId"];
			if (text != null && long.TryParse(text, out result2))
			{
				base.ParentScopeId = result2;
			}
		}
		if (httpRequest != null)
		{
			string text2 = null;
			string text3 = null;
			for (int i = 0; i < m_requestedGuidHeaders.Length; i++)
			{
				text2 = httpRequest.Headers.Get(m_requestedGuidHeaders[i]);
				if (!string.IsNullOrEmpty(text2))
				{
					text3 = m_requestedGuidHeaders[i];
					break;
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				try
				{
					base.Id = new Guid(text2);
					ULS.SendTraceTag(25031327u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "{0} forced correlation switch: {1}", text3, base.Id);
					base.Vector = SPMonitoredScope.GenerateCorrelationVector(base.Id);
				}
				catch (Exception ex3)
				{
					if (!(ex3 is FormatException) && !(ex3 is OverflowException))
					{
						ULS.SendTraceTag(25031329u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Unexpected, "{0} asks correlation switch to {1} but unexpected exception happened. [Exception: {2}]", text3, base.Id, ex3.ToString());
						throw;
					}
					ULS.SendTraceTag(25031328u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.High, "{0} asks correlation switch to {1} but failed. [Exception: {2}]", text3, base.Id, ex3.ToString());
				}
			}
			SetCorrelationVector(httpRequest.Headers["MS-CV"]);
		}
		string value = httpRequest?.Headers.Get("client-request-id");
		string text4 = null;
		if (!string.IsNullOrEmpty(value) && (text4 = httpRequest.Headers.Get("return-client-request-id")) != null)
		{
			try
			{
				if (Convert.ToBoolean(text4, CultureInfo.InvariantCulture))
				{
					current.Items["client-request-id"] = value;
				}
				ULS.SendTraceTag(25031330u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "return-client-request-id header specified: {0}", text4);
			}
			catch (FormatException)
			{
			}
		}
		if (httpRequest != null)
		{
			try
			{
				string[] array = httpRequest.Headers.Get("SPIisTimeStamp").Split(':');
				if (array.Length == 2)
				{
					string text5 = array[1];
					long num = ((text5 != null) ? long.Parse(text5, CultureInfo.InvariantCulture) : 0);
					if (text5 != null)
					{
						m_IisLatency = (timerValue - num) * 1000 / (long)HighResolutionTimer.Frequency;
					}
				}
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
		}
		if (base.Parent == null)
		{
			ULS.CorrelationStart(base.Id);
			ULS.CorrelationAdd("Name", base.Name);
			AddMonitor(new SPCorrelationIdMonitor(base.Id));
		}
		base.IsDeveloperDashboardEnabled = DeveloperDashboard.IsEnabled;
		if (base.IsDeveloperDashboardEnabled)
		{
			SPDiagnosticsEventProvider.Local.LogMonitoredScopeStart(this);
		}
		if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PerfNetworkTelemetry, null, null) && current != null && current.Items["PerfNetInfo"] != null)
		{
			HttpOutputInspectionStream httpOutputInspectionStream = (HttpOutputInspectionStream)current.Response.Filter;
			ULS.SendTraceTag(25031331u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "Output: FirstBytesMilliseconds[{0}ms] LastBytesMilliseconds[{1}ms] Request.ContentLength[{2}]", httpOutputInspectionStream.FirstBytesMilliseconds, httpOutputInspectionStream.LastBytesMilliseconds, current.Request.ContentLength);
		}
		m_IsFirstBrowse = !s_FirstBrowseHasOccured;
	}
}
