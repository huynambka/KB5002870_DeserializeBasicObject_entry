using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ServerConfigPage : PJWebPage
{
	protected CheckBox _entPublishMasterProjects;

	protected CheckBox _entProjectLocalBaseCalendars;

	protected PWADropdown _entCurrencyList;

	protected RadioButton _entPublishSingleCurrencies;

	protected RadioButton _entPublishAllCurrencies;

	protected TextBox _monthsBehind;

	protected bool _monthsBehindIsValid;

	protected TextBox _monthsAhead;

	protected bool _monthsAheadIsValid;

	protected PWAButton _saveButtonTop;

	protected PWAButton _cancelButtonTop;

	protected PWAButton _saveButtonBottom;

	protected PWAButton _cancelButtonBottom;

	protected XmlGrid _gridConflictingProjects;

	protected Label _lblConflict;

	protected Label _rmFeatureActivationResplanMigrationDescription;

	protected Label _rmFeatureActivationResplanMigrationStatus;

	protected HtmlTable _xmlGridProjList;

	protected string _ServerCurrency;

	protected RadioButton _fteBaseCalendar;

	protected RadioButton _fteHoursPerDay;

	protected TextBox _ResPlanHoursPerDay;

	protected TextBox _entProjectProfessionalVersions;

	protected CheckBox _entEnableOofExchangeIntegration;

	protected bool _resPlanHoursPerDayIsValid;

	protected bool _entProjectProfessionalVersionsIsValid = true;

	protected CheckBox _taskModeAllowManualPublish;

	protected RadioButton _taskModeDefaultManuallyScheduled;

	protected RadioButton _taskModeDefaultAutomaticallyScheduled;

	protected CheckBox _taskModeAllowDefaultOverride;

	protected CheckBox _rmFeatureActivationCheckBox;

	protected CheckBox _emailNotificationCheckBox;

	protected InputFormSection _entProjectProfessionalVersionsSection;

	protected InputFormSection _msxIntegrationSection;

	protected InputFormSection _rmFeatureActivationSection;

	protected InputFormSection _emailNotificationSection;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ServerConfig;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		AddClientIDReferences();
		base.OnPreRender(e);
	}

	private string GetProjectProfessionalVersions()
	{
		VersionsDataSet versionsDataSet = new VersionsDataSet();
		versionsDataSet = ((!base.PjContext.IsCentralAdmin) ? base.PjContext.PSI.AdminWebService.GetProjectProfessionalMinimumBuildNumbers() : base.PjContext.InProc.Admin.ElevatedGetProjectProfessionalMinimumBuildNumbers());
		IEnumerable<System.Version> values = from r in versionsDataSet.Versions.Rows.OfType<VersionsDataSet.VersionsRow>()
			select new System.Version(r.Major, r.Minor, r.Build, r.Revision);
		return string.Join(",", values);
	}

	private WebAdminDataSet.WebAdminDataTable ReadConfigSettings()
	{
		if (base.PjContext.IsCentralAdmin)
		{
			return base.PjContext.InProc.PWA.ElevatedAdminReadServerConfigSettings().WebAdmin;
		}
		return base.PjContext.PSI.PWAWebService.AdminReadServerConfigSettings().WebAdmin;
	}

	private ResourcePlanMigrationStatusSummary GetResourcePlanMigrationStatusSummary()
	{
		if (base.PjContext.IsCentralAdmin)
		{
			return base.PjContext.InProc.Engagement.ElevatedGetResourcePlanMigrationStatusSummary();
		}
		return base.PjContext.PSI.EngagementWebService.GetResourcePlanMigrationStatusSummary();
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		((Control)(object)_entProjectProfessionalVersionsSection).Visible = true;
		((Control)(object)_msxIntegrationSection).Visible = base.PjContext.IsCentralAdmin;
		DataTable dataTable = null;
		dataTable = ((!base.PjContext.IsCentralAdmin) ? base.PjContext.PSI.PWAWebService.AdminReadConflictingProjects(_ServerCurrency) : base.PjContext.InProc.PWA.ElevatedAdminReadConflictingProjects(_ServerCurrency));
		_gridConflictingProjects.DataSource = dataTable;
		((Control)(object)this).Page.DataBind();
		_ResPlanHoursPerDay.Style.Add("display", _fteHoursPerDay.Checked ? "" : "none");
		_xmlGridProjList.Style.Add("display", _entPublishSingleCurrencies.Checked ? "" : "none");
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_SERVERCONFIG");
		WebAdminDataSet.WebAdminDataTable webAdminDataTable = ReadConfigSettings();
		_ServerCurrency = webAdminDataTable[0].WADMIN_SERVER_CURRENCY;
		if (base.PjContext.Request["Currency"] != null)
		{
			_ServerCurrency = base.PjContext.Request["Currency"];
		}
		if (!((Page)(object)this).IsPostBack)
		{
			_entPublishMasterProjects.Checked = webAdminDataTable[0].WADMIN_DISPLAY_MASTER_IN_ENTERPRISE != 0;
			_entProjectLocalBaseCalendars.Checked = webAdminDataTable[0].WADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE != 0;
			_entPublishSingleCurrencies.Checked = webAdminDataTable[0].WADMIN_ENFORCE_CURRENCY != 0;
			_entPublishAllCurrencies.Checked = !_entPublishSingleCurrencies.Checked;
			CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.SpecificCultures);
			List<string> list = new List<string>(cultures.GetUpperBound(0));
			CultureInfo[] array = cultures;
			foreach (CultureInfo cultureInfo in array)
			{
				RegionInfo regionInfo = null;
				try
				{
					regionInfo = new RegionInfo(cultureInfo.LCID);
				}
				catch (Exception)
				{
					try
					{
						regionInfo = new RegionInfo(cultureInfo.Name);
					}
					catch (Exception)
					{
					}
				}
				if (regionInfo != null && !list.Contains(regionInfo.ISOCurrencySymbol))
				{
					list.Add(regionInfo.ISOCurrencySymbol);
				}
			}
			list.Sort();
			_entCurrencyList.DataSource = list;
			_entCurrencyList.SelectedValue = _ServerCurrency;
			XmlGridTextColumn value = new XmlGridTextColumn("ProjName", GetLocalizedString("ADMIN_ENTSET_PROJECT_NAME"), "PROJ_NAME", editable: false, base.PjContext);
			XmlGridTextColumn value2 = new XmlGridTextColumn("ProjCurrency", GetLocalizedString("ADMIN_ENTSET_CURRENCY"), "PROJ_OPT_CURRENCY_CODE", editable: false, base.PjContext);
			XmlGridStructure xmlGridStructure = new XmlGridStructure();
			xmlGridStructure.Columns.Add(value2);
			xmlGridStructure.Columns.Add(value);
			xmlGridStructure.AddSortColumn("ProjCurrency", ListSortDirection.Ascending);
			xmlGridStructure.KeyColumn = "PROJ_NAME";
			xmlGridStructure.ClientValidation = false;
			xmlGridStructure.SelectionType = XmlGridSelection.None;
			xmlGridStructure.AllowMultiSelect = false;
			xmlGridStructure.AllowRowInsert = false;
			xmlGridStructure.AllowRowDelete = false;
			_gridConflictingProjects.GridStructure = xmlGridStructure;
			_gridConflictingProjects.AllowPaging = false;
			_entPublishSingleCurrencies.Attributes.Add("onclick", "ChangeEnforcement(this);");
			_entPublishAllCurrencies.Attributes.Add("onclick", "ChangeEnforcement(this);");
			_monthsAhead.Text = webAdminDataTable[0].WADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD.ToString(Thread.CurrentThread.CurrentCulture);
			_monthsBehind.Text = webAdminDataTable[0].WADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND.ToString(Thread.CurrentThread.CurrentCulture);
			_fteBaseCalendar.EnableViewState = true;
			_fteHoursPerDay.EnableViewState = true;
			_ResPlanHoursPerDay.EnableViewState = true;
			if (webAdminDataTable[0].WADMIN_RESPLAN_FTE < 0m)
			{
				_fteBaseCalendar.Checked = true;
			}
			else
			{
				_fteHoursPerDay.Checked = true;
				_ResPlanHoursPerDay.Text = base.PjTextConverter.Duration.ToString(webAdminDataTable[0].WADMIN_RESPLAN_FTE, DurationFormatType.Hours);
			}
			_entProjectProfessionalVersionsSection.Description = PJUtility.GetLocalizedString("SC_ENT_PROJ_PRO_VERSIONS_DESCR", Admin.BaselineVersionsLookup[Admin.BaselineVersions.P16Baseline], Admin.BaselineVersionsLookup[Admin.BaselineVersions.P19Baseline], Admin.BaselineVersionsLookup[Admin.BaselineVersions.P16O365Baseline]);
			_entProjectProfessionalVersions.Text = GetProjectProfessionalVersions();
			if (base.PjContext.IsCentralAdmin)
			{
				_entEnableOofExchangeIntegration.Checked = !webAdminDataTable[0].IsNull("WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED") && webAdminDataTable[0].WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED;
			}
			_taskModeAllowManualPublish.Checked = !webAdminDataTable[0].IsNull("WADMIN_PUBLISH_MANUAL_TASKS") && webAdminDataTable[0].WADMIN_PUBLISH_MANUAL_TASKS;
			_taskModeDefaultManuallyScheduled.Checked = !webAdminDataTable[0].IsNull("WADMIN_SERVER_DEFAULT_TASK_MODE") && webAdminDataTable[0].WADMIN_SERVER_DEFAULT_TASK_MODE;
			_taskModeDefaultAutomaticallyScheduled.Checked = !_taskModeDefaultManuallyScheduled.Checked;
			_taskModeAllowDefaultOverride.Checked = webAdminDataTable[0].IsNull("WADMIN_LOCK_PRO_DEFAULT_TASK_MODE") || !webAdminDataTable[0].WADMIN_LOCK_PRO_DEFAULT_TASK_MODE;
			bool flag = !webAdminDataTable[0].IsNull("WADMIN_USE_ENGAGEMENTS") && webAdminDataTable[0].WADMIN_USE_ENGAGEMENTS;
			PJUtility.SendTraceTag(8757571u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Medium, "Resource Management feature status is {0}", flag ? "enabled" : "disabled");
			InitResourceEngagementSection(flag);
			_emailNotificationCheckBox.Checked = !webAdminDataTable[0].IsNull("WADMIN_IS_NOTIFICATION_ENABLED") && webAdminDataTable[0].WADMIN_IS_NOTIFICATION_ENABLED;
		}
		((Control)(object)_emailNotificationSection).Visible = true;
		LogUserEngagement("ServerConfig");
	}

	private void InitResourceEngagementSection(bool isRMFeatureActivated)
	{
		if (isRMFeatureActivated)
		{
			((Control)(object)_rmFeatureActivationSection).Visible = false;
			return;
		}
		_rmFeatureActivationResplanMigrationStatus.Visible = false;
		_rmFeatureActivationResplanMigrationDescription.Visible = false;
	}

	protected void SaveButton_OnClick(object sender, CommandEventArgs e)
	{
		WebAdminDataSet.WebAdminDataTable webAdminDataTable = ReadConfigSettings();
		webAdminDataTable[0].WADMIN_DISPLAY_MASTER_IN_ENTERPRISE = (byte)(_entPublishMasterProjects.Checked ? 1 : 0);
		webAdminDataTable[0].WADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE = (byte)(_entProjectLocalBaseCalendars.Checked ? 1 : 0);
		webAdminDataTable[0].WADMIN_ENFORCE_CURRENCY = (byte)(_entPublishSingleCurrencies.Checked ? 1 : 0);
		webAdminDataTable[0].WADMIN_SERVER_CURRENCY = _entCurrencyList.SelectedItem.Text;
		if (byte.TryParse(_monthsAhead.Text, out var result) && result >= 0 && result <= 36)
		{
			_monthsAheadIsValid = true;
			webAdminDataTable[0].WADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD = result;
		}
		else
		{
			_monthsAheadIsValid = false;
			AddPageError(GetLocalizedString("ADMIN_SERVERCONFIG_MONTHSAHEAD_RANGEINVALID"));
		}
		if (byte.TryParse(_monthsBehind.Text, out var result2) && result >= 0 && result <= 36)
		{
			_monthsBehindIsValid = true;
			webAdminDataTable[0].WADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND = result2;
		}
		else
		{
			_monthsBehindIsValid = false;
			AddPageError(GetLocalizedString("ADMIN_SERVERCONFIG_MONTHSBEHIND_RANGEINVALID"));
		}
		_resPlanHoursPerDayIsValid = true;
		if (_fteBaseCalendar.Checked)
		{
			webAdminDataTable[0].WADMIN_RESPLAN_FTE = -1m;
		}
		else
		{
			TextConverter textConverter = new TextConverter(base.PjContext);
			textConverter.Duration.DefaultFormat = DurationFormatType.Hours;
			if (textConverter.Duration.TryParse(_ResPlanHoursPerDay.Text, out int result3))
			{
				if (result3 < 0 || result3 > 14400)
				{
					AddPageError(GetLocalizedString("SC_RESPLAN_FTE_HOURS_PER_DAY_ERROR_TXT"));
					_resPlanHoursPerDayIsValid = false;
				}
				else
				{
					webAdminDataTable[0].WADMIN_RESPLAN_FTE = result3;
				}
			}
			else
			{
				AddPageError(GetLocalizedString("SC_RESPLAN_FTE_HOURS_PER_DAY_ERROR_TXT"));
				_resPlanHoursPerDayIsValid = false;
			}
		}
		try
		{
			if (string.IsNullOrEmpty(_entProjectProfessionalVersions.Text))
			{
				AddPageError(GetLocalizedString("ADMIN_PROJECT_PROFESSIONAL_VERSIONS_NULL"));
				_entProjectProfessionalVersionsIsValid = false;
			}
			else
			{
				webAdminDataTable[0].WADMIN_MIN_WINPROJ_BUILD_NUMBERS = _entProjectProfessionalVersions.Text;
				_entProjectProfessionalVersionsIsValid = true;
			}
		}
		catch (ArgumentException)
		{
			_entProjectProfessionalVersionsIsValid = false;
			AddPageError(GetLocalizedString("SC_PROJECT_VERSIONS_ERROR_TXT"));
		}
		catch (OverflowException)
		{
			_entProjectProfessionalVersionsIsValid = false;
			AddPageError(GetLocalizedString("SC_PROJECT_VERSIONS_ERROR_TXT"));
		}
		if (base.PjContext.IsCentralAdmin)
		{
			webAdminDataTable[0].SetWADMIN_EXCHANGE_INTEGRATION_ENABLEDNull();
			webAdminDataTable[0].WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED = _entEnableOofExchangeIntegration.Checked;
		}
		webAdminDataTable[0].WADMIN_PUBLISH_MANUAL_TASKS = _taskModeAllowManualPublish.Checked;
		webAdminDataTable[0].WADMIN_SERVER_DEFAULT_TASK_MODE = _taskModeDefaultManuallyScheduled.Checked;
		webAdminDataTable[0].WADMIN_LOCK_PRO_DEFAULT_TASK_MODE = !_taskModeAllowDefaultOverride.Checked;
		if (webAdminDataTable[0].IsNull("WADMIN_USE_ENGAGEMENTS") || !webAdminDataTable[0].WADMIN_USE_ENGAGEMENTS)
		{
			webAdminDataTable[0].WADMIN_USE_ENGAGEMENTS = _rmFeatureActivationCheckBox.Checked;
		}
		webAdminDataTable[0].WADMIN_IS_NOTIFICATION_ENABLED = _emailNotificationCheckBox.Checked;
		if (PageDataIsValid())
		{
			try
			{
				string text = string.Empty;
				if (base.PjContext.IsCentralAdmin)
				{
					base.PjContext.InProc.PWA.ElevatedAdminUpdateServerConfigSettings((WebAdminDataSet)webAdminDataTable.DataSet);
					base.PjContext.InProc.PWA.ElevatedAdminSetServerCurrency(_entCurrencyList.SelectedItem.Text);
					text = "?" + base.PjContext.SiteIdParameter;
				}
				else
				{
					base.PjContext.PSI.PWAWebService.AdminUpdateServerConfigSettings((WebAdminDataSet)webAdminDataTable.DataSet);
					base.PjContext.PSI.PWAWebService.AdminSetServerCurrency(_entCurrencyList.SelectedItem.Text);
				}
				base.CallbackScript.Add(new RedirectPWAPageAction("Admin/Admin.aspx" + text)
				{
					ExitScript = "g_SkipBeforeUnload = true;"
				});
			}
			catch (SoapException e2)
			{
				PSClientError pSClientError = new PSClientError(e2);
				PSErrorInfo[] allGeneralErrors = pSClientError.GetAllGeneralErrors();
				if (allGeneralErrors != null && allGeneralErrors.Length > 0)
				{
					for (int i = 0; i < allGeneralErrors.Length; i++)
					{
						if (allGeneralErrors[i].ErrId != PSErrorID.AdminInvalidProjectProfessionalVersion)
						{
							AddPageError(allGeneralErrors[i]);
						}
						else
						{
							AddPageError(GetLocalizedString("SC_PROJECT_VERSIONS_ERROR_TXT"));
						}
					}
				}
			}
		}
		base.CallbackScript.AddScript("document.body.style.cursor = '';");
	}

	private bool PageDataIsValid()
	{
		if (_resPlanHoursPerDayIsValid && _entProjectProfessionalVersionsIsValid && _monthsAheadIsValid)
		{
			return _monthsBehindIsValid;
		}
		return false;
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(_entPublishMasterProjects);
		AddClientIDReference(_entProjectLocalBaseCalendars);
		AddClientIDReference(_entCurrencyList);
		AddClientIDReference(_entPublishSingleCurrencies);
		AddClientIDReference(_entPublishAllCurrencies);
		AddClientIDReference((Control)(object)_rmFeatureActivationSection);
		AddClientIDReference(_rmFeatureActivationCheckBox);
		AddClientIDReference(_rmFeatureActivationResplanMigrationDescription);
		AddClientIDReference(_rmFeatureActivationResplanMigrationStatus);
		AddClientIDReference(_monthsBehind);
		AddClientIDReference(_monthsAhead);
		AddClientIDReference(_saveButtonTop);
		AddClientIDReference(_cancelButtonTop);
		AddClientIDReference(_saveButtonBottom);
		AddClientIDReference(_cancelButtonBottom);
		AddClientIDReference(_lblConflict);
		AddClientIDReference(_xmlGridProjList);
		AddClientIDReference(_fteBaseCalendar);
		AddClientIDReference(_fteHoursPerDay);
		AddClientIDReference(_ResPlanHoursPerDay);
		AddClientIDReference(_entProjectProfessionalVersions);
		AddClientIDReference(_taskModeAllowManualPublish);
		AddClientIDReference(_taskModeDefaultManuallyScheduled);
		AddClientIDReference(_taskModeDefaultAutomaticallyScheduled);
		AddClientIDReference(_taskModeAllowDefaultOverride);
		AddClientIDReference((Control)(object)_emailNotificationSection);
		AddClientIDReference(_emailNotificationCheckBox);
	}
}
