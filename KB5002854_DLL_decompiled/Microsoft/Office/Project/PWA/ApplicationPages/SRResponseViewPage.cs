using System;
using System.Data;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SRResponseViewPage : PJWebPage
{
	protected string g_html = string.Empty;

	protected PageProperty idPageProperty;

	protected Toolbar idToolbar;

	protected HyperLink idSRHomeLink;

	protected TextConverter _tc;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.SRResponseView;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		_tc = new TextConverter(base.PjContext);
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_SRRESPONSEVIEW");
		idPageProperty.Title = PJUtility.FormatString(PJUtility.GetLocalizedString("SR_RESPONSE_VIEW_PAGE_TITLE"), base.PjContext.Request["SrName"]);
		InitToolbar();
		idSRHomeLink.Text = PJUtility.FormatString(PJUtility.GetLocalizedString("SR_TEAM_GO_BACK_LINK_TEXT"), PJUtility.GetLocalizedString("SHELL_SR"));
		GenerateMergedReport();
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("SRResponseView");
	}

	protected void InitToolbar()
	{
		ToolbarButton toolbarButton = new ToolbarButton("idExport2Word", PJUtility.GetLocalizedString("PWA_PRINT_BTN_EXPORT_WORD_LBL"), PJUtility.GetLocalizedString("PWA_PRINT_BTN_EXPORT_WORD_ALT"), "$", PJUtility.PWAImagePath("Sr_ExportWord.gif"), PJUtility.GetLocalizedString("PWA_PRINT_BTN_EXPORT_WORD_ALT"), null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None, isReadOnlySafe: true);
		toolbarButton.OnClientClick = "Export2Word()";
		idToolbar.PjContext = base.PjContext;
		idToolbar.Add(toolbarButton);
	}

	protected void GenerateMergedReport()
	{
		string csvRespUid = base.PjContext.Request.Form["CsvRespUid"];
		int num = int.Parse(base.PjContext.Request.Form["MergeBy"], Thread.CurrentThread.CurrentCulture);
		string text = string.Empty;
		string text2 = string.Empty;
		DateTime dateTime = new DateTime(0L);
		DataTable dataTable = base.PjContext.PSI.PWAWebService.StatusReportsReadMergedResponses(csvRespUid).Tables[0];
		string sort = ((num == 0) ? "SR_SECTION_INDEX,SR_SECTION_NAME,RES_NAME,SR_RESP_PERIOD_FINISH_DATE" : "SR_SECTION_INDEX,SR_SECTION_NAME,SR_RESP_PERIOD_FINISH_DATE,RES_NAME");
		DataRow[] array = dataTable.Select(string.Empty, sort);
		DataRow[] array2 = array;
		foreach (DataRow row in array2)
		{
			string text3 = HttpUtility.HtmlEncode(PSDataTable.GetColumnAsString(row, "SR_SECTION_NAME"));
			string columnAsString = PSDataTable.GetColumnAsString(row, "SR_SECTION_TEXT");
			string text4 = HttpUtility.HtmlEncode(PSDataTable.GetColumnAsString(row, "RES_NAME"));
			DateTime columnAsDateTime = PSDataTable.GetColumnAsDateTime(row, "SR_RESP_PERIOD_FINISH_DATE");
			string text5 = string.Format(PJUtility.GetLocalizedString("SR_RESPONSE_DUE_DATE"), _tc.Date.ToString(columnAsDateTime, DateFormatType.ShortDate));
			if (text3 != text)
			{
				SRUtil.WriteHtml(ref g_html, PJUtility.FormatString("<br /><h2>{0}</h2>", text3));
				text = text3;
				text2 = string.Empty;
				dateTime = new DateTime(0L);
			}
			SRUtil.WriteHtml(ref g_html, "<br />");
			if (num == 0)
			{
				if (text4 != text2)
				{
					SRUtil.WriteHtml(ref g_html, PJUtility.FormatString("<h3 class=\"ms-accentText\">{0}</h3>", text4));
					text2 = text4;
					dateTime = new DateTime(0L);
				}
				if (columnAsDateTime != dateTime)
				{
					SRUtil.WriteHtml(ref g_html, SRUtil.WrapInDiv(text5, "ms-textXSmall"));
					dateTime = columnAsDateTime;
				}
			}
			else
			{
				if (columnAsDateTime != dateTime)
				{
					SRUtil.WriteHtml(ref g_html, PJUtility.FormatString("<h3 class=\"ms-accentText\">{0}</h3>", text5));
					dateTime = columnAsDateTime;
					text2 = string.Empty;
				}
				if (text4 != text2)
				{
					SRUtil.WriteHtml(ref g_html, SRUtil.WrapInDiv(text4, "ms-textXSmall"));
					text2 = text4;
				}
			}
			SRUtil.WriteHtml(ref g_html, PJUtility.FormatString("<div>{0}</div>", columnAsString));
		}
	}
}
