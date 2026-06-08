using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DesignPageLayouts : DesignPage
{
	private const string CreateNewHtmlPageName = "CreateNewHtml.aspx";

	private const string CreateEditContentType = "mngctype.aspx";

	protected EncodedLiteral createPageLayout;

	protected XsltListViewWebPart pageLayoutWP;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		ComponentRibbonHelper.RegisterHtmlDesignerClientScript(((Control)(object)this).Page);
		base.SubTitle = Resources.GetString("HtmlDesignManagerPageLayoutsTitle");
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		listGallery = SPContext.Current.Site.RootWeb.GetCatalog((SPListTemplateType)116);
		SPView view = null;
		GetGalleryView("HtmlDesignViewNameHtmlPageLayouts", out view, out var viewId);
		string currentServerRelativeLayoutsUrl = DesignPage.GetCurrentServerRelativeLayoutsUrl("CreateNewHtml.aspx?Mode=PL");
		string callbackScript = string.Format(CultureInfo.InvariantCulture, "designSiteRefreshView('{0}');", new object[1] { viewId });
		((Literal)(object)createPageLayout).Text = string.Format(CultureInfo.InvariantCulture, HttpContext.GetGlobalResourceObject("cms", "htmldesigndesignsite_pagelayoutscreatepagelayouthyperlinktext", CultureInfo.CurrentUICulture).ToString(), new object[3]
		{
			currentServerRelativeLayoutsUrl,
			DesignPage.GetLinkAsPopUpPage(currentServerRelativeLayoutsUrl, callbackScript, maximizeDialog: false),
			HttpContext.GetGlobalResourceObject("cms", "htmldesigndesignsite_pagelayoutscreatepagelayouthyperlinktooltip", CultureInfo.CurrentUICulture).ToString()
		});
		DesignPage.ConfigureXlvWebPart(pageLayoutWP, listGallery, view);
	}
}
