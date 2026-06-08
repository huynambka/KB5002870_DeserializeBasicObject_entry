using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033F9 RID: 13305
	internal class SyncEnumerationRequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x0601F14C RID: 127308 RVA: 0x00AB29B1 File Offset: 0x00AB0BB1
		public SyncEnumerationRequestProcessor(bool isFoldersOnly)
		{
			this.m_foldersOnly = isFoldersOnly;
		}

		// Token: 0x1700A04D RID: 41037
		// (get) Token: 0x0601F14D RID: 127309 RVA: 0x00AB29C0 File Offset: 0x00AB0BC0
		public override RequestType RequestType
		{
			get
			{
				return RequestType.UnknownSync;
			}
		}

		// Token: 0x0601F14E RID: 127310 RVA: 0x00AB29C4 File Offset: 0x00AB0BC4
		protected override SyncResponseContext ProcessSyncRequest()
		{
			ThrottlingState throttlingState = null;
			SyncToken syncToken = SyncToken.Parse(base.RequestValidator.SyncToken, base.RequestValidator.MaxItemCount);
			RequestType requestType = this.GetRequestType(syncToken);
			if (!SPKillSwitch.IsActivated(SyncConstants.SkySyncVerificationThrottling, "02/01/2018", "SkySyncVerificationThrottling"))
			{
				throttlingState = SkySyncThrottlingHelper.GetXThrottlingState(base.RequestContext, HeaderType.XSyncVerificationThrottlingState);
				this.m_isSyncVerificationStartRequest = this.IsSyncVerificationFirstRequest();
				this.m_isThrottledRequest = this.m_isSyncVerificationStartRequest && this.ShouldThrottleOnSyncVerification(throttlingState);
				if (this.m_isThrottledRequest)
				{
					return this.BuildSyncVerificationThrottledResponse(throttlingState);
				}
			}
			base.RequestContext.ApiTelemetry.AddRequestType(requestType);
			ISyncResponseBuilder<SyncQueryResults> syncResponseBuilder = new SyncEnumerationResponseBuilder();
			ISyncView syncView = SyncViews.GetSyncView(base.RequestValidator.SyncViewType);
			ISyncQuery syncQuery = new EnumerationQuery(syncToken, syncView, this.m_foldersOnly);
			SyncQueryResults syncQueryResults = base.DataRetriever.ExecuteQuery(syncQuery);
			if (syncQueryResults == null)
			{
				throw new ClientSyncInternalServerErrorException("Full sync response data is null");
			}
			SyncApiTelemetry apiTelemetry = base.RequestContext.ApiTelemetry;
			apiTelemetry.AddSyncResponse(syncQueryResults);
			SyncResponseContext syncResponseContext = syncResponseBuilder.BuildResponse(syncQueryResults);
			if (!SPKillSwitch.IsActivated(SyncConstants.SkySyncVerificationThrottling, "02/01/2018", "SkySyncVerificationThrottling") && this.m_isSyncVerificationStartRequest && throttlingState != null && throttlingState.RetriedTimes != 0)
			{
				SkySyncThrottlingHelper.AddHeaderInfo(syncResponseContext, "X-SyncVerificationThrottlingState", string.Empty);
				ULS.SendTraceTag(36476643U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncEnumerationRequestProcessor, RetryCount={0}", new object[] { throttlingState.RetriedTimes });
			}
			return syncResponseContext;
		}

		// Token: 0x0601F14F RID: 127311 RVA: 0x00AB2B34 File Offset: 0x00AB0D34
		private RequestType GetRequestType(SyncToken syncToken)
		{
			switch (syncToken.TokenType)
			{
			case SyncTokenFormat.NoToken:
			case SyncTokenFormat.SPQuery:
				return RequestType.FullSync;
			case SyncTokenFormat.SPChangeQuery:
				return RequestType.IncSync;
			}
			return RequestType.UnknownSync;
		}

		// Token: 0x0601F150 RID: 127312 RVA: 0x00AB2B6A File Offset: 0x00AB0D6A
		protected override ISyncRequestValidator GetRequestValidator()
		{
			return new SyncEnumerationRequestValidator();
		}

		// Token: 0x1700A04E RID: 41038
		// (get) Token: 0x0601F151 RID: 127313 RVA: 0x00AB2B71 File Offset: 0x00AB0D71
		public override bool IsRequestThrottled
		{
			get
			{
				return this.m_isThrottledRequest;
			}
		}

		// Token: 0x0601F152 RID: 127314 RVA: 0x00AB2B7C File Offset: 0x00AB0D7C
		private bool IsSyncVerificationFirstRequest()
		{
			string text = "";
			string text2 = "";
			return base.RequestValidator.SyncToken == null && base.RequestContext.QueryStrings.TryGetValue(QueryStringType.Filter, out text2) && base.RequestContext.Headers.TryGetValue(HeaderType.RequestApplication, out text) && (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2) && "OneDriveSyncVerification".Equals(text.Trim(), StringComparison.CurrentCultureIgnoreCase)) && "Changes".Equals(text2.Trim(), StringComparison.CurrentCultureIgnoreCase);
		}

		// Token: 0x0601F153 RID: 127315 RVA: 0x00AB2C08 File Offset: 0x00AB0E08
		private bool ShouldThrottleOnSyncVerification(ThrottlingState throttleState)
		{
			bool flag = false;
			ThrottlingOverrideState throttleOverrideState = SkySyncThrottlingHelper.GetThrottleOverrideState(base.RequestContext, HeaderType.XSyncVerificationThrottlingOverride);
			SPHealthScoreThrottlingThresholds healthScoreThrottlingThresholds = base.DataRetriever.SyncClientThrottlingSettings.HealthScoreThrottlingThresholds;
			int healthScore = SPPerformanceInspector.GetInspector(SPContext.Current.Site.WebApplication).HealthScore;
			double utilization = SPContext.Current.Site.ContentDatabase.Utilization;
			ULS.SendTraceTag(36476672U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CurrentFarmHealthScore={0}, SqlCPUUtilization={1}, RetryCount={2}", new object[] { healthScore, utilization, throttleState.RetriedTimes });
			flag = healthScore >= healthScoreThrottlingThresholds.SyncVerificationFarmScoreThreshold || utilization >= (double)healthScoreThrottlingThresholds.SyncVerificationSqlCPUThreshold || throttleOverrideState == ThrottlingOverrideState.Succeed;
			flag &= throttleState.RetriedTimes <= healthScoreThrottlingThresholds.SyncVerificationRetryTimesThreshold;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SyncVerificationThrottle", TaggingUtilities.ReserveTag(36476673U), TaggingUtilities.ReserveTag(36476674U), TaggingUtilities.ReserveTag(36476675U), SPComponentId.SkySync, SPFeatureId.SkySync_SyncApi, SPOperationId.SkySync_SyncApi_SyncVerificationThrottle, SPLogType.Engagement, null))
			{
				spreliabilityMonitor.Success(new Dictionary<string, object>
				{
					{ "CurrentFarmHealthScore", healthScore },
					{ "SqlCPUUtilization", utilization },
					{ "RetryCount", throttleState.RetriedTimes },
					{ "ThrottleRequest", flag }
				});
			}
			return flag;
		}

		// Token: 0x0601F154 RID: 127316 RVA: 0x00AB2D9C File Offset: 0x00AB0F9C
		private SyncResponseContext BuildSyncVerificationThrottledResponse(ThrottlingState throttleState)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			SPHealthScoreThrottlingThresholds healthScoreThrottlingThresholds = base.DataRetriever.SyncClientThrottlingSettings.HealthScoreThrottlingThresholds;
			string text = SkySyncThrottlingHelper.BuildRetryIntervalHeaderValue(TimeSpan.FromSeconds((double)healthScoreThrottlingThresholds.SyncVerificationBackoffSeconds), ThrottlingType.SyncVerification);
			nameValueCollection.Add("X-SyncVerificationThrottlingState", throttleState.NextThrottlingState().Serialize());
			nameValueCollection.Add("X-Retry-After", text);
			SyncResponseBuilder syncResponseBuilder = new SyncResponseBuilder(HttpStatusCode.ServiceUnavailable, nameValueCollection);
			return syncResponseBuilder.BuildResponse(null);
		}

		// Token: 0x040199EC RID: 104940
		private bool m_foldersOnly;

		// Token: 0x040199ED RID: 104941
		private bool m_isThrottledRequest;

		// Token: 0x040199EE RID: 104942
		private bool m_isSyncVerificationStartRequest;
	}
}
