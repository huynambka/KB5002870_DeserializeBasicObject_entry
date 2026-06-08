using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

public class RouterMessagePage : UnsecuredLayoutsPageBase
{
	private const string AnchorFormat = "<a href=\"{0}\">{1}</a>";

	private const string SuccessMessageFormat = "{0}<br><br>{1}<br>&nbsp;";

	private const string NotYetApprovedMessageFormat = "{0}<br><br>{1}<br><br>{2}<br>&nbsp;";

	private const string EditPageScriptFormat = "javascript:RTR_EditItem('{0}', true, false, '{1}', 'http', null, null)";

	protected Literal messageBody;

	protected Literal pageTitle;

	protected Literal pageTitle2;

	protected Button buttonOk;

	private HtmlImage routerPageImage;

	private bool isDlg;

	private static readonly Guid XSSInRouterMessageFixKillSwitch = new Guid("29afe689-22d2-47fe-a496-5a71c80548f1");

	protected override void OnInit(EventArgs e)
	{
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		string a = SPHttpUtility.UrlKeyValueDecode(HttpContext.Current.Request.QueryString.Get("IsDlg"));
		isDlg = string.Equals(a, "1", StringComparison.OrdinalIgnoreCase);
		string text = SPHttpUtility.UrlKeyValueDecode(HttpContext.Current.Request.QueryString.Get("FileName"));
		string text2 = SPHttpUtility.UrlKeyValueDecode(HttpContext.Current.Request.QueryString.Get("Fnl"));
		if (!SPKillSwitch.IsActivated(XSSInRouterMessageFixKillSwitch, "10/04/2017", "XSSFixForRouterMessage") && !SPUrlUtility.IsValidAbsoluteWebUrl(text2))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidInputUri", new object[0]), "url");
		}
		Uri uri = new Uri(text2);
		if (uri == null)
		{
			throw new ArgumentException(text2);
		}
		HideV4UIControls();
		InitializePageImage();
		string text3 = string.Format(CultureInfo.CurrentUICulture, "<a href=\"{0}\">{1}</a>", new object[2]
		{
			uri.AbsoluteUri,
			SPHttpUtility.HtmlEncode(text2)
		});
		string text4 = HttpContext.Current.Request.QueryString.Get("Source");
		string text5 = HttpContext.Current.Request.QueryString.Get("MType");
		string resourceString = Utility.GetResourceString(PolicyResourceManager.Ids.RouterMessage_PageTitle, SPHttpUtility.HtmlEncode(text));
		bool result = false;
		if (!string.IsNullOrEmpty(HttpContext.Current.Request.QueryString.Get("IsDocSet")) && !bool.TryParse(HttpContext.Current.Request.QueryString.Get("IsDocSet"), out result))
		{
			result = false;
		}
		pageTitle.Text = SPHttpUtility.NoEncode(resourceString);
		string src = "/" + SPUtility.ContextLayoutsFolder + "/images/rtrsendtoicon.png";
		string text6 = Utility.GetResourceString(PolicyResourceManager.Ids.RouterMessage_PageDropOffTitle);
		switch (text5)
		{
		case "Success":
		{
			src = "/" + SPUtility.ContextLayoutsFolder + "/images/save32x32.png";
			text6 = (result ? Utility.GetResourceString(PolicyResourceManager.Ids.RouterMessage_DocSetPageSuccessTitle) : Utility.GetResourceString(PolicyResourceManager.Ids.RouterMessage_PageSuccessTitle));
			string text10 = SPHttpUtility.HtmlEncode(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RouterMessage_SuccessMessage_Message1, CultureInfo.CurrentUICulture));
			string format2 = SPHttpUtility.HtmlEncode(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RouterMessage_SuccessMessage_URLReferenceFormat, CultureInfo.CurrentUICulture));
			string text11 = string.Format(CultureInfo.CurrentUICulture, format2, new object[1] { text3 });
			messageBody.Text = (result ? SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentUICulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "docsetsend_success"), new object[1] { text3 })) : SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentUICulture, "{0}<br><br>{1}<br>&nbsp;", new object[2] { text10, text11 })));
			break;
		}
		case "NoRulesMatched":
			messageBody.Text = SPHttpUtility.NoEncode(Utility.GetResourceString(PolicyResourceManager.Ids.RouterMessage_NoRulesMatchedMessage_Message1, text3));
			break;
		case "NotYetApproved":
		{
			string text7 = SPHttpUtility.HtmlEncode(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RouterMessage_NotYetApprovedMessage_Message1, CultureInfo.CurrentUICulture));
			string text8 = SPHttpUtility.HtmlEncode(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RouterMessage_NotYetApprovedMessage_Message2, CultureInfo.CurrentUICulture));
			string format = SPHttpUtility.HtmlEncode(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RouterMessage_NotYetApprovedMessage_URLReferenceFormat, CultureInfo.CurrentUICulture));
			string text9 = string.Format(CultureInfo.CurrentUICulture, format, new object[1] { text3 });
			messageBody.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentUICulture, "{0}<br><br>{1}<br><br>{2}<br>&nbsp;", new object[3] { text7, text8, text9 }));
			break;
		}
		case "TargetNotFound":
			messageBody.Text = SPHttpUtility.HtmlEncode(Utility.GetResourceString(PolicyResourceManager.Ids.TargetFolderNotFoundForRouting, text2, text4));
			break;
		}
		if (text5 == "MissingProps")
		{
			text6 = Utility.GetResourceString(PolicyResourceManager.Ids.RouterMessage_PageMissingPropertiesTitle);
			src = "/" + SPUtility.ContextLayoutsFolder + "/images/rtreditproperties.png";
			string rootFolderUrl = SPHttpUtility.UrlKeyValueDecode(HttpContext.Current.Request.QueryString.Get("RootFolder"));
			string text12 = SPContext.Current.Site.MakeFullUrl(EcmDocumentRoutingWeb.GetUrlForListItemEditPage(text, rootFolderUrl, SPContext.Current.Web.ServerRelativeUrl, editMode: true));
			string text13 = string.Format(CultureInfo.InvariantCulture, "javascript:RTR_EditItem('{0}', true, false, '{1}', 'http', null, null)", new object[2]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(text12),
				SPHttpUtility.EcmaScriptStringLiteralEncode(uri.AbsoluteUri)
			});
			string text14 = SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, PolicyResourceManager.GetString(result ? PolicyResourceManager.Ids.RouterMessage_MissingProperties_DocSet_Message : PolicyResourceManager.Ids.RouterMessage_MissingProperties_Message, CultureInfo.CurrentUICulture), new object[2]
			{
				text13,
				SPHttpUtility.HtmlEncode(text2)
			}));
			messageBody.Text = text14;
		}
		pageTitle2.Text = SPHttpUtility.HtmlEncode(text6);
		buttonOk.Attributes["onClick"] = ((SPContext.Current.IsPopUI || isDlg) ? ("javascript:closeAndReturnUrl('" + SPHttpUtility.EcmaScriptStringLiteralEncode(uri.AbsoluteUri) + "');") : ("javascript:STSNavigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "');")) + "return false;";
		if (routerPageImage != null)
		{
			routerPageImage.Src = src;
		}
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
	}

	protected void ButtonOk_Click(object sender, EventArgs e)
	{
		if (!isDlg)
		{
			string empty = string.Empty;
			EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(SPContext.Current.Web);
			empty = ecmDocumentRoutingWeb.DropOffZoneUrl;
			SPUtility.Redirect(empty, (SPRedirectFlags)0, HttpContext.Current);
		}
	}

	private void HideV4UIControls()
	{
		if (((Page)this).Master != null)
		{
			Control control = ((Page)this).Master.FindControl("PlaceHolderGoBackLink");
			if (control != null)
			{
				control.Visible = false;
			}
			Control control2 = ((Page)this).Master.FindControl("PlaceHolderSimpleCloseX");
			if (control2 != null)
			{
				control2.Visible = false;
			}
			Control control3 = ((Page)this).Master.FindControl("PlaceHolderHelpButton");
			if (control3 != null)
			{
				control3.Visible = false;
			}
		}
	}

	private void InitializePageImage()
	{
		Control control = ((Page)this).Master.FindControl("PlaceHolderSimpleIcon");
		if (control != null)
		{
			Control control2 = control.FindControl("PlaceHolderIcon");
			if (control2 != null && control2.Controls.Count >= 1 && control2.Controls[0] is HtmlImage)
			{
				routerPageImage = (HtmlImage)control2.Controls[0];
			}
		}
	}
}
