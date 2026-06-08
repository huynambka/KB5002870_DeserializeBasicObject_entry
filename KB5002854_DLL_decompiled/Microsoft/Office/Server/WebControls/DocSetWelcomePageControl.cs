using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.VideoSets;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.CommandUI;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DocSetWelcomePageControl : DocSetControl, IPostBackEventHandler
{
	private const string DocSetRibbonLoadScript = "\r\nfunction loadDocSetRibbon2(){ EnsureScript('sp.ui.docset.ribbon.js', typeof(MailLinkToDocSet), null); }\r\nfunction loadDocSetRibbon1(){ ExecuteOrDelayUntilScriptLoaded(loadDocSetRibbon2,'sp.ribbon.js'); }\r\n_spBodyOnLoadFunctionNames.push('loadDocSetRibbon1');";

	private const string DocSetBreadCrumbScriptKey = "docSetWelcomePageContronlBreadCrumb";

	private const string DocSetRibbonLoadScriptKey = "docSetRibbonLoadScript";

	private const string DocSetWelcomePageControlScriptKey = "docSetWelcomePageContronl";

	private const string RefreshSetPostBackEventArgument = "_RefreshSet";

	private const string AnchorHTMLTemplate = "<a href='{0}'>{1}</a>";

	private const string HorizontalEllipsisSymbol = "&hellip;";

	private const string BreadCrumbArrowScriptVariabelName = "arrow";

	private const string PanelBeginHTML = "<table cellpadding='2' width='100%' class='ms-informationbar s4-status-s3' style='margin-bottom: 5px;'><tbody><tr><td>";

	private const string PanelEndHTML = "</td></tr></tbody></table>";

	protected virtual string DialogOptionsJavaScript => "width:720, height:480";

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	protected override void OnLoad(EventArgs e)
	{
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Invalid comparison between I4 and Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (base.DocumentSetFolder == null)
		{
			return;
		}
		if (base.DocumentSetItem.Properties.ContainsKey(Microsoft.Office.DocumentManagement.CommonUtility.StubPropertyKey))
		{
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(DocSetControl.s_guidUseSPResourcePath, "12/31/2016", "DocSetWelcomePageControl.OnLoadKillSwitchId"))
			{
				SPResourcePath val = SPUrlUtility.CombineUrl(base.DocumentSetFolder.ServerRelativePath, DocumentSet.LinkStubPath);
				SPUtility.Redirect(val, (SPRedirectFlags)0, Context);
			}
			else
			{
				string text = base.DocumentSetFolder.ServerRelativeUrl + "/linkstub.aspx";
				SPUtility.Redirect(text, (SPRedirectFlags)0, Context);
			}
		}
		if (base.DocumentSetParentList != null && base.DocumentSetParentList.ParentWeb != null && base.DocumentSetParentList.ParentWeb.UIVersion >= 4 && SPContext.Current.Web.UIVersion >= 4)
		{
			ScriptLink.RegisterOnDemand(Page, "SP.Core.js", false);
			ScriptLink.RegisterOnDemand(Page, "CUI.js", false);
			ScriptLink.RegisterOnDemand(Page, "core.js", SPUtility.ContextCompatibilityLevel < 15);
			ScriptLink.RegisterOnDemand(Page, "SP.Ribbon.js", false);
			ScriptLink.RegisterOnDemand(Page, "SP.Runtime.js", false);
			ScriptLink.RegisterOnDemand(Page, "SP.js", false);
			if (!SPPageContentManager.IsStartupScriptRegistered(Page, typeof(DocSetWelcomePageControl), "docSetRibbonLoadScript"))
			{
				SPPageContentManager.RegisterStartupScript(Page, typeof(DocSetWelcomePageControl), "docSetRibbonLoadScript", "\r\nfunction loadDocSetRibbon2(){ EnsureScript('sp.ui.docset.ribbon.js', typeof(MailLinkToDocSet), null); }\r\nfunction loadDocSetRibbon1(){ ExecuteOrDelayUntilScriptLoaded(loadDocSetRibbon2,'sp.ribbon.js'); }\r\n_spBodyOnLoadFunctionNames.push('loadDocSetRibbon1');");
			}
			ScriptLink.RegisterOnDemand(Page, "SP.UI.DocSet.Ribbon.js", false);
			Controls.Add(new DocSetRibbonActions());
		}
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current != null && ((Control)(object)current).Visible && 1 == (int)base.DocumentSetParentList.BaseType)
		{
			((Ribbon)(object)current).CommandUIVisible = true;
			((Ribbon)(object)current).MakeContextualGroupInitiallyVisible("Ribbon.ManageDocumentSet", "WSSGeneral");
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.ManageDocumentSet.MDS");
			((Ribbon)(object)current).TrimById("Ribbon.Library.Navigation.NavigateUp");
			((Ribbon)(object)current).TrimById("Ribbon.Library.CustomViews");
			SPContentTypeId contentTypeId = base.DocumentSetItem.ContentTypeId;
			if (!((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.VideoSet))
			{
				((Ribbon)(object)current).TrimById("Ribbon.ManageDocumentSet.MDS.Manage.ManageVideoRenditions");
			}
		}
		if (!Page.IsPostBack && !Page.IsCallback)
		{
			LogAnalyticsViewEvent();
		}
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "_RefreshSet" && base.DocumentSetItem != null && base.DocumentSetFolder != null)
		{
			DocumentSet documentSet = DocumentSet.GetDocumentSet(base.DocumentSetFolder, base.DocumentSetItem);
			documentSet.RefreshInstance();
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(DocSetControl.s_guidUseSPResourcePath, "12/31/2016", "DocSetWelcomePageControl.RaisePostBackEventKillSwitch"))
			{
				SPUtility.Redirect(documentSet.WelcomePageUrl, (SPRedirectFlags)64, Context);
			}
			else
			{
				SPUtility.Redirect(documentSet.WelcomePageUrl, (SPRedirectFlags)0, Context);
			}
		}
	}

	internal string RefreshSetPostBack()
	{
		return Page.ClientScript.GetPostBackEventReference(this, "_RefreshSet");
	}

	private static string GetAnchorHtml(string hrefPath, string anchorText)
	{
		return string.Format(CultureInfo.InvariantCulture, "<a href='{0}'>{1}</a>", new object[2]
		{
			SPHttpUtility.HtmlUrlAttributeEncode(hrefPath),
			SPHttpUtility.HtmlEncode(anchorText)
		});
	}

	internal void RenderBreadcrumb()
	{
		string text = null;
		text = ((SPContext.Current.Site.CompatibilityLevel >= 15) ? BuildV15BreadcrumbScript() : BuildV14BreadcrumbScript());
		RegisterStartupScript(text, "docSetWelcomePageContronlBreadCrumb");
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345", "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	private string BuildV14BreadcrumbScript()
	{
		string title = base.DocumentSetParentList.Title;
		SPFolder rootFolder = base.DocumentSetParentList.RootFolder;
		SPFolder documentSetFolder = base.DocumentSetFolder;
		SPFolder parentFolder = documentSetFolder.ParentFolder;
		string url = SPContext.Current.Web.Url;
		StringBuilder stringBuilder = new StringBuilder();
		string anchorHtml = GetAnchorHtml(SPUrlUtility.CombineUrl(url, base.DocumentSetParentList.RootFolder.Url), title);
		stringBuilder.AppendFormat("var {0} = document.getElementById(\"idTitleSeparator\").innerHTML;\n", "arrow");
		stringBuilder.AppendFormat("document.getElementById(\"idParentListName\").innerHTML=\"{0}\";\n", anchorHtml);
		if (!parentFolder.ServerRelativeUrl.Equals(rootFolder.ServerRelativeUrl))
		{
			if (!parentFolder.ParentFolder.Name.Equals(title, StringComparison.CurrentCulture))
			{
				stringBuilder.AppendFormat("document.getElementById(\"idTitleSeparator\").innerHTML=\"{0}\";\n", "&hellip;");
			}
			string anchorHtml2 = GetAnchorHtml(SPUrlUtility.CombineUrl(url, parentFolder.Url), parentFolder.Name);
			stringBuilder.AppendFormat("document.getElementById(\"idParentFolderName\").innerHTML=\"{0}\";\n", anchorHtml2);
		}
		else
		{
			stringBuilder.Append("document.getElementById(\"idMiddleSection\").innerHTML=\"\";\n");
		}
		if (base.DocumentSetSubFolder.ServerRelativeUrl.Equals(documentSetFolder.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
		{
			stringBuilder.AppendFormat("var breadcrumb = \"{0}\";\n", SPHttpUtility.EcmaScriptStringLiteralEncode(documentSetFolder.Name));
		}
		else
		{
			string anchorHtml3 = GetAnchorHtml(documentSetFolder.ServerRelativeUrl, documentSetFolder.Name);
			bool flag = base.DocumentSetSubFolder.ParentFolder.ServerRelativeUrl == documentSetFolder.ServerRelativeUrl;
			stringBuilder.AppendFormat("var breadcrumb = \"{0}\" + {1} + \"{2}\";\n", anchorHtml3, flag ? "arrow" : "&hellip;", SPHttpUtility.EcmaScriptStringLiteralEncode(base.DocumentSetSubFolder.Name));
		}
		stringBuilder.Append("document.getElementById(\"idDocsetName\").innerHTML=breadcrumb;\n");
		stringBuilder.AppendFormat("document.title=\"{0}\";\n", SPHttpUtility.EcmaScriptStringLiteralEncode(documentSetFolder.Name));
		return stringBuilder.ToString();
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345", "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	private string BuildV15BreadcrumbScript()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		string title = base.DocumentSetParentList.Title;
		SPFolder documentSetFolder = base.DocumentSetFolder;
		string url = SPContext.Current.Web.Url;
		StringBuilder stringBuilder = new StringBuilder();
		if (base.DocumentSetSubFolder.ServerRelativeUrl.Equals(documentSetFolder.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase) || (VideoSet.IsVideoSet(base.DocumentSetItem.ContentTypeId) && base.DocumentSetSubFolder.ServerRelativeUrl.Equals(SPUrlUtility.CombineUrl(documentSetFolder.ServerRelativeUrl, "Additional Content"), StringComparison.OrdinalIgnoreCase)))
		{
			AddCoreBreadcrumbScript(parentLabelText: (!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(DocSetControl.s_guidUseSPResourcePath, "12/31/2016", "DocSetWelcomePageControl.BuildV15BreadcrumbScriptKillSwitchId")) ? ((documentSetFolder.ParentFolder.Url == base.DocumentSetParentList.RootFolder.Url) ? title : documentSetFolder.ParentFolder.Name) : (SPResourcePath.Equals(documentSetFolder.ParentFolder.Path, base.DocumentSetParentList.RootFolder.Path) ? title : documentSetFolder.ParentFolder.Name), breadcrumbScript: stringBuilder, parentHrefPath: SPResourcePath.FromDecodedUrl(CommonUtilities.ConcatUrls(url, documentSetFolder.ParentFolder.Url)), breadcrumbText: documentSetFolder.Name);
		}
		else
		{
			DocumentSet documentSet = DocumentSet.GetDocumentSet(documentSetFolder);
			string text = UrlUtility.EnsureNoTrailingSlash(base.DocumentSetSubFolder.ServerRelativeUrl);
			int length = text.LastIndexOf('/');
			string rootFolderUrl = text.Substring(0, length);
			string welcomePageUrl = documentSet.GetWelcomePageUrl(rootFolderUrl);
			AddCoreBreadcrumbScript(stringBuilder, welcomePageUrl, base.DocumentSetSubFolder.ParentFolder.Name, base.DocumentSetSubFolder.Name);
		}
		stringBuilder.Append("document.getElementById(\"idDocsetName\").innerHTML=breadcrumb;\n");
		stringBuilder.AppendFormat("document.title=\"{0}\";\n", SPHttpUtility.EcmaScriptStringLiteralEncode(documentSetFolder.Name));
		return stringBuilder.ToString();
	}

	private static void AddCoreBreadcrumbScript(StringBuilder breadcrumbScript, SPResourcePath parentHrefPath, string parentLabelText, string breadcrumbText)
	{
		string anchorHtml = GetAnchorHtml(parentHrefPath.DecodedUrl, parentLabelText);
		breadcrumbScript.AppendFormat("document.getElementById(\"idParentFolderName\").innerHTML=\"{0}\";\n", SPHttpUtility.EcmaScriptStringLiteralEncode(anchorHtml));
		breadcrumbScript.AppendFormat("var breadcrumb = \"{0}\";\n", SPHttpUtility.EcmaScriptStringLiteralEncode(breadcrumbText));
	}

	private static void AddCoreBreadcrumbScript(StringBuilder breadcrumbScript, string parentHref, string parentLabelText, string breadcrumbText)
	{
		AddCoreBreadcrumbScript(breadcrumbScript, SPResourcePath.FromDecodedUrl(parentHref), parentLabelText, breadcrumbText);
	}

	public override void RenderControl(HtmlTextWriter writer)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		if (writer == null || base.DocumentSetFolder == null)
		{
			return;
		}
		RenderBreadcrumb();
		WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(Page);
		SPWebPartManager val = (SPWebPartManager)(object)((currentWebPartManager is SPWebPartManager) ? currentWebPartManager : null);
		if (((WebPartManager)(object)val).DisplayMode != WebPartManager.BrowseDisplayMode)
		{
			string text = string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetWP_WarningOnEdit, CultureInfo.CurrentUICulture), new object[1] { base.DocumentSetFolder.Item.ContentType.Name });
			Literal literal = new Literal();
			literal.Text = SPHttpUtility.HtmlEncode(text);
			GenericInformationBar val2 = new GenericInformationBar();
			((Control)(object)val2).Controls.Add(literal);
			((Control)(object)val2).RenderControl(writer);
		}
		else
		{
			DocumentSet documentSet = DocumentSet.GetDocumentSet(base.DocumentSetFolder, base.DocumentSetItem);
			if (((SPSecurableObject)base.DocumentSetItem).DoesUserHavePermissions((SPBasePermissions)4) && documentSet.NeedsRefresh())
			{
				Control control = CreateRefreshDocumentSetInstanceControl();
				control.RenderControl(writer);
			}
		}
		RegisterControlScript();
	}

	private void RegisterControlScript()
	{
		if (!SPPageContentManager.IsStartupScriptRegistered(Page, typeof(DocSetWelcomePageControl), "docSetWelcomePageContronl"))
		{
			string text = SPHttpUtility.EcmaScriptStringLiteralEncode(SPContext.Current.Web.Url);
			string text2 = "?List=" + base.DocumentSetParentList.ID.ToString("B") + "&ItemId=" + ((SPItem)base.DocumentSetItem).ID;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("function dialogCallback(dialogResult, returnValue){}\n");
			stringBuilder.Append("function dialogEditPropCallback(dialogResult, returnValue){\n");
			stringBuilder.Append(" if (dialogResult == 1){\n");
			stringBuilder.Append("  STSNavigate(\"" + SPUrlUtility.CombineUrl(text, "/" + SPUtility.ContextLayoutsFolder + "/docsethome.aspx") + text2 + "\");\n");
			stringBuilder.Append(" }\n");
			stringBuilder.Append("}\n");
			RenderFormFunction(stringBuilder, (PAGETYPE)4);
			RenderFormFunction(stringBuilder, (PAGETYPE)6);
			SPPageContentManager.RegisterStartupScript(Page, typeof(DocSetWelcomePageControl), "docSetWelcomePageContronl", stringBuilder.ToString());
		}
	}

	private void RenderFormFunction(StringBuilder scriptBuilder, PAGETYPE type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected I4, but got Unknown
		string arg = (((int)type == 6) ? "EditAllProps" : "ViewAllProps");
		string text = base.DocumentSetParentList.ParentWeb.Url + "/" + SPUtility.ContextLayoutsFolder + "/listform.aspx?PageType=" + ((int)type).ToString(CultureInfo.InvariantCulture) + "&ListId=" + base.DocumentSetParentList.ID.ToString("B") + "&ID=" + ((SPItem)base.DocumentSetItem).ID + "&Source=" + SPHttpUtility.UrlKeyValueEncode(Microsoft.Office.Server.Utilities.CommonUtility.CurrentUri.PathAndQuery);
		scriptBuilder.AppendFormat("function {0}(){{\n", arg);
		scriptBuilder.AppendFormat("var options = {{{0}}};\n", DialogOptionsJavaScript);
		scriptBuilder.AppendFormat("STSNavigate('{0}', options, dialogEditPropCallback, null);\n", SPHttpUtility.EcmaScriptStringLiteralEncode(text));
		scriptBuilder.Append("}\n");
	}

	private Control CreateRefreshDocumentSetInstanceControl()
	{
		Literal literal = new Literal();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<table cellpadding='2' width='100%' class='ms-informationbar s4-status-s3' style='margin-bottom: 5px;'><tbody><tr><td>");
		string text = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetRefresh_Description, CultureInfo.CurrentUICulture);
		stringBuilder.Append(SPHttpUtility.HtmlEncode(text));
		string text2 = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetRefresh_Action, CultureInfo.CurrentUICulture);
		stringBuilder.Append("&#160 <u><a href='' class='ms-informationbar' target='_self' onclick=\"" + RefreshSetPostBack() + "; return false;\">");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(text2));
		stringBuilder.Append("</a></u>");
		stringBuilder.Append("</td></tr></tbody></table>");
		literal.Text = SPHttpUtility.NoEncode(stringBuilder.ToString());
		return literal;
	}

	private void RegisterStartupScript(string scriptSource, string scriptKey)
	{
		if (!SPPageContentManager.IsStartupScriptRegistered(Page, typeof(DocSetWelcomePageControl), scriptKey))
		{
			SPPageContentManager.RegisterStartupScript(Page, typeof(DocSetWelcomePageControl), scriptKey, scriptSource);
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	protected virtual void LogAnalyticsViewEvent()
	{
		try
		{
			SPAnalyticsUsageEntry.LogAnalyticsEvent(1, SPUrlUtility.CombineUrl(base.DocumentSetItem.Web.Url, base.DocumentSetItem.Url));
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(894749u, ULSCat.msoulscat_DLC_DM, ex);
		}
	}
}
