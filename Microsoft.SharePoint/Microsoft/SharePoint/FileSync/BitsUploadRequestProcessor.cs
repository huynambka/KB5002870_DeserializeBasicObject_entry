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

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033FE RID: 13310
	internal class BitsUploadRequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x1700A053 RID: 41043
		// (get) Token: 0x0601F165 RID: 127333 RVA: 0x00AB2FBA File Offset: 0x00AB11BA
		public override RequestType RequestType
		{
			get
			{
				return RequestType.BitsUpload;
			}
		}

		// Token: 0x1700A054 RID: 41044
		// (get) Token: 0x0601F166 RID: 127334 RVA: 0x00AB2FBE File Offset: 0x00AB11BE
		// (set) Token: 0x0601F167 RID: 127335 RVA: 0x00AB2FC6 File Offset: 0x00AB11C6
		private bool IsNewFile { get; set; }

		// Token: 0x0601F168 RID: 127336 RVA: 0x00AB2FCF File Offset: 0x00AB11CF
		internal BitsUploadRequestProcessor(bool isNewFile = false)
		{
			this.IsNewFile = isNewFile;
		}

		// Token: 0x0601F169 RID: 127337 RVA: 0x00AB2FE0 File Offset: 0x00AB11E0
		protected override SyncResponseContext ProcessSyncRequest()
		{
			Killswitch.WriteAccess.Test();
			SyncApiTelemetry apiTelemetry = base.RequestContext.ApiTelemetry;
			ISyncResponseBuilder<BitsUploadResult> syncResponseBuilder = new BitsUploadResponseBuilder();
			apiTelemetry.AddBitsUploadInfo(base.RequestValidator.UploadInfo);
			base.RequestValidator.UploadInfo.SyncRequestContext = base.RequestContext;
			BitsUploadResult bitsUploadResult = BitsUpload.ProcessUploadRequest(base.RequestValidator.UploadInfo, new Func<string, bool>(this.ShouldThrottleFileRequest));
			apiTelemetry.AddBitsUploadResult(bitsUploadResult);
			this.m_isThrottledRequest = bitsUploadResult.WriteStatus == WriteStatus.RequestThrottled;
			if (this.m_isThrottledRequest)
			{
				return this.BuildThrottledResponse();
			}
			if (base.RequestContext.PerformanceTracer != null)
			{
				bitsUploadResult.PerformanceTrace = base.RequestContext.PerformanceTracer.GetCurrentTrace();
			}
			this.syncResponse = syncResponseBuilder.BuildResponse(bitsUploadResult);
			if (!SPKillSwitch.IsActivated(SyncConstants.SyncFileThrottling, "03/25/2018", "SyncApi_FileThrottling") && bitsUploadResult.BitsOperation == BitsOperation.CreateSession && !this.m_isThrottledRequest)
			{
				ThrottlingState xthrottlingState = SkySyncThrottlingHelper.GetXThrottlingState(base.RequestContext, HeaderType.XItemThrottlingState);
				if (xthrottlingState.RetriedTimes != 0)
				{
					SkySyncThrottlingHelper.AddHeaderInfo(this.syncResponse, "X-ItemThrottlingState", string.Empty);
					ULS.SendTraceTag(36726146U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUploadRequestProcessor, RetryCount={0}", new object[] { xthrottlingState.RetriedTimes });
				}
			}
			return this.syncResponse;
		}

		// Token: 0x0601F16A RID: 127338 RVA: 0x00AB312A File Offset: 0x00AB132A
		protected override ISyncRequestValidator GetRequestValidator()
		{
			return new BitsUploadRequestValidator(this.IsNewFile);
		}

		// Token: 0x1700A055 RID: 41045
		// (get) Token: 0x0601F16B RID: 127339 RVA: 0x00AB3137 File Offset: 0x00AB1337
		public override bool IsRequestThrottled
		{
			get
			{
				return this.m_isThrottledRequest;
			}
		}

		// Token: 0x0601F16C RID: 127340 RVA: 0x00AB3140 File Offset: 0x00AB1340
		private bool IsFileExtensionInThrottlingList(string fileName, SPFileExtensionsCollection fileExtensionsCollection)
		{
			if (!string.IsNullOrWhiteSpace(fileName) && fileExtensionsCollection != null && fileExtensionsCollection.Count > 0)
			{
				string extension = Path.GetExtension(fileName);
				return !string.IsNullOrWhiteSpace(extension) && fileExtensionsCollection.ContainExtension(extension);
			}
			return false;
		}

		// Token: 0x0601F16D RID: 127341 RVA: 0x00AB317C File Offset: 0x00AB137C
		private bool ShouldThrottleFileRequest(string fileName)
		{
			bool flag = false;
			SPHealthScoreThrottlingThresholds healthScoreThrottlingThresholds = base.DataRetriever.SyncClientThrottlingSettings.HealthScoreThrottlingThresholds;
			if (this.IsFileExtensionInThrottlingList(fileName, healthScoreThrottlingThresholds.FileThrottlingExtensions))
			{
				ThrottlingState xthrottlingState = SkySyncThrottlingHelper.GetXThrottlingState(base.RequestContext, HeaderType.XItemThrottlingState);
				ThrottlingOverrideState throttleOverrideState = SkySyncThrottlingHelper.GetThrottleOverrideState(base.RequestContext, HeaderType.XItemThrottlingOverride);
				int healthScore = SPPerformanceInspector.GetInspector(SPContext.Current.Site.WebApplication).HealthScore;
				double utilization = SPContext.Current.Site.ContentDatabase.Utilization;
				ULS.SendTraceTag(36726147U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CurrentFarmHealthScore={0}, SqlCPUUtilization={1}, RetryCount={2}", new object[] { healthScore, utilization, xthrottlingState.RetriedTimes });
				flag = healthScore >= healthScoreThrottlingThresholds.FileThrottlingFarmScoreThreshold || utilization >= (double)healthScoreThrottlingThresholds.FileThrottlingSqlCPUThreshold || throttleOverrideState == ThrottlingOverrideState.Succeed;
				flag &= xthrottlingState.RetriedTimes <= healthScoreThrottlingThresholds.FileThrottlingRetryTimesThreshold;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SyncApi_FileThrottle", TaggingUtilities.ReserveTag(36726148U), TaggingUtilities.ReserveTag(36726149U), TaggingUtilities.ReserveTag(36726150U), SPComponentId.SkySync, SPFeatureId.SkySync_SyncApi, SPOperationId.SkySync_SyncApi_SyncFileThrottle, SPLogType.Engagement, null))
				{
					spreliabilityMonitor.Success(new Dictionary<string, object>
					{
						{
							"ResourceId",
							base.RequestValidator.ResourceID
						},
						{ "CurrentFarmHealthScore", healthScore },
						{ "SqlCPUUtilization", utilization },
						{ "RetryCount", xthrottlingState.RetriedTimes },
						{ "ThrottleRequest", flag }
					});
				}
			}
			return flag;
		}

		// Token: 0x0601F16E RID: 127342 RVA: 0x00AB334C File Offset: 0x00AB154C
		private SyncResponseContext BuildThrottledResponse()
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			ThrottlingState xthrottlingState = SkySyncThrottlingHelper.GetXThrottlingState(base.RequestContext, HeaderType.XItemThrottlingState);
			SPHealthScoreThrottlingThresholds healthScoreThrottlingThresholds = base.DataRetriever.SyncClientThrottlingSettings.HealthScoreThrottlingThresholds;
			string text = SkySyncThrottlingHelper.BuildRetryIntervalHeaderValue(TimeSpan.FromSeconds((double)healthScoreThrottlingThresholds.FileThrottlingBackoffSeconds), base.RequestValidator.ResourceID);
			nameValueCollection.Add("X-ItemThrottlingState", xthrottlingState.NextThrottlingState().Serialize());
			nameValueCollection.Add("X-Retry-After", text);
			SyncResponseBuilder syncResponseBuilder = new SyncResponseBuilder(HttpStatusCode.ServiceUnavailable, nameValueCollection);
			return syncResponseBuilder.BuildResponse(null);
		}

		// Token: 0x040199EF RID: 104943
		private bool m_isThrottledRequest;

		// Token: 0x040199F0 RID: 104944
		private SyncResponseContext syncResponse;
	}
}
