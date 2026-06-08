using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SmallBusinessWebsitePreviewsPage : SmallBusinessWebsiteDesignPage
{
	protected XsltListViewWebPart listView;

	protected Literal help;

	protected override void OnInit(EventArgs e)
	{
		base.SubTitle = Resources.GetString("SmallBusinessWebsitePreviewsTitle");
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPList catalog = SPContext.Current.Site.RootWeb.GetCatalog((SPListTemplateType)116);
		DesignPage.ConfigureXlvWebPart(listView, catalog, catalog.Views[Resources.GetString("MasterPagePreviewsViewTitle")]);
		listView.View.TabularView = false;
		string text = CommonUtilities.ConcatUrls(((UnsecuredLayoutsPageBase)this).Site.Url, "/_layouts/15/DesignGallery.aspx?Source=" + ((UnsecuredLayoutsPageBase)this).Site.ServerRelativeUrl + "/_layouts/15/DesignPreviews.aspx");
		help.Text = Resources.GetFormattedString("HtmlDesignPreviewsPageHelp", text);
	}
}
