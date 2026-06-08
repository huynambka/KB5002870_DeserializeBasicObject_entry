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

namespace Microsoft.SharePoint.MicroService.Internal
{
	// Token: 0x02001D09 RID: 7433
	internal sealed class SPItemMediaTAEventReceiver : SPItemEventReceiver
	{
		// Token: 0x06012613 RID: 75283 RVA: 0x0070DA30 File Offset: 0x0070BC30
		public override void ItemUpdated(SPItemEventProperties properties)
		{
		}

		// Token: 0x06012614 RID: 75284 RVA: 0x0070DA32 File Offset: 0x0070BC32
		public override void ItemAdded(SPItemEventProperties properties)
		{
			if (!SPKillSwitch.IsActivated(new Guid("1307929B-AE23-4CD9-AD0C-80210CC347F8"), "11/1/2016", "Enable ItemAdded in SPItemMediaTAEventReceiver"))
			{
				this.AddWorkItem(properties);
			}
		}

		// Token: 0x06012615 RID: 75285 RVA: 0x0070DA58 File Offset: 0x0070BC58
		private void AddWorkItem(SPItemEventProperties properties)
		{
			string empty = string.Empty;
			Guid siteSubscriptionId;
			if (properties == null || (siteSubscriptionId = properties.SiteSubscriptionId) == Guid.Empty)
			{
				ULS.SendTraceTag(20714690U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "SPItemMediaTAEventReceiver:  tenant id is empty, skip media processing");
				return;
			}
			if (!this.IsMediaServiceSupported(siteSubscriptionId, properties.AfterUrl, out empty))
			{
				ULS.SendTraceTag(20714691U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "SPItemMediaTAEventReceiver: The file extension is not supported {0}", new object[] { empty });
				return;
			}
			if (string.IsNullOrEmpty(properties.WebUrl))
			{
				ULS.SendTraceTag(20714692U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "SPItemMediaTAEventReceiver: WebUrl is empty");
				return;
			}
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.MediaTAEnableAnalysisEvent, siteSubscriptionId))
			{
				new JavaScriptSerializer();
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPItemMediaTAEventReceiver_SendMediaTARequest", TaggingUtilities.ReserveTag(20714693U), TaggingUtilities.ReserveTag(20714694U), TaggingUtilities.ReserveTag(20714695U), SPLogType.Diagnostic, null))
				{
					ULS.SendTraceTag(20714696U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "SPItemMediaTAEventReceiver: Sending mediaTA analysis web request for doc [webUrl={0}; itemRelativeUrl={1}]", new object[] { properties.WebUrl, properties.AfterUrl });
					try
					{
						SPMediaAnalysisDataContract spmediaAnalysisDataContract;
						using (new SPMonitoredScope("Creating Media contract data"))
						{
							string text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
							{
								properties.WebUrl.TrimEnd(new char[] { '/' }),
								properties.AfterUrl.TrimStart(new char[] { '/' })
							});
							spmediaAnalysisDataContract = new SPMediaAnalysisDataContract(properties.WebId, properties.SiteId, properties.ListId, properties.ListItemUniqueId, properties.WebUrl, text, SPFilePostProcessorWorkItemSourceAction.Add, SPFileLevel.Published, 1033U);
						}
						Uri uri = new Uri(properties.WebUrl);
						SPWebApplication spwebApplication = SPWebApplication.Lookup(uri);
						ICredentials credentials;
						if (properties.EventUserToken != null && !properties.EventUserToken.IsSystemAccount)
						{
							ULS.SendTraceTag(21599439U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "SPItemMediaTAEventReceiver: getting event user token: IsAppAccount = {0}", new object[] { properties.EventUserToken.IsAppAccount });
							credentials = MicroServiceUtilities.GetSPCredentialForAppAndUser(spwebApplication, properties.SiteSubscriptionId, properties.EventUserToken);
						}
						else
						{
							ULS.SendTraceTag(20714697U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "SPItemMediaTAEventReceiver: Sending mediaTA analysis web request using app only OAuth: ", new object[] { (properties.EventUserToken == null) ? "Empty user token" : "the user is system account" });
							credentials = MicroServiceUtilities.GetSPCredentialForAppOnly(spwebApplication, properties.SiteSubscriptionId);
						}
						MediaTAServiceManager.AddAnalysisRequestToQueue(spmediaAnalysisDataContract, credentials);
						spreliabilityMonitor.Success(null);
					}
					catch (Exception ex)
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "Exception was thrown when sending mediaTA analysis web request: {0}", new object[] { ex });
						ULS.SendTraceTag(20714698U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, text2);
						spreliabilityMonitor.UnexpectedFailure(text2, null);
					}
					return;
				}
			}
			ULS.SendTraceTag(20714699U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "MediaTAEnableAnalysisEvent is not enabled for the tenant {0}", new object[] { siteSubscriptionId });
		}

		// Token: 0x06012616 RID: 75286 RVA: 0x0070DD9C File Offset: 0x0070BF9C
		private bool IsMediaServiceSupported(Guid tenantId, string itemUrl, out string fileExtension)
		{
			fileExtension = string.Empty;
			if (!string.IsNullOrEmpty(itemUrl))
			{
				string extension = Path.GetExtension(itemUrl);
				if (!string.IsNullOrWhiteSpace(extension))
				{
					fileExtension = extension.TrimStart(new char[] { '.' });
					if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.MediaTAEnableUploadAnalysisForAllFiles, tenantId) || MediaTAUrlGenerator.SupportedTypesForAnalysis.Contains(fileExtension))
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
