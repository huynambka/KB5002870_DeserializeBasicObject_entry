using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class ImportTimesheetPage : PJWebPage
{
	private enum Step
	{
		SelectTimesheet,
		Preview
	}

	protected PWADropdown mnuPeriods;

	protected XmlGrid previewGrid;

	protected PWAButton BtnImportTop;

	protected PWAButton BtnCancelTop;

	protected PWAButton BtnImportBottom;

	protected PWAButton BtnCancelBottom;

	protected PlaceHolder HeaderStatusTxt;

	protected CheckBox cbSubmit;

	protected TextBox txtComments;

	private ImportTimesheetDataSet _ds;

	private TextConverter _textconv;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.Import;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_IMPORT");
		_textconv = new TextConverter(PJContext.Current);
		mnuPeriods.SelectedIndexChanged += mnuPeriods_SelectedIndexChanged;
		if (!((Page)(object)this).IsPostBack)
		{
			TimesheetListDataSet timesheetListDataSet = base.PjContext.PSI.TimeSheetWebService.ReadTimesheetList(base.PjContext.UserGuid, new DateTime(1980, 1, 1), new DateTime(2149, 1, 1), 31);
			if (timesheetListDataSet.Timesheets.Rows.Count == 0)
			{
				mnuPeriods.Enabled = false;
				previewGrid.Enabled = false;
				PWAButton btnImportBottom = BtnImportBottom;
				bool enabled = (BtnImportTop.Enabled = false);
				btnImportBottom.Enabled = enabled;
				cbSubmit.Enabled = false;
				txtComments.Enabled = false;
				AddPageError(PJUtility.GetLocalizedString("SHARED_ERRMSG_NOTIMESHEETDEFINED"));
				return;
			}
			DataView dataView = timesheetListDataSet.DefaultViewManager.CreateDataView(timesheetListDataSet.Timesheets);
			dataView.Sort = "WPRD_START_DATE DESC";
			mnuPeriods.DataSource = dataView;
			mnuPeriods.ItemBound += mnuPeriods_ItemBound;
			mnuPeriods.DataBind();
		}
		AddClientIDReferences();
		LogUserEngagement("ImportTimesheet");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoadComplete(EventArgs e)
	{
		if (!((Page)(object)this).IsPostBack)
		{
			if (mnuPeriods.Items.Count > 0)
			{
				_ds = base.PjContext.PSI.StatusingWebService.ReadImportTimesheetData(new Guid(mnuPeriods.SelectedValue));
			}
			else
			{
				_ds = new ImportTimesheetDataSet();
			}
			((Control)(object)this).ViewState.Add("PreviewDS", _ds);
			InitGridStruct();
		}
		else
		{
			_ds = ((Control)(object)this).ViewState["PreviewDS"] as ImportTimesheetDataSet;
			XmlGridColumn xmlGridColumn = previewGrid.GridStructure.Columns["CurProgress"];
			xmlGridColumn.OnBeforeInitCell += colCurProgress_OnBeforeInitCell;
		}
		PWAButton btnImportBottom = BtnImportBottom;
		bool enabled = (BtnImportTop.Enabled = _ds.Lines.Count > 0);
		btnImportBottom.Enabled = enabled;
		previewGrid.DataSource = _ds;
		previewGrid.AllowPaging = true;
		previewGrid.AllowSorting = true;
		previewGrid.DataBind();
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(mnuPeriods);
		AddClientIDReference(BtnImportTop);
		AddClientIDReference(BtnCancelTop);
		AddClientIDReference(BtnImportBottom);
		AddClientIDReference(BtnCancelBottom);
		AddClientIDReference(cbSubmit);
		AddClientIDReference(txtComments);
	}

	private void InitGridStruct()
	{
		previewGrid.GridStructure = new XmlGridStructure();
		previewGrid.GridStructure.KeyColumn = "TS_LINE_UID";
		previewGrid.GridStructure.SelectionType = XmlGridSelection.None;
		previewGrid.GridStructure.GroupDisplayColumn = "Title";
		previewGrid.GridStructure.AddGroupColumn("PROJ_NAME", ListSortDirection.Ascending);
		previewGrid.GridStructure.AddSortColumn("TASK_NAME", ListSortDirection.Ascending);
		XmlGridTextColumn value = new XmlGridTextColumn("Title", PJUtility.GetLocalizedString("STATUSING_IMPORT_GRID_TASKNAME"), "TASK_NAME", editable: false, base.PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn("Class", PJUtility.GetLocalizedString("STATUSING_IMPORT_GRID_CLASSNAME"), "TS_LINE_CLASS_NAME", editable: false, base.PjContext);
		XmlGridNumericColumn xmlGridNumericColumn = new XmlGridNumericColumn("CurProgress", PJUtility.GetLocalizedString("STATUSING_IMPORT_GRID_CURRENTPROGRESS"), "ASSN_ACT_WORK", editable: false, ConversionType.Work, DurationFormatType.Invalid, WorkFormatType.Hours, base.PjContext);
		XmlGridNumericColumn value3 = new XmlGridNumericColumn("TimesheetHours", PJUtility.GetLocalizedString("STATUSING_IMPORT_GRID_DATAFROMTIMESHEET"), "TS_LINE_ACT_SUM_VALUE", editable: false, ConversionType.Work, DurationFormatType.Invalid, WorkFormatType.Hours, base.PjContext);
		xmlGridNumericColumn.OnBeforeInitCell += colCurProgress_OnBeforeInitCell;
		previewGrid.GridStructure.Columns.Add(value);
		previewGrid.GridStructure.Columns.Add(value2);
		previewGrid.GridStructure.Columns.Add(xmlGridNumericColumn);
		previewGrid.GridStructure.Columns.Add(value3);
	}

	private void mnuPeriods_SelectedIndexChanged(PWADropdown sender, PWADropdownEventArgs args)
	{
		_ds = base.PjContext.PSI.StatusingWebService.ReadImportTimesheetData(new Guid(sender.SelectedValue));
		((Control)(object)this).ViewState["PreviewDS"] = _ds;
	}

	private void mnuPeriods_ItemBound(PWADropdown sender, PWADropdownEventArgs args)
	{
		string propertyValue = DataBinder.GetPropertyValue(args.DataItem, "TS_NAME", null);
		DateTime dateTime = base.PjTextConverter.Date.Parse(DataBinder.GetPropertyValue(args.DataItem, "WPRD_START_DATE", null));
		DateTime dateTime2 = base.PjTextConverter.Date.Parse(DataBinder.GetPropertyValue(args.DataItem, "WPRD_FINISH_DATE", null));
		args.Item.Value = DataBinder.GetPropertyValue(args.DataItem, "WPRD_UID", null);
		args.Item.Text = PJUtility.GetLocalizedString("STATUSING_IMPORT_DROPDOWN_OPTION_TEXT", propertyValue, _textconv.Date.ToString(dateTime, DateFormatType.ShortDate), _textconv.Date.ToString(dateTime2, DateFormatType.ShortDate));
		DateTime currentLocalDateTime = PJUtility.GetCurrentLocalDateTime();
		args.Item.Selected = dateTime <= currentLocalDateTime && dateTime2 >= currentLocalDateTime;
	}

	protected void ActionBtn_Click(object sender, CommandEventArgs args)
	{
		if (sender == null)
		{
			throw new ArgumentNullException("sender");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		if (args.CommandName == "Cancel")
		{
			LeavePage();
		}
		if (!(args.CommandName == "Import") || mnuPeriods.Items.Count <= 0)
		{
			return;
		}
		base.PjContext.TryPSITag(1853010u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			psi.StatusingWebService.ImportTimesheet(new Guid(mnuPeriods.SelectedValue));
			if (cbSubmit.Checked)
			{
				DoSubmit();
			}
			LeavePage();
		}, delegate(PSI psi, PSClientError err)
		{
			SetPageErrorHeader(PJUtility.GetLocalizedString("STATUSING_IMPORT_CANNOT_SAVE_ERR"));
			AddPageError(err);
		}, () => false);
	}

	private void DoSubmit()
	{
		_ds = ((Control)(object)this).ViewState["PreviewDS"] as ImportTimesheetDataSet;
		if (_ds == null || _ds.Lines.Count <= 0)
		{
			return;
		}
		List<Guid> list = new List<Guid>(_ds.Lines.Count);
		foreach (ImportTimesheetDataSet.LinesRow line in _ds.Lines)
		{
			list.Add(line.ASSN_UID);
		}
		base.PjContext.PSI.StatusingWebService.SubmitStatus(list.ToArray(), txtComments.Text);
	}

	private static void colCurProgress_OnBeforeInitCell(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		if (!args.Row.IsGroupHeader)
		{
			string innerText = string.Empty;
			HtmlAnchor htmlAnchor = new HtmlAnchor();
			args.Cell.Controls.Add(htmlAnchor);
			if ((Guid)args.Row["TS_LINE_CLASS_UID"] == TimesheetConst.const_StandardLineClassGuid)
			{
				string text = sender.TextConv.ToString(ConversionType.Work, args.Row["ASSN_ACT_WORK"]);
				string text2 = sender.TextConv.ToString(ConversionType.Work, args.Row["ASSN_WORK"]);
				string text3 = ((!((double)args.Row["ASSN_WORK"] > 0.0)) ? sender.TextConv.Percent.ToString(0) : sender.TextConv.Percent.ToString(Convert.ToInt16((double)args.Row["ASSN_ACT_WORK"] / (double)args.Row["ASSN_WORK"] * 100.0)));
				innerText = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("STATUSING_IMPORT_CURRENT_PROGRESS_CELL_TEXT", text, text2, text3));
			}
			htmlAnchor.InnerText = innerText;
			htmlAnchor.Attributes.Add("tabindex", "0");
			htmlAnchor.Attributes.Add("hidefocus", "true");
			htmlAnchor.EnableViewState = false;
			args.Cancel = true;
		}
	}
}
