using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TeamSiteDocumentLibaryFeatureReceiver : SPFeatureReceiver
{
	private SPLog log;

	private static readonly Guid s_EnsureNavNodeListTemplateTypeUpgraderKillSwitch = new Guid("D534E9B2-E6FB-41CA-BD72-95E1A25DBA36");

	private SPLog Log
	{
		get
		{
			if (log == null)
			{
				log = SPLog.GetInstance(GetType());
			}
			return log;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("TeamSiteDocumentLibaryFeatureReceiver.FeatureUpgrading", TaggingUtilities.ReserveTag(7177818u), TaggingUtilities.ReserveTag(7177819u), TaggingUtilities.ReserveTag(7177820u));
		try
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			SPWeb sPWeb = properties.Feature.Parent as SPWeb;
			if (sPWeb == null)
			{
				throw new SPException(SPResource.GetString(sPWeb.UICulture, "NoWebException"));
			}
			Log.InfoTag(7177821u, "Begin Do " + upgradeActionName + "() [SPWeb Url=" + sPWeb.Url + "]");
			switch (upgradeActionName)
			{
			case "EnsureVersioningSettings":
				DoTeamSiteDocumentLibrary_EnsureVersioningSettings(sPWeb);
				break;
			case "EnsureOneNoteSortBehavior":
				DocumentLibrary_EnsureOneNoteSortBehavior(sPWeb);
				break;
			case "EnsureNavNodeListTemplateType":
				DocumentLibrary_EnsureNavNodeListTemplateType(sPWeb);
				break;
			}
			Log.InfoTag(7177822u, "End Do " + upgradeActionName + "() [SPWeb Url=" + sPWeb.Url + "]");
		}
		catch (Exception ex)
		{
			Log.InfoTag(7177823u, "TeamSiteDocumentLibaryFeatureReceiver.FeatureUpgrading:Exception:" + ex.ToString());
			throw;
		}
		base.FeatureUpgrading(properties, upgradeActionName, parameters);
		sPReliabilityMonitor.Success();
	}

	private void DoTeamSiteDocumentLibrary_EnsureVersioningSettings(SPWeb web)
	{
		if (!SPGlobal.IsSPO)
		{
			return;
		}
		int num = 500;
		try
		{
			SPListCollection listsOfTemplate = web.GetListsOfTemplate(SPListTemplateType.DocumentLibrary);
			foreach (SPList item in listsOfTemplate)
			{
				if (item == null)
				{
					continue;
				}
				try
				{
					if (!(item is SPPictureLibrary) && !item.IsCatalog_Client && !item.IsSiteAssetsLibrary && !item.IsApplicationList && !item.RootFolder.ServerRelativeUrl.Equals(web.ServerRelativeUrl + "FormServerTemplates", StringComparison.OrdinalIgnoreCase))
					{
						if (!item.EnableVersioning)
						{
							item.EnableVersioning = true;
							item.MajorVersionLimit = num;
							item.Update();
							string output = string.Format(CultureInfo.InvariantCulture, "DoTeamSiteDocumentLibrary_EnsureVersioningSettings: Updated DocLib {0} with version enabled and major version limit = {1}.", new object[2] { item.ID, num });
							Log.InfoTag(7177824u, output);
							ULS.SendTraceTag(7366237u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Verbose, output);
						}
						else
						{
							string output2 = string.Format(CultureInfo.InvariantCulture, "DoTeamSiteDocumentLibrary_EnsureVersioningSettings: Doclib {0} already has versioning enabled.", new object[1] { item.ID });
							Log.InfoTag(7177825u, output2);
							ULS.SendTraceTag(7366238u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Verbose, output2);
						}
					}
				}
				catch (Exception ex)
				{
					string output3 = string.Concat("DoTeamSiteDocumentLibrary_EnsureVersioningSettings: Exception occured while trying to Upgrade the version of the Document Library: ", item.ID, ", error: ", ex.Message);
					Log.WarningTag(7177826u, output3);
					ULS.SendExceptionTag(7366239u, ULSCat.msoulscat_WSS_Upgrade, ex, output3);
				}
			}
		}
		catch (Exception ex2)
		{
			string output4 = string.Format(CultureInfo.InvariantCulture, "Error ensuring versioning settings for [SPWeb Url= {0}]. Exception: {1}.", new object[2] { web.Url, ex2.Message });
			Log.WarningTag(7366240u, output4);
			ULS.SendExceptionTag(7366241u, ULSCat.msoulscat_WSS_Upgrade, ex2, output4);
			throw;
		}
	}

	private void DocumentLibrary_EnsureOneNoteSortBehavior(SPWeb web)
	{
		int num = 5000;
		int num2 = -1;
		try
		{
			if (web != null && web.Site != null)
			{
				while (num2 < 0 || num2 >= num)
				{
					num2 = web.Site.FixDocumentsSortBehavior("OneNote.Notebook", 0, num);
				}
			}
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "Error ensuring OneNote SortBehaviorToFile for [SPSite Url= {0}]. Exception: {1}.", new object[2]
			{
				web.Site.Url,
				ex.Message
			});
			Log.WarningTag(17835974u, output);
			ULS.SendExceptionTag(17835975u, ULSCat.msoulscat_WSS_Upgrade, ex, output);
			throw;
		}
	}

	private void DocumentLibrary_EnsureNavNodeListTemplateType(SPWeb web)
	{
		if (!SPKillSwitch.IsActivated(s_EnsureNavNodeListTemplateTypeUpgraderKillSwitch, "08/17/2017", "DocumentLibrary_EnsureNavNodeListTemplateType upgrader killswitch"))
		{
			if (web != null && web.Site != null)
			{
				web.UpgradeWebNavigationListTemplateType();
			}
			else
			{
				ULS.SendTraceTag(24479624u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "DocumentLibrary_EnsureNavNodeListTemplateType failure: web or site is null");
			}
		}
	}
}
