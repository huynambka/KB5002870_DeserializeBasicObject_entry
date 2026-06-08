using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DesignMasterPages : DesignPage
{
	private const string CreateNewHtmlPageName = "CreateNewHtml.aspx";

	protected EncodedLiteral createMasterPageText;

	protected EncodedLiteral convertToMasterPageText;

	protected XsltListViewWebPart masterPageWP;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		ComponentRibbonHelper.RegisterHtmlDesignerClientScript(((Control)(object)this).Page);
		base.SubTitle = Resources.GetString("HtmlDesignManagerMasterPagesTitle");
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		listGallery = SPContext.Current.Site.RootWeb.GetCatalog((SPListTemplateType)116);
		SPView view = null;
		GetGalleryView("HtmlDesignViewNameHtmlMasterPages", out view, out var viewId);
		string currentServerRelativeLayoutsUrl = DesignPage.GetCurrentServerRelativeLayoutsUrl("CreateNewHtml.aspx?Mode=MP");
		string callbackScript = string.Format(CultureInfo.InvariantCulture, "designSiteRefreshView('{0}');", new object[1] { viewId });
		((Literal)(object)createMasterPageText).Text = string.Format(CultureInfo.InvariantCulture, HttpContext.GetGlobalResourceObject("cms", "htmldesigndesignsite_sectionmasterpagescreatemasterpagehyperlinktext", CultureInfo.CurrentUICulture).ToString(), new object[3]
		{
			currentServerRelativeLayoutsUrl,
			DesignPage.GetLinkAsPopUpPage(currentServerRelativeLayoutsUrl, callbackScript, maximizeDialog: false),
			HttpContext.GetGlobalResourceObject("cms", "htmldesigndesignsite_sectionmasterpagescreatemasterpagehyperlinktooltip", CultureInfo.CurrentUICulture).ToString()
		});
		currentServerRelativeLayoutsUrl = string.Format(CultureInfo.InvariantCulture, "designSiteShowAssetPickerDialog('{0}', '{1}');", new object[2]
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString(ResourceFileType.Templates, "HtmlDesignViewNameHtmlDesignFiles")),
			viewId
		});
		((Literal)(object)convertToMasterPageText).Text = string.Format(CultureInfo.InvariantCulture, HttpContext.GetGlobalResourceObject("cms", "htmldesigndesignsite_sectionmasterpagesconverttomasterpagehyperlinktext", CultureInfo.CurrentUICulture).ToString(), new object[3]
		{
			"javascript:{}",
			currentServerRelativeLayoutsUrl,
			HttpContext.GetGlobalResourceObject("cms", "htmldesigndesignsite_sectionmasterpagesconverttomasterpagehyperlinktooltip", CultureInfo.CurrentUICulture).ToString()
		});
		DesignPage.ConfigureXlvWebPart(masterPageWP, listGallery, view);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "AssetPickers.js", false);
	}
}
