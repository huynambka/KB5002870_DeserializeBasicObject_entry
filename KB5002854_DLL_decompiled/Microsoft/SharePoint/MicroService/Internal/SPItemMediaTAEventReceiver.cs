using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MicroService.Internal;

internal sealed class SPItemMediaTAEventReceiver : SPItemEventReceiver
{
	public override void ItemUpdated(SPItemEventProperties properties)
	{
	}

	public override void ItemAdded(SPItemEventProperties properties)
	{
		if (!SPKillSwitch.IsActivated(new Guid("1307929B-AE23-4CD9-AD0C-80210CC347F8"), "11/1/2016", "Enable ItemAdded in SPItemMediaTAEventReceiver"))
		{
			AddWorkItem(properties);
		}
	}

	private void AddWorkItem(SPItemEventProperties properties)
	{
		string fileExtension = string.Empty;
		Guid siteSubscriptionId;
		if (properties == null || (siteSubscriptionId = properties.SiteSubscriptionId) == Guid.Empty)
		{
			ULS.SendTraceTag(20714690u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "SPItemMediaTAEventReceiver:  tenant id is empty, skip media processing");
			return;
		}
		if (!IsMediaServiceSupported(siteSubscriptionId, properties.AfterUrl, out fileExtension))
		{
			ULS.SendTraceTag(20714691u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "SPItemMediaTAEventReceiver: The file extension is not supported {0}", fileExtension);
			return;
		}
		if (string.IsNullOrEmpty(properties.WebUrl))
		{
			ULS.SendTraceTag(20714692u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "SPItemMediaTAEventReceiver: WebUrl is empty");
			return;
		}
		if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.MediaTAEnableAnalysisEvent, siteSubscriptionId))
		{
			new JavaScriptSerializer();
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPItemMediaTAEventReceiver_SendMediaTARequest", TaggingUtilities.ReserveTag(20714693u), TaggingUtilities.ReserveTag(20714694u), TaggingUtilities.ReserveTag(20714695u), SPLogType.Diagnostic);
			ULS.SendTraceTag(20714696u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "SPItemMediaTAEventReceiver: Sending mediaTA analysis web request for doc [webUrl={0}; itemRelativeUrl={1}]", properties.WebUrl, properties.AfterUrl);
			try
			{
				SPMediaAnalysisDataContract dataContract;
				using (new SPMonitoredScope("Creating Media contract data"))
				{
					string originalUrl = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
					{
						properties.WebUrl.TrimEnd('/'),
						properties.AfterUrl.TrimStart('/')
					});
					dataContract = new SPMediaAnalysisDataContract(properties.WebId, properties.SiteId, properties.ListId, properties.ListItemUniqueId, properties.WebUrl, originalUrl, SPFilePostProcessorWorkItemSourceAction.Add);
				}
				Uri requestUri = new Uri(properties.WebUrl);
				SPWebApplication webApplication = SPWebApplication.Lookup(requestUri);
				ICredentials credential;
				if (properties.EventUserToken != null && !properties.EventUserToken.IsSystemAccount)
				{
					ULS.SendTraceTag(21599439u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "SPItemMediaTAEventReceiver: getting event user token: IsAppAccount = {0}", properties.EventUserToken.IsAppAccount);
					credential = MicroServiceUtilities.GetSPCredentialForAppAndUser(webApplication, properties.SiteSubscriptionId, properties.EventUserToken);
				}
				else
				{
					ULS.SendTraceTag(20714697u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "SPItemMediaTAEventReceiver: Sending mediaTA analysis web request using app only OAuth: ", (properties.EventUserToken == null) ? "Empty user token" : "the user is system account");
					credential = MicroServiceUtilities.GetSPCredentialForAppOnly(webApplication, properties.SiteSubscriptionId);
				}
				MediaTAServiceManager.AddAnalysisRequestToQueue(dataContract, credential);
				sPReliabilityMonitor.Success();
				return;
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Exception was thrown when sending mediaTA analysis web request: {0}", new object[1] { ex });
				ULS.SendTraceTag(20714698u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, text);
				sPReliabilityMonitor.UnexpectedFailure(text);
				return;
			}
		}
		ULS.SendTraceTag(20714699u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "MediaTAEnableAnalysisEvent is not enabled for the tenant {0}", siteSubscriptionId);
	}

	private bool IsMediaServiceSupported(Guid tenantId, string itemUrl, out string fileExtension)
	{
		fileExtension = string.Empty;
		if (!string.IsNullOrEmpty(itemUrl))
		{
			string extension = Path.GetExtension(itemUrl);
			if (!string.IsNullOrWhiteSpace(extension))
			{
				fileExtension = extension.TrimStart('.');
				if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.MediaTAEnableUploadAnalysisForAllFiles, tenantId) || MediaTAUrlGenerator.SupportedTypesForAnalysis.Contains(fileExtension))
				{
					return true;
				}
			}
		}
		return false;
	}
}
