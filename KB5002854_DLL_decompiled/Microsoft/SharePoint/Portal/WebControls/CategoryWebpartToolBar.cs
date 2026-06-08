using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.SiteDirectory;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CategoryWebpartToolBar : Control
{
	private const string ToolbarBeginHtml = "    <TABLE cellSpacing=\"0\" cellPadding=\"0\" class=\"ms-toolbar\">\n        <TR>\n";

	private const string ToolbarSeparatorHtml = "";

	private const string ToolbarEndHtml = "            <TD width=100%>&nbsp;</TD>\n        </TR>\n    </TABLE>\n";

	private const string EditImageUrl = "/IMAGES/EditItem.GIF";

	private const string LAYOUTS_URL = "_layouts/";

	private const string NewColumnFile = "fldNew.aspx";

	protected override void CreateChildControls()
	{
		Control control = CreateToolbar();
		if (control != null)
		{
			Controls.Add(control);
		}
		base.CreateChildControls();
	}

	private Control CreateToolbar()
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		SPList siteDirectoryList = SiteDirectoryUtil.GetSiteDirectoryList(contextWeb);
		if (contextWeb == null)
		{
			ULS.SendTraceTag(926508921u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Unexpected, "CategoryWebpartToolBar: Could not get the context web");
			return null;
		}
		if (siteDirectoryList == null)
		{
			ULS.SendTraceTag(926508922u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.High, "CategoryWebpartToolBar: Could not find the Site directory list", null);
			return null;
		}
		string text = contextWeb.ServerRelativeUrl;
		if (!text.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			text += "/";
		}
		string defaultViewUrl = siteDirectoryList.DefaultViewUrl;
		string text2 = text + "_layouts/fldNew.aspx?List=" + SPHttpUtility.UrlKeyValueEncode(siteDirectoryList.ID.ToString()) + "&FieldTypeParam=Choice";
		string imageUrl = text + StringUtils.ConcatUrls("_layouts/", "/IMAGES/EditItem.GIF");
		RepeatedControls val = new RepeatedControls();
		val.HeaderHtml = "    <TABLE cellSpacing=\"0\" cellPadding=\"0\" class=\"ms-toolbar\">\n        <TR>\n";
		val.FooterHtml = "            <TD width=100%>&nbsp;</TD>\n        </TR>\n    </TABLE>\n";
		val.SeparatorHtml = "";
		if (!string.IsNullOrEmpty(text2))
		{
			SelectorToolbarButton selectorToolbarButton = new SelectorToolbarButton();
			selectorToolbarButton.ID = "CategoryWebPart_NewCat";
			selectorToolbarButton.SelectorClientID = ClientID;
			selectorToolbarButton.ImageUrl = imageUrl;
			selectorToolbarButton.ButtonText = StringResourceManager.GetString((LocStringId)7052);
			selectorToolbarButton.AlternateButtonText = "";
			selectorToolbarButton.ActionUrl = text2;
			selectorToolbarButton.ShowButtonTextInline = true;
			((Control)(object)val).Controls.Add(selectorToolbarButton);
		}
		else
		{
			ULS.SendTraceTag(926509104u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Unexpected, "CategoryWebpartToolBar: NewCategoryUrl is empty or null");
		}
		if (!string.IsNullOrEmpty(defaultViewUrl))
		{
			SelectorToolbarButton selectorToolbarButton2 = new SelectorToolbarButton();
			selectorToolbarButton2.ID = "CategoryWebPart_EditSiteAndCat";
			selectorToolbarButton2.SelectorClientID = ClientID;
			selectorToolbarButton2.ImageUrl = imageUrl;
			selectorToolbarButton2.ButtonText = StringResourceManager.GetString((LocStringId)7053);
			selectorToolbarButton2.AlternateButtonText = "";
			selectorToolbarButton2.ActionUrl = defaultViewUrl;
			selectorToolbarButton2.ShowButtonTextInline = true;
			((Control)(object)val).Controls.Add(selectorToolbarButton2);
		}
		else
		{
			ULS.SendTraceTag(926509105u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Unexpected, "CategoryWebpartToolBar: EditCategoryUrl is empty or null");
		}
		if (((Control)(object)val).Controls.Count > 0)
		{
			return (Control)(object)val;
		}
		return null;
	}
}
