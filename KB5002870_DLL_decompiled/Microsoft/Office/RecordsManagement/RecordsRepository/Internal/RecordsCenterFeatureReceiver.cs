using System;
using System.Security.Permissions;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.RecordsManagement.RecordsRepository.Internal;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RecordsCenterFeatureReceiver : SPFeatureReceiver
{
	private static SPQuickLaunchHeading[] QuickLaunchLinkIdsToRemove = (SPQuickLaunchHeading[])(object)new SPQuickLaunchHeading[3]
	{
		(SPQuickLaunchHeading)1003,
		(SPQuickLaunchHeading)1026,
		(SPQuickLaunchHeading)1027
	};

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		if (properties != null && properties.Feature != null && properties.Feature.Parent != null)
		{
			ULS.SendTraceTag(880440696u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Hold Feature activation event handled.");
			ProvisionWeb((SPWeb)properties.Feature.Parent);
			return;
		}
		throw new ArgumentException("properties");
	}

	private static void ProvisionWeb(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		ULS.SendTraceTag(1634695785u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.High, "Beginning provision");
		CultureUtility.RunWithWebCulture(web, delegate
		{
			try
			{
				bool flag = SPManager.PeekIsUpgradeRunning();
				if (!flag)
				{
					web.ParserEnabled = false;
					web.Update();
				}
				EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(web);
				if (ecmDocumentRoutingWeb.IsRoutingEnabled)
				{
					ecmDocumentRoutingWeb.EnforceRouting = true;
					ecmDocumentRoutingWeb.AutoFolderSettings.Enabled = true;
					ecmDocumentRoutingWeb.AutoFolderSettings.MaxFolderItems = 2500;
					ecmDocumentRoutingWeb.AutoFolderSettings.AutoFolderFolderNameFormat = Utility.GetResourceString(PolicyResourceManager.Ids.DocumentRouterSettings_AutoFolder_DefaultFolderName);
					ecmDocumentRoutingWeb.SaveAuditLogs = true;
					ecmDocumentRoutingWeb.Versioning = EcmDocumentRoutingWeb.EcmDocumentRouterVersioningOptions.AppendUniqueSuffixes;
					ecmDocumentRoutingWeb.Update();
				}
				else
				{
					ULS.SendTraceTag(880440697u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.Unexpected, "Document Routing feature is not activated on this web.");
					if (!flag)
					{
						throw new InvalidOperationException(Utility.GetResourceString(PolicyResourceManager.Ids.NoPreReqFeatureForRecordsCenterConfigFeature));
					}
				}
				if (web.Features[DlcFeatureIds.Holds] == null)
				{
					ULS.SendTraceTag(880440698u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.Unexpected, "Holds feature is not activated on this web.");
					if (!flag)
					{
						throw new InvalidOperationException(Utility.GetResourceString(PolicyResourceManager.Ids.NoPreReqFeatureForRecordsCenterConfigFeature));
					}
				}
				if (Records.IsInPlaceRecordsEnabled(web.Site))
				{
					if (!flag && !EcmCommonUrls.DoesListExist(web, EcmCommonUrls.Id.RecordsLib))
					{
						using (EventReceiverUtility.GetDisabledEventFiringScope())
						{
							Guid guid = web.Lists.Add("$Resources:dlccore, RecordsListTemplate_DisplayName;", "$Resources:dlccore, RecordsListTemplate_DefaultDescription;", EcmCommonUrls.GetUrl(web, EcmCommonUrls.Id.RecordsLib), DlcFeatureIds.InPlaceRecords.ToString(), 1302, (string)null, (QuickLaunchOptions)1);
							SPList list = web.Lists[guid];
							Records.ConfigureListForAutoDeclaration(list, autoDeclare: true);
						}
					}
				}
				else
				{
					ULS.SendTraceTag(964194425u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.High, "InPlaceRecords feature is not activated on this site; skipping creation of default Records library.");
				}
				Microsoft.Office.DocumentManagement.CommonUtility.RemoveQuickLaunchHeadings(web, QuickLaunchLinkIdsToRemove);
			}
			catch (Exception ex)
			{
				ULSEvent.eventDlcPolRCProvFailed_ss.Send(web.Url, ex.ToString());
				throw;
			}
		});
		ULS.SendTraceTag(1634695786u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.High, "Ending provision of Records Center");
	}
}
