using System;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.StatusingLib;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class StatusingAdminPage : PJWebPage
{
	protected StatusingAdminSettings settings;

	protected bool fDirty;

	protected RadioButtonList opTrackingMethod;

	protected CheckBox cbEnforceTracking;

	protected CheckBox cbRestrictUpdates;

	protected CheckBox cbImportLineClasses;

	protected CheckBox cbAllowFreeformPeriods;

	protected RadioButtonList opReportingDisplay;

	protected DropDownList mnuWeekdays;

	protected TextConvBox txtNearFutureTasks;

	protected PWAButton BtnSave;

	protected PWAButton BtnCancel;

	protected TextConvValidator ValCurTasks;

	protected CheckBox cbTeamTaskMultipleAssignment;

	protected InputFormSection idFormSectionTeamTask;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.Statusing;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_STATUSING");
		AddClientIdReferences();
		InitNearFutureTasksValidator();
		LogUserEngagement("Statusing");
	}

	protected void AddClientIdReferences()
	{
		AddClientIDReference(cbEnforceTracking);
		AddClientIDReference(cbRestrictUpdates);
		AddClientIDReference(cbImportLineClasses);
		AddClientIDReference(cbAllowFreeformPeriods);
		AddClientIDReference(mnuWeekdays);
		AddClientIDReference(opTrackingMethod);
		AddClientIDReference(opReportingDisplay);
		AddClientIDReference(txtNearFutureTasks);
		AddClientIDReference(cbTeamTaskMultipleAssignment);
		AddClientIDReference(BtnSave);
		AddClientIDReference(BtnCancel);
	}

	protected void InitNearFutureTasksValidator()
	{
		TextConverter textConverter = new TextConverter(base.PjContext);
		TextConvValidator valCurTasks = ValCurTasks;
		TextConvValidator valCurTasks2 = ValCurTasks;
		string text = (ValCurTasks.ErrMsgInvalidValue = PJUtility.FormatString(GetLocalizedString("ADMIN_STATUSING_INVALID_CURRENT_TASK_ERR"), textConverter.Number.ToString(ValCurTasks.MinNumValue), textConverter.Number.ToString(ValCurTasks.MaxNumValue)));
		string errMsgMinNum = (valCurTasks2.ErrMsgMaxNum = text);
		valCurTasks.ErrMsgMinNum = errMsgMinNum;
	}

	protected override void OnInit(EventArgs e)
	{
		settings = new StatusingAdminSettings(base.PjContext);
		fDirty = false;
		opTrackingMethod.SelectedValue = settings.DefaultTrackingMethod.ToString(Thread.CurrentThread.CurrentCulture);
		cbEnforceTracking.Checked = settings.IsTrackingMethodLocked;
		cbRestrictUpdates.Checked = settings.UseProtectActuals;
		cbImportLineClasses.Checked = settings.ImportLineClasses;
		cbAllowFreeformPeriods.Checked = settings.AllowFreeformPeriods;
		opReportingDisplay.SelectedValue = settings.ReportingDisplayPeriod.ToString();
		mnuWeekdays.SelectedValue = ((byte)settings.FirstDayOfWeek).ToString(Thread.CurrentThread.CurrentCulture);
		txtNearFutureTasks.DataSource = settings.NearFuturePeriods;
		if (settings.TimesheetTiedMode)
		{
			opTrackingMethod.Enabled = false;
			cbEnforceTracking.Enabled = false;
		}
		cbTeamTaskMultipleAssignment.Checked = settings.TeamTaskMultipleAssignment;
		((Control)(object)idFormSectionTeamTask).Visible = true;
	}

	protected void ProcessChange(object sender, EventArgs e)
	{
		if (!fDirty)
		{
			settings.ChangeSettings();
			fDirty = true;
		}
		if (sender == opTrackingMethod)
		{
			settings.DefaultTrackingMethod = Convert.ToByte(opTrackingMethod.SelectedValue, Thread.CurrentThread.CurrentCulture);
		}
		if (sender == cbEnforceTracking)
		{
			settings.IsTrackingMethodLocked = cbEnforceTracking.Checked;
		}
		if (sender == cbRestrictUpdates)
		{
			settings.UseProtectActuals = cbRestrictUpdates.Checked;
		}
		if (sender == cbImportLineClasses)
		{
			settings.ImportLineClasses = cbImportLineClasses.Checked;
		}
		if (sender == cbAllowFreeformPeriods)
		{
			settings.AllowFreeformPeriods = cbAllowFreeformPeriods.Checked;
		}
		if (sender == opReportingDisplay)
		{
			settings.ReportingDisplayPeriod = (StatusingReportingDisplay)Enum.Parse(typeof(StatusingReportingDisplay), opReportingDisplay.SelectedValue);
		}
		if (sender == mnuWeekdays)
		{
			settings.FirstDayOfWeek = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), mnuWeekdays.SelectedValue);
		}
		if (sender == txtNearFutureTasks)
		{
			settings.NearFuturePeriods = Convert.ToInt32(txtNearFutureTasks.DataSource, Thread.CurrentThread.CurrentCulture);
		}
		if (sender == cbTeamTaskMultipleAssignment)
		{
			settings.TeamTaskMultipleAssignment = cbTeamTaskMultipleAssignment.Checked;
		}
	}

	protected void ActionBtn_Click(object sender, CommandEventArgs e)
	{
		if (e == null)
		{
			return;
		}
		if (((Control)(object)this).Page.IsValid && e.CommandName == "Save")
		{
			if (fDirty)
			{
				settings.SaveSettings();
			}
			base.CallbackScript.Add(new RedirectPWAPageAction("Admin/Admin.aspx")
			{
				ExitScript = "g_SkipBeforeUnload = true;"
			});
		}
		if (e.CommandName == "Cancel")
		{
			base.CallbackScript.Add(new RedirectPWAPageAction("Admin/Admin.aspx")
			{
				ExitScript = "g_SkipBeforeUnload = true;"
			});
		}
	}
}
