using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class BitsUploadRequestProcessor : SyncRequestProcessorBase
{
	private bool m_isThrottledRequest;

	private SyncResponseContext syncResponse;

	public override RequestType RequestType => RequestType.BitsUpload;

	private bool IsNewFile { get; set; }

	public override bool IsRequestThrottled => m_isThrottledRequest;

	internal BitsUploadRequestProcessor(bool isNewFile = false)
	{
		IsNewFile = isNewFile;
	}

	protected override SyncResponseContext ProcessSyncRequest()
	{
		Killswitch.WriteAccess.Test();
		SyncApiTelemetry apiTelemetry = base.RequestContext.ApiTelemetry;
		ISyncResponseBuilder<BitsUploadResult> syncResponseBuilder = new BitsUploadResponseBuilder();
		apiTelemetry.AddBitsUploadInfo(base.RequestValidator.UploadInfo);
		base.RequestValidator.UploadInfo.SyncRequestContext = base.RequestContext;
		BitsUploadResult bitsUploadResult = BitsUpload.ProcessUploadRequest(base.RequestValidator.UploadInfo, ShouldThrottleFileRequest);
		apiTelemetry.AddBitsUploadResult(bitsUploadResult);
		m_isThrottledRequest = bitsUploadResult.WriteStatus == WriteStatus.RequestThrottled;
		if (m_isThrottledRequest)
		{
			return BuildThrottledResponse();
		}
		if (base.RequestContext.PerformanceTracer != null)
		{
			bitsUploadResult.PerformanceTrace = base.RequestContext.PerformanceTracer.GetCurrentTrace();
		}
		syncResponse = syncResponseBuilder.BuildResponse(bitsUploadResult);
		if (!SPKillSwitch.IsActivated(SyncConstants.SyncFileThrottling, "03/25/2018", "SyncApi_FileThrottling") && bitsUploadResult.BitsOperation == BitsOperation.CreateSession && !m_isThrottledRequest)
		{
			ThrottlingState xThrottlingState = SkySyncThrottlingHelper.GetXThrottlingState(base.RequestContext, HeaderType.XItemThrottlingState);
			if (xThrottlingState.RetriedTimes != 0)
			{
				SkySyncThrottlingHelper.AddHeaderInfo(syncResponse, "X-ItemThrottlingState", string.Empty);
				ULS.SendTraceTag(36726146u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUploadRequestProcessor, RetryCount={0}", xThrottlingState.RetriedTimes);
			}
		}
		return syncResponse;
	}

	protected override ISyncRequestValidator GetRequestValidator()
	{
		return new BitsUploadRequestValidator(IsNewFile);
	}

	private bool IsFileExtensionInThrottlingList(string fileName, SPFileExtensionsCollection fileExtensionsCollection)
	{
		if (!string.IsNullOrWhiteSpace(fileName) && fileExtensionsCollection != null && fileExtensionsCollection.Count > 0)
		{
			string extension = Path.GetExtension(fileName);
			if (!string.IsNullOrWhiteSpace(extension))
			{
				return fileExtensionsCollection.ContainExtension(extension);
			}
			return false;
		}
		return false;
	}

	private bool ShouldThrottleFileRequest(string fileName)
	{
		bool flag = false;
		SPHealthScoreThrottlingThresholds healthScoreThrottlingThresholds = base.DataRetriever.SyncClientThrottlingSettings.HealthScoreThrottlingThresholds;
		if (IsFileExtensionInThrottlingList(fileName, healthScoreThrottlingThresholds.FileThrottlingExtensions))
		{
			ThrottlingState xThrottlingState = SkySyncThrottlingHelper.GetXThrottlingState(base.RequestContext, HeaderType.XItemThrottlingState);
			ThrottlingOverrideState throttleOverrideState = SkySyncThrottlingHelper.GetThrottleOverrideState(base.RequestContext, HeaderType.XItemThrottlingOverride);
			int healthScore = SPPerformanceInspector.GetInspector(SPContext.Current.Site.WebApplication).HealthScore;
			double utilization = SPContext.Current.Site.ContentDatabase.Utilization;
			ULS.SendTraceTag(36726147u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CurrentFarmHealthScore={0}, SqlCPUUtilization={1}, RetryCount={2}", healthScore, utilization, xThrottlingState.RetriedTimes);
			flag = healthScore >= healthScoreThrottlingThresholds.FileThrottlingFarmScoreThreshold || utilization >= (double)healthScoreThrottlingThresholds.FileThrottlingSqlCPUThreshold || throttleOverrideState == ThrottlingOverrideState.Succeed;
			flag &= xThrottlingState.RetriedTimes <= healthScoreThrottlingThresholds.FileThrottlingRetryTimesThreshold;
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SyncApi_FileThrottle", TaggingUtilities.ReserveTag(36726148u), TaggingUtilities.ReserveTag(36726149u), TaggingUtilities.ReserveTag(36726150u), SPComponentId.SkySync, SPFeatureId.SkySync_SyncApi, SPOperationId.SkySync_SyncApi_SyncFileThrottle);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ResourceId", base.RequestValidator.ResourceID);
			dictionary.Add("CurrentFarmHealthScore", healthScore);
			dictionary.Add("SqlCPUUtilization", utilization);
			dictionary.Add("RetryCount", xThrottlingState.RetriedTimes);
			dictionary.Add("ThrottleRequest", flag);
			sPReliabilityMonitor.Success(dictionary);
		}
		return flag;
	}

	private SyncResponseContext BuildThrottledResponse()
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		ThrottlingState xThrottlingState = SkySyncThrottlingHelper.GetXThrottlingState(base.RequestContext, HeaderType.XItemThrottlingState);
		SPHealthScoreThrottlingThresholds healthScoreThrottlingThresholds = base.DataRetriever.SyncClientThrottlingSettings.HealthScoreThrottlingThresholds;
		string value = SkySyncThrottlingHelper.BuildRetryIntervalHeaderValue(TimeSpan.FromSeconds(healthScoreThrottlingThresholds.FileThrottlingBackoffSeconds), base.RequestValidator.ResourceID);
		nameValueCollection.Add("X-ItemThrottlingState", xThrottlingState.NextThrottlingState().Serialize());
		nameValueCollection.Add("X-Retry-After", value);
		SyncResponseBuilder syncResponseBuilder = new SyncResponseBuilder(HttpStatusCode.ServiceUnavailable, nameValueCollection);
		return syncResponseBuilder.BuildResponse(null);
	}
}
