using System;
using System.Diagnostics;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class TSSettingsPage : PJWebPage
{
	private const double _maxCellValue = 999.0;

	private const int maxLineItemsValue = 9999;

	private const int defaultLineItemsValue = 9999;

	protected HtmlInputButton idCancelBtnTop;

	protected HtmlInputButton idCancelBtnBottom;

	protected PWAButton idSaveBtnTop;

	protected PWAButton idSaveBtnBottom;

	protected PWAButton idPurgeBtn;

	protected CheckBox idPWACheckbox;

	protected CheckBox idFutureCheckbox;

	protected CheckBox idUnverifiedCheckbox;

	protected CheckBox idAuditCheckbox;

	protected CheckBox idFixedApprovalRoutingCheckbox;

	protected CheckBox idTiedModeCheckbox;

	protected RadioButton idCreateRB1;

	protected RadioButton idCreateRB2;

	protected RadioButton idCreateRB3;

	protected RadioButton idGrnDays;

	protected RadioButton idGrnWeeks;

	protected RadioButton idUnitRB1;

	protected RadioButton idUnitRB2;

	protected TextBox idHoursPerDay;

	protected TextBox idHoursPerWeek;

	protected TextBox idMaxHours;

	protected TextBox idMinHours;

	protected TextBox idMaxPerDay;

	protected RegularExpressionValidator idHoursPerDayVal;

	protected RegularExpressionValidator idMaxHoursVal;

	protected RegularExpressionValidator idMinHoursVal;

	protected RegularExpressionValidator idMaxPerDayVal;

	protected RegularExpressionValidator idHoursPerWeekVal;

	protected RegularExpressionValidator idMinLessThanMaxVal;

	protected RadioButton idProjectMangerAppovalEnabledRB;

	protected RadioButton idProjectMangerAppovalDisabledRB;

	protected CheckBox idRequireLineApprovalBeforeTimeSheetCheckBox;

	protected Label idError;

	protected CheckBox idAllowProjectLevelCheckbox;

	protected TimeSheetSettingsDataSet SettingsDataSet { get; set; }

	protected TimeSheetSettingsDataSet.TimeSheetSettingsRow SettingsRow => SettingsDataSet.TimeSheetSettings[0];

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.TSSettings;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_TSSETTINGS");
		base.PjContext.TryPSITag(1646738u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			SettingsDataSet = psi.AdminWebService.ReadTimeSheetSettings();
		}, delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
		}, () => false);
		idSaveBtnTop.AccessKey = "B";
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (SettingsRow.WADMIN_TS_DEF_DISPLAY_ENUM == 7)
			{
				idPWACheckbox.Checked = true;
			}
			else
			{
				idPWACheckbox.Checked = false;
			}
			if (SettingsRow.WADMIN_TS_CREATE_MODE_ENUM == 1)
			{
				idCreateRB1.Checked = true;
			}
			else if (SettingsRow.WADMIN_TS_CREATE_MODE_ENUM == 2)
			{
				idCreateRB2.Checked = true;
			}
			else
			{
				idCreateRB3.Checked = true;
			}
			if (SettingsRow.WADMIN_TS_DEF_ENTRY_MODE_ENUM == 0)
			{
				idGrnDays.Checked = true;
			}
			else
			{
				idGrnWeeks.Checked = true;
			}
			idHoursPerDay.Text = ((double)SettingsRow.WADMIN_TS_HOURS_PER_DAY / 60000.0).ToString(Thread.CurrentThread.CurrentCulture);
			idHoursPerWeek.Text = ((double)SettingsRow.WADMIN_TS_HOURS_PER_WEEK / 60000.0).ToString(Thread.CurrentThread.CurrentCulture);
			idMaxHours.Text = ((double)SettingsRow.WADMIN_TS_MAX_HR_PER_TS / 60000.0).ToString(Thread.CurrentThread.CurrentCulture);
			idMinHours.Text = ((double)SettingsRow.WADMIN_TS_MIN_HR_PER_TS / 60000.0).ToString(Thread.CurrentThread.CurrentCulture);
			idMaxPerDay.Text = ((double)SettingsRow.WADMIN_TS_MAX_HR_PER_DAY / 60000.0).ToString(Thread.CurrentThread.CurrentCulture);
			if (!SettingsRow.IsWADMIN_TS_IS_FUTURE_REP_ALLOWEDNull() && SettingsRow.WADMIN_TS_IS_FUTURE_REP_ALLOWED)
			{
				idFutureCheckbox.Checked = true;
			}
			if (!SettingsRow.IsWADMIN_TS_IS_AUDIT_ENABLEDNull() && SettingsRow.WADMIN_TS_IS_AUDIT_ENABLED)
			{
				idAuditCheckbox.Checked = true;
			}
			if (!SettingsRow.IsWADMIN_TS_FIXED_APPROVAL_ROUTINGNull() && SettingsRow.WADMIN_TS_FIXED_APPROVAL_ROUTING)
			{
				idFixedApprovalRoutingCheckbox.Checked = true;
			}
			if (!SettingsRow.IsWADMIN_TS_IS_UNVERS_TASK_ALLOWEDNull() && SettingsRow.WADMIN_TS_IS_UNVERS_TASK_ALLOWED)
			{
				idUnverifiedCheckbox.Checked = true;
			}
			if (!SettingsRow.IsWADMIN_TS_PROJECT_MANAGER_COORDINATIONNull() && SettingsRow.WADMIN_TS_PROJECT_MANAGER_COORDINATION)
			{
				idProjectMangerAppovalEnabledRB.Checked = true;
				if (!SettingsRow.IsWADMIN_TS_PROJECT_MANAGER_APPROVALNull() && SettingsRow.WADMIN_TS_PROJECT_MANAGER_APPROVAL)
				{
					idRequireLineApprovalBeforeTimeSheetCheckBox.Checked = true;
				}
				else
				{
					idRequireLineApprovalBeforeTimeSheetCheckBox.Checked = false;
				}
			}
			else
			{
				idProjectMangerAppovalDisabledRB.Checked = true;
			}
			if (!SettingsRow.IsWADMIN_TS_FIXED_APPROVAL_ROUTINGNull() && !SettingsRow.IsWADMIN_TS_TIED_MODENull() && SettingsRow.WADMIN_TS_TIED_MODE)
			{
				idTiedModeCheckbox.Checked = true;
			}
			if (SettingsRow.WADMIN_TS_REPORT_UNIT_ENUM == 0)
			{
				idUnitRB1.Checked = true;
			}
			else
			{
				idUnitRB2.Checked = true;
			}
			idAllowProjectLevelCheckbox.Checked = SettingsRow.WADMIN_TS_ALLOW_PROJECT_LEVEL;
		}
		AddClientIDReferences();
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("TSSettings");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idSaveBtnTop);
		AddClientIDReference(idCancelBtnTop);
		AddClientIDReference(idSaveBtnBottom);
		AddClientIDReference(idCancelBtnBottom);
		AddClientIDReference(idPurgeBtn);
		AddClientIDReference(idPWACheckbox);
		AddClientIDReference(idFutureCheckbox);
		AddClientIDReference(idUnverifiedCheckbox);
		AddClientIDReference(idAllowProjectLevelCheckbox);
		AddClientIDReference(idProjectMangerAppovalEnabledRB);
		AddClientIDReference(idProjectMangerAppovalDisabledRB);
		AddClientIDReference(idRequireLineApprovalBeforeTimeSheetCheckBox);
		AddClientIDReference(idTiedModeCheckbox);
		AddClientIDReference(idAuditCheckbox);
		AddClientIDReference(idFixedApprovalRoutingCheckbox);
		AddClientIDReference(idCreateRB1);
		AddClientIDReference(idCreateRB2);
		AddClientIDReference(idCreateRB3);
		AddClientIDReference(idGrnDays);
		AddClientIDReference(idGrnWeeks);
		AddClientIDReference(idUnitRB1);
		AddClientIDReference(idUnitRB2);
		AddClientIDReference(idHoursPerDay);
		AddClientIDReference(idHoursPerWeek);
		AddClientIDReference(idMaxHours);
		AddClientIDReference(idMinHours);
		AddClientIDReference(idMaxPerDay);
	}

	protected void CancelBtn_OnClick(object sender, EventArgs e)
	{
		base.PjContext.RedirectPWAPage("Admin/Admin.aspx");
	}

	protected void PurgeBtn_OnClick(object sender, EventArgs e)
	{
		base.PjContext.TryPSITag(1646739u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			psi.AdminWebService.PurgeTimesheetAuditLog();
			AddPageError(GetLocalizedString("ADMIN_TSSETTING_ERROR_PURGED"));
		}, delegate
		{
			AddPageError(GetLocalizedString("ADMIN_TSSETTING_ERROR_GENERAL"));
		}, () => false);
	}

	protected void SaveBtn_OnClick(object sender, CommandEventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		if (idPWACheckbox.Checked)
		{
			SettingsRow.WADMIN_TS_DEF_DISPLAY_ENUM = 7;
		}
		else
		{
			SettingsRow.WADMIN_TS_DEF_DISPLAY_ENUM = 0;
		}
		if (idCreateRB1.Checked)
		{
			SettingsRow.WADMIN_TS_CREATE_MODE_ENUM = 1;
		}
		else if (idCreateRB2.Checked)
		{
			SettingsRow.WADMIN_TS_CREATE_MODE_ENUM = 2;
		}
		else
		{
			SettingsRow.WADMIN_TS_CREATE_MODE_ENUM = 0;
		}
		if (idGrnDays.Checked)
		{
			SettingsRow.WADMIN_TS_DEF_ENTRY_MODE_ENUM = 0;
		}
		else
		{
			SettingsRow.WADMIN_TS_DEF_ENTRY_MODE_ENUM = 1;
		}
		if (idUnitRB1.Checked)
		{
			SettingsRow.WADMIN_TS_REPORT_UNIT_ENUM = 0;
		}
		else
		{
			SettingsRow.WADMIN_TS_REPORT_UNIT_ENUM = 1;
		}
		SettingsRow.WADMIN_TS_ALLOW_PROJECT_LEVEL = idAllowProjectLevelCheckbox.Checked;
		try
		{
			double num = double.Parse(idHoursPerDay.Text, Thread.CurrentThread.CurrentCulture);
			if (num > 24.0 || num < 0.0)
			{
				idHoursPerDayVal.IsValid = false;
				return;
			}
			SettingsRow.WADMIN_TS_HOURS_PER_DAY = (int)(num * 60000.0);
		}
		catch (FormatException)
		{
			idHoursPerDayVal.IsValid = false;
			return;
		}
		try
		{
			double num2 = double.Parse(idHoursPerWeek.Text, Thread.CurrentThread.CurrentCulture);
			if (num2 > 168.0 || num2 < 0.0)
			{
				idHoursPerWeekVal.IsValid = false;
				return;
			}
			SettingsRow.WADMIN_TS_HOURS_PER_WEEK = (int)(num2 * 60000.0);
		}
		catch (FormatException)
		{
			idHoursPerWeekVal.IsValid = false;
			return;
		}
		double num3 = 0.0;
		try
		{
			double num4 = double.Parse(idMinHours.Text, Thread.CurrentThread.CurrentCulture);
			if (num4 > 999.0 || num4 < 0.0)
			{
				throw new FormatException();
			}
			num3 = num4;
			SettingsRow.WADMIN_TS_MIN_HR_PER_TS = (long)(num4 * 60000.0);
		}
		catch (FormatException)
		{
			idMinHoursVal.IsValid = false;
			return;
		}
		try
		{
			double num5 = double.Parse(idMaxHours.Text, Thread.CurrentThread.CurrentCulture);
			if (num5 > 999.0 || num5 < 0.0)
			{
				throw new FormatException();
			}
			if (num5 < num3)
			{
				idMinLessThanMaxVal.IsValid = false;
				return;
			}
			SettingsRow.WADMIN_TS_MAX_HR_PER_TS = (long)(num5 * 60000.0);
		}
		catch (FormatException)
		{
			idMaxHoursVal.IsValid = false;
			return;
		}
		try
		{
			double num6 = double.Parse(idMaxPerDay.Text, Thread.CurrentThread.CurrentCulture);
			if (num6 > 999.0 || num6 < 0.0)
			{
				throw new FormatException();
			}
			SettingsRow.WADMIN_TS_MAX_HR_PER_DAY = (long)(num6 * 60000.0);
		}
		catch (FormatException)
		{
			idMaxPerDayVal.IsValid = false;
			return;
		}
		SettingsRow.WADMIN_TS_IS_FUTURE_REP_ALLOWED = idFutureCheckbox.Checked;
		SettingsRow.WADMIN_TS_IS_AUDIT_ENABLED = idAuditCheckbox.Checked;
		SettingsRow.WADMIN_TS_FIXED_APPROVAL_ROUTING = idFixedApprovalRoutingCheckbox.Checked;
		SettingsRow.WADMIN_TS_IS_UNVERS_TASK_ALLOWED = idUnverifiedCheckbox.Checked;
		SettingsRow.WADMIN_TS_PROJECT_MANAGER_COORDINATION = idProjectMangerAppovalEnabledRB.Checked;
		SettingsRow.WADMIN_TS_PROJECT_MANAGER_APPROVAL = idRequireLineApprovalBeforeTimeSheetCheckBox.Checked;
		SettingsRow.WADMIN_TS_TIED_MODE = idTiedModeCheckbox.Checked;
		if (SettingsRow.WADMIN_TS_TIED_MODE)
		{
			SettingsRow.WADMIN_TS_PROJECT_MANAGER_COORDINATION = true;
			SettingsRow.WADMIN_DEFAULT_TRACKING_METHOD = 1;
			SettingsRow.WADMIN_IS_TRACKING_METHOD_LOCKED = true;
		}
		base.PjContext.TryPSITag(1646740u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			psi.AdminWebService.UpdateTimeSheetSettings(SettingsDataSet);
			base.CallbackScript.Add(new RedirectPWAPageAction("Admin/Admin.aspx")
			{
				ExitScript = "g_SkipBeforeUnload = true;"
			});
		}, delegate
		{
			AddPageError(GetLocalizedString("ADMIN_TSSETTING_ERROR_GENERAL"));
		}, () => false);
	}
}
