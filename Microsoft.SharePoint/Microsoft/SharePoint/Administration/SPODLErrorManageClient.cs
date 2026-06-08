using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Threading;
using Microsoft.SharePoint.Administration.SPUploadManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020002BD RID: 701
	internal class SPODLErrorManageClient
	{
		// Token: 0x060022E5 RID: 8933 RVA: 0x001E5411 File Offset: 0x001E3611
		private SPODLErrorManageClient()
		{
			this.lastCapturedLogEntryCreationTime = DateTime.UtcNow;
			this.spODLErrorHandler = new SPODLErrorHandler("OfficeDataLoader");
			this.spODLErrorTransform = new SPTransform();
			this.spODLErrorUpload = new SPUpload();
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x060022E6 RID: 8934 RVA: 0x001E544A File Offset: 0x001E364A
		public static SPODLErrorManageClient Instance
		{
			get
			{
				if (SPODLErrorManageClient.instance == null)
				{
					SPODLErrorManageClient.instance = new SPODLErrorManageClient();
				}
				return SPODLErrorManageClient.instance;
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x060022E7 RID: 8935 RVA: 0x001E5462 File Offset: 0x001E3662
		// (set) Token: 0x060022E8 RID: 8936 RVA: 0x001E546A File Offset: 0x001E366A
		internal DateTime LastCapturedLogEntryCreationTime
		{
			get
			{
				return this.lastCapturedLogEntryCreationTime;
			}
			set
			{
				this.lastCapturedLogEntryCreationTime = value;
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x060022E9 RID: 8937 RVA: 0x001E5473 File Offset: 0x001E3673
		// (set) Token: 0x060022EA RID: 8938 RVA: 0x001E5480 File Offset: 0x001E3680
		internal Uri EndPointUri
		{
			get
			{
				return this.spODLErrorUpload.EndPointUri;
			}
			set
			{
				this.spODLErrorUpload.EndPointUri = value;
			}
		}

		// Token: 0x060022EB RID: 8939 RVA: 0x001E5490 File Offset: 0x001E3690
		internal bool RunToUpLoadLogs()
		{
			long ticks = Ticks.GetTicks64();
			if (!this.IsServiceRunning("SPInsights"))
			{
				ULS.SendTraceTag(20800472U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "SP Insights service isn't running now.");
				return false;
			}
			if (!this.spODLErrorHandler.ReadAndHandleErrorLogs(this.LastCapturedLogEntryCreationTime))
			{
				ULS.SendTraceTag(20800473U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Failed to read the Error Logs from Event Viewer.");
				return false;
			}
			List<Dictionary<string, object>> odluploaderErrors = this.spODLErrorHandler.GetODLUploaderErrors();
			if (!odluploaderErrors.Any<Dictionary<string, object>>())
			{
				ULS.SendTraceTag(20800474U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Medium, "Error Logs don't exist.");
				return false;
			}
			this.spODLErrorTransform.StartHandleTime = ticks;
			this.spODLErrorTransform.EngagementName = "SPInsights Critical Error";
			this.spODLErrorTransform.SourceOfUploadEngagement = "SharePointInsightsUserEngagement";
			if (!this.spODLErrorTransform.TransformUploadDictionariesToUserEngagements(odluploaderErrors))
			{
				ULS.SendTraceTag(20800475U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Error logs transforming failed.");
				return false;
			}
			List<string> uploadStrings = this.spODLErrorTransform.UploadStrings;
			this.spODLErrorUpload.UserAgent = "SharePointInsightsClientLogging";
			bool flag = false;
			int num = 0;
			while (num < 5 && !flag)
			{
				flag = this.spODLErrorUpload.SendUploadEngagementsToEndPoint(uploadStrings);
				if (!flag)
				{
					int num2 = (int)Math.Pow(2.0, (double)num);
					ULS.SendTraceTag(20800476U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Retry sending ODL error log after {0} seconds...", new object[] { num2 });
					Thread.Sleep(num2 * 1000);
				}
				num++;
			}
			if (flag)
			{
				ULS.SendTraceTag(20800477U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Error logs send successfully.");
				this.LastCapturedLogEntryCreationTime = this.spODLErrorHandler.GetLastLogCreatedTime();
			}
			else
			{
				ULS.SendTraceTag(20800478U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Failed to send Error logs.");
			}
			return flag;
		}

		// Token: 0x060022EC RID: 8940 RVA: 0x001E5660 File Offset: 0x001E3860
		private bool IsServiceRunning(string serviceName)
		{
			ServiceController serviceController = ServiceController.GetServices().FirstOrDefault<ServiceController>((ServiceController s) => s.ServiceName.Equals(serviceName, StringComparison.InvariantCultureIgnoreCase));
			if (serviceController == null)
			{
				return false;
			}
			switch (serviceController.Status)
			{
			case ServiceControllerStatus.Stopped:
			case ServiceControllerStatus.StartPending:
			case ServiceControllerStatus.StopPending:
			case ServiceControllerStatus.Paused:
				return false;
			case ServiceControllerStatus.Running:
				return true;
			}
			return false;
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x001E56C8 File Offset: 0x001E38C8
		internal bool DoesSPInsightsCriticalErrorExist(DateTime lastCheckTime)
		{
			this.spODLErrorHandler.SetLogStartCaptureTime(lastCheckTime);
			this.spODLErrorHandler.ClearAllErrorLogsCache();
			return this.spODLErrorHandler.ReadLogsFromEventViewer(new object[]
			{
				new List<EventLevel>
				{
					EventLevel.Critical,
					EventLevel.Error
				},
				new List<int> { 0, 8616 },
				lastCheckTime
			}) && this.spODLErrorHandler.GetODLUploaderErrors().Count > 0;
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x001E5753 File Offset: 0x001E3953
		internal bool IsHealthAnalyzerRuleFeatureEnabled()
		{
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TASharePointHybridInsightsMonitoring);
		}

		// Token: 0x04001760 RID: 5984
		private const string SERVICENAME_SPINSIGHTS = "SPInsights";

		// Token: 0x04001761 RID: 5985
		private const string EVENT_APPLICATIONNAME_OFFICEDATALOADER = "OfficeDataLoader";

		// Token: 0x04001762 RID: 5986
		private const string USERENGAGEMENT_NAME_SPINSIGHTS_CRITICALERROR = "SPInsights Critical Error";

		// Token: 0x04001763 RID: 5987
		private const string USERENGAGEMENT_SOURCE_SPINSIGHTS_CRITICALERROR = "SharePointInsightsUserEngagement";

		// Token: 0x04001764 RID: 5988
		private const string USERENGAGEMENT_USERAGENT_SPINSIGHTS_CLIENTLOGGGING = "SharePointInsightsClientLogging";

		// Token: 0x04001765 RID: 5989
		private const int SPInsightsDumpperErrorEventID = 8616;

		// Token: 0x04001766 RID: 5990
		private const int SPInsightsUnExpectedEventID = 0;

		// Token: 0x04001767 RID: 5991
		private static SPODLErrorManageClient instance;

		// Token: 0x04001768 RID: 5992
		private DateTime lastCapturedLogEntryCreationTime;

		// Token: 0x04001769 RID: 5993
		private SPODLErrorHandler spODLErrorHandler;

		// Token: 0x0400176A RID: 5994
		private SPTransform spODLErrorTransform;

		// Token: 0x0400176B RID: 5995
		private SPUpload spODLErrorUpload;
	}
}
