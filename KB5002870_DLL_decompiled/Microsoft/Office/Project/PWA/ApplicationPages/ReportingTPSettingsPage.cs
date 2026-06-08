using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ReportingTPSettingsPage : PJWebPage
{
	protected Literal _byWeekNotesLiteral;

	protected Literal _byFiscalPeriodLiteral;

	protected PWAButton _saveButtonTop;

	protected PWAButton _cancelButtonTop;

	protected PWAButton _saveButtonBottom;

	protected PWAButton _cancelButtonBottom;

	protected RadioButton _rbSyncDisabled;

	protected RadioButton _rbSyncByDay;

	protected RadioButton _rbSyncByWeek;

	protected RadioButton _rbSyncByMonth;

	protected RadioButton _rbSyncByFiscalPeriod;

	protected InputFormSection _reportingTPModeSection;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ReportingTPSettings;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("ADMIN_REPORTING_TPSETTINGS_PAGE_TITLE");
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("ReportingTPSettings");
		if (!CheckFeatureAndPermission())
		{
			base.PjContext.RedirectPWAPage("Admin/Admin.aspx");
		}
		if (((Control)(object)this).Page.IsPostBack)
		{
			Admin.ReportingTimephasedMode clientReportingTPMode = GetClientReportingTPMode();
			if (clientReportingTPMode != GetServerReportingTPMode())
			{
				base.PjContext.PSI.PWAWebService.SetReportingTimephasedMode((int)clientReportingTPMode);
				base.PjContext.RedirectPWAPage("Admin/Admin.aspx");
			}
		}
		else
		{
			SetClientReportingTPMode();
		}
	}

	private void AddClientIDReferences()
	{
		string text = base.PjContext.Site.Url;
		if (!KillSwitch.ProjectSiteEncodeKillSwitch_IsActivated)
		{
			text = SPHttpUtility.HtmlUrlAttributeEncode(text);
		}
		_byWeekNotesLiteral.Text = PJUtility.GetLocalizedString("ADMIN_REPORTING_TPSETTINGS_PAGE_SECTION_OPTION_BYWEEK_DESCRIPTION", text);
		_byFiscalPeriodLiteral.Text = PJUtility.GetLocalizedString("ADMIN_REPORTING_TPSETTINGS_PAGE_SECTION_OPTION_BYFISCALPERIOD_DESCRIPTION", text);
		AddClientIDReference(_saveButtonTop);
		AddClientIDReference(_cancelButtonTop);
		AddClientIDReference(_saveButtonBottom);
		AddClientIDReference(_cancelButtonBottom);
		AddClientIDReference(_rbSyncDisabled);
		AddClientIDReference(_rbSyncByDay);
		AddClientIDReference(_rbSyncByWeek);
		AddClientIDReference(_rbSyncByMonth);
		AddClientIDReference(_rbSyncByFiscalPeriod);
		AddClientIDReference((Control)(object)_reportingTPModeSection);
	}

	private Admin.ReportingTimephasedMode GetClientReportingTPMode()
	{
		Admin.ReportingTimephasedMode result = Admin.ReportingTimephasedMode.Daily;
		if (_rbSyncDisabled.Checked)
		{
			result = Admin.ReportingTimephasedMode.Disabled;
		}
		else if (_rbSyncByDay.Checked)
		{
			result = Admin.ReportingTimephasedMode.Daily;
		}
		else if (_rbSyncByWeek.Checked)
		{
			result = Admin.ReportingTimephasedMode.Weekly;
		}
		else if (_rbSyncByMonth.Checked)
		{
			result = Admin.ReportingTimephasedMode.Monthly;
		}
		else if (_rbSyncByFiscalPeriod.Checked)
		{
			result = Admin.ReportingTimephasedMode.FiscalYear;
		}
		return result;
	}

	private void SetClientReportingTPMode()
	{
		switch (GetServerReportingTPMode())
		{
		case Admin.ReportingTimephasedMode.Disabled:
			_rbSyncDisabled.Checked = true;
			break;
		case Admin.ReportingTimephasedMode.Daily:
			_rbSyncByDay.Checked = true;
			break;
		case Admin.ReportingTimephasedMode.Weekly:
			_rbSyncByWeek.Checked = true;
			break;
		case Admin.ReportingTimephasedMode.Monthly:
			_rbSyncByMonth.Checked = true;
			break;
		case Admin.ReportingTimephasedMode.FiscalYear:
			_rbSyncByFiscalPeriod.Checked = true;
			break;
		}
	}

	private Admin.ReportingTimephasedMode GetServerReportingTPMode()
	{
		return (Admin.ReportingTimephasedMode)base.PjContext.PSI.PWAWebService.GetReportingTimephasedMode();
	}

	private bool CheckFeatureAndPermission()
	{
		Guid guid = new Guid("15dfb9ae-f0a2-4707-b399-ae6b5f281b94");
		if (!SPKillSwitch.IsActivated(guid, "1/11/2018", "ProjectServer_ReportingRollupPermissionCheck"))
		{
			if (base.PjContext.PSI.PWAWebService.IsReportingRollupFeatureEnabled())
			{
				return base.PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ManageServerConfiguration];
			}
			return false;
		}
		return base.PjContext.PSI.PWAWebService.IsReportingRollupFeatureEnabled();
	}

	protected override void OnPreRender(EventArgs e)
	{
		AddClientIDReferences();
		base.OnPreRender(e);
	}
}
