using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SRMiscPage : PJWebPage
{
	protected HtmlInputHidden _Operation;

	protected XmlGrid idGrid;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.SRMisc;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_SRMISC");
		InitRibbon(RibbonTab.Ribbon_Tabs_SRMisc_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_SRMisc_Home }, null);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.teammembers.js"), false);
		InitGrid();
		HandlePrintAndExportToExcel();
		AddClientIDReference(_Operation);
		LogUserEngagement("SRMisc");
	}

	private void InitGrid()
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idGrid.GridStructure = InitGridStructure();
			idGrid.HeaderStyle.Height = new Unit(22);
			idGrid.PagerStyle.Mode = PagerMode.NumericPages;
		}
		idGrid.DataSource = base.PjContext.PSI.PWAWebService.StatusReportsReadMiscResponses().Tables[0];
		idGrid.AllowSorting = true;
		idGrid.AllowPaging = true;
		idGrid.PageSize = 14;
		idGrid.BackImageUrl = "";
		idGrid.DataBind();
	}

	private XmlGridStructure InitGridStructure()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn("SR_NAME", PJUtility.GetLocalizedString("SR_MYSR_REPORT_COLUMN_LBL"), "SR_NAME", editable: false, base.PjContext);
		XmlGridTextColumn value = new XmlGridTextColumn("RES_NAME", PJUtility.GetLocalizedString("SR_FROM_COLUMN_LBL"), "RES_NAME", editable: false, base.PjContext);
		XmlGridImageColumn xmlGridImageColumn = new XmlGridImageColumn("STATUS_ICON", PJUtility.GetLocalizedString("SR_MYSR_STATUS_COLUMN_LBL"), "SR_RESP_SUBMIT_STATUS", base.PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn("SR_RESP_SUBMIT_STATUS", PJUtility.GetLocalizedString("SR_MYSR_STATUS_COLUMN_LBL"), "SR_RESP_SUBMIT_STATUS", editable: false, base.PjContext);
		XmlGridDateColumn value3 = new XmlGridDateColumn("SR_RESP_SUBMIT_DATE", PJUtility.GetLocalizedString("SR_SUBMIT_DATE_COLUMN_LBL"), "SR_RESP_SUBMIT_DATE", editable: false, DateFormatType.ShortDate, base.PjContext);
		XmlGridDateColumn value4 = new XmlGridDateColumn("SR_RESP_PERIOD_START_DATE", PJUtility.GetLocalizedString("SR_MYSR_START_DATE_COLUMN_LBL"), "SR_RESP_PERIOD_START_DATE", editable: false, DateFormatType.ShortDate, base.PjContext);
		XmlGridDateColumn value5 = new XmlGridDateColumn("SR_RESP_PERIOD_FINISH_DATE", PJUtility.GetLocalizedString("SR_MYSR_END_DATE_COLUMN_LBL"), "SR_RESP_PERIOD_FINISH_DATE", editable: false, DateFormatType.ShortDate, base.PjContext);
		xmlGridStructure.KeyColumn = "SR_RESP_UID";
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(xmlGridImageColumn);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.Columns.Add(value3);
		xmlGridStructure.Columns.Add(value4);
		xmlGridStructure.Columns.Add(value5);
		xmlGridStructure.Columns["STATUS_ICON"].AddTranslation(0, PJUtility.PWAImagePath("Sr_New.gif"));
		xmlGridStructure.Columns["STATUS_ICON"].AddTranslation(1, PJUtility.PWAImagePath("Sr_Saved.gif"));
		xmlGridStructure.Columns["STATUS_ICON"].AddTranslation(2, PJUtility.PWAImagePath("Sr_Updated.gif"));
		xmlGridStructure.Columns["STATUS_ICON"].AddTranslation(3, PJUtility.PWAImagePath("Sr_Sent.gif"));
		xmlGridStructure.Columns["STATUS_ICON"].AddTranslation(4, PJUtility.PWAImagePath("Sr_SentUpdated.gif"));
		xmlGridImageColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		xmlGridStructure.Columns["SR_RESP_SUBMIT_STATUS"].AddTranslation(0, PJUtility.GetLocalizedString("SR_SHARED_INDICATOR_NEW_TEXT"));
		xmlGridStructure.Columns["SR_RESP_SUBMIT_STATUS"].AddTranslation(1, PJUtility.GetLocalizedString("SR_SHARED_INDICATOR_SAVED_TEXT"));
		xmlGridStructure.Columns["SR_RESP_SUBMIT_STATUS"].AddTranslation(2, PJUtility.GetLocalizedString("SR_SHARED_INDICATOR_UPDATED_TEXT"));
		xmlGridStructure.Columns["SR_RESP_SUBMIT_STATUS"].AddTranslation(3, PJUtility.GetLocalizedString("SR_SHARED_INDICATOR_SENT_TEXT"));
		xmlGridStructure.Columns["SR_RESP_SUBMIT_STATUS"].AddTranslation(4, PJUtility.GetLocalizedString("SR_SHARED_INDICATOR_SENT_UPDATED_TEXT"));
		xmlGridStructure.AddSortColumn("SR_RESP_SUBMIT_DATE", ListSortDirection.Ascending);
		xmlGridLinkColumn.Url = "javascript:ViewReport('{0}')";
		xmlGridLinkColumn.Tooltip = PJUtility.FormatString(PJUtility.GetLocalizedString("SR_MYSR_OPEN_ALT"), "{1}");
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.RowCell;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		return xmlGridStructure;
	}

	private void HandlePrintAndExportToExcel()
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			if (_Operation.Value == "Print")
			{
				idGrid.GridRendering = new PrintGrid(((Page)(object)this).Title, base.PjContext);
			}
			else if (_Operation.Value == "ExportExcel")
			{
				idGrid.GridRendering = new ExportExcel(((Page)(object)this).Title);
			}
		}
	}
}
