using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class SyncEnumerationRequestProcessor : SyncRequestProcessorBase
{
	private bool m_foldersOnly;

	private bool m_isThrottledRequest;

	private bool m_isSyncVerificationStartRequest;

	public override RequestType RequestType => RequestType.UnknownSync;

	public override bool IsRequestThrottled => m_isThrottledRequest;

	public SyncEnumerationRequestProcessor(bool isFoldersOnly)
	{
		m_foldersOnly = isFoldersOnly;
	}

	protected override SyncResponseContext ProcessSyncRequest()
	{
		SyncToken syncToken = null;
		SyncResponseContext syncResponseContext = null;
		ThrottlingState throttlingState = null;
		syncToken = SyncToken.Parse(base.RequestValidator.SyncToken, base.RequestValidator.MaxItemCount);
		RequestType requestType = GetRequestType(syncToken);
		if (!SPKillSwitch.IsActivated(SyncConstants.SkySyncVerificationThrottling, "02/01/2018", "SkySyncVerificationThrottling"))
		{
			throttlingState = SkySyncThrottlingHelper.GetXThrottlingState(base.RequestContext, HeaderType.XSyncVerificationThrottlingState);
			m_isSyncVerificationStartRequest = IsSyncVerificationFirstRequest();
			m_isThrottledRequest = m_isSyncVerificationStartRequest && ShouldThrottleOnSyncVerification(throttlingState);
			if (m_isThrottledRequest)
			{
				return BuildSyncVerificationThrottledResponse(throttlingState);
			}
		}
		base.RequestContext.ApiTelemetry.AddRequestType(requestType);
		ISyncResponseBuilder<SyncQueryResults> syncResponseBuilder = new SyncEnumerationResponseBuilder();
		ISyncView syncView = SyncViews.GetSyncView(base.RequestValidator.SyncViewType);
		ISyncQuery query = new EnumerationQuery(syncToken, syncView, m_foldersOnly);
		SyncQueryResults syncQueryResults = base.DataRetriever.ExecuteQuery(query);
		if (syncQueryResults == null)
		{
			throw new ClientSyncInternalServerErrorException("Full sync response data is null");
		}
		SyncApiTelemetry apiTelemetry = base.RequestContext.ApiTelemetry;
		apiTelemetry.AddSyncResponse(syncQueryResults);
		syncResponseContext = syncResponseBuilder.BuildResponse(syncQueryResults);
		if (!SPKillSwitch.IsActivated(SyncConstants.SkySyncVerificationThrottling, "02/01/2018", "SkySyncVerificationThrottling") && m_isSyncVerificationStartRequest && throttlingState != null && throttlingState.RetriedTimes != 0)
		{
			SkySyncThrottlingHelper.AddHeaderInfo(syncResponseContext, "X-SyncVerificationThrottlingState", string.Empty);
			ULS.SendTraceTag(36476643u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncEnumerationRequestProcessor, RetryCount={0}", throttlingState.RetriedTimes);
		}
		return syncResponseContext;
	}

	private RequestType GetRequestType(SyncToken syncToken)
	{
		switch (syncToken.TokenType)
		{
		case SyncTokenFormat.SPChangeQuery:
			return RequestType.IncSync;
		case SyncTokenFormat.NoToken:
		case SyncTokenFormat.SPQuery:
			return RequestType.FullSync;
		default:
			return RequestType.UnknownSync;
		}
	}

	protected override ISyncRequestValidator GetRequestValidator()
	{
		return new SyncEnumerationRequestValidator();
	}

	private bool IsSyncVerificationFirstRequest()
	{
		string value = "";
		string value2 = "";
		if (base.RequestValidator.SyncToken == null && base.RequestContext.QueryStrings.TryGetValue(QueryStringType.Filter, out value2) && base.RequestContext.Headers.TryGetValue(HeaderType.RequestApplication, out value))
		{
			if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(value2) && "OneDriveSyncVerification".Equals(value.Trim(), StringComparison.CurrentCultureIgnoreCase))
			{
				return "Changes".Equals(value2.Trim(), StringComparison.CurrentCultureIgnoreCase);
			}
			return false;
		}
		return false;
	}

	private bool ShouldThrottleOnSyncVerification(ThrottlingState throttleState)
	{
		bool flag = false;
		ThrottlingOverrideState throttleOverrideState = SkySyncThrottlingHelper.GetThrottleOverrideState(base.RequestContext, HeaderType.XSyncVerificationThrottlingOverride);
		SPHealthScoreThrottlingThresholds healthScoreThrottlingThresholds = base.DataRetriever.SyncClientThrottlingSettings.HealthScoreThrottlingThresholds;
		int healthScore = SPPerformanceInspector.GetInspector(SPContext.Current.Site.WebApplication).HealthScore;
		double utilization = SPContext.Current.Site.ContentDatabase.Utilization;
		ULS.SendTraceTag(36476672u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CurrentFarmHealthScore={0}, SqlCPUUtilization={1}, RetryCount={2}", healthScore, utilization, throttleState.RetriedTimes);
		flag = healthScore >= healthScoreThrottlingThresholds.SyncVerificationFarmScoreThreshold || utilization >= (double)healthScoreThrottlingThresholds.SyncVerificationSqlCPUThreshold || throttleOverrideState == ThrottlingOverrideState.Succeed;
		flag &= throttleState.RetriedTimes <= healthScoreThrottlingThresholds.SyncVerificationRetryTimesThreshold;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SyncVerificationThrottle", TaggingUtilities.ReserveTag(36476673u), TaggingUtilities.ReserveTag(36476674u), TaggingUtilities.ReserveTag(36476675u), SPComponentId.SkySync, SPFeatureId.SkySync_SyncApi, SPOperationId.SkySync_SyncApi_SyncVerificationThrottle);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("CurrentFarmHealthScore", healthScore);
		dictionary.Add("SqlCPUUtilization", utilization);
		dictionary.Add("RetryCount", throttleState.RetriedTimes);
		dictionary.Add("ThrottleRequest", flag);
		sPReliabilityMonitor.Success(dictionary);
		return flag;
	}

	private SyncResponseContext BuildSyncVerificationThrottledResponse(ThrottlingState throttleState)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		SPHealthScoreThrottlingThresholds healthScoreThrottlingThresholds = base.DataRetriever.SyncClientThrottlingSettings.HealthScoreThrottlingThresholds;
		string value = SkySyncThrottlingHelper.BuildRetryIntervalHeaderValue(TimeSpan.FromSeconds(healthScoreThrottlingThresholds.SyncVerificationBackoffSeconds), ThrottlingType.SyncVerification);
		nameValueCollection.Add("X-SyncVerificationThrottlingState", throttleState.NextThrottlingState().Serialize());
		nameValueCollection.Add("X-Retry-After", value);
		SyncResponseBuilder syncResponseBuilder = new SyncResponseBuilder(HttpStatusCode.ServiceUnavailable, nameValueCollection);
		return syncResponseBuilder.BuildResponse(null);
	}
}
