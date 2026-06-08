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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BD7 RID: 3031
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRequestUsageMonitoredScope : SPResourceBudget
	{
		// Token: 0x17002698 RID: 9880
		// (get) Token: 0x06008255 RID: 33365 RVA: 0x003A6E58 File Offset: 0x003A5058
		internal static SPRequestUsageMonitoredScope Local
		{
			get
			{
				SPRequestUsageMonitoredScope sprequestUsageMonitoredScope = null;
				SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
				if (spmonitoredScope == null)
				{
					sprequestUsageMonitoredScope = null;
				}
				else
				{
					while (spmonitoredScope != null)
					{
						if (spmonitoredScope is SPRequestUsageMonitoredScope)
						{
							sprequestUsageMonitoredScope = spmonitoredScope as SPRequestUsageMonitoredScope;
							break;
						}
						spmonitoredScope = spmonitoredScope.Parent;
					}
				}
				return sprequestUsageMonitoredScope;
			}
		}

		// Token: 0x17002699 RID: 9881
		// (get) Token: 0x06008256 RID: 33366 RVA: 0x003A6E90 File Offset: 0x003A5090
		internal bool FirstBrowseHasOccured
		{
			get
			{
				return SPRequestUsageMonitoredScope.s_FirstBrowseHasOccured && !this.m_IsFirstBrowse;
			}
		}

		// Token: 0x1700269A RID: 9882
		// (get) Token: 0x06008257 RID: 33367 RVA: 0x003A6EA4 File Offset: 0x003A50A4
		internal SPRequestUsageEntry UsageEntry
		{
			get
			{
				return this.m_UsageEntry;
			}
		}

		// Token: 0x1700269B RID: 9883
		// (get) Token: 0x06008258 RID: 33368 RVA: 0x003A6EAC File Offset: 0x003A50AC
		internal bool HasPageViewedAuditSuppressed
		{
			get
			{
				return this.m_HasPageViewedAuditSuppressed;
			}
		}

		// Token: 0x1700269C RID: 9884
		// (get) Token: 0x06008259 RID: 33369 RVA: 0x003A6EB4 File Offset: 0x003A50B4
		internal bool HasRecordableActivity
		{
			get
			{
				return this.m_activityInfo != null && this.m_activityInfo.HaveRecordableActivity;
			}
		}

		// Token: 0x1700269D RID: 9885
		// (get) Token: 0x0600825A RID: 33370 RVA: 0x003A6ECB File Offset: 0x003A50CB
		internal ISPActivity ActivityInfo
		{
			get
			{
				return this.m_activityInfo;
			}
		}

		// Token: 0x1700269E RID: 9886
		// (get) Token: 0x0600825B RID: 33371 RVA: 0x003A6ED3 File Offset: 0x003A50D3
		internal ActivityResource ActivityResourceInfo
		{
			get
			{
				return this.m_activityResourceInfo;
			}
		}

		// Token: 0x1700269F RID: 9887
		// (get) Token: 0x0600825C RID: 33372 RVA: 0x003A6EDB File Offset: 0x003A50DB
		internal bool HasStoredActivityBeenMergedToAudit
		{
			get
			{
				return this.m_hasStoredActivityBeenMergedToAudit;
			}
		}

		// Token: 0x0600825D RID: 33373 RVA: 0x003A6EE4 File Offset: 0x003A50E4
		internal static ISPScopedPerformanceMonitor[] CreatePerformanceMonitors()
		{
			return new ISPScopedPerformanceMonitor[]
			{
				new SPRequestUsageCounter(100),
				new SPSqlQueryCounter(1000),
				new SPExecutionTimeCounter(2147483647U),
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

		// Token: 0x0600825E RID: 33374 RVA: 0x003A6FB2 File Offset: 0x003A51B2
		internal SPRequestUsageMonitoredScope(string name)
			: this(true, name)
		{
		}

		// Token: 0x0600825F RID: 33375 RVA: 0x003A6FBC File Offset: 0x003A51BC
		public SPRequestUsageMonitoredScope(ServiceCallHeaderInfo serviceContext, string name)
		{
			this.m_SessionGuid = Guid.Empty;
			this.m_IisLatency = -1L;
			this.m_RequestFilterUrlTypes = new string[] { "js", "css", "jpg", "gif", "png", "axd" };
			this.m_requestedGuidHeaders = new string[] { "SPResponseGuid", "client-request-id", "client-request-id", "X-WOPI-CorrelationID" };
			base..ctor(false, name, TraceSeverity.Medium, SPRequestUsageMonitoredScope.CreatePerformanceMonitors());
			if (serviceContext != null)
			{
				if (serviceContext.CorrelationId != Guid.Empty && serviceContext.CorrelationId != ULS.CorrelationGetVisibleID())
				{
					this.m_SavedCorrelationIds = SPMonitoredScope.SaveAndClearCorrelationIdOnThread();
					ULS.CorrelationStart(serviceContext.CorrelationId);
					base.Id = serviceContext.CorrelationId;
				}
				this.SetCorrelationVector(serviceContext.CorrelationVector);
				if (serviceContext.ScopeId != -1L)
				{
					base.ParentScopeId = serviceContext.ScopeId;
				}
				if (serviceContext.DeveloperDashboardIsEnabled)
				{
					base.IsDeveloperDashboardEnabled = true;
					DeveloperDashboard.IsEnabled = true;
					ULS.TraceLevelOverrideStart(ULSTraceLevel.VerboseEx);
					SPDiagnosticsEventProvider.Local.LogMonitoredScopeStart(this);
					return;
				}
				if (serviceContext.ULSTraceOverrideLevel != 10)
				{
					ULS.TraceLevelOverrideStart((ULSTraceLevel)serviceContext.ULSTraceOverrideLevel);
				}
			}
		}

		// Token: 0x06008260 RID: 33376 RVA: 0x003A7108 File Offset: 0x003A5308
		internal SPRequestUsageMonitoredScope(bool clearCorrelationId, string name)
		{
			this.m_SessionGuid = Guid.Empty;
			this.m_IisLatency = -1L;
			this.m_RequestFilterUrlTypes = new string[] { "js", "css", "jpg", "gif", "png", "axd" };
			this.m_requestedGuidHeaders = new string[] { "SPResponseGuid", "client-request-id", "client-request-id", "X-WOPI-CorrelationID" };
			base..ctor(clearCorrelationId, name, TraceSeverity.Medium, SPRequestUsageMonitoredScope.CreatePerformanceMonitors());
			if (!SPKillSwitch.IsActivated(SPRequestUsageMonitoredScope.UseInitializeMethodKillSwitch, "10/06/2017", "Use new version of IsOn with default value input."))
			{
				this.Initialize();
				return;
			}
			long currentValue = (long)HighResolutionTimer.CurrentValue;
			DeveloperDashboard.Initialize();
			HttpRequest httpRequest = null;
			HttpResponse httpResponse = null;
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpRequest = httpContext.Request;
				httpResponse = httpContext.Response;
			}
			if (httpRequest != null && httpRequest.Headers["SPDebug"] != null && !CorrelationId.IsDebugCorrelationId(base.Id))
			{
				base.Id = SPMonitoredScope.CreateUlsCorrelationId(true);
				ULS.SendTraceTag(2762754U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "Header {0} found. Created a debugable correlation id {1}", new object[] { "SPDebug", base.Id });
			}
			Guid guid;
			if (httpRequest != null && !string.IsNullOrEmpty(httpRequest.Headers["SPRequestManagementGuid"]) && Guid.TryParse(httpRequest.Headers["SPRequestManagementGuid"], out guid))
			{
				base.Id = guid;
			}
			if (httpRequest != null && !string.IsNullOrEmpty(httpRequest.Headers["X-MS-WF-RequestorId"]) && Guid.TryParse(httpRequest.Headers["X-MS-WF-RequestorId"], out guid))
			{
				SPAppRequestMonitor monitor = base.GetMonitor<SPAppRequestMonitor>();
				if (monitor != null)
				{
					monitor["X-MS-WF-RequestorId"] = guid;
				}
			}
			if (httpRequest != null && httpResponse != null)
			{
				HttpCookie httpCookie = httpRequest.Cookies.Get("SPSessionGuid");
				if (httpCookie != null)
				{
					try
					{
						this.m_SessionGuid = new Guid(httpCookie.Value);
						if (this.m_SessionGuid != Guid.Empty)
						{
							base.Id = this.m_SessionGuid;
						}
						goto IL_025C;
					}
					catch (FormatException)
					{
						goto IL_025C;
					}
					catch (OverflowException)
					{
						goto IL_025C;
					}
				}
				Guid? guid2 = SPRequestParameterUtility.TryGetValue<Guid?>(httpRequest, "CorrelationId");
				if (guid2 != null)
				{
					this.m_SessionGuid = guid2.Value;
					base.Id = this.m_SessionGuid;
				}
			}
			IL_025C:
			if (base.ParentScopeId == -1L && httpRequest != null)
			{
				long parentScopeId = base.ParentScopeId;
				string text = httpRequest.Headers["SPParentScopeId"];
				if (text != null && long.TryParse(text, out parentScopeId))
				{
					base.ParentScopeId = parentScopeId;
				}
			}
			if (httpRequest != null)
			{
				string text2 = null;
				string text3 = null;
				for (int i = 0; i < this.m_requestedGuidHeaders.Length; i++)
				{
					text2 = httpRequest.Headers.Get(this.m_requestedGuidHeaders[i]);
					if (!string.IsNullOrEmpty(text2))
					{
						text3 = this.m_requestedGuidHeaders[i];
						break;
					}
				}
				if (!string.IsNullOrEmpty(text2))
				{
					try
					{
						base.Id = new Guid(text2);
						ULS.SendTraceTag(2446609U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "{0} forced correlation switch: {1}", new object[] { text3, base.Id });
						base.Vector = SPMonitoredScope.GenerateCorrelationVector(base.Id);
					}
					catch (Exception ex)
					{
						if (!(ex is FormatException) && !(ex is OverflowException))
						{
							ULS.SendTraceTag(2446611U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Unexpected, "{0} asks correlation switch to {1} but unexpected exception happened. [Exception: {2}]", new object[]
							{
								text3,
								base.Id,
								ex.ToString()
							});
							throw;
						}
						ULS.SendTraceTag(2446610U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.High, "{0} asks correlation switch to {1} but failed. [Exception: {2}]", new object[]
						{
							text3,
							base.Id,
							ex.ToString()
						});
					}
				}
				this.SetCorrelationVector(httpRequest.Headers["MS-CV"]);
			}
			string text4 = ((httpRequest != null) ? httpRequest.Headers.Get("client-request-id") : null);
			string text5;
			if (!string.IsNullOrEmpty(text4) && (text5 = httpRequest.Headers.Get("return-client-request-id")) != null)
			{
				try
				{
					bool flag = Convert.ToBoolean(text5, CultureInfo.InvariantCulture);
					if (flag)
					{
						httpContext.Items["client-request-id"] = text4;
					}
					ULS.SendTraceTag(2185302U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "return-client-request-id header specified: {0}", new object[] { text5 });
				}
				catch (FormatException)
				{
				}
			}
			if (httpRequest != null)
			{
				try
				{
					string[] array = httpRequest.Headers.Get("SPIisTimeStamp").Split(new char[] { ':' });
					if (array.Length == 2)
					{
						string text6 = array[1];
						long num = ((text6 != null) ? long.Parse(text6, CultureInfo.InvariantCulture) : 0L);
						if (text6 != null)
						{
							this.m_IisLatency = (currentValue - num) * 1000L / (long)HighResolutionTimer.Frequency;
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
				base.AddMonitor<SPCorrelationIdMonitor>(new SPCorrelationIdMonitor(base.Id));
			}
			base.IsDeveloperDashboardEnabled = DeveloperDashboard.IsEnabled;
			if (base.IsDeveloperDashboardEnabled)
			{
				SPDiagnosticsEventProvider.Local.LogMonitoredScopeStart(this);
			}
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PerfNetworkTelemetry, null, null) && httpContext != null && httpContext.Items["PerfNetInfo"] != null)
			{
				HttpOutputInspectionStream httpOutputInspectionStream = (HttpOutputInspectionStream)httpContext.Response.Filter;
				ULS.SendTraceTag(8406222U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "Output: FirstBytesMilliseconds[{0}ms] LastBytesMilliseconds[{1}ms] Request.ContentLength[{2}]", new object[]
				{
					httpOutputInspectionStream.FirstBytesMilliseconds,
					httpOutputInspectionStream.LastBytesMilliseconds,
					httpContext.Request.ContentLength
				});
			}
			this.m_IsFirstBrowse = !SPRequestUsageMonitoredScope.s_FirstBrowseHasOccured;
		}

		// Token: 0x06008261 RID: 33377 RVA: 0x003A774C File Offset: 0x003A594C
		internal SPRequestUsageMonitoredScope(bool clearCorrelationId, string name, bool defaultDeveloperDashboardState)
		{
			this.m_SessionGuid = Guid.Empty;
			this.m_IisLatency = -1L;
			this.m_RequestFilterUrlTypes = new string[] { "js", "css", "jpg", "gif", "png", "axd" };
			this.m_requestedGuidHeaders = new string[] { "SPResponseGuid", "client-request-id", "client-request-id", "X-WOPI-CorrelationID" };
			base..ctor(clearCorrelationId, name, TraceSeverity.Medium, SPRequestUsageMonitoredScope.CreatePerformanceMonitors());
			this.Initialize(defaultDeveloperDashboardState);
		}

		// Token: 0x170026A0 RID: 9888
		// (get) Token: 0x06008262 RID: 33378 RVA: 0x003A77EE File Offset: 0x003A59EE
		internal long IisLatency
		{
			get
			{
				return this.m_IisLatency;
			}
		}

		// Token: 0x170026A1 RID: 9889
		// (get) Token: 0x06008263 RID: 33379 RVA: 0x003A77F6 File Offset: 0x003A59F6
		// (set) Token: 0x06008264 RID: 33380 RVA: 0x003A77FE File Offset: 0x003A59FE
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

		// Token: 0x170026A2 RID: 9890
		// (get) Token: 0x06008265 RID: 33381 RVA: 0x003A7808 File Offset: 0x003A5A08
		internal string UserAddress
		{
			get
			{
				ISPPerformanceMonitor monitor = base.GetMonitor<SPUserAddressMonitor>();
				if (monitor.Value == null)
				{
					return string.Empty;
				}
				return monitor.Value.ToString();
			}
		}

		// Token: 0x06008266 RID: 33382 RVA: 0x003A7835 File Offset: 0x003A5A35
		protected override bool PreviouslyEnteredScope(string scopeName)
		{
			return !this.m_IsFirstBrowse;
		}

		// Token: 0x06008267 RID: 33383 RVA: 0x003A7840 File Offset: 0x003A5A40
		protected override void OnDisposing()
		{
			try
			{
				base.OnDisposing();
				SPDiagnosticsEventProvider.Local.LogMonitoredScopeEnd(this);
				this.ReportTalliedValues();
				if (this.m_UsageEntry != null)
				{
					if (string.IsNullOrEmpty(this.m_UsageEntry.User))
					{
						this.m_UsageEntry.User = SPUtility.GetCurrentThreadUserLogin();
						if (string.IsNullOrEmpty(this.m_UsageEntry.User))
						{
							SPRequestUsageEntry usageEntry = this.m_UsageEntry;
							if (usageEntry != null && !this.FilterRequestUrl(usageEntry.DocNameAndPath))
							{
								this.m_UsageEntry.User = Environment.UserDomainName.ToLowerInvariant() + "\\" + Environment.UserName.ToLowerInvariant();
							}
						}
					}
					else
					{
						this.m_UsageEntry.User = this.m_UsageEntry.User.ToLowerInvariant();
					}
					this.CollectMonitorInfo();
					this.m_UsageEntry.IisLatency = new long?(this.m_IisLatency);
					this.m_UsageEntry.UsageLimitData = this.m_UsageLimitData;
					HttpContext httpContext = HttpContext.Current;
					if (httpContext != null)
					{
						this.m_UsageEntry.HeadersForwarded = httpContext.Request.Headers["X-FD-ClientIP"];
						if (string.IsNullOrEmpty(this.m_UsageEntry.HeadersForwarded))
						{
							this.m_UsageEntry.HeadersForwarded = httpContext.Request.Headers["x-forwarded-for"];
						}
					}
					else
					{
						this.m_UsageEntry.HeadersForwarded = "";
					}
					SPRequestsProfiler.Local.RequestUsageLogged();
					SPUsageManager local = SPUsageManager.Local;
					if (local != null)
					{
						this.m_UsageEntry.CorrelationId = base.Id;
						bool flag = local.LogUsage(this.m_UsageEntry);
						if (local.LoggingEnabled && !flag)
						{
							ULS.SendTraceTag(5017608U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Log RequestUsage Failed");
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1735668086U, ULSCat.msoulscat_WSS_Usage, ex, "Usage entry dropped due to exception.", new object[0]);
			}
			finally
			{
				if (this.m_CPUCycleCounter != null)
				{
					this.m_CPUCycleCounter.Dispose();
					this.m_CPUCycleCounter.OwnerScope = null;
				}
				if (this.m_MemoryCounter != null)
				{
					this.m_MemoryCounter.Dispose();
					this.m_MemoryCounter.OwnerScope = null;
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

		// Token: 0x06008268 RID: 33384 RVA: 0x003A7AB8 File Offset: 0x003A5CB8
		private void ReportTalliedValues()
		{
			try
			{
				SPCPUCycleCounter monitor = base.GetMonitor<SPCPUCycleCounter>();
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
				if (this.m_UsageEntry != null && this.m_UsageEntry.ReqContentLength != null)
				{
					SPAggregateResourceTally.ChargeCurrentWithTruncation(SPResourceKind.NetworkIngressKB, (long)Math.Floor((double)this.m_UsageEntry.ReqContentLength.Value / 1024.0));
				}
				if (this.m_UsageEntry != null && this.m_UsageEntry.ResponseLengthBytes != null)
				{
					if (SPKillSwitch.IsActivated(SPRequestModule.AnonymousEgressSigninPageIgnoreThrottlingKillSwitchId, "2/20/2018", "AnonymousEgressSigninPageIgnoreThrottling"))
					{
						SPAggregateResourceTally.ChargeCurrentWithTruncation(SPResourceKind.NetworkEgressKB, (long)Math.Floor((double)this.m_UsageEntry.ResponseLengthBytes.Value / 1024.0));
					}
					else if (!SPAnonymousResourceTallyCache.IsSigninPage(HttpContext.Current))
					{
						SPAggregateResourceTally.ChargeCurrentWithTruncation(SPResourceKind.NetworkEgressKB, (long)Math.Floor((double)this.m_UsageEntry.ResponseLengthBytes.Value / 1024.0));
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8197026U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure encountered in ReportTalliedValues(), Exception: {0}", new object[] { ex });
			}
		}

		// Token: 0x06008269 RID: 33385 RVA: 0x003A7C48 File Offset: 0x003A5E48
		private void SetCorrelationVector(string correlationVector)
		{
			if (string.IsNullOrEmpty(correlationVector))
			{
				ULS.SendTraceTag(24928600U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Verbose, "Ignoring null or empty correlation vector");
				return;
			}
			try
			{
				CorrelationVector correlationVector2;
				if (CorrelationVector.TryParse(correlationVector, out correlationVector2))
				{
					base.Vector = correlationVector2;
					ULS.SendTraceTag(24928601U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Verbose, "Set correlation vector to: {0}", new object[] { correlationVector });
				}
				else
				{
					ULS.SendTraceTag(24928602U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Unexpected, "Received invalid correlation vector: {0}", new object[] { correlationVector });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24928603U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Unexpected, "Exception thrown while parsing correlation vector \"{0}\": {1}", new object[] { correlationVector, ex });
			}
		}

		// Token: 0x0600826A RID: 33386 RVA: 0x003A7D0C File Offset: 0x003A5F0C
		private void CollectMonitorInfo()
		{
			ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = base.GetMonitor<SPExecutionTimeCounter>();
			this.m_UsageEntry.Duration = Convert.ToInt64(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
			if (SPGlobal.IsSPO && (int)this.m_UsageEntry.HttpStatus < SPEdgeHeaderManagerSettings.HttpStatusLogLevel && this.m_UsageEntry.Duration < SPEdgeHeaderManagerSettings.DurationMSLogLevel)
			{
				this.m_UsageEntry.EdgeRefString = string.Empty;
			}
			ispscopedPerformanceMonitor = base.GetMonitor<SPRequestUsageCounter>();
			this.m_UsageEntry.RequestCount = SPRequestUsageMonitoredScope.ConvertUsageEntryFieldToInt16(ispscopedPerformanceMonitor.Value, "RequestCount");
			SPSqlQueryCounter monitor = base.GetMonitor<SPSqlQueryCounter>();
			this.m_UsageEntry.QueryCount = SPRequestUsageMonitoredScope.ConvertUsageEntryFieldToInt16(monitor.Value, "QueryCount");
			this.m_UsageEntry.QueryDurationSum = Convert.ToInt64(monitor.TotalDuration);
			this.m_UsageEntry.SqlConnectionDurationSum = Convert.ToInt64(monitor.TotalConnectionDuration);
			this.m_UsageEntry.SqlConnectionExceptionSum = Convert.ToInt64(monitor.TotalConnectionExceptions);
			this.m_UsageEntry.SqlQueryExceptionSum = Convert.ToInt64(monitor.TotalQueryExceptions);
			this.m_UsageEntry.SqlExceptionNumber = Convert.ToInt64(monitor.LastExceptionNumber);
			this.m_UsageEntry.SqlRetries = Convert.ToInt64(monitor.TotalRetries);
			this.m_UsageEntry.SqlLogicalReads = 0L;
			this.m_UsageEntry.SlowestQueryDatabase = monitor.SlowestQueryDatabase;
			this.m_UsageEntry.SlowestQueryServer = monitor.SlowestQueryServer;
			this.m_UsageEntry.SlowestQueryDuration = monitor.SlowestQueryDuration;
			foreach (SqlQueryData sqlQueryData in monitor.SqlQueries)
			{
				this.m_UsageEntry.SqlLogicalReads += (long)sqlQueryData.NumLogicalReads;
			}
			ispscopedPerformanceMonitor = base.GetMonitor<SPCurrentOperationCounter>();
			this.m_UsageEntry.OperationCount = Convert.ToInt64(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
			ispscopedPerformanceMonitor = base.GetMonitor<SPServiceCallCounter>();
			this.m_UsageEntry.ServiceCallCount = SPRequestUsageMonitoredScope.ConvertUsageEntryFieldToInt16(ispscopedPerformanceMonitor.Value, "ServiceCallCount");
			this.m_UsageEntry.ServiceCallDurationSum = Convert.ToInt64((ispscopedPerformanceMonitor as SPServiceCallCounter).TotalDuration);
			ispscopedPerformanceMonitor = base.GetMonitor<SPLockWaitCounter>();
			this.m_UsageEntry.LockWaitDuration = Convert.ToInt64((ispscopedPerformanceMonitor as SPLockWaitCounter).TotalDuration);
			SPCPUCycleCounter monitor2 = base.GetMonitor<SPCPUCycleCounter>();
			this.m_UsageEntry.CPUMCycles = Convert.ToInt64(monitor2.Value, CultureInfo.InvariantCulture) >> 20;
			this.m_UsageEntry.CPUDuration = Convert.ToInt64(monitor2.ValueInMS, CultureInfo.InvariantCulture);
			ispscopedPerformanceMonitor = base.GetMonitor<SPDistributedCacheCounter>();
			if (ispscopedPerformanceMonitor != null)
			{
				SPDistributedCacheCounter spdistributedCacheCounter = ispscopedPerformanceMonitor as SPDistributedCacheCounter;
				this.m_UsageEntry.DistributedCacheReads = Convert.ToInt64(spdistributedCacheCounter.TotalReads, CultureInfo.InvariantCulture);
				this.m_UsageEntry.DistributedCacheReadsDuration = Convert.ToInt64(spdistributedCacheCounter.TotalReadDuration, CultureInfo.InvariantCulture);
				this.m_UsageEntry.DistributedCacheWrites = Convert.ToInt64(spdistributedCacheCounter.TotalWrites, CultureInfo.InvariantCulture);
				this.m_UsageEntry.DistributedCacheWritesDuration = Convert.ToInt64(spdistributedCacheCounter.TotalWriteDuration, CultureInfo.InvariantCulture);
				this.m_UsageEntry.DistributedCacheReadsSize = Convert.ToInt64(spdistributedCacheCounter.TotalReadSize, CultureInfo.InvariantCulture);
				this.m_UsageEntry.DistributedCacheWritesSize = Convert.ToInt64(spdistributedCacheCounter.TotalWriteSize, CultureInfo.InvariantCulture);
				this.m_UsageEntry.DistributedCacheMisses = Convert.ToInt64(spdistributedCacheCounter.TotalMisses, CultureInfo.InvariantCulture);
				this.m_UsageEntry.DistributedCacheHits = Convert.ToInt64(spdistributedCacheCounter.TotalHits, CultureInfo.InvariantCulture);
				this.m_UsageEntry.DistributedCacheFailures = Convert.ToInt64(spdistributedCacheCounter.TotalFailures, CultureInfo.InvariantCulture);
				this.m_UsageEntry.DistributedCachedObjectsRequested = Convert.ToInt64(spdistributedCacheCounter.TotalObjectsRequested, CultureInfo.InvariantCulture);
			}
			ispscopedPerformanceMonitor = base.GetMonitor<SPRequestManagementCounter>();
			if (ispscopedPerformanceMonitor != null)
			{
				SPRequestManagementCounter sprequestManagementCounter = ispscopedPerformanceMonitor as SPRequestManagementCounter;
				this.m_UsageEntry.RequestManagementRoutedServerUrl = sprequestManagementCounter.RequestManagementRoutedServerUrl;
				this.m_UsageEntry.RequestManagementThrottled = sprequestManagementCounter.RequestManagementThrottled;
				this.m_UsageEntry.RequestManagementUploadDuration = sprequestManagementCounter.RequestManagementUploadDuration;
				this.m_UsageEntry.RequestManagementResponseDuration = sprequestManagementCounter.RequestManagementResponseDuration;
				this.m_UsageEntry.RequestManagementDownloadDuration = sprequestManagementCounter.RequestManagementDownloadDuration;
			}
			ispscopedPerformanceMonitor = base.GetMonitor<SPULSLargeGapCounter>();
			if (ispscopedPerformanceMonitor != null)
			{
				SPULSLargeGapCounter spulslargeGapCounter = ispscopedPerformanceMonitor as SPULSLargeGapCounter;
				spulslargeGapCounter.UpdateFromContext();
				this.m_UsageEntry.LargeGapStartTag = spulslargeGapCounter.LargestGapStartTag;
				this.m_UsageEntry.LargeGapEndTag = spulslargeGapCounter.LargestGapEndTag;
				this.m_UsageEntry.LargeGapTime = spulslargeGapCounter.LargestGapTime;
			}
			SPMemoryCounter monitor3 = base.GetMonitor<SPMemoryCounter>();
			if (monitor3 != null)
			{
				this.m_UsageEntry.ManagedMemoryBytes = new long?(Convert.ToInt64(monitor3.ManagedBytes, CultureInfo.InvariantCulture));
				this.m_UsageEntry.ManagedMemoryBytesLOH = new long?(Convert.ToInt64(monitor3.ManagedBytesLOH, CultureInfo.InvariantCulture));
			}
			SPClaimsCounter monitor4 = base.GetMonitor<SPClaimsCounter>();
			if (monitor4 == null)
			{
				ULS.SendTraceTag(2160788U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Missing SPClaimsCounter counter.");
			}
			else
			{
				this.m_UsageEntry.ClaimsAuthenticationTime = (long)Convert.ToInt32(monitor4.ClaimsAuthenticationTime, CultureInfo.InvariantCulture);
				this.m_UsageEntry.ClaimsAuthenticationTimeType = monitor4.ClaimsAuthenticationTimeTypeString;
			}
			SPQosFailureTagMonitor monitor5 = base.GetMonitor<SPQosFailureTagMonitor>();
			if (monitor5 != null && monitor5.QosFailureTags != null)
			{
				this.m_UsageEntry.QosFailureTags = monitor5.QosFailureTags.ToString();
			}
			SPOutboundCallCounter monitor6 = base.GetMonitor<SPOutboundCallCounter>();
			if (monitor6 != null && monitor6.Enabled)
			{
				this.m_UsageEntry.OutboundCallTotalCount = SPRequestUsageMonitoredScope.ConvertUsageEntryFieldToInt16(monitor6.Value, "OutboundCallTotalCount");
				this.m_UsageEntry.OutboundCallTotalDuration = Convert.ToInt64(monitor6.TotalDuration);
				this.m_UsageEntry.OutboundCallSlowestName = monitor6.SlowestCallName;
				this.m_UsageEntry.OutboundCallSlowestDuration = Convert.ToInt64(monitor6.SlowestCallDuration);
			}
			SPUserAddressMonitor monitor7 = base.GetMonitor<SPUserAddressMonitor>();
			if (monitor7 != null)
			{
				this.m_UsageEntry.UserAddress = monitor7.Value.ToString();
				this.m_UsageEntry.UserPort = (int)monitor7.Port;
			}
		}

		// Token: 0x0600826B RID: 33387 RVA: 0x003A8334 File Offset: 0x003A6534
		private static short ConvertUsageEntryFieldToInt16(object value, string name)
		{
			long num = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			if (num <= 32767L)
			{
				return (short)num;
			}
			ULS.SendTraceTag(1735668087U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Overflow in conversion to Int16, SPRequestUsageEntry.{0}. Real Value is {1}", new object[] { name, num });
			return short.MaxValue;
		}

		// Token: 0x0600826C RID: 33388 RVA: 0x003A8389 File Offset: 0x003A6589
		internal void CollectUsageData(SPRequestUsageEntry requestEntry)
		{
			this.m_UsageEntry = requestEntry;
		}

		// Token: 0x0600826D RID: 33389 RVA: 0x003A8394 File Offset: 0x003A6594
		internal static void CheckDevDashboardForUser(HttpContext context)
		{
			if (context.Request != null && context.Request.Path != null && context.Request.Path.StartsWith("/_vti_bin/diagnosticsdata.svc", StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			string currentUserName = SPCurrentUsernameMonitor.GetCurrentUserName();
			SPRequestUsageMonitoredScope.DevDashboardUserSettings devDashboardUserSettings;
			if (!string.IsNullOrEmpty(currentUserName) && SPRequestUsageMonitoredScope.ShouldUseUserSpecificSettings(currentUserName, out devDashboardUserSettings))
			{
				bool flag = devDashboardUserSettings.AlwaysEnabledDevDashboard && !DeveloperDashboard.IsEnabled;
				SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
				bool flag2 = devDashboardUserSettings.CorrelationId != Guid.Empty && spmonitoredScope.Id != devDashboardUserSettings.CorrelationId;
				ULS.SendTraceTag(532578U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "We have a user specific setting. Enable DevDashboar = {0} ;Reset Correlation id = {1}", new object[] { flag, flag2 });
				if (flag)
				{
					DeveloperDashboard.IsEnabled = true;
					ULS.TraceLevelOverrideStart(ULSTraceLevel.VerboseEx);
				}
				if (flag || flag2)
				{
					Stack<SPMonitoredScope> stack = new Stack<SPMonitoredScope>();
					while (spmonitoredScope != null)
					{
						if (devDashboardUserSettings.CorrelationId != Guid.Empty && spmonitoredScope.Id != devDashboardUserSettings.CorrelationId)
						{
							if (!flag)
							{
								SPDiagnosticsEventProvider.Local.LogMonitoredScopeEnd(spmonitoredScope);
							}
							spmonitoredScope.Id = devDashboardUserSettings.CorrelationId;
						}
						if (flag)
						{
							spmonitoredScope.IsDeveloperDashboardEnabled = true;
						}
						stack.Push(spmonitoredScope);
						spmonitoredScope = spmonitoredScope.Parent;
					}
					if (flag2)
					{
						int i = 100;
						Stack<Guid> stack2 = new Stack<Guid>();
						while (i > 0)
						{
							Guid guid = ULS.CorrelationGet();
							if (guid == Guid.Empty)
							{
								break;
							}
							stack2.Push(guid);
							ULS.CorrelationEnd();
							i--;
						}
						ULS.CorrelationStart(devDashboardUserSettings.CorrelationId);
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
			}
		}

		// Token: 0x0600826E RID: 33390 RVA: 0x003A856C File Offset: 0x003A676C
		internal static bool ShouldUseUserSpecificSettings(string user, out SPRequestUsageMonitoredScope.DevDashboardUserSettings userSettings)
		{
			userSettings = null;
			if (SPRequestUsageMonitoredScope.s_DevDashboardUsers.Count == 0)
			{
				return false;
			}
			ULS.SendTraceTag(1445956U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Check user {0} for devdashboard settings", new object[] { user });
			bool flag = false;
			if (SPRequestUsageMonitoredScope.s_DevDashboardUsers.TryGetValue(user, out userSettings))
			{
				if (userSettings.CorrelationId == Guid.Empty && userSettings.TimeStamp.AddMinutes(3.0) < DateTime.UtcNow)
				{
					SPRequestUsageMonitoredScope.s_DevDashboardUsers.TryRemove(user, out userSettings);
				}
				else if (userSettings.CorrelationId != Guid.Empty && userSettings.TimeStamp.AddMinutes(60.0) < DateTime.UtcNow)
				{
					SPRequestUsageMonitoredScope.s_DevDashboardUsers.TryRemove(user, out userSettings);
				}
				else
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600826F RID: 33391 RVA: 0x003A864C File Offset: 0x003A684C
		internal static void LogDevDashboardUser(string user)
		{
			DateTime utcNow = DateTime.UtcNow;
			SPRequestUsageMonitoredScope.DevDashboardUserSettings devDashboardUserSettings;
			if (!SPRequestUsageMonitoredScope.s_DevDashboardUsers.TryGetValue(user, out devDashboardUserSettings))
			{
				List<string> list = new List<string>();
				foreach (KeyValuePair<string, SPRequestUsageMonitoredScope.DevDashboardUserSettings> keyValuePair in SPRequestUsageMonitoredScope.s_DevDashboardUsers)
				{
					if (keyValuePair.Value.TimeStamp.AddMinutes(3.0) < utcNow)
					{
						list.Add(keyValuePair.Key);
					}
				}
				foreach (string text in list)
				{
					SPRequestUsageMonitoredScope.DevDashboardUserSettings devDashboardUserSettings2;
					SPRequestUsageMonitoredScope.s_DevDashboardUsers.TryRemove(text, out devDashboardUserSettings2);
				}
				devDashboardUserSettings = new SPRequestUsageMonitoredScope.DevDashboardUserSettings(utcNow, true);
				SPRequestUsageMonitoredScope.s_DevDashboardUsers[user] = devDashboardUserSettings;
				return;
			}
			devDashboardUserSettings.AlwaysEnabledDevDashboard = true;
		}

		// Token: 0x06008270 RID: 33392 RVA: 0x003A874C File Offset: 0x003A694C
		internal static void SetUserSpecificCorrelationid(string user, Guid correlationId, bool enableDevDashboard)
		{
			DateTime utcNow = DateTime.UtcNow;
			ULS.SendTraceTag(1445957U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Add a user specific setting. User = {0} Correlation id = {1} Enable devdashboard ={2}", new object[] { user, correlationId, enableDevDashboard });
			SPRequestUsageMonitoredScope.DevDashboardUserSettings devDashboardUserSettings;
			if (correlationId == Guid.Empty)
			{
				SPRequestUsageMonitoredScope.s_DevDashboardUsers.TryRemove(user, out devDashboardUserSettings);
				return;
			}
			if (!SPRequestUsageMonitoredScope.s_DevDashboardUsers.TryGetValue(user, out devDashboardUserSettings))
			{
				devDashboardUserSettings = new SPRequestUsageMonitoredScope.DevDashboardUserSettings(utcNow, false, correlationId);
				SPRequestUsageMonitoredScope.s_DevDashboardUsers[user] = devDashboardUserSettings;
			}
			else
			{
				devDashboardUserSettings.CorrelationId = correlationId;
			}
			devDashboardUserSettings.AlwaysEnabledDevDashboard = enableDevDashboard;
		}

		// Token: 0x06008271 RID: 33393 RVA: 0x003A87E8 File Offset: 0x003A69E8
		internal static bool TryGetUserSpecificCorrelationId(string user, out Guid correlationId)
		{
			correlationId = Guid.Empty;
			SPRequestUsageMonitoredScope.DevDashboardUserSettings devDashboardUserSettings;
			if (SPRequestUsageMonitoredScope.s_DevDashboardUsers.TryGetValue(user, out devDashboardUserSettings))
			{
				correlationId = devDashboardUserSettings.CorrelationId;
			}
			return correlationId != Guid.Empty;
		}

		// Token: 0x06008272 RID: 33394 RVA: 0x003A882D File Offset: 0x003A6A2D
		internal void SuppressPageViewedAudit()
		{
			this.m_HasPageViewedAuditSuppressed = true;
		}

		// Token: 0x06008273 RID: 33395 RVA: 0x003A8838 File Offset: 0x003A6A38
		internal void SetActivityInfo(SPActivityNative activity, ActivityResource resource)
		{
			if (activity == null || !activity.HaveRecordableActivity)
			{
				ULS.SendTraceTag(25003726U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPRequestUsage.SetActivityInfo was called with a null or non-recordable activity.");
				return;
			}
			if (this.m_activityInfo == null)
			{
				this.m_activityInfo = activity;
				ULS.SendTraceTag(25003722U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPRequestUsage.SetActivityInfo has stored the supplied activity object.");
			}
			else
			{
				ULS.SendTraceTag(25003723U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPRequestUsage.SetActivityInfo was called with an activity object, but one has already been set.");
			}
			if (this.m_activityResourceInfo == null)
			{
				this.m_activityResourceInfo = resource;
				ULS.SendTraceTag(25003724U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPRequestUsage.SetActivityInfo has stored the supplied resource object.");
				return;
			}
			ULS.SendTraceTag(25003725U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPRequestUsage.SetActivityInfo was called with an activity object, but its resource has already been set.");
		}

		// Token: 0x06008274 RID: 33396 RVA: 0x003A88E3 File Offset: 0x003A6AE3
		internal void RecordActivityMergedToAudit()
		{
			this.m_hasStoredActivityBeenMergedToAudit = true;
		}

		// Token: 0x06008275 RID: 33397 RVA: 0x003A88EC File Offset: 0x003A6AEC
		private bool FilterRequestUrl(string uri)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(uri))
			{
				return flag;
			}
			foreach (string text in this.m_RequestFilterUrlTypes)
			{
				if (uri.EndsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x06008276 RID: 33398 RVA: 0x003A8930 File Offset: 0x003A6B30
		private void Initialize(bool defaultDeveloperDashboardState)
		{
			long currentValue = (long)HighResolutionTimer.CurrentValue;
			DeveloperDashboard.Initialize(defaultDeveloperDashboardState);
			this.Initialize(currentValue);
		}

		// Token: 0x06008277 RID: 33399 RVA: 0x003A8954 File Offset: 0x003A6B54
		private void Initialize()
		{
			long currentValue = (long)HighResolutionTimer.CurrentValue;
			DeveloperDashboard.Initialize();
			this.Initialize(currentValue);
		}

		// Token: 0x06008278 RID: 33400 RVA: 0x003A8974 File Offset: 0x003A6B74
		private void Initialize(long timerValue)
		{
			HttpRequest httpRequest = null;
			HttpResponse httpResponse = null;
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpRequest = httpContext.Request;
				httpResponse = httpContext.Response;
			}
			if (httpRequest != null && httpRequest.Headers["SPDebug"] != null && !CorrelationId.IsDebugCorrelationId(base.Id))
			{
				base.Id = SPMonitoredScope.CreateUlsCorrelationId(true);
				ULS.SendTraceTag(25031326U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "Header {0} found. Created a debugable correlation id {1}", new object[] { "SPDebug", base.Id });
			}
			Guid guid;
			if (httpRequest != null && !string.IsNullOrEmpty(httpRequest.Headers["SPRequestManagementGuid"]) && Guid.TryParse(httpRequest.Headers["SPRequestManagementGuid"], out guid))
			{
				base.Id = guid;
			}
			if (httpRequest != null && !string.IsNullOrEmpty(httpRequest.Headers["X-MS-WF-RequestorId"]) && Guid.TryParse(httpRequest.Headers["X-MS-WF-RequestorId"], out guid))
			{
				SPAppRequestMonitor monitor = base.GetMonitor<SPAppRequestMonitor>();
				if (monitor != null)
				{
					monitor["X-MS-WF-RequestorId"] = guid;
				}
			}
			if (httpRequest != null && httpResponse != null)
			{
				HttpCookie httpCookie = httpRequest.Cookies.Get("SPSessionGuid");
				if (httpCookie != null)
				{
					try
					{
						this.m_SessionGuid = new Guid(httpCookie.Value);
						if (this.m_SessionGuid != Guid.Empty)
						{
							base.Id = this.m_SessionGuid;
						}
						goto IL_0195;
					}
					catch (FormatException)
					{
						goto IL_0195;
					}
					catch (OverflowException)
					{
						goto IL_0195;
					}
				}
				Guid? guid2 = SPRequestParameterUtility.TryGetValue<Guid?>(httpRequest, "CorrelationId");
				if (guid2 != null)
				{
					this.m_SessionGuid = guid2.Value;
					base.Id = this.m_SessionGuid;
				}
			}
			IL_0195:
			if (base.ParentScopeId == -1L && httpRequest != null)
			{
				long parentScopeId = base.ParentScopeId;
				string text = httpRequest.Headers["SPParentScopeId"];
				if (text != null && long.TryParse(text, out parentScopeId))
				{
					base.ParentScopeId = parentScopeId;
				}
			}
			if (httpRequest != null)
			{
				string text2 = null;
				string text3 = null;
				for (int i = 0; i < this.m_requestedGuidHeaders.Length; i++)
				{
					text2 = httpRequest.Headers.Get(this.m_requestedGuidHeaders[i]);
					if (!string.IsNullOrEmpty(text2))
					{
						text3 = this.m_requestedGuidHeaders[i];
						break;
					}
				}
				if (!string.IsNullOrEmpty(text2))
				{
					try
					{
						base.Id = new Guid(text2);
						ULS.SendTraceTag(25031327U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "{0} forced correlation switch: {1}", new object[] { text3, base.Id });
						base.Vector = SPMonitoredScope.GenerateCorrelationVector(base.Id);
					}
					catch (Exception ex)
					{
						if (!(ex is FormatException) && !(ex is OverflowException))
						{
							ULS.SendTraceTag(25031329U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Unexpected, "{0} asks correlation switch to {1} but unexpected exception happened. [Exception: {2}]", new object[]
							{
								text3,
								base.Id,
								ex.ToString()
							});
							throw;
						}
						ULS.SendTraceTag(25031328U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.High, "{0} asks correlation switch to {1} but failed. [Exception: {2}]", new object[]
						{
							text3,
							base.Id,
							ex.ToString()
						});
					}
				}
				this.SetCorrelationVector(httpRequest.Headers["MS-CV"]);
			}
			string text4 = ((httpRequest != null) ? httpRequest.Headers.Get("client-request-id") : null);
			string text5;
			if (!string.IsNullOrEmpty(text4) && (text5 = httpRequest.Headers.Get("return-client-request-id")) != null)
			{
				try
				{
					bool flag = Convert.ToBoolean(text5, CultureInfo.InvariantCulture);
					if (flag)
					{
						httpContext.Items["client-request-id"] = text4;
					}
					ULS.SendTraceTag(25031330U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "return-client-request-id header specified: {0}", new object[] { text5 });
				}
				catch (FormatException)
				{
				}
			}
			if (httpRequest != null)
			{
				try
				{
					string[] array = httpRequest.Headers.Get("SPIisTimeStamp").Split(new char[] { ':' });
					if (array.Length == 2)
					{
						string text6 = array[1];
						long num = ((text6 != null) ? long.Parse(text6, CultureInfo.InvariantCulture) : 0L);
						if (text6 != null)
						{
							this.m_IisLatency = (timerValue - num) * 1000L / (long)HighResolutionTimer.Frequency;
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
				base.AddMonitor<SPCorrelationIdMonitor>(new SPCorrelationIdMonitor(base.Id));
			}
			base.IsDeveloperDashboardEnabled = DeveloperDashboard.IsEnabled;
			if (base.IsDeveloperDashboardEnabled)
			{
				SPDiagnosticsEventProvider.Local.LogMonitoredScopeStart(this);
			}
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PerfNetworkTelemetry, null, null) && httpContext != null && httpContext.Items["PerfNetInfo"] != null)
			{
				HttpOutputInspectionStream httpOutputInspectionStream = (HttpOutputInspectionStream)httpContext.Response.Filter;
				ULS.SendTraceTag(25031331U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "Output: FirstBytesMilliseconds[{0}ms] LastBytesMilliseconds[{1}ms] Request.ContentLength[{2}]", new object[]
				{
					httpOutputInspectionStream.FirstBytesMilliseconds,
					httpOutputInspectionStream.LastBytesMilliseconds,
					httpContext.Request.ContentLength
				});
			}
			this.m_IsFirstBrowse = !SPRequestUsageMonitoredScope.s_FirstBrowseHasOccured;
		}

		// Token: 0x04004942 RID: 18754
		internal const string SPResponseGuidHeader = "SPResponseGuid";

		// Token: 0x04004943 RID: 18755
		internal const string SPRequestGuidHeader = "SPRequestGuid";

		// Token: 0x04004944 RID: 18756
		internal const string SPIisTimeStampHeader = "SPIisTimeStamp";

		// Token: 0x04004945 RID: 18757
		internal const string SPRequestDurationHeader = "SPRequestDuration";

		// Token: 0x04004946 RID: 18758
		internal const string SPIisLatencyHeader = "SPIisLatency";

		// Token: 0x04004947 RID: 18759
		internal const string SPParentScopeId = "SPParentScopeId";

		// Token: 0x04004948 RID: 18760
		internal const string SPRequestManagementGuidHeader = "SPRequestManagementGuid";

		// Token: 0x04004949 RID: 18761
		internal const string SPWFRequestorIdHeader = "client-request-id";

		// Token: 0x0400494A RID: 18762
		internal const string SPWFRecursionIdHeader = "X-MS-WF-RequestorId";

		// Token: 0x0400494B RID: 18763
		internal const string SPGatewayHeader = "x-ms-gateway-serviceRoot";

		// Token: 0x0400494C RID: 18764
		internal const string SPWOPIRequestIdHeader = "X-WOPI-CorrelationID";

		// Token: 0x0400494D RID: 18765
		internal const string SPDebugHeader = "SPDebug";

		// Token: 0x0400494E RID: 18766
		internal const string SPCorrelationVectorHeader = "MS-CV";

		// Token: 0x0400494F RID: 18767
		private static readonly Guid UseInitializeMethodKillSwitch = new Guid("97DC7F69-4BFC-4FAD-8B5A-B629FAC23210");

		// Token: 0x04004950 RID: 18768
		internal static bool s_FirstBrowseHasOccured = false;

		// Token: 0x04004951 RID: 18769
		private SPRequestUsageEntry m_UsageEntry;

		// Token: 0x04004952 RID: 18770
		private Guid m_SessionGuid;

		// Token: 0x04004953 RID: 18771
		private bool m_IsFirstBrowse;

		// Token: 0x04004954 RID: 18772
		private long m_IisLatency;

		// Token: 0x04004955 RID: 18773
		private string m_UsageLimitData;

		// Token: 0x04004956 RID: 18774
		private bool m_HasPageViewedAuditSuppressed;

		// Token: 0x04004957 RID: 18775
		internal string m_RequestUserAgent;

		// Token: 0x04004958 RID: 18776
		internal string m_RequestClientIP;

		// Token: 0x04004959 RID: 18777
		private SPActivityNative m_activityInfo;

		// Token: 0x0400495A RID: 18778
		private ActivityResource m_activityResourceInfo;

		// Token: 0x0400495B RID: 18779
		private bool m_hasStoredActivityBeenMergedToAudit;

		// Token: 0x0400495C RID: 18780
		private string[] m_RequestFilterUrlTypes;

		// Token: 0x0400495D RID: 18781
		private string[] m_requestedGuidHeaders;

		// Token: 0x0400495E RID: 18782
		private static ConcurrentDictionary<string, SPRequestUsageMonitoredScope.DevDashboardUserSettings> s_DevDashboardUsers = new ConcurrentDictionary<string, SPRequestUsageMonitoredScope.DevDashboardUserSettings>();

		// Token: 0x0400495F RID: 18783
		private Stack<Guid> m_SavedCorrelationIds;

		// Token: 0x02000BD8 RID: 3032
		internal sealed class DevDashboardUserSettings
		{
			// Token: 0x0600827A RID: 33402 RVA: 0x003A8F11 File Offset: 0x003A7111
			public DevDashboardUserSettings(DateTime timeStamp, bool alwaysEnabledDevDashboard)
				: this(timeStamp, alwaysEnabledDevDashboard, Guid.Empty)
			{
			}

			// Token: 0x0600827B RID: 33403 RVA: 0x003A8F20 File Offset: 0x003A7120
			public DevDashboardUserSettings(DateTime timeStamp, bool alwaysEnabledDevDashboard, Guid correlationId)
			{
				this.TimeStamp = timeStamp;
				this.AlwaysEnabledDevDashboard = alwaysEnabledDevDashboard;
				this.CorrelationId = correlationId;
			}

			// Token: 0x04004960 RID: 18784
			public DateTime TimeStamp;

			// Token: 0x04004961 RID: 18785
			public bool AlwaysEnabledDevDashboard;

			// Token: 0x04004962 RID: 18786
			public Guid CorrelationId;
		}
	}
}
