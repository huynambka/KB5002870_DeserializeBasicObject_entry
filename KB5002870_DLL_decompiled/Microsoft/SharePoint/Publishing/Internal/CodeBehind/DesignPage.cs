using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public abstract class DesignPage : BasePublishingPage
{
	internal const string RefreshViewScriptTemplate = "designSiteRefreshView('{0}');";

	internal const string designerLearnAboutUrl = "https://go.microsoft.com/fwlink/?LinkId=402673";

	internal const string designerTakeTourUrl = "https://go.microsoft.com/fwlink/?LinkId=402674";

	protected DesignNavigationControl navigationControl;

	internal SPList listGallery;

	internal string SubTitle { get; set; }

	internal DesignNavigation Navigation { get; private set; }

	protected override SPBasePermissions RightsRequired => CommonUtilities.DesignerRequiredRightsMask;

	internal string CreateNetworkDriveLink(string relativePath)
	{
		string text = CommonUtilities.ConcatUrls(((UnsecuredLayoutsPageBase)this).Site.Url, relativePath);
		if (((Page)(object)this).Request.Browser.Browser == "IE")
		{
			string text2 = (((UnsecuredLayoutsPageBase)this).Site.Protocol.Equals("https:") ? "@SSL" : string.Empty);
			string firstPart = "file://///" + ((UnsecuredLayoutsPageBase)this).Site.HostName + text2 + "@" + ((UnsecuredLayoutsPageBase)this).Site.Port + ((UnsecuredLayoutsPageBase)this).Site.ServerRelativeUrl;
			firstPart = CommonUtilities.ConcatUrls(firstPart, relativePath);
			return "<a href=\"" + firstPart + "\">" + text + "</a>";
		}
		return text;
	}

	protected override void OnPreInit(EventArgs e)
	{
		Navigation = new DesignNavigation();
		((LayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		string text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("HtmlDesignManagerTitle", SubTitle));
		Control control = ((Page)(object)this).Master.FindControl("PlaceHolderPageTitle");
		control.Controls.Add(new LiteralControl(text));
		Control control2 = ((Page)(object)this).Master.FindControl("PlaceHolderPageTitleInTitleArea");
		control2.Controls.Add(new LiteralControl(text));
		Navigation.CalculateIndex();
	}

	internal static string GetCurrentServerRelativeLayoutsUrl(string pageName)
	{
		return GetCurrentServerRelativeUrl(SPUrlUtility.CombineUrl(SPUtility.GetLayoutsFolder(SPContext.Current.Site), pageName));
	}

	internal static string GetCurrentServerRelativeUrl(string targetUrl)
	{
		return SPUrlUtility.CombineUrl(SPContext.Current.Site.ServerRelativeUrl, targetUrl);
	}

	internal static string GetLinkAsPopUpPage(string targetUrl, string callbackScript, bool maximizeDialog)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("var dialogOptions = { showClose: true, ");
		if (maximizeDialog)
		{
			stringBuilder.Append("showMaximized: true, autoSize: false, ");
		}
		stringBuilder.Append("url: '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(targetUrl));
		stringBuilder.Append("'};");
		if (!string.IsNullOrEmpty(callbackScript))
		{
			stringBuilder.Append("dialogOptions.dialogReturnValueCallback = function(dialogResult, returnValue){ if(dialogResult==1){");
			stringBuilder.Append(callbackScript);
			stringBuilder.Append("} };");
		}
		stringBuilder.Append("SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { SP.UI.ModalDialog.showModalDialog(dialogOptions); return null;});return false;");
		return stringBuilder.ToString();
	}

	internal static void ConfigureXlvWebPart(XsltListViewWebPart webPart, SPList sourceList, SPView sourceView)
	{
		CommonUtilities.ConfirmNotNull(webPart, "webPart");
		CommonUtilities.ConfirmNotNull(sourceList, "sourceList");
		CommonUtilities.ConfirmNotNull(sourceView, "sourceView");
		webPart.ViewFlag = "1";
		((DataFormWebPart)webPart).XmlDefinition = sourceView.HtmlSchemaXml;
		((BaseXsltListWebPart)webPart).ViewGuid = sourceView.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		((DataFormWebPart)webPart).ListName = sourceList.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		((Part)(object)webPart).ChromeType = PartChromeType.None;
		webPart.DisableViewSelectorMenu = true;
		((BaseXsltListWebPart)webPart).JSLink = "clienttemplates.js";
		webPart.InplaceSearchEnabled = false;
	}

	internal void GetGalleryView(string viewName, out SPView view, out string viewId)
	{
		try
		{
			Guid guid = new Guid(((StringDictionary)(object)SPContext.Current.Site.RootWeb.Properties)[viewName]);
			view = listGallery.Views[guid];
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1435393u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "DesignMasterPages: Unexpected error: View '{0}' is not found: {1}", viewName, ex.Message);
			view = listGallery.DefaultView;
		}
		viewId = view.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
	}
}
