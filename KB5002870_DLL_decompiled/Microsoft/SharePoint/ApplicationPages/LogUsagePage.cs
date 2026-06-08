using System;
using System.Data.SqlClient;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class LogUsagePage : OperationsPage
{
	protected Label LabelErrorMessage;

	protected Button BtnSetUsage;

	protected Button BtnInvokeUsage;

	protected TextBox TxtLogDirectory;

	protected CheckBoxList CblUsageDefinitionList;

	protected ContentDatabaseSection LoggingDatabaseSection;

	protected HyperLink UsageTimerJobsLinkId;

	protected HyperLink HealthProvidersLinkId;

	protected CheckBox CbHealthEnabled;

	protected CheckBox CbUsageEnabled;

	protected override bool AccessibleBySharePointAdminGroup => false;

	public override string PageToRedirectOnCancel => RedirectAddress();

	public override string PageToRedirectOnOK => RedirectAddress();

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Page.IsPostBack)
		{
			LoadPageControls();
		}
	}

	protected void CustomLogDirectoryValidation_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		bool isValid = !IsLoggingEnabled() || SPUtilityInternal.IsLogLocationValid(TxtLogDirectory.Text, 181);
		e.IsValid = isValid;
	}

	protected void CbUsageEnabledChanged(object sender, EventArgs e)
	{
		bool enabled = CbUsageEnabled.Checked;
		TxtLogDirectory.Enabled = enabled;
		foreach (ListItem item in CblUsageDefinitionList.Items)
		{
			item.Enabled = enabled;
		}
	}

	protected void CBCheckedChanged(object sender, EventArgs e)
	{
		bool enabled = IsLoggingEnabled();
		TxtLogDirectory.Enabled = enabled;
	}

	protected void BtnSetUsage_Click(object sender, EventArgs e)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		if (!Page.IsValid)
		{
			LabelErrorMessage.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("InvalidInputInWebForm", new object[0]));
			return;
		}
		SPLongOperation val = new SPLongOperation((Page)this);
		try
		{
			val.Begin();
			ProvisionUsageService();
			PersistUsageManagerSettings();
			PersistUsageProviderChanges();
			PersistLoggingDatabaseSettings();
			PersistHealthLoggingSettings();
			val.End(RedirectAddress(), (SPRedirectFlags)17, Context, (string)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void LoadPageControls()
	{
		bool flag = true;
		bool flag2 = false;
		SPUsageManager local = SPUsageManager.Local;
		CblUsageDefinitionList.Items.Clear();
		foreach (SPUsageDefinition item in (SPPersistedObjectCollection<SPUsageDefinition>)(object)local.RegisteredUsageDefinitions)
		{
			if (!item.Hidden)
			{
				ListItem listItem = new ListItem();
				listItem.Text = ((!string.IsNullOrEmpty(item.Description)) ? SPHttpUtility.HtmlEncode(item.Description) : SPHttpUtility.HtmlEncode(((SPPersistedObject)item).TypeName));
				listItem.Value = ((SPPersistedObject)item).Id.ToString();
				listItem.Selected = item.Enabled;
				CblUsageDefinitionList.Items.Add(listItem);
			}
			flag &= !item.Enabled;
			flag2 = true;
		}
		TxtLogDirectory.Text = SPHttpUtility.NoEncode(local.UsageLogDir);
		SPTimerService timerService = SPFarm.Local.TimerService;
		if ((SPPersistedObject)(object)timerService != (SPPersistedObject)null)
		{
			HealthProvidersLinkId.NavigateUrl = "/_admin/ServiceJobDefinitions.aspx?" + SPHttpUtility.UrlKeyValueEncode("View", "1") + "&" + SPHttpUtility.UrlKeyValueEncode("ServiceId", ((SPPersistedObject)timerService).Id.ToString());
		}
		SPUsageService local2 = SPUsageService.Local;
		if ((SPPersistedObject)(object)local2 != (SPPersistedObject)null)
		{
			UsageTimerJobsLinkId.NavigateUrl = "/_admin/ServiceJobDefinitions.aspx?" + SPHttpUtility.UrlKeyValueEncode("View", "1") + "&" + SPHttpUtility.UrlKeyValueEncode("ServiceId", ((SPPersistedObject)local2).Id.ToString());
		}
		if (flag2)
		{
			CbUsageEnabled.Checked = AreUsageProvidersEnabled();
			flag &= !CbUsageEnabled.Checked;
			CbHealthEnabled.Checked = AreHealthProvidersEnabled();
			flag &= !CbHealthEnabled.Checked;
		}
		else
		{
			CbUsageEnabled.Enabled = false;
			CbHealthEnabled.Enabled = false;
			flag = false;
		}
		SPUsageApplicationProxy val = SPUsageApplicationProxy.Default;
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			LoggingDatabaseSection.ConnectionString = val.UsageDataProcessor.DatabaseConnectionString;
		}
		else
		{
			SPDatabaseParameters val2 = SPDatabaseParameters.CreateParameters("WSS_Logging", (SPDatabaseParameterOptions)2);
			LoggingDatabaseSection.ConnectionString = val2.ConnectionString;
			flag = true;
		}
		if (flag)
		{
			LoggingDatabaseSection.DisplayMode = (ContentDatabaseSectionMode)0;
		}
		else
		{
			LoggingDatabaseSection.DisplayMode = (ContentDatabaseSectionMode)2;
		}
	}

	private bool IsLoggingEnabled()
	{
		bool result = false;
		foreach (ListItem item in CblUsageDefinitionList.Items)
		{
			if (item.Selected)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void PersistUsageManagerSettings()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		SPUsageManager val = SPUsageManager.Local;
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			val = new SPUsageManager(SPFarm.Local);
		}
		val.LoggingEnabled = CbUsageEnabled.Checked && IsLoggingEnabled();
		if (val.LoggingEnabled)
		{
			val.UsageLogDir = TxtLogDirectory.Text.Trim();
		}
		((SPPersistedObject)val).Update();
		((SPPersistedObject)val).Provision();
		SPUsageService local = SPUsageService.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			SPUsageProcessingJobDefinition usageJobDefinition = local.GetUsageJobDefinition<SPUsageProcessingJobDefinition>(SPUsageProcessingJobDefinition.DefaultJobName);
			if ((SPPersistedObject)(object)usageJobDefinition != (SPPersistedObject)null && ((SPJobDefinition)usageJobDefinition).IsDisabled == val.LoggingEnabled)
			{
				((SPJobDefinition)usageJobDefinition).IsDisabled = !val.LoggingEnabled;
				((SPPersistedObject)usageJobDefinition).Update();
			}
		}
	}

	private static void ProvisionUsageService()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SPUsageService local = SPUsageService.Local;
		if (!((SPPersistedObject)(object)local == (SPPersistedObject)null))
		{
			if ((int)((SPPersistedObject)local).Status != 0)
			{
				((SPPersistedObject)local).Provision();
				((SPPersistedObject)local).Update();
			}
			local.ProvisionUsageServiceInstances();
		}
	}

	private void PersistUsageProviderChanges()
	{
		SPUsageManager local = SPUsageManager.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			return;
		}
		foreach (ListItem item in CblUsageDefinitionList.Items)
		{
			if (!GlobalAdminPageBase.IsValidGuid(item.Value))
			{
				continue;
			}
			Guid guid = new Guid(item.Value);
			SPUsageDefinition value = ((SPPersistedObjectCollection<SPUsageDefinition>)(object)local.RegisteredUsageDefinitions).GetValue<SPUsageDefinition>(guid);
			if (!((SPPersistedObject)(object)value == (SPPersistedObject)null))
			{
				if (!CbUsageEnabled.Checked)
				{
					item.Selected = false;
				}
				if (item.Selected != value.Enabled)
				{
					value.Enabled = item.Selected;
					((SPPersistedObject)value).Update();
					SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
					ULSEvent.eventWSS_UsageProviderChange.Send(value.Description, value.Enabled ? "enabled" : "disabled", ((SPPrincipal)contextWeb.CurrentUser).LoginName, Dns.GetHostName());
				}
			}
		}
	}

	private void PersistLoggingDatabaseSettings()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		SPUsageApplicationProxy val = SPUsageApplicationProxy.Default;
		SPUsageApplication val2 = (((SPPersistedObject)(object)val != (SPPersistedObject)null) ? val.UsageApplication : null);
		if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null)
		{
			SPUsageService local = SPUsageService.Local;
			if ((int)((SPPersistedObject)local).Status != 0)
			{
				((SPPersistedObject)local).Provision();
				((SPPersistedObject)local).Update();
			}
			SPDatabaseParameters val3 = SPDatabaseParameters.FromConnectionString(LoggingDatabaseSection.ConnectionString, (SPDatabaseParameterOptions)0);
			SPDiagnosticsProvider.DisableAll(((SPPersistedObject)local).Farm);
			val2 = local.ProvisionApplicationAndProxy(SPUsageApplication.GenerateUniqueName(), val3);
			return;
		}
		SPUsageDatabase usageDatabase = val2.UsageDatabase;
		SafeSqlConnectionStringBuilder val4 = (((SPPersistedObject)(object)usageDatabase != (SPPersistedObject)null) ? ((SPDatabase)usageDatabase).ConnectionString : null);
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(LoggingDatabaseSection.ConnectionString);
		if ((SPPersistedObject)(object)usageDatabase == (SPPersistedObject)null || val4 == null || !SPUtility.StsCompareStrings(val4.DataSource, sqlConnectionStringBuilder.DataSource) || !SPUtility.StsCompareStrings(val4.InitialCatalog, sqlConnectionStringBuilder.InitialCatalog))
		{
			SPDatabaseParameters val5 = SPDatabaseParameters.FromConnectionString(sqlConnectionStringBuilder.ConnectionString, (SPDatabaseParameterOptions)0);
			SPDiagnosticsProvider.DisableAll(((SPPersistedObject)val2).Farm);
			val2.AttachDatabase(val5);
			((SPPersistedObject)val2).Provision();
			((SPPersistedObject)val2).Update();
		}
		else if (!val4.IntegratedSecurity && !sqlConnectionStringBuilder.IntegratedSecurity && (string.CompareOrdinal(val4.UserID, sqlConnectionStringBuilder.UserID) != 0 || string.CompareOrdinal(val4.Password, sqlConnectionStringBuilder.Password) != 0))
		{
			((SPDatabase)usageDatabase).Username = sqlConnectionStringBuilder.UserID;
			((SPDatabase)usageDatabase).Password = sqlConnectionStringBuilder.Password;
			((SPPersistedObject)usageDatabase).Update();
		}
	}

	private static string RedirectAddress()
	{
		return "/monitoring.aspx";
	}

	private bool AreUsageProvidersEnabled()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			return false;
		}
		if (!IsLoggingEnabled())
		{
			return false;
		}
		SPUsageService local2 = SPUsageService.Local;
		if ((int)((SPPersistedObject)local2).Status != 0)
		{
			return false;
		}
		bool result = false;
		SPUsageApplicationProxy val = SPUsageApplicationProxy.Default;
		SPUsageApplication val2 = (((SPPersistedObject)(object)val != (SPPersistedObject)null) ? val.UsageApplication : null);
		if ((SPPersistedObject)(object)val2 != (SPPersistedObject)null)
		{
			result = true;
		}
		return result;
	}

	private static bool AreHealthProvidersEnabled()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			return false;
		}
		bool result = false;
		SPPersistedTypeCollection val = new SPPersistedTypeCollection(local, typeof(SPDiagnosticsProvider));
		foreach (SPDiagnosticsProvider item in val)
		{
			SPDiagnosticsProvider val2 = item;
			if (!((SPJobDefinition)val2).IsDisabled)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void PersistHealthLoggingSettings()
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			return;
		}
		if (CbHealthEnabled.Checked)
		{
			if (!AreHealthProvidersEnabled())
			{
				SPDiagnosticsProvider.EnableAll(local);
			}
		}
		else
		{
			SPDiagnosticsProvider.DisableAll(local);
		}
	}
}
