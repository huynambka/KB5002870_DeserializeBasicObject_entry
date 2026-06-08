using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.ClientOM;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class CubeGenAdminPage : PJWebPage
{
	protected enum PageActions
	{
		PGAddCube,
		PGEdit,
		PGCopy
	}

	protected const string DepartmentValSuffix = "CF_VAL_";

	protected const string ProjectDepartments = "ProjectDepartments";

	protected const string ResourceDepartments = "ResourceDepartments";

	protected Label lblCubeStatus;

	protected Label lblServerTime;

	protected RadioButton rbDateRange1;

	protected RadioButton rbDateRange2;

	protected RadioButton rbDateRange3;

	protected CheckBox rbUpdateFreq1;

	protected TextBox tbExtranetAddress;

	protected TextBox tbASDBDescription;

	protected TextBox tbDbName;

	protected TextBox tbServerName;

	protected TextBox tbPast;

	protected TextBox tbNext;

	protected TextBox tbFreqNumber;

	protected ListBox lbFreqUnit;

	protected TextBox tbUpdateStartDate;

	protected ListBox lbStartTimeSel;

	protected Label lblUpdateOnDemandFailedStatus;

	protected ListBox lbPast;

	protected ListBox lbNext;

	protected TextBox tbFromDate;

	protected TextBox tbToDate;

	protected CheckBox updateAfterFailure;

	protected RequiredFieldValidator pastDateRequiredValidator;

	protected RangeValidator pastDateRangeValidator;

	protected RequiredFieldValidator futureDateRequiredValidator;

	protected RangeValidator futureDateRangeValidator;

	protected RequiredFieldValidator fromDateRequiredValidator;

	protected CompareValidator fromDateRangeValidator;

	protected RequiredFieldValidator toDateRequiredValidator;

	protected CompareValidator toDateRangeValidator;

	protected CompareValidator fromDateBeforeToDateValidator;

	protected RequiredFieldValidator frequencyRequiredValidator;

	protected RangeValidator frequencyRangeValidator;

	protected RequiredFieldValidator updateDateRequiredValidator;

	protected CompareValidator updateDateRangeValidator;

	protected PWAButton saveButton;

	protected PWAButton cancelButton;

	protected Guid olapDatabaseUID;

	protected Guid cubeSettingOriginalGuid;

	protected string initialMessage;

	protected string redirectTarget;

	protected PageActions curAction;

	protected bool IsEnabled;

	protected bool IsDefault;

	protected TreePickerDropper ResourceDepartmentTreePicker;

	protected TreePickerDropper ProjectDepartmentTreePicker;

	protected CubeSettingsDataSet.DepartmentsDataTable cubeDepartmentTable;

	protected bool IsInactiveTasksEnabled { get; set; }

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.CubeGenAdmin;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_CUBEGENADMIN");
		if (!((Control)(object)this).Page.IsPostBack)
		{
			InitPageAction();
			InitStaticServerControls();
			AttachClientEventHandlers();
			LoadCubeGenSetting();
			PopulateDepartmentCustomFieldDiv();
			SaveCustomViewState();
		}
		else
		{
			LoadCustomViewState();
		}
		AddClientIDReferences();
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("CubeGenAdmin");
	}

	protected void InitPageAction()
	{
		if (string.Compare(GetQS("Action"), "Add", StringComparison.OrdinalIgnoreCase) == 0)
		{
			curAction = PageActions.PGAddCube;
		}
		else if (string.Compare(GetQS("Action"), "Edit", StringComparison.OrdinalIgnoreCase) == 0)
		{
			curAction = PageActions.PGEdit;
		}
		else if (string.Compare(GetQS("Action"), "Copy", StringComparison.OrdinalIgnoreCase) == 0)
		{
			curAction = PageActions.PGCopy;
		}
		if (curAction == PageActions.PGCopy || curAction == PageActions.PGEdit)
		{
			string qS = GetQS("CubeDbUID");
			if (qS.Length > 0)
			{
				cubeSettingOriginalGuid = new Guid(qS);
			}
			else
			{
				cubeSettingOriginalGuid = Guid.Empty;
			}
		}
	}

	protected void InitStaticServerControls()
	{
		pastDateRangeValidator.MaximumValue = int.MaxValue.ToString(CultureInfo.InvariantCulture);
		futureDateRangeValidator.MaximumValue = int.MaxValue.ToString(CultureInfo.InvariantCulture);
		frequencyRangeValidator.MaximumValue = int.MaxValue.ToString(CultureInfo.InvariantCulture);
		lblCubeStatus.Text = PJUtility.GetLocalizedString("CUBEADMIN_CUBEGENADMIN_lblCubeStatus");
		lblServerTime.Text = base.PjTextConverter.Date.ToString(PJUtility.GetCurrentLocalDateTime());
	}

	protected void AttachClientEventHandlers()
	{
		rbDateRange1.Attributes.Add("onclick", "OnSelectDateRange(1)");
		rbDateRange2.Attributes.Add("onclick", "OnSelectDateRange(2)");
		rbDateRange3.Attributes.Add("onclick", "OnSelectDateRange(3)");
		rbUpdateFreq1.Attributes.Add("onclick", "OnUpdateFreq()");
		tbServerName.Attributes.Add("onkeypress", "ServerNameChange()");
		tbDbName.Attributes.Add("onkeypress", "CharacterCheck()");
		tbPast.Attributes.Add("onkeypress", "NumericCheck()");
		tbNext.Attributes.Add("onkeypress", "NumericCheck()");
		tbFreqNumber.Attributes.Add("onkeypress", "NumericCheck()");
		tbPast.Attributes.Add("onblur", "EnablePastDateValidators()");
		tbNext.Attributes.Add("onblur", "EnableNextDateValidators()");
		tbServerName.Attributes.Add("onkeyup", "UpdateSaveButton()");
		tbDbName.Attributes.Add("onkeyup", "UpdateSaveButton()");
		tbPast.Attributes.Add("onkeyup", "UpdateSaveButton()");
		tbNext.Attributes.Add("onkeyup", "UpdateSaveButton()");
		tbFreqNumber.Attributes.Add("onkeyup", "UpdateSaveButton()");
		tbExtranetAddress.Attributes.Add("onkeyup", "UpdateSaveButton()");
		tbASDBDescription.Attributes.Add("onkeyup", "UpdateSaveButton()");
		tbFromDate.Attributes.Add("onblur", "EnableFromDateValidators()");
		tbToDate.Attributes.Add("onblur", "EnableToDateValidators()");
	}

	protected void LoadCubeGenSetting()
	{
		CubeSettingsDataSet cubeSettingsDataSet = null;
		bool flag = false;
		try
		{
			if (curAction == PageActions.PGAddCube)
			{
				flag = true;
			}
			else if (curAction == PageActions.PGEdit || curAction == PageActions.PGCopy)
			{
				try
				{
					cubeSettingsDataSet = base.PjContext.InProc.CubeAdmin.ElevatedReadOlapDatabaseSetting(cubeSettingOriginalGuid);
				}
				catch (SoapException)
				{
					base.PjContext.RedirectPWAPage("CubeAdmin/CubeAnalysisAdmin.aspx?" + base.PjContext.SiteIdParameter);
				}
				flag = false;
				if (curAction == PageActions.PGEdit)
				{
					olapDatabaseUID = cubeSettingsDataSet.CubeSettings[0].WADMIN_AS_DATABASE_UID;
					tbDbName.Text = cubeSettingsDataSet.CubeSettings[0].WADMIN_CUBE_NAME;
					IsInactiveTasksEnabled = cubeSettingsDataSet.CubeSettings[0].WADMIN_IS_INACTIVETASKS_ENABLED;
				}
				else if (cubeSettingsDataSet.Tables[0].Rows.Count == 1)
				{
					olapDatabaseUID = PSUtility.NewSequentialUid();
					tbDbName.Text = PJUtility.GetLocalizedString("CUBEADMIN_CUBEGENADMIN_COPYOFDATABASE") + cubeSettingsDataSet.CubeSettings[0].WADMIN_CUBE_NAME;
				}
				else
				{
					AddPageError(GetLocalizedString("CUBEADMIN_CUBEGENADMIN_SVR_Error"));
				}
			}
			else
			{
				AddPageError(GetLocalizedString("CUBEADMIN_CUBEGENADMIN_SVR_Error"));
				flag = true;
			}
		}
		catch (SoapException)
		{
			AddPageError(GetLocalizedString("CUBEADMIN_CUBEGENADMIN_SVR_Error"));
			flag = true;
		}
		if (cubeSettingsDataSet != null)
		{
			cubeDepartmentTable = cubeSettingsDataSet.Departments;
		}
		else
		{
			cubeDepartmentTable = new CubeSettingsDataSet.DepartmentsDataTable();
		}
		if (!flag && cubeSettingsDataSet.Tables[0].Rows.Count != 0)
		{
			tbServerName.Text = cubeSettingsDataSet.CubeSettings[0].WADMIN_CUBE_OLAP_SERVER;
			tbASDBDescription.Text = cubeSettingsDataSet.CubeSettings[0].WADMIN_CUBE_DESCRIPTION;
			tbExtranetAddress.Text = cubeSettingsDataSet.CubeSettings[0].WADMIN_CUBE_EXTRANET_OLAP_SERVER;
			switch (cubeSettingsDataSet.CubeSettings[0].WADMIN_CUBE_DATE_RANGE)
			{
			case 0:
				rbDateRange1.Checked = true;
				break;
			case 1:
				rbDateRange2.Checked = true;
				break;
			case 2:
				rbDateRange3.Checked = true;
				break;
			}
			tbPast.Text = cubeSettingsDataSet.CubeSettings[0].WADMIN_CUBE_DATE_RANGE_PAST_NUM.ToString(Thread.CurrentThread.CurrentCulture);
			lbPast.SelectedIndex = cubeSettingsDataSet.CubeSettings[0].WADMIN_CUBE_DATE_RANGE_PAST_UNIT;
			tbNext.Text = cubeSettingsDataSet.CubeSettings[0].WADMIN_CUBE_DATE_RANGE_NEXT_NUM.ToString(Thread.CurrentThread.CurrentCulture);
			lbNext.SelectedIndex = cubeSettingsDataSet.CubeSettings[0].WADMIN_CUBE_DATE_RANGE_NEXT_UNIT;
			tbFromDate.Text = base.PjTextConverter.Date.ToString(cubeSettingsDataSet.CubeSettings[0].WADMIN_CUBE_DATE_RANGE_FROM, DateFormatType.ShortDate);
			tbToDate.Text = base.PjTextConverter.Date.ToString(cubeSettingsDataSet.CubeSettings[0].WADMIN_CUBE_DATE_RANGE_TO, DateFormatType.ShortDate);
			byte wADMIN_UPDATE_RECUR = cubeSettingsDataSet.CubeSettings[0].WADMIN_UPDATE_RECUR;
			rbUpdateFreq1.Checked = wADMIN_UPDATE_RECUR == 0 || wADMIN_UPDATE_RECUR == 2;
			updateAfterFailure.Checked = wADMIN_UPDATE_RECUR == 0;
			DateTime dateTime = cubeSettingsDataSet.CubeSettings[0].WADMIN_UPDATE_FREQ_START_DATE;
			DateTime todaysLocalDate = PJUtility.GetTodaysLocalDate();
			if (dateTime.Date < todaysLocalDate)
			{
				dateTime = todaysLocalDate;
			}
			int wADMIN_UPDATE_FREQ_UNIT = cubeSettingsDataSet.CubeSettings[0].WADMIN_UPDATE_FREQ_UNIT;
			foreach (ListItem item in lbFreqUnit.Items)
			{
				if (int.Parse(item.Value, Thread.CurrentThread.CurrentCulture) == wADMIN_UPDATE_FREQ_UNIT)
				{
					lbFreqUnit.ClearSelection();
					item.Selected = true;
					break;
				}
			}
			tbFreqNumber.Text = cubeSettingsDataSet.CubeSettings[0].WADMIN_UPDATE_FREQ_EVERY.ToString(Thread.CurrentThread.CurrentCulture);
			tbUpdateStartDate.Text = base.PjTextConverter.Date.ToString(dateTime, DateFormatType.ShortDate);
			lbStartTimeSel.SelectedIndex = cubeSettingsDataSet.CubeSettings[0].WADMIN_UPDATE_FREQ_START_TIME;
			IsEnabled = cubeSettingsDataSet.CubeSettings[0].WADMIN_IS_DATABASE_ENABLED;
			IsDefault = cubeSettingsDataSet.CubeSettings[0].WADMIN_IS_DATABASE_DEFAULT;
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			olapDatabaseUID = PSUtility.NewSequentialUid();
			tbServerName.Text = string.Empty;
			tbDbName.Text = string.Empty;
			tbASDBDescription.Text = string.Empty;
			tbExtranetAddress.Text = string.Empty;
			rbDateRange1.Checked = true;
			tbPast.Text = string.Empty;
			lbPast.SelectedIndex = 0;
			tbNext.Text = string.Empty;
			lbNext.SelectedIndex = 0;
			tbFromDate.Text = string.Empty;
			tbToDate.Text = string.Empty;
			rbUpdateFreq1.Checked = true;
			updateAfterFailure.Checked = true;
			tbFreqNumber.Text = 1.ToString(Thread.CurrentThread.CurrentCulture);
			lbFreqUnit.SelectedIndex = 1;
			tbUpdateStartDate.Text = base.PjTextConverter.Date.ToString(PJUtility.GetTodaysLocalDate(), DateFormatType.ShortDate);
			lbStartTimeSel.SelectedIndex = 0;
		}
	}

	private void LoadCustomViewState()
	{
		olapDatabaseUID = (Guid)((Control)(object)this).ViewState["olapDatabaseUID"];
		cubeSettingOriginalGuid = (Guid)((Control)(object)this).ViewState["cubeSettingOriginalGuid"];
		curAction = (PageActions)((Control)(object)this).ViewState["curAction"];
		IsEnabled = (bool)((Control)(object)this).ViewState["IsEnabled"];
		IsDefault = (bool)((Control)(object)this).ViewState["IsDefault"];
		cubeDepartmentTable = (CubeSettingsDataSet.DepartmentsDataTable)((Control)(object)this).ViewState["cubeDepartmentTable"];
		IsInactiveTasksEnabled = (bool)((Control)(object)this).ViewState["IsInactiveTasksEnabled"];
	}

	private void SaveCustomViewState()
	{
		((Control)(object)this).ViewState["olapDatabaseUID"] = olapDatabaseUID;
		((Control)(object)this).ViewState["cubeSettingOriginalGuid"] = cubeSettingOriginalGuid;
		((Control)(object)this).ViewState["curAction"] = curAction;
		((Control)(object)this).ViewState["IsEnabled"] = IsEnabled;
		((Control)(object)this).ViewState["IsDefault"] = IsDefault;
		((Control)(object)this).ViewState["cubeDepartmentTable"] = cubeDepartmentTable;
		((Control)(object)this).ViewState["IsInactiveTasksEnabled"] = IsInactiveTasksEnabled;
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(tbServerName);
		AddClientIDReference(tbDbName);
		AddClientIDReference(tbASDBDescription);
		AddClientIDReference(tbExtranetAddress);
		AddClientIDReference(rbUpdateFreq1);
		AddClientIDReference(tbFreqNumber);
		AddClientIDReference(lbFreqUnit);
		AddClientIDReference(tbUpdateStartDate);
		AddClientIDReference(lbStartTimeSel);
		AddClientIDReference(updateAfterFailure);
		AddClientIDReference(rbDateRange1);
		AddClientIDReference(rbDateRange2);
		AddClientIDReference(rbDateRange3);
		AddClientIDReference(lblUpdateOnDemandFailedStatus);
		AddClientIDReference(tbPast);
		AddClientIDReference(lbPast);
		AddClientIDReference(tbNext);
		AddClientIDReference(lbNext);
		AddClientIDReference(tbFromDate);
		AddClientIDReference(tbToDate);
		AddClientIDReference(pastDateRequiredValidator);
		AddClientIDReference(pastDateRangeValidator);
		AddClientIDReference(futureDateRequiredValidator);
		AddClientIDReference(futureDateRangeValidator);
		AddClientIDReference(frequencyRequiredValidator);
		AddClientIDReference(frequencyRangeValidator);
		AddClientIDReference(fromDateRequiredValidator);
		AddClientIDReference(fromDateRangeValidator);
		AddClientIDReference(toDateRequiredValidator);
		AddClientIDReference(toDateRangeValidator);
		AddClientIDReference(fromDateBeforeToDateValidator);
		AddClientIDReference(updateDateRequiredValidator);
		AddClientIDReference(updateDateRangeValidator);
	}

	protected void ValidateDatabaseName(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (args.Value == null || args.Value.Length <= 0)
		{
			return;
		}
		char c = args.Value[0];
		if (!char.IsLetter(c))
		{
			args.IsValid = false;
			return;
		}
		for (int i = 0; i < args.Value.Length; i++)
		{
			switch (args.Value[i])
			{
			case 33:
			case 34:
			case 36:
			case 37:
			case 38:
			case 39:
			case 40:
			case 41:
			case 42:
			case 43:
			case 44:
			case 45:
			case 46:
			case 47:
			case 58:
			case 59:
			case 60:
			case 61:
			case 62:
			case 63:
			case 91:
			case 92:
			case 93:
			case 94:
			case 96:
			case 123:
			case 124:
			case 125:
			case 126:
				args.IsValid = false;
				return;
			}
		}
	}

	private void PopulateDepartmentCustomFieldDiv()
	{
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		foreach (CubeSettingsDataSet.DepartmentsRow item in cubeDepartmentTable)
		{
			if (item.IsSelected)
			{
				if (item.CUSTOM_FIELD_PROP_UID == CustomField.PROJECT_DEPARTMENT_MD_PROP_UID)
				{
					arrayList.Add(item.DEPARTMENT_CF_UID);
				}
				else if (item.CUSTOM_FIELD_PROP_UID == CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID)
				{
					arrayList2.Add(item.DEPARTMENT_CF_UID);
				}
			}
		}
		InitDepartmentTreePicker(ProjectDepartmentTreePicker, "Project Department", "idProjectDepartmentDiv", arrayList);
		InitDepartmentTreePicker(ResourceDepartmentTreePicker, "Resource Department", "idResourceDepartmentDiv", arrayList2);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("idProjectDepartmentDiv", "txtProjectDepartment");
		dictionary.Add("idResourceDepartmentDiv", "txtResourceDepartment");
		CustomFieldUtil.WriteDefaultTreePickerCallback(((Control)(object)this).Page, dictionary, base.PjContext);
	}

	private void InitDepartmentTreePicker(TreePickerDropper treePicker, string fieldName, string targetDiv, ArrayList preSelected)
	{
		treePicker.TargetDivID = targetDiv;
		treePicker.FieldName = fieldName;
		treePicker.Model = new TreePickerDataModel(targetDiv);
		treePicker.Model.Data = BuildTreePickerModel();
		treePicker.Preselected = preSelected;
		treePicker.SelectionMode = SelectionModel.MultiSelectWithOkCancel;
		treePicker.SearchOptions = SearchMode.Disabled;
	}

	private string BuildTreePickerModel()
	{
		Guid dEPARTMENTS_LT_UID = LookupTables.DEPARTMENTS_LT_UID;
		LookupTableDataSet ltds = base.PjContext.InProc.LookupTable.ElevatedReadLookupTablesByUids(new Guid[1] { dEPARTMENTS_LT_UID }, autoCheckOut: false, base.PjContext.PageLCID);
		TextConverter textConv = new TextConverter(base.PjContext);
		TPModelProducer tPModelProducer = CustomFieldUtility.BuildTreePickerModelProducerFromLookupTable(ltds, dEPARTMENTS_LT_UID, textConv, base.PjContext.ServerCurrency, DateFormatType.ShortDate);
		return tPModelProducer.SerializeModel();
	}

	private void SaveCubeSettings(bool buildNow)
	{
		try
		{
			int wADMIN_CUBE_DATE_RANGE = (rbDateRange2.Checked ? 1 : (rbDateRange3.Checked ? 2 : 0));
			int wADMIN_CUBE_DATE_RANGE_PAST_NUM = (string.IsNullOrEmpty(tbPast.Text) ? 1 : int.Parse(tbPast.Text, Thread.CurrentThread.CurrentCulture));
			int wADMIN_CUBE_DATE_RANGE_PAST_UNIT = ((lbPast.SelectedIndex != -1) ? lbPast.SelectedIndex : 0);
			int wADMIN_CUBE_DATE_RANGE_NEXT_NUM = (string.IsNullOrEmpty(tbNext.Text) ? 1 : int.Parse(tbNext.Text, Thread.CurrentThread.CurrentCulture));
			int wADMIN_CUBE_DATE_RANGE_NEXT_UNIT = ((lbNext.SelectedIndex != -1) ? lbNext.SelectedIndex : 0);
			DateTime currentLocalDateTime = PJUtility.GetCurrentLocalDateTime();
			new TextConverter(base.PjContext);
			DateTime wADMIN_CUBE_DATE_RANGE_FROM = (string.IsNullOrEmpty(tbFromDate.Text) ? currentLocalDateTime : base.PjTextConverter.Date.Parse(tbFromDate.Text));
			DateTime wADMIN_CUBE_DATE_RANGE_TO = (string.IsNullOrEmpty(tbToDate.Text) ? currentLocalDateTime : base.PjTextConverter.Date.Parse(tbToDate.Text));
			int num = ((!rbUpdateFreq1.Checked) ? 1 : ((!updateAfterFailure.Checked) ? 2 : 0));
			int wADMIN_UPDATE_FREQ_EVERY = (string.IsNullOrEmpty(tbFreqNumber.Text) ? 1 : int.Parse(tbFreqNumber.Text, Thread.CurrentThread.CurrentCulture));
			int wADMIN_UPDATE_FREQ_UNIT = ((lbFreqUnit.SelectedIndex != -1) ? int.Parse(lbFreqUnit.SelectedValue, Thread.CurrentThread.CurrentCulture) : 0);
			DateTime wADMIN_UPDATE_FREQ_START_DATE = (string.IsNullOrEmpty(tbUpdateStartDate.Text) ? currentLocalDateTime : base.PjTextConverter.Date.Parse(tbUpdateStartDate.Text));
			int wADMIN_UPDATE_FREQ_START_TIME = ((lbStartTimeSel.SelectedIndex != -1) ? lbStartTimeSel.SelectedIndex : 0);
			if (curAction != PageActions.PGEdit)
			{
				IsDefault = false;
			}
			if (curAction == PageActions.PGAddCube)
			{
				IsEnabled = true;
			}
			CubeSettingsDataSet cubeSettingsDataSet = new CubeSettingsDataSet();
			CubeSettingsDataSet.CubeSettingsRow cubeSettingsRow = cubeSettingsDataSet.CubeSettings.NewCubeSettingsRow();
			cubeSettingsRow.WADMIN_AS_DATABASE_UID = olapDatabaseUID;
			cubeSettingsRow.WADMIN_CUBE_OLAP_SERVER = tbServerName.Text;
			cubeSettingsRow.WADMIN_CUBE_DESCRIPTION = tbASDBDescription.Text;
			cubeSettingsRow.WADMIN_CUBE_NAME = tbDbName.Text;
			cubeSettingsRow.WADMIN_CUBE_EXTRANET_OLAP_SERVER = tbExtranetAddress.Text;
			cubeSettingsRow.WADMIN_CUBE_DATE_RANGE = wADMIN_CUBE_DATE_RANGE;
			cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_PAST_NUM = wADMIN_CUBE_DATE_RANGE_PAST_NUM;
			cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_PAST_UNIT = wADMIN_CUBE_DATE_RANGE_PAST_UNIT;
			cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_NEXT_NUM = wADMIN_CUBE_DATE_RANGE_NEXT_NUM;
			cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_NEXT_UNIT = wADMIN_CUBE_DATE_RANGE_NEXT_UNIT;
			cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_FROM = wADMIN_CUBE_DATE_RANGE_FROM;
			cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_TO = wADMIN_CUBE_DATE_RANGE_TO;
			cubeSettingsRow.WADMIN_UPDATE_RECUR = (byte)num;
			cubeSettingsRow.WADMIN_UPDATE_FREQ_EVERY = wADMIN_UPDATE_FREQ_EVERY;
			cubeSettingsRow.WADMIN_UPDATE_FREQ_UNIT = wADMIN_UPDATE_FREQ_UNIT;
			cubeSettingsRow.WADMIN_IS_DATABASE_ENABLED = IsEnabled;
			cubeSettingsRow.WADMIN_IS_DATABASE_DEFAULT = IsDefault;
			cubeSettingsRow.WADMIN_IS_INACTIVETASKS_ENABLED = IsInactiveTasksEnabled;
			cubeSettingsRow.WADMIN_UPDATE_FREQ_START_DATE = wADMIN_UPDATE_FREQ_START_DATE;
			cubeSettingsRow.WADMIN_UPDATE_FREQ_START_TIME = wADMIN_UPDATE_FREQ_START_TIME;
			cubeSettingsDataSet.EnforceConstraints = false;
			cubeSettingsDataSet.CubeSettings.AddCubeSettingsRow(cubeSettingsRow);
			cubeSettingsDataSet.CubeSettings.AcceptChanges();
			string[] array = null;
			string[] array2 = null;
			if (((Control)(object)this).Context.Request.Form["CF_VAL_ProjectDepartments"] != null)
			{
				array = ((Control)(object)this).Context.Request.Form["CF_VAL_ProjectDepartments"].Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			}
			if (((Control)(object)this).Context.Request.Form["CF_VAL_ResourceDepartments"] != null)
			{
				array2 = ((Control)(object)this).Context.Request.Form["CF_VAL_ResourceDepartments"].Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			}
			if (curAction == PageActions.PGAddCube)
			{
				DepartmentsDataSet departmentsDataSet = PJContext.Current.InProc.Admin.ElevatedReadDepartments(PJContext.Current.PageLCID);
				if (departmentsDataSet != null)
				{
					foreach (DepartmentsDataSet.DepartmentsRow row2 in departmentsDataSet.Departments.Rows)
					{
						cubeDepartmentTable.AddDepartmentsRow(CustomField.PROJECT_DEPARTMENT_MD_PROP_UID, row2.DEPARTMENT_UID, IsSelected: false);
						cubeDepartmentTable.AddDepartmentsRow(CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID, row2.DEPARTMENT_UID, IsSelected: false);
					}
				}
			}
			foreach (CubeSettingsDataSet.DepartmentsRow rowDept in cubeDepartmentTable.Rows)
			{
				string value = null;
				Predicate<string> predicate = (string _uidCompare) => StringComparer.OrdinalIgnoreCase.Compare(rowDept.DEPARTMENT_CF_UID.ToString(), _uidCompare) == 0;
				Predicate<string> match = predicate;
				if (rowDept.CUSTOM_FIELD_PROP_UID.CompareTo(CustomField.PROJECT_DEPARTMENT_MD_PROP_UID) == 0)
				{
					if (array != null)
					{
						value = Array.Find(array, match);
					}
				}
				else if (array2 != null)
				{
					value = Array.Find(array2, match);
				}
				bool flag = !string.IsNullOrEmpty(value);
				if (rowDept.IsSelected != flag)
				{
					cubeSettingsDataSet.Departments.AddDepartmentsRow(rowDept.CUSTOM_FIELD_PROP_UID, rowDept.DEPARTMENT_CF_UID, flag);
				}
			}
			if (curAction == PageActions.PGCopy)
			{
				CubeSettingsDataSet cubeSettingsDataSet2 = null;
				cubeSettingsDataSet2 = base.PjContext.InProc.CubeAdmin.ElevatedReadOlapDatabaseSetting(cubeSettingOriginalGuid);
				DataRow[] array3 = cubeSettingsDataSet2.CubeFieldSettings.Select("IsIntrinsic = 1 AND OlapRole = " + ((byte)2).ToString(CultureInfo.InvariantCulture));
				for (int num2 = 0; num2 < array3.Length; num2++)
				{
					CubeSettingsDataSet.CubeFieldSettingsRow row = (CubeSettingsDataSet.CubeFieldSettingsRow)array3[num2];
					cubeSettingsDataSet.CubeFieldSettings.ImportRow(row);
				}
				foreach (CubeSettingsDataSet.CalculatedMembersRow row3 in cubeSettingsDataSet2.CalculatedMembers.Rows)
				{
					cubeSettingsDataSet.CalculatedMembers.AddCalculatedMembersRow(PSUtility.NewSequentialUid(), row3.CubeID, row3.MemberName, row3.MemberDefinition, row3.IsEnabled);
				}
				cubeSettingsDataSet.CubeSettings[0].WADMIN_IS_INACTIVETASKS_ENABLED = cubeSettingsDataSet2.CubeSettings[0].WADMIN_IS_INACTIVETASKS_ENABLED;
			}
			if (curAction == PageActions.PGAddCube || curAction == PageActions.PGCopy)
			{
				base.PjContext.InProc.CubeAdmin.ElevatedCreateOlapDatabase(olapDatabaseUID, cubeSettingsDataSet);
			}
			else
			{
				base.PjContext.InProc.CubeAdmin.ElevatedUpdateOlapDatabaseSettings(olapDatabaseUID, cubeSettingsDataSet);
			}
			if (curAction == PageActions.PGCopy)
			{
				FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet = base.PjContext.InProc.PWA.ElevatedReadOlapDatabaseAssocFields(cubeSettingOriginalGuid);
				base.PjContext.InProc.PWA.UpdateOlapDatabaseAssocFields(olapDatabaseUID, fieldsAssocSettingsDataSet);
			}
			initialMessage = GetLocalizedString("CUBEADMIN_CUBEGENADMIN_SAVE_SUCCESS_MSG");
			redirectTarget = "CubeAdmin/CubeAnalysisAdmin.aspx?" + base.PjContext.SiteIdParameter;
			if (!buildNow)
			{
				return;
			}
			try
			{
				base.PjContext.InProc.CubeAdmin.ElevatedBuildOlapDatabase(olapDatabaseUID);
			}
			catch (SoapException)
			{
			}
			finally
			{
				redirectTarget = "CubeAdmin/CubeAnalysisAdmin.aspx?" + base.PjContext.SiteIdParameter;
			}
		}
		catch (SoapException e)
		{
			bool flag2 = false;
			PSClientError pSClientError = new PSClientError(e);
			PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
			for (int num3 = 0; num3 < allErrors.Length; num3++)
			{
				if (allErrors[num3].ErrId == PSErrorID.CBSUpdateOlapDBOperationDuplicateOrFailure)
				{
					AddPageError(GetLocalizedString("CUBEADMIN_CUBEGENADMIN_SQLSVR_Error"));
					flag2 = true;
					break;
				}
				if (allErrors[num3].ErrId == PSErrorID.CBSErrorMaxOlapDatabaseCountReached)
				{
					string localizedString = PJUtility.GetLocalizedString("CUBEADMIN_CUBEGENADMIN_MAXCUBEREACHED_Error");
					AddPageError(PJUtility.FormatString(localizedString, CubeBuildingService.MAX_OLAP_DATABASES));
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				AddPageError(GetLocalizedString("CUBEADMIN_CUBEGENADMIN_SVR_Error"));
			}
		}
		catch
		{
			AddPageError(GetLocalizedString("CUBEADMIN_CUBEGENADMIN_SVR_Error"));
		}
	}

	protected void OnSaveButtonClicked(object sender, CommandEventArgs args)
	{
		if (((Page)(object)this).IsValid)
		{
			SaveCubeSettings(buildNow: false);
			if (!string.IsNullOrEmpty(redirectTarget))
			{
				base.CallbackScript.Add(new RedirectPWAPageAction(redirectTarget));
			}
		}
	}

	protected void OnCancelButtonClicked(object sender, CommandEventArgs args)
	{
		base.CallbackScript.Add(new RedirectPWAPageAction("CubeAdmin/CubeAnalysisAdmin.aspx?" + base.PjContext.SiteIdParameter));
	}
}
