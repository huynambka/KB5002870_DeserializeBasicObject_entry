using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SmallBusinessWebsiteDesignEditorAction : SmallBusinessWebsiteControlBase
{
	private static void RemoveLink(string url, IList<DesignNavigationLink> links)
	{
		DesignNavigationLink designNavigationLink = links.FirstOrDefault((DesignNavigationLink l) => l.Url.EndsWith(url, StringComparison.OrdinalIgnoreCase));
		if (designNavigationLink != null)
		{
			links.Remove(designNavigationLink);
		}
	}

	private static void AddLink(string url, int index, string title, string alt, IList<DesignNavigationLink> links)
	{
		DesignNavigationLink designNavigationLink = links.FirstOrDefault((DesignNavigationLink l) => l.Url.EndsWith(url, StringComparison.OrdinalIgnoreCase));
		if (designNavigationLink == null)
		{
			links.Insert(Math.Min(checked(links.Count - 1), index), new DesignNavigationLink(title, url, alt));
		}
	}

	private void ConfigureNavPane()
	{
		if (Page is DesignPage)
		{
			ULS.SendTraceTag(1444052u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SmallBusinessWebsiteDesignEditorAction: Configuring the design editor wizard navigation pane.");
			DesignPage designPage2 = Page as DesignPage;
			DesignNavigation navigation = designPage2.Navigation;
			IList<DesignNavigationLink> links = navigation.Links;
			RemoveLink("DesignWelcomePage.aspx", links);
			RemoveLink("DesignChannels.aspx", links);
			RemoveLink("DesignDisplayTemplates.aspx", links);
			RemoveLink("DesignPackageExport.aspx", links);
			AddLink("DesignComposedLooks.aspx", 6, Resources.GetString("SmallBusinessWebsiteComposedLooks"), Resources.GetString("SmallBusinessWebsiteComposedLooksTooltip"), links);
			AddLink("DesignPreviews.aspx", 3, Resources.GetString("SmallBusinessWebsitePreviews"), Resources.GetString("SmallBusinessWebsitePreviewsTooltip"), links);
			AddLink("DesignThemes.aspx", 0, Resources.GetString("SmallBusinessWebsiteThemes"), Resources.GetString("SmallBusinessWebsiteThemesTooltip"), links);
		}
	}

	protected override void OnInit(EventArgs e)
	{
		ConfigureNavPane();
		base.OnInit(e);
	}
}
