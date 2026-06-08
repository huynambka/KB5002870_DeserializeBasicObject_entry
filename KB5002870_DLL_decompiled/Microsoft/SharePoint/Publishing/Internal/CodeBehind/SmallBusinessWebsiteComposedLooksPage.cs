using System;
using System.Globalization;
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
public class SmallBusinessWebsiteComposedLooksPage : SmallBusinessWebsiteDesignPage
{
	protected XsltListViewWebPart listView;

	protected EncodedLiteral navigateToComposedLooksList;

	protected override void OnInit(EventArgs e)
	{
		base.SubTitle = Resources.GetString("SmallBusinessWebsiteComposedLooksTitle");
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPList catalog = SPContext.Current.Site.RootWeb.GetCatalog((SPListTemplateType)124);
		string defaultViewUrl = catalog.DefaultViewUrl;
		string callbackScript = string.Format(CultureInfo.InvariantCulture, "designSiteRefreshView('{0}');", new object[1] { catalog.DefaultView.ID });
		string linkAsPopUpPage = DesignPage.GetLinkAsPopUpPage(defaultViewUrl, callbackScript, maximizeDialog: false);
		((Literal)(object)navigateToComposedLooksList).Text = string.Format(CultureInfo.InvariantCulture, HttpContext.GetGlobalResourceObject("cms", "smallbusinesswebsite_composedlooksurl", CultureInfo.CurrentUICulture).ToString(), new object[3]
		{
			defaultViewUrl,
			linkAsPopUpPage,
			HttpContext.GetGlobalResourceObject("cms", "smallbusinesswebsite_composedlooksurltooltip", CultureInfo.CurrentUICulture).ToString()
		});
		DesignPage.ConfigureXlvWebPart(listView, catalog, catalog.DefaultView);
		listView.View.TabularView = false;
	}
}
