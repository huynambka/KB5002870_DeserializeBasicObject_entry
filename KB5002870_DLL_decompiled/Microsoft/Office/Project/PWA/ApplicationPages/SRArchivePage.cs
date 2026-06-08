using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SRArchivePage : PJWebPage
{
	protected HtmlInputHidden _Operation;

	protected XmlGrid SrSavedResponsesGrid;

	protected HtmlGenericControl idSavedResponses_Container;

	protected HtmlTableCell idSavedResponsesGrid_Container;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.SRArchive;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_SRARCHIVE");
		InitRibbon(RibbonTab.Ribbon_Tabs_SRArchive_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_SRArchive_Home }, null);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.teammembers.js"), false);
		InitSavedResponsesXmlGrid();
		HandlePrintAndExportToExcel();
		AddClientIDReference(_Operation);
		LogUserEngagement("SRArchive");
	}

	private void InitSavedResponsesXmlGrid()
	{
		SrSavedResponsesGrid = new XmlGrid("SrSavedResponsesGrid");
		SrSavedResponsesGrid.Width = new Unit("100%", Thread.CurrentThread.CurrentCulture);
		idSavedResponsesGrid_Container.Controls.Add(SrSavedResponsesGrid);
		StatusReportsDataSet statusReportsDataSet = base.PjContext.PSI.PWAWebService.StatusReportsReadArchivePageData();
		statusReportsDataSet.Relations.Add("FK_Reports_Responses", statusReportsDataSet.Reports.Columns["SR_UID"], statusReportsDataSet.Responses.Columns["SR_UID"]);
		statusReportsDataSet.Responses.Columns.Add("SR_NAME", typeof(string), "Parent(FK_Reports_Responses).SR_NAME");
		if (!((Control)(object)this).Page.IsPostBack)
		{
			SrSavedResponsesGrid.GridStructure = GetSavedResponsesGridStruct();
			SrSavedResponsesGrid.HeaderStyle.Height = new Unit(22);
			SrSavedResponsesGrid.PagerStyle.Mode = PagerMode.NumericPages;
		}
		XmlGridBinding xmlGridBinding = new XmlGridBinding(statusReportsDataSet.Responses, SrSavedResponsesGrid.GridStructure);
		xmlGridBinding.OnCreateGridHeaderRow += b_OnCreateGridHeaderRow;
		SrSavedResponsesGrid.DataSource = xmlGridBinding;
		SrSavedResponsesGrid.AllowSorting = true;
		SrSavedResponsesGrid.AllowPaging = true;
		SrSavedResponsesGrid.PageSize = 14;
		SrSavedResponsesGrid.BackImageUrl = "";
		SrSavedResponsesGrid.DataBind();
	}

	private XmlGridStructure GetSavedResponsesGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridImageColumn xmlGridImageColumn = new XmlGridImageColumn("STATUS_ICON", string.Empty, "SR_RESP_SUBMIT_STATUS", base.PjContext);
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn("SR_NAME", PJUtility.GetLocalizedString("SR_MYSR_REPORT_COLUMN_LBL"), "SR_NAME", editable: false, base.PjContext);
		xmlGridLinkColumn.Url = "javascript:EditResponse();";
		XmlGridDateColumn value = new XmlGridDateColumn("SR_RESP_SUBMIT_DATE", PJUtility.GetLocalizedString("SR_MYSR_SUBMITTED_ON_DATE_COLUMN_LBL"), "SR_RESP_SUBMIT_DATE", editable: false, DateFormatType.ShortDate, base.PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn("SR_RESP_SUBMIT_STATUS", PJUtility.GetLocalizedString("SR_MYSR_STATUS_COLUMN_LBL"), "SR_RESP_SUBMIT_STATUS", editable: false, base.PjContext);
		XmlGridDateColumn value3 = new XmlGridDateColumn("SR_RESP_PERIOD_START_DATE", PJUtility.GetLocalizedString("SR_MYSR_START_DATE_COLUMN_LBL"), "SR_RESP_PERIOD_START_DATE", editable: false, DateFormatType.ShortDate, base.PjContext);
		XmlGridDateColumn value4 = new XmlGridDateColumn("SR_RESP_PERIOD_FINISH_DATE", PJUtility.GetLocalizedString("SR_MYSR_END_DATE_COLUMN_LBL"), "SR_RESP_PERIOD_FINISH_DATE", editable: false, DateFormatType.ShortDate, base.PjContext);
		xmlGridStructure.KeyColumn = "SR_RESP_UID";
		xmlGridStructure.Columns.Add(xmlGridImageColumn);
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.Columns.Add(value3);
		xmlGridStructure.Columns.Add(value4);
		xmlGridStructure.Columns["SR_RESP_SUBMIT_STATUS"].AddTranslation(0, PJUtility.GetLocalizedString("SR_SHARED_INDICATOR_NEW_TEXT"));
		xmlGridStructure.Columns["SR_RESP_SUBMIT_STATUS"].AddTranslation(1, PJUtility.GetLocalizedString("SR_SHARED_INDICATOR_SAVED_TEXT"));
		xmlGridStructure.Columns["SR_RESP_SUBMIT_STATUS"].AddTranslation(2, PJUtility.GetLocalizedString("SR_SHARED_INDICATOR_UPDATED_TEXT"));
		xmlGridStructure.Columns["SR_RESP_SUBMIT_STATUS"].AddTranslation(3, PJUtility.GetLocalizedString("SR_SHARED_INDICATOR_SENT_TEXT"));
		xmlGridStructure.Columns["SR_RESP_SUBMIT_STATUS"].AddTranslation(4, PJUtility.GetLocalizedString("SR_SHARED_INDICATOR_SENT_UPDATED_TEXT"));
		xmlGridStructure.Columns["STATUS_ICON"].AddTranslation(0, PJUtility.PWAImagePath("Sr_New.gif"));
		xmlGridStructure.Columns["STATUS_ICON"].AddTranslation(1, PJUtility.PWAImagePath("Sr_Saved.gif"));
		xmlGridStructure.Columns["STATUS_ICON"].AddTranslation(2, PJUtility.PWAImagePath("Sr_Updated.gif"));
		xmlGridStructure.Columns["STATUS_ICON"].AddTranslation(3, PJUtility.PWAImagePath("Sr_Sent.gif"));
		xmlGridStructure.Columns["STATUS_ICON"].AddTranslation(4, PJUtility.PWAImagePath("Sr_SentUpdated.gif"));
		xmlGridImageColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		xmlGridStructure.AddSortColumn("SR_RESP_SUBMIT_STATUS", ListSortDirection.Ascending);
		xmlGridStructure.ChangelistProps.Add("respUid", "SR_RESP_UID");
		xmlGridStructure.ChangelistProps.Add("srUid", "SR_UID");
		xmlGridStructure.ChangelistProps.Add("finishDate", "SR_RESP_PERIOD_FINISH_DATE");
		xmlGridStructure.ChangelistProps.Add("submitStatus", "SR_RESP_SUBMIT_STATUS");
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.RowCell;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		return xmlGridStructure;
	}

	private void b_OnCreateGridHeaderRow(XmlGridBinding sender, XmlGridBindingEventArgs args)
	{
		if (args.Row["SR_NAME"] != DBNull.Value)
		{
			switch (Convert.ToInt32(args.Row["SR_NAME"], Thread.CurrentThread.CurrentCulture))
			{
			case 0:
				args.Row["SR_NAME"] = PJUtility.GetLocalizedString("SR_ARCHIVE_SUBMIT_STATUS_NEW");
				break;
			case 1:
				args.Row["SR_NAME"] = PJUtility.GetLocalizedString("SR_ARCHIVE_SUBMIT_STATUS_SAVED");
				break;
			case 2:
				args.Row["SR_NAME"] = PJUtility.GetLocalizedString("SR_ARCHIVE_SUBMIT_STATUS_UPDATED");
				break;
			case 3:
				args.Row["SR_NAME"] = PJUtility.GetLocalizedString("SR_ARCHIVE_SUBMIT_STATUS_SENT");
				break;
			case 4:
				args.Row["SR_NAME"] = PJUtility.GetLocalizedString("SR_ARCHIVE_SUBMIT_STATUS_SENT_AND_UPDATED");
				break;
			}
		}
	}

	private void HandlePrintAndExportToExcel()
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			if (_Operation.Value == "Print")
			{
				SrSavedResponsesGrid.GridRendering = new PrintGrid(((Page)(object)this).Title, base.PjContext);
			}
			else if (_Operation.Value == "ExportExcel")
			{
				SrSavedResponsesGrid.GridRendering = new ExportExcel(((Page)(object)this).Title);
			}
		}
	}
}
