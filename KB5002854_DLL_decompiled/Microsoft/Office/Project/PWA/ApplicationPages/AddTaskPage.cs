using System;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class AddTaskPage : PJWebPage
{
	protected PlaceHolder HeaderStatusTxt;

	protected PWADropdown ProjectDropdown;

	protected PWADropdown SumTaskDropdown;

	protected TextBox txtTaskName;

	protected PWADropdown TaskDropdown;

	protected TextConvBox dtStart;

	protected TextConvBox dtEnd;

	protected TextConvBox txtWork;

	protected DatePickerLink dtStartPicker;

	protected DatePickerLink dtEndPicker;

	protected HtmlTextArea txtComments;

	protected PWAButton BtnSubmitTop;

	protected PWAButton BtnCancelTop;

	protected PWAButton BtnSubmitBottom;

	protected PWAButton BtnCancelBottom;

	protected HtmlTable NewTaskTable;

	protected HtmlTable NewAssnTable;

	protected HtmlInputHidden minutesPerDay;

	protected HtmlInputHidden minutesPerWeek;

	protected HtmlInputHidden daysPerMonth;

	protected Literal LblFormSectionNameDesc;

	protected RadioButton finishDateRadio;

	protected RadioButton totalWorkRadio;

	protected RadioButton milestoneRadio;

	protected string OutlineSeparator = " | ";

	protected int mode;

	protected string pageDisplayTitle;

	private bool fAllowAddAssn;

	protected override void OnInit(EventArgs e)
	{
		fAllowAddAssn = base.PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.NewTaskAssignment];
		if (!fAllowAddAssn)
		{
			LeavePage();
		}
		if (((Page)(object)this).Request.QueryString["mode"] == "1")
		{
			mode = 1;
			pageDisplayTitle = PJUtility.GetLocalizedString("STATUSING_ADDTASK_PAGE_TITLE_EXISTING_TASK");
			LblFormSectionNameDesc.Text = PJUtility.GetLocalizedString("STATUSING_ADDTASK_TASK_NAME_DESC2");
		}
		else
		{
			pageDisplayTitle = PJUtility.GetLocalizedString("STATUSING_ADDTASK_PAGE_TITLE");
			LblFormSectionNameDesc.Text = PJUtility.GetLocalizedString("STATUSING_ADDTASK_TASK_NAME_DESC1");
		}
		NewTaskTable.Visible = mode == 0;
		NewAssnTable.Visible = mode == 1;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			DataSet dataSet = PJContext.Current.PSI.PWAWebService.ProjectReadProjectsForAddTask();
			if (dataSet.Tables[0].Rows.Count == 0)
			{
				SetPageErrorHeader(PJUtility.GetLocalizedString("STATUSING_ADDTASK_CANNOT_SAVE_ERR"));
				AddPageError(PJUtility.GetLocalizedString("STATUSING_ADDTASK_NOPROJECTS_ERR"));
			}
			ProjectDropdown.Items.Add("0", PJUtility.GetLocalizedString("STATUSING_ADDTASK_SELECT_PROJECT_TEXT"));
			ProjectDropdown.DataSource = dataSet;
			ProjectDropdown.DataValueField = "PROJ_UID";
			ProjectDropdown.DataTextField = "PROJ_NAME";
			ProjectDropdown.Attributes.Add("aria-required", "true");
			dtStart.DataSource = PJUtility.GetTodaysLocalDate();
			SumTaskDropdown.Items.Add(Guid.Empty.ToString(), PJUtility.GetLocalizedString("STATUSING_ADDTASK_SELECT_TASK_TEXT"));
			TaskDropdown.Items.Add(Guid.Empty.ToString(), PJUtility.GetLocalizedString("STATUSING_ADDTASK_SELECT_TASK_TEXT"));
			AttributeCollection attributes = finishDateRadio.Attributes;
			AttributeCollection attributes2 = totalWorkRadio.Attributes;
			string text = (milestoneRadio.Attributes["readOnly"] = "readOnly");
			string value = (attributes2["readOnly"] = text);
			attributes["readOnly"] = value;
			AttributeCollection attributes3 = dtEnd.Attributes;
			string value2 = (txtWork.Attributes["readOnly"] = "readOnly");
			attributes3["readOnly"] = value2;
			PWADropdown sumTaskDropdown = SumTaskDropdown;
			bool enabled = (TaskDropdown.Enabled = false);
			sumTaskDropdown.Enabled = enabled;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		RegisterControls();
		((Control)(object)this).Page.DataBind();
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_ADDTASK");
		if (!string.IsNullOrEmpty(minutesPerDay.Value))
		{
			TextConvBox textConvBox = dtStart;
			TextConvBox textConvBox2 = dtEnd;
			int num = (txtWork.MinsPerDay = int.Parse(minutesPerDay.Value, CultureInfo.InvariantCulture));
			int minsPerDay = (textConvBox2.MinsPerDay = num);
			textConvBox.MinsPerDay = minsPerDay;
		}
		if (!string.IsNullOrEmpty(minutesPerWeek.Value))
		{
			TextConverter textConv = dtStart.TextConv;
			TextConverter textConv2 = dtEnd.TextConv;
			int num4 = (txtWork.TextConv.MinutesPerWeek = int.Parse(minutesPerWeek.Value, CultureInfo.InvariantCulture));
			int num6 = (textConv2.MinutesPerWeek = num4);
			textConv.MinutesPerWeek = num6;
		}
		if (!string.IsNullOrEmpty(daysPerMonth.Value))
		{
			TextConverter textConv3 = dtStart.TextConv;
			TextConverter textConv4 = dtEnd.TextConv;
			int num8 = (txtWork.TextConv.DaysPerMonth = int.Parse(daysPerMonth.Value, CultureInfo.InvariantCulture));
			int num10 = (textConv4.DaysPerMonth = num8);
			textConv3.DaysPerMonth = num10;
		}
		EnforceUI();
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("AddTask");
	}

	private void EnforceUI()
	{
		bool flag = ProjectDropdown.SelectedIndex > 0;
		BtnSubmitTop.Enabled = flag;
		BtnSubmitBottom.Enabled = flag;
		txtTaskName.Enabled = flag;
		dtStart.Enabled = flag;
		dtEnd.Enabled = flag;
		txtWork.Enabled = flag;
		dtStartPicker.Enabled = flag;
		dtEndPicker.Enabled = flag;
		finishDateRadio.Enabled = flag;
		totalWorkRadio.Enabled = flag;
		milestoneRadio.Enabled = flag;
		txtComments.Disabled = !flag;
	}

	public override void DataBind()
	{
		((Control)(object)this).DataBind();
		if (!((Control)(object)this).Page.IsPostBack && ((Control)(object)this).Page.Request["ProjID"] != null)
		{
			ProjectDropdown.SelectedValue = ((Control)(object)this).Page.Request["ProjID"];
			ProjectDropdownChange(ProjectDropdown, new PWADropdownEventArgs());
		}
	}

	private void RegisterControls()
	{
		AddClientIDReference(ProjectDropdown);
		AddClientIDReference(SumTaskDropdown);
		AddClientIDReference(txtTaskName);
		AddClientIDReference(TaskDropdown);
		AddClientIDReference(dtStart);
		AddClientIDReference(dtEnd);
		AddClientIDReference(txtComments);
		AddClientIDReference(BtnSubmitTop);
		AddClientIDReference(BtnCancelTop);
		AddClientIDReference(BtnSubmitBottom);
		AddClientIDReference(BtnCancelBottom);
	}

	protected void ProjectDropdownChange(PWADropdown sender, PWADropdownEventArgs args)
	{
		if (ProjectDropdown.SelectedIndex > 0)
		{
			Guid projectUid = new Guid(ProjectDropdown.SelectedValue);
			SumTaskDropdown.Enabled = true;
			SumTaskDropdown.Clear();
			DataSet dataSet = PJContext.Current.PSI.PWAWebService.ProjectReadTopLevelSummaryTasksForProject(projectUid, DataStoreEnum.PublishedStore);
			SumTaskDropdown.DataSource = dataSet;
			SumTaskDropdown.DataValueField = "TASK_UID";
			SumTaskDropdown.ItemBound += SumTaskDropdown_ItemBound;
			SumTaskDropdown.DataBind();
			SumTaskDropdown.SelectedIndex = 0;
			SumTaskDropdownChange(sender, args);
			if (dataSet.Tables["Defaults"] != null && dataSet.Tables["Defaults"].Rows.Count > 0)
			{
				DataRow dataRow = dataSet.Tables["Defaults"].Rows[0];
				minutesPerDay.Value = (dataRow.IsNull("PROJ_OPT_MINUTES_PER_DAY") ? string.Empty : dataRow.GetValue<int>("PROJ_OPT_MINUTES_PER_DAY").ToString(CultureInfo.InvariantCulture));
				minutesPerWeek.Value = (dataRow.IsNull("PROJ_OPT_MINUTES_PER_WEEK") ? string.Empty : dataRow.GetValue<int>("PROJ_OPT_MINUTES_PER_WEEK").ToString(CultureInfo.InvariantCulture));
				daysPerMonth.Value = (dataRow.IsNull("PROJ_OPT_DAYS_PER_MONTH") ? string.Empty : dataRow.GetValue<int>("PROJ_OPT_DAYS_PER_MONTH").ToString(CultureInfo.InvariantCulture));
			}
		}
		else
		{
			SumTaskDropdown.Clear();
			TaskDropdown.Clear();
			PWADropdown taskDropdown = TaskDropdown;
			object dataSource = (SumTaskDropdown.DataSource = null);
			taskDropdown.DataSource = dataSource;
			SumTaskDropdown.Items.Add(Guid.Empty.ToString(), PJUtility.GetLocalizedString("STATUSING_ADDTASK_SELECT_TASK_TEXT"));
			TaskDropdown.Items.Add(Guid.Empty.ToString(), PJUtility.GetLocalizedString("STATUSING_ADDTASK_SELECT_TASK_TEXT"));
			PWADropdown sumTaskDropdown = SumTaskDropdown;
			bool enabled = (TaskDropdown.Enabled = false);
			sumTaskDropdown.Enabled = enabled;
		}
	}

	private void SumTaskDropdown_ItemBound(PWADropdown sender, PWADropdownEventArgs args)
	{
		int num = Convert.ToInt32(DataBinder.GetPropertyValue(args.DataItem, "TASK_OUTLINE_LEVEL", null), CultureInfo.InvariantCulture);
		string propertyValue = DataBinder.GetPropertyValue(args.DataItem, "TASK_NAME", null);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < num; i++)
		{
			stringBuilder.Append(OutlineSeparator);
		}
		if (PJContext.Current.IsLanguageCultureRightToLeft)
		{
			args.Item.Text = propertyValue + stringBuilder.ToString();
		}
		else
		{
			args.Item.Text = stringBuilder.ToString() + propertyValue;
		}
	}

	protected void SumTaskDropdownChange(PWADropdown sender, PWADropdownEventArgs args)
	{
		Guid projectUid = new Guid(ProjectDropdown.SelectedValue);
		Guid taskID = new Guid(SumTaskDropdown.SelectedValue);
		TaskDropdown.Enabled = true;
		TaskDropdown.Clear();
		TaskDropdown.Items.Add(Guid.Empty.ToString(), PJUtility.GetLocalizedString("STATUSING_ADDTASK_SELECT_TASK_TEXT"));
		TaskDropdown.DataSource = base.PjContext.PSI.PWAWebService.ProjectReadMyAvailableTasksByProject(projectUid, taskID);
		TaskDropdown.DataValueField = "TASK_UID";
		TaskDropdown.DataTextField = "TASK_NAME";
		TaskDropdown.DataBind();
		finishDateRadio.Attributes.Remove("readOnly");
		totalWorkRadio.Attributes.Remove("readOnly");
		milestoneRadio.Attributes.Remove("readOnly");
		dtEnd.Attributes.Remove("readOnly");
		txtWork.Attributes.Remove("readOnly");
	}

	protected void TaskDropdownChange(PWADropdown sender, PWADropdownEventArgs args)
	{
		if (TaskDropdown.SelectedIndex > 0)
		{
			Guid projguid = new Guid(ProjectDropdown.SelectedValue);
			Guid taskguid = new Guid(TaskDropdown.SelectedValue);
			DataSet dataSet = base.PjContext.PSI.PWAWebService.StatusingReadTaskDataForAddTask(projguid, taskguid);
			dtStart.DataSource = dataSet.Tables[0].Rows[0]["TASK_START_DATE"];
			dtEnd.DataSource = dataSet.Tables[0].Rows[0]["TASK_FINISH_DATE"];
		}
	}

	protected void ValidateDropdown(object source, ServerValidateEventArgs args)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		string controlToValidate = ((CustomValidator)source).ControlToValidate;
		if (controlToValidate == ProjectDropdown.ID)
		{
			args.IsValid = ProjectDropdown.SelectedIndex > 0;
		}
		if (controlToValidate == TaskDropdown.ID)
		{
			args.IsValid = TaskDropdown.SelectedIndex > 0;
		}
	}

	private void SubmitTask()
	{
		((Control)(object)this).Page.Validate();
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		Guid taskGuid = Guid.Empty;
		Guid assnGuid = PSUtility.NewSequentialUid();
		Guid projGuid = default(Guid);
		ref Guid reference = ref projGuid;
		reference = new Guid(ProjectDropdown.SelectedValue);
		Guid sumTaskGuid = default(Guid);
		ref Guid reference2 = ref sumTaskGuid;
		reference2 = new Guid(SumTaskDropdown.SelectedValue);
		string sName;
		if (mode == 0)
		{
			sName = txtTaskName.Text;
		}
		else
		{
			sName = TaskDropdown.SelectedItem.Text;
			ref Guid reference3 = ref taskGuid;
			reference3 = new Guid(TaskDropdown.SelectedValue);
		}
		DateTime start = (DateTime)dtStart.DataSource;
		DateTime end = ((dtEnd.DataSource == null) ? DateTime.MinValue : ((DateTime)dtEnd.DataSource));
		double work = ((txtWork.DataSource == null) ? 0.0 : ((double)txtWork.DataSource));
		bool isMilestone = milestoneRadio.Checked;
		string sComment = txtComments.Value;
		base.PjContext.TryPSITag(1906511u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			psi.StatusingWebService.CreateNewAssignmentWithWork(sName, projGuid, taskGuid, assnGuid, sumTaskGuid, start, end, work, isMilestone, fAddToTimesheet: false, fSubmit: true, sComment);
			if (!string.IsNullOrEmpty(((Page)(object)this).Request["tsUID"]))
			{
				Guid guid = new Guid(((Page)(object)this).Request["tsUID"]);
				if (psi.PWAWebService.TimesheetExists(guid))
				{
					TimesheetDataSet timesheetDataSet = new TimesheetDataSet();
					TimesheetDataSet.LinesRow linesRow = timesheetDataSet.Lines.NewLinesRow();
					linesRow.TS_UID = guid;
					linesRow.TS_LINE_UID = PSUtility.NewSequentialUid();
					linesRow.TS_LINE_CLASS_UID = TimesheetConst.const_StandardLineClassGuid;
					linesRow.TS_LINE_STATUS = 3;
					linesRow.TS_LINE_COMMENT = sComment;
					linesRow.ASSN_UID = assnGuid;
					linesRow.TASK_UID = taskGuid;
					linesRow.PROJ_UID = projGuid;
					linesRow.TS_LINE_VALIDATION_TYPE = 1;
					timesheetDataSet.Lines.AddLinesRow(linesRow);
					psi.TimeSheetWebService.QueueUpdateTimesheet(PSUtility.NewSequentialUid(), guid, timesheetDataSet.GetChanges() as TimesheetDataSet);
				}
			}
			LeavePage();
		}, delegate(PSI psi, PSClientError err)
		{
			SetPageErrorHeader(PJUtility.GetLocalizedString("STATUSING_ADDTASK_CANNOT_SAVE_ERR"));
			OverrideError(PSErrorID.StatusingInvalidInterval, PJUtility.GetLocalizedString("STATUSING_ADDTASK_INVALIDDATE_ERR"));
			AddPageError(err);
		}, () => false);
	}

	protected void ActionBtn_Click(object sender, CommandEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (e.CommandName == "Cancel")
		{
			LeavePage();
		}
		if (e.CommandName == "Submit")
		{
			SubmitTask();
		}
	}
}
