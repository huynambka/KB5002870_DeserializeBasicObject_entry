using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.PWA.WebParts;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA;

internal static class P15WebPartUpgrader
{
	internal static void AddProjectCenterTimelineToProjectsPage(SPWeb web)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		SPFile sharePointFile = UpgradedPWAPages.GetSharePointFile(web, "Projects.aspx");
		if (sharePointFile == null)
		{
			ULS.SendTraceTag(2172575u, ULSCat.msoulscat_PS_ProjectServerTimeline, ULSTraceLevel.Medium, "Unable to connect the Project Center and Timeline webparts because we were unable to get an SPFile for the Projects.aspx page.");
			return;
		}
		SPLimitedWebPartManager limitedWebPartManager = sharePointFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
		SPTimelineWebPart val = null;
		foreach (object item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
		{
			if (val == null)
			{
				val = (SPTimelineWebPart)((item is SPTimelineWebPart) ? item : null);
			}
			if (val != null)
			{
				break;
			}
		}
		if (val == null)
		{
			SPTimelineWebPart val2 = new SPTimelineWebPart();
			((Part)(object)val2).Title = SPUtility.GetLocalizedString("$Resources:core,TimelineWebPart_Title;", (string)null, web.Language);
			((Part)(object)val2).Description = SPUtility.GetLocalizedString("$Resources:core,TimelineWebPart_Description;", (string)null, web.Language);
			string zoneId = "Main";
			int indexInZone = 0;
			ULS.SendTraceTag(2172576u, ULSCat.msoulscat_PS_ProjectServerTimeline, ULSTraceLevel.Medium, "Inside P15WebPartUpgrader, Adding the Timeline to the Project Center Page.");
			UpgradedPWAPages.AddWebpartToPage(web, "Projects.aspx", (WebPart)(object)val2, indexInZone, zoneId);
			ULS.SendTraceTag(2172577u, ULSCat.msoulscat_PS_ProjectServerTimeline, ULSTraceLevel.Medium, "Inside P15WebPartUpgrader, Connecting the Timeline and Project Center WebParts.");
			UpgradedPWAPages.ConnectTimelineToProjectCenter(web);
		}
	}

	internal static void RemoveChromeTypeFromIssuesAndRisks(SPWeb web)
	{
		ULS.SendTraceTag(2172578u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Entering custom upgrade action 'Remove Chrome Type From Issues And Risks'");
		SPFile sharePointFile = UpgradedPWAPages.GetSharePointFile(web, "IssuesAndRisks.aspx");
		if (sharePointFile == null)
		{
			ULS.SendTraceTag(2172579u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Unable to clear the chrome type from the issues and risks page, because the page could not be found on this web.");
		}
		else
		{
			SPLimitedWebPartManager webPartManager = sharePointFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
			try
			{
				(from webPart in ((IEnumerable)webPartManager.WebParts).OfType<WebPart>()
					where ((Part)(object)webPart).ChromeType != PartChromeType.Default
					select webPart).Apply(delegate(WebPart webPart)
				{
					((Part)(object)webPart).ChromeType = PartChromeType.Default;
					webPartManager.SaveChanges((WebPart)(object)webPart);
				});
			}
			finally
			{
				if (webPartManager != null)
				{
					((IDisposable)webPartManager).Dispose();
				}
			}
		}
		ULS.SendTraceTag(2172608u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Leaving custom upgrade action 'Remove Chrome Type From Issues And Risks'.");
	}

	internal static void RemoveChromeTypeFromReminders(SPWeb web)
	{
		ULS.SendTraceTag(2172609u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Entering custom upgrade action 'Remove Chrome Type From Reminders'");
		SPFile sharePointFile = UpgradedPWAPages.GetSharePointFile(web, "default.aspx");
		if (sharePointFile == null)
		{
			ULS.SendTraceTag(2172610u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Unable to clear the chrome type from the reminders web part.");
		}
		else
		{
			SPLimitedWebPartManager limitedWebPartManager = sharePointFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
			try
			{
				foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
				{
					if (item is RemindersPart remindersPart)
					{
						ULS.SendTraceTag(2172611u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Found Reminders WebPart on the home page'Remove Chrome Type From Reminders'");
						((Part)(object)remindersPart).ChromeType = PartChromeType.None;
						limitedWebPartManager.SaveChanges((WebPart)(object)remindersPart);
					}
				}
			}
			finally
			{
				((IDisposable)limitedWebPartManager)?.Dispose();
			}
		}
		ULS.SendTraceTag(2172612u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Leaving custom upgrade action 'Remove Chrome Type From Reminders'");
	}

	internal static void RemoveHomeNavLink(SPWeb web)
	{
		ULS.SendTraceTag(2369696u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Entering custom upgrade action 'RemoveHomeNavLink'");
		string homeLinkURL = web.ServerRelativeUrl + "/default.aspx";
		SPNavigationNodeCollection topNavigationBar = web.Navigation.TopNavigationBar;
		string homeLinkName = SPUtility.GetLocalizedString("$Resources:core,nav_Home;", (string)null, web.Language);
		IEnumerable<SPNavigationNode> enumerable = (from SPNavigationNode nd in (IEnumerable)topNavigationBar
			where string.Compare(nd.Title, homeLinkName, StringComparison.OrdinalIgnoreCase) == 0 && nd.Url.Equals(homeLinkURL, StringComparison.OrdinalIgnoreCase)
			select nd).ToArray();
		foreach (SPNavigationNode item in enumerable)
		{
			item.Delete();
			ULS.SendTraceTag(2369697u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Deleted the home nav link");
		}
		ULS.SendTraceTag(2369698u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Leaving custom upgrade action 'RemoveHomeNavLink'");
	}

	internal static void UpdateProjectBICenterLogo(SPWeb web)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		ULS.SendTraceTag(2369699u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Entering custom upgrade action 'UpdateProjectBICenterLogo'");
		string text = web.ServerRelativeUrl + "/ProjectBICenter";
		SPSite val = new SPSite(web.Site.ID);
		try
		{
			SPWeb val2 = val.OpenWeb(text);
			try
			{
				if (val2.Exists)
				{
					if (string.Compare(val2.SiteLogoUrl, "/_layouts/images/titlegraphic.gif", StringComparison.OrdinalIgnoreCase) == 0)
					{
						val2.SiteLogoUrl = PJUtility.PWAImagePath("SiteIcon.png");
						ULS.SendTraceTag(2369728u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Updated PWA BI Web SiteLogoUrl.");
					}
					val2.Update();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(2369729u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Leaving custom upgrade action 'UpdateProjectBICenterLogo'");
	}
}
