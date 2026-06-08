using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Discovery.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Discovery;

internal class DataLossPreventionFeatureReceiver : SPFeatureReceiver
{
	private SPLog log;

	private SPLog Log
	{
		get
		{
			if (log == null)
			{
				log = SPLog.GetInstance(((object)this).GetType());
			}
			return log;
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		if (properties == null || properties.Feature == null)
		{
			return;
		}
		Log.InfoTag(9209877u, "Data loss prevention feature is activating!");
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val != null && !SPGlobal.IsSPO && Utility.IsMossEnterpriseEnabled())
		{
			SPNavigation val2 = null;
			SPNavigationNodeCollection val3 = null;
			val2 = val.Navigation;
			if (val2 != null)
			{
				val3 = val2.QuickLaunch;
			}
			if (val3 != null)
			{
				val3.AddAsLast(new SPNavigationNode("$Resources:dlccore,EDiscoveryDLPQueriesListTitle;", EcmCommonUrls.GetUrl(val, EcmCommonUrls.Id.DlpQueryMainPage)));
			}
		}
		Log.InfoTag(9209878u, "Data loss prevention feature is activated!");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Expected O, but got Unknown
		if (properties == null || properties.Feature == null || properties.Feature.Parent == null || upgradeActionName == null)
		{
			return;
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			Log.ErrorTag(17056611u, "Web is null");
		}
		else
		{
			if (upgradeActionName == "AddWebPartAsFirst")
			{
				SPFile file = val.GetFile("DlpSearchExport.aspx");
				if (file == null || !file.Exists)
				{
					return;
				}
				try
				{
					Log.InfoTag(17056640u, "Start adding web part.");
					if ((int)file.CheckOutType != 2)
					{
						file.UndoCheckOut();
					}
					file.CheckOut();
					Log.InfoTag(17056641u, "Check out File");
					SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
					Log.InfoTag(17056642u, "Moving existing web parts.");
					foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
					{
						WebPart val2 = item;
						limitedWebPartManager.MoveWebPart((WebPart)(object)val2, val2.ZoneID, ((WebPart)(object)val2).ZoneIndex + 1);
					}
					Log.InfoTag(17056643u, "Adding new web part.");
					DLPContentEditorWebPart dLPContentEditorWebPart = new DLPContentEditorWebPart();
					((Part)(object)dLPContentEditorWebPart).ChromeType = PartChromeType.None;
					((Part)(object)dLPContentEditorWebPart).ChromeState = PartChromeState.Normal;
					dLPContentEditorWebPart.ContentShowBegin = "\r\n                            <span class=\"ms-textLarge\">\r\n                                <p>$Resources:dlccore,DLPQueryInfo;</p>\r\n                                <p><a href='javascript:HelpWindowKey(\"WSSEndUser_DLPQueriesAndPolicies\")'>$Resources:dlccore,CSH_DLPQueriesAndPolicies;</a></p>\r\n                            </span>\r\n                            ";
					dLPContentEditorWebPart.ContentSPOHidden = "";
					dLPContentEditorWebPart.ContentShowEnd = "";
					limitedWebPartManager.AddWebPart((WebPart)(object)dLPContentEditorWebPart, "QueryAndExportDescription", 1);
					Log.InfoTag(17056644u, "Upgrade action completed.");
					return;
				}
				catch (Exception ex)
				{
					Log.ErrorTag(17056645u, ex.ToString());
					throw;
				}
				finally
				{
					file.CheckIn(string.Empty);
					val.Update();
				}
			}
			if (!(upgradeActionName == "DeleteDLPQueryNavigationNode"))
			{
				return;
			}
			Log.InfoTag(17170883u, "Entering into DeleteDLPQueryNavigationNode upgrade action");
			SPNavigation val3 = null;
			SPNavigationNodeCollection val4 = null;
			val3 = val.Navigation;
			if (val3 != null)
			{
				val4 = val3.QuickLaunch;
			}
			if (val4 != null && (SPGlobal.IsSPO || !Utility.IsMossEnterpriseEnabled()))
			{
				foreach (SPNavigationNode item2 in (SPBaseCollection)val4)
				{
					SPNavigationNode val5 = item2;
					if (val5 != null && val5.Url != null && val5.Url.EndsWith(EcmCommonUrls.GetUrl(val, EcmCommonUrls.Id.DlpQueryMainPage)))
					{
						Log.InfoTag(17170884u, "Deleting navigation node with url: " + val5.Url);
						val4.Delete(val5);
					}
				}
				val.Update();
			}
			Log.InfoTag(17170885u, "Finishing DeleteDLPQueryNavigationNode upgrade action");
		}
	}
}
