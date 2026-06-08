using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SmallBusinessWebsiteThemesPage : SmallBusinessWebsiteDesignPage
{
	protected XsltListViewWebPart listView;

	protected Literal help;

	protected override void OnInit(EventArgs e)
	{
		base.SubTitle = Resources.GetString("SmallBusinessWebsiteThemesTitle");
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPList catalog = SPContext.Current.Site.RootWeb.GetCatalog((SPListTemplateType)123);
		DesignPage.ConfigureXlvWebPart(listView, catalog, catalog.DefaultView);
		listView.View.TabularView = false;
		string text = CreateNetworkDriveLink("/" + "_catalogs/theme");
		help.Text = Resources.GetFormattedString("HtmlDesignThemesPageHelp", text);
	}
}
