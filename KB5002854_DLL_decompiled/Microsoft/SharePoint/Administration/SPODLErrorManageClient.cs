using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Threading;
using Microsoft.SharePoint.Administration.SPUploadManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Administration;

internal class SPODLErrorManageClient
{
	private const string SERVICENAME_SPINSIGHTS = "SPInsights";

	private const string EVENT_APPLICATIONNAME_OFFICEDATALOADER = "OfficeDataLoader";

	private const string USERENGAGEMENT_NAME_SPINSIGHTS_CRITICALERROR = "SPInsights Critical Error";

	private const string USERENGAGEMENT_SOURCE_SPINSIGHTS_CRITICALERROR = "SharePointInsightsUserEngagement";

	private const string USERENGAGEMENT_USERAGENT_SPINSIGHTS_CLIENTLOGGGING = "SharePointInsightsClientLogging";

	private const int SPInsightsDumpperErrorEventID = 8616;

	private const int SPInsightsUnExpectedEventID = 0;

	private static SPODLErrorManageClient instance;

	private DateTime lastCapturedLogEntryCreationTime;

	private SPODLErrorHandler spODLErrorHandler;

	private SPTransform spODLErrorTransform;

	private SPUpload spODLErrorUpload;

	public static SPODLErrorManageClient Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new SPODLErrorManageClient();
			}
			return instance;
		}
	}

	internal DateTime LastCapturedLogEntryCreationTime
	{
		get
		{
			return lastCapturedLogEntryCreationTime;
		}
		set
		{
			lastCapturedLogEntryCreationTime = value;
		}
	}

	internal Uri EndPointUri
	{
		get
		{
			return spODLErrorUpload.EndPointUri;
		}
		set
		{
			spODLErrorUpload.EndPointUri = value;
		}
	}

	private SPODLErrorManageClient()
	{
		lastCapturedLogEntryCreationTime = DateTime.UtcNow;
		spODLErrorHandler = new SPODLErrorHandler("OfficeDataLoader");
		spODLErrorTransform = new SPTransform();
		spODLErrorUpload = new SPUpload();
	}

	internal bool RunToUpLoadLogs()
	{
		long ticks = Ticks.GetTicks64();
		if (!IsServiceRunning("SPInsights"))
		{
			ULS.SendTraceTag(20800472u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "SP Insights service isn't running now.");
			return false;
		}
		if (!spODLErrorHandler.ReadAndHandleErrorLogs(LastCapturedLogEntryCreationTime))
		{
			ULS.SendTraceTag(20800473u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Failed to read the Error Logs from Event Viewer.");
			return false;
		}
		List<Dictionary<string, object>> oDLUploaderErrors = spODLErrorHandler.GetODLUploaderErrors();
		if (!oDLUploaderErrors.Any())
		{
			ULS.SendTraceTag(20800474u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Medium, "Error Logs don't exist.");
			return false;
		}
		spODLErrorTransform.StartHandleTime = ticks;
		spODLErrorTransform.EngagementName = "SPInsights Critical Error";
		spODLErrorTransform.SourceOfUploadEngagement = "SharePointInsightsUserEngagement";
		if (!spODLErrorTransform.TransformUploadDictionariesToUserEngagements(oDLUploaderErrors))
		{
			ULS.SendTraceTag(20800475u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Error logs transforming failed.");
			return false;
		}
		List<string> uploadStrings = spODLErrorTransform.UploadStrings;
		spODLErrorUpload.UserAgent = "SharePointInsightsClientLogging";
		bool flag = false;
		for (int i = 0; i < 5; i++)
		{
			if (flag)
			{
				break;
			}
			flag = spODLErrorUpload.SendUploadEngagementsToEndPoint(uploadStrings);
			if (!flag)
			{
				int num = (int)Math.Pow(2.0, i);
				ULS.SendTraceTag(20800476u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Retry sending ODL error log after {0} seconds...", num);
				Thread.Sleep(num * 1000);
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(20800477u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Error logs send successfully.");
			LastCapturedLogEntryCreationTime = spODLErrorHandler.GetLastLogCreatedTime();
		}
		else
		{
			ULS.SendTraceTag(20800478u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Failed to send Error logs.");
		}
		return flag;
	}

	private bool IsServiceRunning(string serviceName)
	{
		ServiceController serviceController = ServiceController.GetServices().FirstOrDefault((ServiceController s) => s.ServiceName.Equals(serviceName, StringComparison.InvariantCultureIgnoreCase));
		if (serviceController == null)
		{
			return false;
		}
		switch (serviceController.Status)
		{
		case ServiceControllerStatus.Running:
			return true;
		case ServiceControllerStatus.Stopped:
		case ServiceControllerStatus.StartPending:
		case ServiceControllerStatus.StopPending:
		case ServiceControllerStatus.Paused:
			return false;
		default:
			return false;
		}
	}

	internal bool DoesSPInsightsCriticalErrorExist(DateTime lastCheckTime)
	{
		spODLErrorHandler.SetLogStartCaptureTime(lastCheckTime);
		spODLErrorHandler.ClearAllErrorLogsCache();
		if (spODLErrorHandler.ReadLogsFromEventViewer(new List<EventLevel>
		{
			EventLevel.Critical,
			EventLevel.Error
		}, new List<int> { 0, 8616 }, lastCheckTime))
		{
			return spODLErrorHandler.GetODLUploaderErrors().Count > 0;
		}
		return false;
	}

	internal bool IsHealthAnalyzerRuleFeatureEnabled()
	{
		return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TASharePointHybridInsightsMonitoring);
	}
}
