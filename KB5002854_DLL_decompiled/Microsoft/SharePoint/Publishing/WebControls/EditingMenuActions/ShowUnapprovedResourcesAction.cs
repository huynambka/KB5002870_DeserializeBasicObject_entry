using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebServices;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ShowUnapprovedResourcesAction : ConsoleAction
{
	[DataContract]
	internal class JsonCheckForDraft
	{
		[DataMember]
		internal string checkForDraftFn;
	}

	private const string ComprehensiveCheckFunctionName = "ComprehensiveElementCheck";

	private const string MainFunctionName = "ShowUnapprovedResourcesPage";

	internal const string MainFunctionNameWithSetTimeout = "ShowUnapprovedResourcesWithTimeout";

	private const string XmlHiddenField = "MSOShowUnapproved_Xml";

	internal const string PreFullReportMarkupFormat = "<a href=\\\"#\\\" onclick=\\\"{0}\\\" title=\\\"{1}\\\">";

	internal const string PreRefreshThisPageMarkupFormat = "<a href=\\\"#\\\" onclick=\\\"{0}\\\">";

	internal const string EndAnchorMarkup = "</a>";

	public override AuthoringStates RequiredStates
	{
		get
		{
			if (SPContext.Current.Web.UIVersion > 3)
			{
				return AuthoringStates.EmptyMask;
			}
			return AuthoringStates.EditingMenuEnabled;
		}
	}

	public override SPBasePermissions UserRights => (SPBasePermissions)1;

	public override string NavigateUrl => "javascript:" + CheckForDraftFunction();

	private static string CurrentFileVersionInScript
	{
		get
		{
			if (ConsoleUtilities.ContextualListItemCached != null)
			{
				string fileUIVersionLabel = ConsoleUtilities.ContextualListItemCached.FileUIVersionLabel;
				if (ConsoleUtilities.ContextualList.EnableVersioning)
				{
					return "var g_PageFileVersionForDisplay = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(fileUIVersionLabel) + "';\n";
				}
				return "var g_PageFileVersionForDisplay = 'none';\n";
			}
			return "var g_PageFileVersionForDisplay = 'none';\n";
		}
	}

	private static string CurrentFileNameInScript
	{
		get
		{
			string result = string.Empty;
			if (ConsoleUtilities.ContextualListItemCached != null)
			{
				result = ConsoleUtilities.ContextualListItemCached.DisplayName;
			}
			return result;
		}
	}

	public ShowUnapprovedResourcesAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentCulture, Resources.GetString("ShowUnapprovedResources"));
	}

	internal string CheckForDraftFunction()
	{
		string format = SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("UnapprovedResourcesExistNoRuntimeStyle"));
		string text = string.Format(CultureInfo.InvariantCulture, "<a href=\\\"#\\\" onclick=\\\"{0}\\\" title=\\\"{1}\\\">", new object[2]
		{
			"javascript:window.top.open('" + SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(SiteAdminUrls.GetUrl(SiteAdminPages.UnapprovedResources))) + "', '_unapprovedResourcesReport', 'height=580,width=540,resizable=yes,status=no,location=no,toolbar=no,menubar=no,directories=no,scrollbars=no');",
			SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetFormattedString("UnpublishedResourcesFullReportToolTip"))
		});
		string text2 = string.Format(CultureInfo.InvariantCulture, "<a href=\\\"#\\\" onclick=\\\"{0}\\\">", new object[1] { "g_bWarnBeforeLeave = false;theForm.submit();" });
		string format2 = SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("UnapprovedResourcesExist"));
		string text3 = string.Format(CultureInfo.InvariantCulture, format2, new object[2] { text, "</a>" });
		string text4 = string.Format(CultureInfo.InvariantCulture, format, text, "</a>", text2, "</a>");
		string text5 = "function ShowUnapprovedResourcesWithTimeout() { if (!browseris.ie6up && g_bResourcesAlreadyChecked) { alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("UnapprovedResourcesExistNoRuntimeStyleAlertMessage")) + "'); return false; } showConsoleMessage(l_ur_plsWait, false);window.setTimeout(\"ShowUnapprovedResourcesPage()\",10); }";
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ShowUnapprovedResourcesAction), "mainURSScript", text5);
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ShowUnapprovedResourcesAction), "unappResStatusString", "l_chkResStatus = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetFormattedString("UnapprovedResourcesCurrentlyCheckingStatus")) + "';\n");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ShowUnapprovedResourcesAction), "unappResPleaseWaitString", "l_ur_plsWait = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetFormattedString("UnapprovedResourcesBeingScanned")) + "';\n");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ShowUnapprovedResourcesAction), "unappResReusableString", "l_ur_rfct = '" + SPHttpUtility.NoEncode("__publishingReusableFragment") + "';\n");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ShowUnapprovedResourcesAction), "unappResWebServiceString", "l_ur_wsurl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(PublishingService.GetWebServiceUrl(ConsoleUtilities.ContextualWeb.Url))) + "';\n");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ShowUnapprovedResourcesAction), "unappResFormNameString", "l_ur_formname = '" + SPHttpUtility.NoEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(Page.Form.Name)) + "';\n");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ShowUnapprovedResourcesAction), "unappResFullReportString", "l_ur_fullreport = \"" + SPHttpUtility.NoEncode(text3) + "\";\n");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ShowUnapprovedResourcesAction), "unappResFullReportNoRsString", "l_ur_fullreportnors = \"" + SPHttpUtility.NoEncode(text4) + "\";\n");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ShowUnapprovedResourcesAction), "unappResNoProblemsString", "l_ur_recsready = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetFormattedString("UnapprovedResourcesDoNotExist")) + "';\n");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ShowUnapprovedResourcesAction), "unappProcessedXml", "var g_ProcessedXml;\n");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ShowUnapprovedResourcesAction), "unappPageNameForDisplay", "var g_PageNameForDisplay = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(CurrentFileNameInScript) + "';\n");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ShowUnapprovedResourcesAction), "unappPageVersionForDisplay", SPHttpUtility.NoEncode(CurrentFileVersionInScript));
		SPPageContentManager.RegisterHiddenField(Page, "MSOShowUnapproved_Xml", string.Empty);
		return "ShowUnapprovedResourcesWithTimeout();HideServerGeneratedMessage()";
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.WikiPageTab" };
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		JsonCheckForDraft jsonCheckForDraft = new JsonCheckForDraft();
		jsonCheckForDraft.checkForDraftFn = CheckForDraftFunction();
		jsonCheckForDraft.OutputJson(Page, "checkForDraft");
	}
}
