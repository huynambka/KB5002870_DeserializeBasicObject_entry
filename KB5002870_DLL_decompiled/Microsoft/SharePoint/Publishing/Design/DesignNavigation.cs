using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Design;

internal class DesignNavigation
{
	internal IList<DesignNavigationLink> Links { get; private set; }

	internal int CurrentPageLinkIndex { get; set; }

	internal DesignNavigation()
	{
		Links = new List<DesignNavigationLink>();
		Links.Add(new DesignNavigationLink(Resources.GetString("HtmlDesignManagerWelcomePageTitle"), "DesignWelcomePage.aspx", Resources.GetString("HtmlDesignManagerWelcomePageToolTip")));
		Links.Add(new DesignNavigationLink(Resources.GetString("HtmlDesignManagerChannelsTitle"), "DesignChannels.aspx", Resources.GetString("HtmlDesignManagerChannelsToolTip")));
		Links.Add(new DesignNavigationLink(Resources.GetString("HtmlDesignManagerMapDrive"), "DesignMapDrive.aspx", Resources.GetString("HtmlDesignManagerMapDriveToolTip")));
		Links.Add(new DesignNavigationLink(Resources.GetString("HtmlDesignManagerMasterPagesTitle"), "DesignMasterPages.aspx", Resources.GetString("HtmlDesignManagerMasterPagesToolTip")));
		Links.Add(new DesignNavigationLink(Resources.GetString("HtmlDesignManagerDisplayTemplatesTitle"), "DesignDisplayTemplates.aspx", Resources.GetString("HtmlDesignManagerDisplayTemplatesToolTip")));
		Links.Add(new DesignNavigationLink(Resources.GetString("HtmlDesignManagerPageLayoutsTitle"), "DesignPageLayouts.aspx", Resources.GetString("HtmlDesignManagerPageLayoutsToolTip")));
		Links.Add(new DesignNavigationLink(Resources.GetString("HtmlDesignManagerAssignMasterTitle"), "DesignAssignMaster.aspx", Resources.GetString("HtmlDesignManagerAssignMasterToolTip")));
		Links.Add(new DesignNavigationLink(Resources.GetString("HtmlDesignManagerExportPackage"), "DesignPackageExport.aspx", Resources.GetString("HtmlDesignManagerExportPackage")));
		CurrentPageLinkIndex = -1;
	}

	internal void NavigateFirst()
	{
		SPUtility.Redirect(Links[0].Url, (SPRedirectFlags)5, HttpContext.Current);
	}

	internal void AddNavigationLinkAt(int index, DesignNavigationLink navigationLink)
	{
		Links.Insert(index, navigationLink);
	}

	internal void CalculateIndex()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Links.Count; i = checked(i + 1))
		{
			if (CommonUtilities.CurrentUri.AbsolutePath.EndsWith(Links[i].Url, StringComparison.OrdinalIgnoreCase))
			{
				CurrentPageLinkIndex = i;
				return;
			}
		}
		ULS.SendTraceTag(1435363u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "DesignNavigation: Failed to determine navigation step: {0}", CommonUtilities.CurrentUri);
		throw new SPException(Resources.GetString("HtmlDesignErrorNavigationUnknownStep"));
	}
}
