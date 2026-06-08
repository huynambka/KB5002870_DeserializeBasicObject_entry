using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class TimePeriodPage : PJWebPage
{
	private TimePeriodDataSet _ds;

	private bool bSaveStage;

	protected HtmlInputButton idCreateBulk;

	protected HtmlInputButton idSaveBtnTop;

	protected HtmlInputButton idCancelBtnTop;

	protected HtmlInputButton idSaveBtnBottom;

	protected HtmlInputButton idCancelBtnBottom;

	protected XmlGrid idGrid;

	protected Label idError;

	protected Label idNameSample;

	protected TextBox idBulkNum;

	protected TextConvBox idBulkStartDate;

	protected TextBox idBulkLength;

	protected TextBox idNamePrefix;

	protected TextBox idNameSeq;

	protected TextBox idNameSuffix;

	protected Toolbar idToolbar;

	protected ToolbarButton idBtnInsertBefore;

	protected ToolbarButton idBtnInsertAfter;

	protected ToolbarButton idBtnDelete;

	protected bool _pwaDataDirty;

	protected HtmlInputHidden _savedDataset;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.TimePeriod;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_TIMEPERIOD");
		InitializeToolbar();
		idBulkStartDate.TextConv.Date.ConstrainToProjectRange = false;
		string text = ((Page)(object)this).Request.Form.Get("action");
		if (!string.IsNullOrEmpty(text))
		{
			bSaveStage = text.Equals("Save", StringComparison.OrdinalIgnoreCase);
			if (bSaveStage)
			{
				_savedDataset.Value = ((Page)(object)this).Request.Form.Get("changes");
			}
		}
		LoadData();
		if (!string.IsNullOrEmpty(_savedDataset.Value))
		{
			TimePeriodDataSet timePeriodDataSet = new TimePeriodDataSet();
			timePeriodDataSet.ReadXml(new StringReader(PJUtility.PJUnescape(_savedDataset.Value)));
			_ds.Merge(timePeriodDataSet);
		}
		DateTime dateTime = PJUtility.GetCurrentLocalDateTime();
		for (int i = 0; i < _ds.TimePeriods.Count; i++)
		{
			dateTime = _ds.TimePeriods[i].WPRD_FINISH_DATE.Date.AddDays(1.0);
		}
		idBulkStartDate.DataType = ConversionType.Date;
		idBulkStartDate.DataSource = dateTime;
		idGrid.GridStructure = GetGridStruct();
		idGrid.HeaderStyle.Height = new Unit(22);
		idGrid.AllowSorting = false;
		idGrid.AllowPaging = false;
		idGrid.DataSource = _ds;
		idGrid.ValidateChangeList();
		AddClientIDReferences();
		LogUserEngagement("TimePeriod");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idCreateBulk);
		AddClientIDReference(idSaveBtnTop);
		AddClientIDReference(idCancelBtnTop);
		AddClientIDReference(idSaveBtnBottom);
		AddClientIDReference(idCancelBtnBottom);
		AddClientIDReference(idBulkStartDate);
		AddClientIDReference(idBulkLength);
		AddClientIDReference(idNameSample);
		AddClientIDReference(idNamePrefix);
		AddClientIDReference(idNameSuffix);
		AddClientIDReference(idNameSeq);
		AddClientIDReference(idError);
		AddClientIDReference(idBulkNum);
	}

	protected void LoadData()
	{
		base.PjContext.TryPSITag(914524u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			_ds = psi.AdminWebService.ReadPeriods(TimesheetEnum.PeriodState.All);
			_ds.TimePeriods.Columns["TReadOnly"].DefaultValue = 0;
			for (int i = 0; i < _ds.TimePeriods.Count; i++)
			{
				DateTime wPRD_FINISH_DATE = _ds.TimePeriods[i].WPRD_FINISH_DATE;
				_ds.TimePeriods[i].WPRD_FINISH_DATE = new DateTime(wPRD_FINISH_DATE.Year, wPRD_FINISH_DATE.Month, wPRD_FINISH_DATE.Day, 23, 0, 0);
			}
		}, delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
		}, () => false);
		_ds.AcceptChanges();
	}

	protected void SaveBtn_OnClick(object sender, EventArgs e)
	{
		if (!idGrid.HasErrors)
		{
			List<Guid> list = new List<Guid>();
			TimePeriodDataSet.TimePeriodsDataTable timePeriods = _ds.TimePeriods;
			for (int i = 0; i < timePeriods.Count; i++)
			{
				if (timePeriods[i].RowState == DataRowState.Modified && (int)timePeriods[i]["TReadOnly"] != 0 && (byte)timePeriods[i]["WPRD_STATE_ENUM", DataRowVersion.Current] == 1 && (byte)timePeriods[i]["WPRD_STATE_ENUM", DataRowVersion.Original] == 0)
				{
					list.Add((Guid)timePeriods[i]["WPRD_UID"]);
				}
			}
			if (list.Count != 0)
			{
				SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(TimePeriodPage), "post", $"\r\n                              var timePeriodForm = document.createElement(\"form\");\r\n                              timePeriodForm.setAttribute(\"method\",\"post\");\r\n                              timePeriodForm.setAttribute(\"action\", PJ_GetPWAPageUrl('Admin/PeriodCloseConfirmation.aspx', '{PJUtility.GetPWASiteUrl(PJContext.Current.HttpContext)}'));\r\n\r\n                              var selectedUids = document.createElement(\"INPUT\");\r\n                              selectedUids.name = 'selectedUids';\r\n                              selectedUids.value = '{PSDBUtility.GuidListToCommaDelimitedString(list)}';\r\n                              selectedUids.style.display = 'none';\r\n\r\n                              var changes = document.createElement(\"INPUT\");\r\n                              changes.name = 'changes';\r\n                              changes.value = '{PJUtility.PJEscape(_ds.GetChanges().GetXml())}';\r\n                              changes.style.display = 'none';\r\n\r\n                              timePeriodForm.appendChild(selectedUids);\r\n                              timePeriodForm.appendChild(changes);\r\n                              document.body.appendChild(timePeriodForm);\r\n                              timePeriodForm.submit();");
			}
			else
			{
				SaveData(validateOnly: false);
			}
		}
		else
		{
			AddPageError(GetLocalizedString("ADMIN_TIMEPERIOD_ERROR_GENERAL"));
		}
	}

	protected bool SaveData(bool validateOnly)
	{
		TimePeriodDataSet dsDelta = (TimePeriodDataSet)_ds.GetChanges();
		if (dsDelta != null)
		{
			bool noErr = false;
			base.PjContext.TryPSITag(914525u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				psi.AdminWebService.UpdateReportingPeriods(dsDelta, validateOnly);
				noErr = true;
			}, delegate(PSI psi, PSClientError errors)
			{
				if (errors.HasDataSetErrors)
				{
					AddDataSetErrorsToPage(dsDelta, errors);
				}
				else
				{
					AddPageError(GetLocalizedString("ADMIN_TIMEPERIOD_ERROR_GENERAL"));
				}
			}, () => false);
			if (!noErr)
			{
				return false;
			}
		}
		if (!validateOnly)
		{
			base.PjContext.RedirectPWAPage("Admin/Admin.aspx");
		}
		return true;
	}

	private void AddDataSetErrorsToPage(TimePeriodDataSet dsDelta, PSClientError errors)
	{
		List<PSErrorInfo[]> errInfoList = new List<PSErrorInfo[]>();
		DataSet errorDataSet = errors.GetErrorDataSet("TimePeriodDataSet", out errInfoList);
		foreach (DataRow row in errorDataSet.Tables[0].Rows)
		{
			PSErrorInfo[] array = errInfoList[(int)row["ErrorIndex"]];
			for (int i = 0; i < array.Length; i++)
			{
				AddPageError(LookupErrorStringForDataRow(dsDelta, row, array[i]));
			}
		}
	}

	private string LookupErrorStringForDataRow(TimePeriodDataSet dsDelta, DataRow row, PSErrorInfo error)
	{
		if (error.ErrId == PSErrorID.TimesheetIncorrectPeriod || error.ErrId == PSErrorID.GeneralDuplicatedNames)
		{
			return PJUtility.FormatString(GetLocalizedString("ADMIN_TIMEPERIOD_ERROR_CONFLICT"), HttpUtility.HtmlEncode(LookupColumnValueForErrorAttribute(dsDelta, row, error)));
		}
		if (error.ErrId == PSErrorID.GeneralInvalidColumnValue)
		{
			return PJUtility.FormatString(GetLocalizedString("ADMIN_TIMEPERIOD_ERROR_INVALID_DATE"), HttpUtility.HtmlEncode(LookupColumnValueForErrorAttribute(dsDelta, row, error)));
		}
		return GetLocalizedString("ADMIN_TIMEPERIOD_ERROR_GENERAL");
	}

	private string LookupColumnValueForErrorAttribute(TimePeriodDataSet dsDelta, DataRow row, PSErrorInfo error)
	{
		string text = error.ErrorAttributes[0];
		DataTable dataTable = dsDelta.Tables[row.Table.TableName];
		if (dataTable.Columns.Contains(text))
		{
			Guid guid = (Guid)row[0];
			foreach (DataRow row2 in dataTable.Rows)
			{
				if (guid == (Guid)row2[dataTable.PrimaryKey[0]])
				{
					object obj = row2[text];
					if (DBNull.Value != obj)
					{
						return obj.ToString();
					}
				}
			}
		}
		return text;
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (idGrid != null && idGrid.DataSource != null)
		{
			idGrid.DataBind();
		}
		if (bSaveStage)
		{
			SaveData(validateOnly: false);
		}
		_pwaDataDirty = false;
		if (_ds != null && _ds.HasChanges())
		{
			_pwaDataDirty = true;
		}
	}

	private void InitializeToolbar()
	{
		idToolbar.PjContext = base.PjContext;
		idBtnInsertBefore = new ToolbarButton("idBtnInsertBefore", PJUtility.GetLocalizedString("ADMIN_TIMEPERIOD_SECTION3_BUTTON_BEFORE_TEXT"), PJUtility.GetLocalizedString("ADMIN_TIMEPERIOD_SECTION3_BUTTON_BEFORE_ALT"), "-", PJUtility.PWAImagePath("InsertB.gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		idBtnInsertAfter = new ToolbarButton("idBtnInsertAfter", PJUtility.GetLocalizedString("ADMIN_TIMEPERIOD_SECTION3_BUTTON_AFTER_TEXT"), PJUtility.GetLocalizedString("ADMIN_TIMEPERIOD_SECTION3_BUTTON_AFTER_ALT"), "=", PJUtility.PWAImagePath("InsertA.gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		idBtnDelete = new ToolbarButton("idBtnDelete", PJUtility.GetLocalizedString("ADMIN_TIMEPERIOD_SECTION3_BUTTON_DELETE_TEXT"), PJUtility.GetLocalizedString("ADMIN_TIMEPERIOD_SECTION3_BUTTON_DELETE_ALT"), "X", PJUtility.PWAImagePath("Delete.gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		idBtnInsertBefore.OnClientClick = "InsertRow(1)";
		idBtnInsertAfter.OnClientClick = "InsertRow(0)";
		idBtnDelete.OnClientClick = "DeleteRows()";
		idToolbar.Add(idBtnInsertBefore);
		idToolbar.Add(idBtnInsertAfter);
		idToolbar.Add(idBtnDelete);
		AddClientIDReference(idToolbar);
	}

	protected void BulkBtn_OnClick(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid)
		{
			string text = idNamePrefix.Text;
			string text2 = idNameSuffix.Text;
			int num = int.Parse(idBulkNum.Text, Thread.CurrentThread.CurrentCulture);
			DateTime dateTime = (DateTime)idBulkStartDate.DataSource;
			dateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0, 0);
			int num2 = int.Parse(idBulkLength.Text, Thread.CurrentThread.CurrentCulture);
			int num3 = int.Parse(idNameSeq.Text, Thread.CurrentThread.CurrentCulture);
			TimePeriodDataSet.TimePeriodsDataTable timePeriods = _ds.TimePeriods;
			for (int i = 0; i < num && i < 1000; i++)
			{
				TimePeriodDataSet.TimePeriodsRow timePeriodsRow = timePeriods.NewTimePeriodsRow();
				timePeriodsRow.WPRD_UID = PSUtility.NewSequentialUid();
				timePeriodsRow.WPRD_NAME = (text + num3.ToString(CultureInfo.InvariantCulture) + text2).Trim();
				timePeriodsRow.WPRD_STATE_ENUM = 0;
				timePeriodsRow.WPRD_START_DATE = dateTime;
				DateTime dateTime2 = dateTime.AddDays(num2 - 1);
				dateTime2 = new DateTime(dateTime2.Year, dateTime2.Month, dateTime2.Day, 23, 59, 0, 0);
				timePeriodsRow["WPRD_FINISH_DATE"] = dateTime2;
				dateTime = dateTime.AddDays(num2);
				num3++;
				timePeriods.AddTimePeriodsRow(timePeriodsRow);
			}
			idNameSeq.Text = num3.ToString(Thread.CurrentThread.CurrentCulture);
			idBulkStartDate.DataType = ConversionType.Date;
			idBulkStartDate.DataSource = dateTime;
			idGrid.DataSource = _ds;
			_savedDataset.Value = PJUtility.PJEscape(_ds.GetChanges().GetXml());
		}
	}

	private XmlGridStructure GetGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridDropdownKey xmlGridDropdownKey = new XmlGridDropdownKey("State");
		xmlGridDropdownKey.Add("0", GetLocalizedString("ADMIN_TIMEPERIOD_GRID_STATUS_OPEN"));
		xmlGridDropdownKey.Add("1", GetLocalizedString("ADMIN_TIMEPERIOD_GRID_STATUS_CLOSED"));
		xmlGridStructure.AddDropdown(xmlGridDropdownKey);
		xmlGridStructure.KeyColumn = "WPRD_UID";
		XmlGridDateColumn xmlGridDateColumn = new XmlGridDateColumn("WPRD_START_DATE", GetLocalizedString("ADMIN_TIMEPERIOD_SECTION3_GRID_COLUMN_START"), "WPRD_START_DATE", editable: true, DateFormatType.ShortDate, base.PjContext);
		XmlGridDateColumn xmlGridDateColumn2 = new XmlGridDateColumn("WPRD_FINISH_DATE", GetLocalizedString("ADMIN_TIMEPERIOD_SECTION3_GRID_COLUMN_END"), "WPRD_FINISH_DATE", editable: true, DateFormatType.ShortDate, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("WPRD_NAME", GetLocalizedString("ADMIN_TIMEPERIOD_SECTION3_GRID_COLUMN_NAME"), "WPRD_NAME", editable: true, base.PjContext);
		XmlGridDropdownColumn xmlGridDropdownColumn = new XmlGridDropdownColumn("WPRD_STATE_ENUM", GetLocalizedString("ADMIN_TIMEPERIOD_SECTION3_GRID_COLUMN_STATUS"), "WPRD_STATE_ENUM", editable: true, xmlGridDropdownKey, base.PjContext);
		xmlGridTextColumn.SuperEditable = true;
		xmlGridDropdownColumn.SuperEditable = true;
		xmlGridStructure.ReadOnlyColumn = "TReadOnly";
		xmlGridStructure.ReadOnlyValue = 1;
		xmlGridTextColumn.OnBeforeInitCell += ColNameInitCell;
		xmlGridDateColumn.TextConv.Date.ConstrainToProjectRange = false;
		xmlGridDateColumn.ValidationRules.MaxDate = DateTime.MaxValue;
		xmlGridDateColumn.ValidationRules.MinDate = DateTime.MinValue;
		xmlGridDropdownColumn.DefaultValue = "0";
		xmlGridDateColumn2.TextConv.Date.ConstrainToProjectRange = false;
		xmlGridDateColumn2.ValidationRules.MaxDate = DateTime.MaxValue;
		xmlGridDateColumn2.ValidationRules.MinDate = DateTime.MinValue;
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(xmlGridDateColumn);
		xmlGridStructure.Columns.Add(xmlGridDateColumn2);
		xmlGridStructure.Columns.Add(xmlGridDropdownColumn);
		xmlGridStructure.ClientValidation = true;
		xmlGridStructure.SelectionType = XmlGridSelection.RowCell;
		xmlGridStructure.AllowRowInsert = true;
		xmlGridStructure.AllowRowDelete = true;
		xmlGridStructure.AllowMultiSelect = true;
		xmlGridStructure.AddSortColumn("WPRD_START_DATE", ListSortDirection.Ascending);
		xmlGridTextColumn.ValidationRules.AllowNull = false;
		xmlGridDateColumn.ValidationRules.AllowNull = false;
		xmlGridDateColumn2.ValidationRules.AllowNull = false;
		xmlGridStructure.ReadOnlyColumn = "TReadOnly";
		xmlGridStructure.ReadOnlyValue = 1;
		return xmlGridStructure;
	}

	private static void ColNameInitCell(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		args.Cell.Attributes.Add("TReadOnly", args.Row.ReadOnly ? "1" : "0");
	}

	protected override string ProcessCallback(string arg)
	{
		PJServerCallBack pJServerCallBack = new TimesheetCallBack();
		return pJServerCallBack.ProcessCallBack(arg);
	}
}
