using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.DirectorySoap;
using Microsoft.SharePoint.EmailIntegration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class IncomingEmailPage : OperationsPage
{
	private static readonly Guid s_notSupportAutomaticModeKillSwitch = new Guid("022bd3d4-2de8-4f6c-819e-2bfc5dfe4537");

	protected RadioButton IncomingEmailOn;

	protected RadioButton IncomingEmailOff;

	protected RadioButton DirManEnabledLocal;

	protected RadioButton DirManEnabledRemote;

	protected RadioButton DirManEnabledFalse;

	protected RadioButton DirManSupportsDLsTrue;

	protected RadioButton DirManSupportsDLsFalse;

	protected RadioButton DirManDLsRequireAuthTrue;

	protected RadioButton DirManDLsRequireAuthFalse;

	protected RadioButton SettingsModeAutomatic;

	protected RadioButton SettingsModeManual;

	protected RadioButton IPRestrictionOn;

	protected RadioButton IPRestrictionOff;

	protected TextBox TxtDisplayAddress;

	protected TextBox TxtEmailDropFolder;

	protected TextBox TxtDirManUrl;

	protected TextBox TxtServerAddress;

	protected TextBox IPRestrictionList;

	protected TextBox TxtADContainerObject;

	protected CheckBox ChkCreate;

	protected CheckBox ChkModify;

	protected CheckBox ChkRename;

	protected CheckBox ChkDelete;

	protected RequiredFieldValidator ReqValADContainerObject;

	protected RequiredFieldValidator ReqValEmailDropFolder;

	protected RequiredFieldValidator ReqValDirManUrl;

	private SPIncomingEmailService m_EmailService;

	private SPIncomingEmailServiceInstance m_LocalEmailInstance;

	protected Label LabelMessage;

	private bool? m_AutomaticSettingsAvailable = null;

	protected override bool AccessibleBySharePointAdminGroup => false;

	private SPIncomingEmailServiceInstance LocalEmailInstance
	{
		get
		{
			if ((SPPersistedObject)(object)m_LocalEmailInstance == (SPPersistedObject)null)
			{
				m_LocalEmailInstance = ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<SPIncomingEmailServiceInstance>();
			}
			return m_LocalEmailInstance;
		}
	}

	protected bool AutomaticSettingsAvailable
	{
		get
		{
			if (SPKillSwitch.IsActivated(s_notSupportAutomaticModeKillSwitch, "7/12/2018", "notSupportAutomaticMode"))
			{
				if (!m_AutomaticSettingsAvailable.HasValue)
				{
					if (((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)SPFarm.Local.TimerService).Instances).Count > 1)
					{
						m_AutomaticSettingsAvailable = true;
					}
					else
					{
						SPIisSmtpServer defaultInstance = SPIisSmtpServer.GetDefaultInstance();
						try
						{
							if (defaultInstance == null || string.IsNullOrEmpty(defaultInstance.DropDirectory))
							{
								m_AutomaticSettingsAvailable = false;
							}
							else
							{
								m_AutomaticSettingsAvailable = true;
							}
						}
						finally
						{
							((IDisposable)defaultInstance)?.Dispose();
						}
					}
				}
			}
			else
			{
				m_AutomaticSettingsAvailable = false;
			}
			return m_AutomaticSettingsAvailable.Value;
		}
	}

	protected bool AdvancedSettingsConfigured => !m_EmailService.UseAutomaticSettings;

	protected override void OnLoad(EventArgs args)
	{
		base.OnLoad(args);
		m_EmailService = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPIncomingEmailService>();
		if (!base.IsPostBack)
		{
			InitPropertyValues();
		}
	}

	protected string GetRefreshJavaScript(CheckBox[][] enablingControls, WebControl[] dependentControls)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{\nvar isEnabled = true;\n");
		foreach (CheckBox[] array in enablingControls)
		{
			stringBuilder.Append("{\nvar clause = false;\n");
			CheckBox[] array2 = array;
			foreach (CheckBox checkBox in array2)
			{
				stringBuilder.Append("clause |= document.getElementById(\"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(checkBox.ClientID));
				stringBuilder.Append("\").checked;\n");
			}
			stringBuilder.Append("isEnabled &= clause;\n}\n");
		}
		foreach (WebControl webControl in dependentControls)
		{
			stringBuilder.Append("document.getElementById(\"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(webControl.ClientID));
			stringBuilder.Append("\").disabled = !isEnabled;\n");
		}
		stringBuilder.Append("}\n");
		return stringBuilder.ToString();
	}

	protected string GetRefreshJavaScriptHideSection(CheckBox[][] enablingControls, Control[] dependentControls)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{\nvar isEnabled = true;\nvar dispValue = true;\n");
		foreach (CheckBox[] array in enablingControls)
		{
			stringBuilder.Append("{\nvar clause = false;\n");
			CheckBox[] array2 = array;
			foreach (CheckBox checkBox in array2)
			{
				stringBuilder.Append("clause |= document.getElementById(\"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(checkBox.ClientID));
				stringBuilder.Append("\").checked;\n");
			}
			stringBuilder.Append("isEnabled &= clause;\n}\n");
			stringBuilder.Append("if(isEnabled) {dispValue=true;}\nelse {dispValue=false;}\n");
		}
		foreach (Control control in dependentControls)
		{
			stringBuilder.Append("ShowHideInputFormSection(\"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(control.ClientID));
			stringBuilder.Append("\", dispValue);\n");
		}
		stringBuilder.Append("}\n");
		return stringBuilder.ToString();
	}

	protected string GetRefreshJavaScriptHideArea(CheckBox[][] enablingControls, string[] dependentControls)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{\nvar isEnabled = true;\nvar dispValue = '';\n");
		foreach (CheckBox[] array in enablingControls)
		{
			stringBuilder.Append("{\nvar clause = false;\n");
			CheckBox[] array2 = array;
			foreach (CheckBox checkBox in array2)
			{
				stringBuilder.Append("clause |= document.getElementById(\"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(checkBox.ClientID));
				stringBuilder.Append("\").checked;\n");
			}
			stringBuilder.Append("isEnabled &= clause;\n}\n");
			stringBuilder.Append("if(isEnabled) {dispValue='';}\nelse {dispValue='none';}\n");
		}
		foreach (string text in dependentControls)
		{
			stringBuilder.Append("document.getElementById(\"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
			stringBuilder.Append("\").style.display = dispValue;\n");
		}
		stringBuilder.Append("}\n");
		return stringBuilder.ToString();
	}

	protected string GetRefreshJavaScriptHideAreaOr(CheckBox[][] enablingControls, string[] dependentControls)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{\nvar isEnabled = false;\nvar dispValue = '';\n");
		foreach (CheckBox[] array in enablingControls)
		{
			stringBuilder.Append("{\nvar clause = false;\n");
			CheckBox[] array2 = array;
			foreach (CheckBox checkBox in array2)
			{
				stringBuilder.Append("clause |= document.getElementById(\"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(checkBox.ClientID));
				stringBuilder.Append("\").checked;\n");
			}
			stringBuilder.Append("isEnabled |= clause;\n}\n");
			stringBuilder.Append("if(isEnabled) {dispValue='';}\nelse {dispValue='none';}\n");
		}
		foreach (string text in dependentControls)
		{
			stringBuilder.Append("document.getElementById(\"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
			stringBuilder.Append("\").style.display = dispValue;\n");
		}
		stringBuilder.Append("}\n");
		return stringBuilder.ToString();
	}

	private void InitPropertyValues()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		if (m_EmailService.Enabled)
		{
			IncomingEmailOn.Checked = true;
		}
		else
		{
			IncomingEmailOff.Checked = true;
		}
		if (SPKillSwitch.IsActivated(s_notSupportAutomaticModeKillSwitch, "7/12/2018", "notSupportAutomaticMode"))
		{
			if (m_EmailService.UseAutomaticSettings)
			{
				SettingsModeAutomatic.Checked = true;
			}
			else
			{
				SettingsModeManual.Checked = true;
			}
		}
		else
		{
			SettingsModeManual.Checked = true;
		}
		if (m_EmailService.UseDirectoryManagementService)
		{
			if (m_EmailService.RemoteDirectoryManagementService)
			{
				DirManEnabledRemote.Checked = true;
			}
			else
			{
				DirManEnabledLocal.Checked = true;
			}
		}
		else
		{
			DirManEnabledFalse.Checked = true;
		}
		TxtDirManUrl.Text = SPHttpUtility.NoEncode(m_EmailService.DirectoryManagementServiceUrl);
		SPEWSADManager val = new SPEWSADManager();
		try
		{
			string aDContainer = val.ADContainer;
			if (aDContainer != null)
			{
				TxtADContainerObject.Text = aDContainer;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPEWSApprovalManager val2 = new SPEWSApprovalManager();
		ChkCreate.Checked = val2.RequireCreateDLApproval;
		ChkRename.Checked = val2.RequireRenameDLApproval;
		ChkModify.Checked = val2.RequireModifyDLApproval;
		ChkDelete.Checked = val2.RequireDeleteDLApproval;
		string text = "";
		try
		{
			SPIisSmtpServer defaultInstance = SPIisSmtpServer.GetDefaultInstance();
			try
			{
				text = defaultInstance.FullyQualifiedDomainName;
			}
			finally
			{
				((IDisposable)defaultInstance)?.Dispose();
			}
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(m_EmailService.ServerDisplayAddress))
		{
			TxtDisplayAddress.Text = text;
		}
		else
		{
			TxtDisplayAddress.Text = SPHttpUtility.NoEncode(m_EmailService.ServerDisplayAddress);
		}
		if (string.IsNullOrEmpty(m_EmailService.ServerAddress))
		{
			TxtServerAddress.Text = text;
		}
		else
		{
			TxtServerAddress.Text = SPHttpUtility.NoEncode(m_EmailService.ServerAddress);
		}
		if (m_EmailService.DLsRequireAuthenticatedSenders)
		{
			DirManDLsRequireAuthTrue.Checked = true;
		}
		else
		{
			DirManDLsRequireAuthFalse.Checked = true;
		}
		if (m_EmailService.DistributionGroupsEnabled)
		{
			DirManSupportsDLsTrue.Checked = true;
		}
		else
		{
			DirManSupportsDLsFalse.Checked = true;
		}
		if (SPKillSwitch.IsActivated(s_notSupportAutomaticModeKillSwitch, "7/12/2018", "notSupportAutomaticMode"))
		{
			if (m_EmailService.GetIPRestrictionList() == null)
			{
				IPRestrictionOff.Checked = true;
			}
			else
			{
				IPRestrictionOn.Checked = true;
				IPRestrictionList.Text = SPHttpUtility.NoEncode(BuildIPRestrictionList(m_EmailService.GetIPRestrictionList()));
			}
		}
		TxtEmailDropFolder.Text = SPHttpUtility.NoEncode(m_EmailService.DropFolder);
	}

	private string BuildIPRestrictionList(string[] ipList)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string value in ipList)
		{
			stringBuilder.AppendLine(value);
		}
		return stringBuilder.ToString();
	}

	private string[] ParseIPRestrictionList(string listText)
	{
		List<string> list = new List<string>();
		StringReader stringReader = new StringReader(listText);
		string item;
		while ((item = stringReader.ReadLine()) != null)
		{
			list.Add(item);
		}
		return list.ToArray();
	}

	private void SetConfigurationFromForm()
	{
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Expected O, but got Unknown
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Expected O, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected O, but got Unknown
		bool flag = IncomingEmailOn.Checked;
		bool flag2 = DirManEnabledLocal.Checked || DirManEnabledRemote.Checked;
		bool distributionGroupsEnabled = DirManSupportsDLsTrue.Checked;
		bool flag3 = false;
		bool flag4 = false;
		bool enabled = m_EmailService.Enabled;
		if (flag)
		{
			if (SPKillSwitch.IsActivated(s_notSupportAutomaticModeKillSwitch, "7/12/2018", "notSupportAutomaticMode"))
			{
				if (SettingsModeAutomatic.Checked)
				{
					if (!enabled || !m_EmailService.UseAutomaticSettings)
					{
						flag3 = true;
					}
					m_EmailService.UseAutomaticSettings = true;
					if (IPRestrictionOn.Checked)
					{
						flag4 = true;
						m_EmailService.ChangeIPRestrictionList(ParseIPRestrictionList(IPRestrictionList.Text));
					}
					else if (IPRestrictionOff.Checked)
					{
						if (m_EmailService.GetIPRestrictionList() != null)
						{
							flag4 = true;
						}
						m_EmailService.ChangeIPRestrictionList((string[])null);
					}
				}
				else if (SettingsModeManual.Checked)
				{
					m_EmailService.UseAutomaticSettings = false;
					m_EmailService.DropFolder = TxtEmailDropFolder.Text;
				}
			}
			else
			{
				m_EmailService.UseAutomaticSettings = false;
				m_EmailService.DropFolder = TxtEmailDropFolder.Text;
			}
			m_EmailService.UseDirectoryManagementService = flag2;
			if (flag2)
			{
				m_EmailService.ServerAddress = TxtServerAddress.Text;
				if (DirManEnabledRemote.Checked)
				{
					m_EmailService.RemoteDirectoryManagementService = true;
					m_EmailService.DirectoryManagementServiceUrl = TxtDirManUrl.Text;
					m_EmailService.DirectoryManagementServiceVersion = QueryDirectoryManagementServiceVersion();
				}
				else
				{
					m_EmailService.RemoteDirectoryManagementService = false;
					SPEWSADManager val = new SPEWSADManager();
					try
					{
						_ = val.ADContainer;
						val.ADContainer = TxtADContainerObject.Text;
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
					bool requireCreateDLApproval = ChkCreate.Checked;
					bool requireRenameDLApproval = ChkRename.Checked;
					bool requireModifyDLApproval = ChkModify.Checked;
					bool requireDeleteDLApproval = ChkDelete.Checked;
					SPEWSApprovalManager val2 = new SPEWSApprovalManager();
					val2.RequireCreateDLApproval = requireCreateDLApproval;
					val2.RequireRenameDLApproval = requireRenameDLApproval;
					val2.RequireModifyDLApproval = requireModifyDLApproval;
					val2.RequireDeleteDLApproval = requireDeleteDLApproval;
				}
				m_EmailService.DLsRequireAuthenticatedSenders = DirManDLsRequireAuthTrue.Checked;
				m_EmailService.DistributionGroupsEnabled = distributionGroupsEnabled;
			}
			m_EmailService.ServerDisplayAddress = TxtDisplayAddress.Text;
		}
		m_EmailService.Enabled = flag;
		((SPPersistedObject)m_EmailService).Update();
		if (!SPKillSwitch.IsActivated(s_notSupportAutomaticModeKillSwitch, "7/12/2018", "notSupportAutomaticMode"))
		{
			return;
		}
		if (flag3)
		{
			LocalEmailInstance.GetSettingsFromIis();
			if (((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)SPFarm.Local.TimerService).Instances).Count > 1)
			{
				m_EmailService.ScheduleAutomaticSettingsUpdate();
			}
		}
		if (!flag4)
		{
			return;
		}
		LocalEmailInstance.PushSettingsToIis();
		if (((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)SPFarm.Local.TimerService).Instances).Count > 1)
		{
			string text = "Push SMTP IP restriction settings";
			SPSmtpSettingsPushJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)m_EmailService).JobDefinitions).GetValue<SPSmtpSettingsPushJobDefinition>(text);
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				value = new SPSmtpSettingsPushJobDefinition(text, (SPService)(object)m_EmailService);
				((SPJobDefinition)value).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
				((SPPersistedObject)value).Update();
			}
		}
	}

	protected int QueryDirectoryManagementServiceVersion()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (!m_EmailService.RemoteDirectoryManagementService || string.IsNullOrEmpty(m_EmailService.DirectoryManagementServiceUrl))
		{
			return 2;
		}
		try
		{
			SPDirectoryManagementProxy directoryManagementService = m_EmailService.DirectoryManagementService;
			int version = directoryManagementService.GetVersion();
			if (version > 2)
			{
				return 2;
			}
			return version;
		}
		catch (SoapException)
		{
			return 1;
		}
		catch (Exception ex2)
		{
			throw new SPException(SPResource.GetString("EmailWSSettings_DMS_Unreachable", new object[1] { ex2.Message }));
		}
	}

	protected void CusValADContainer_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		//IL_002f: Expected O, but got Unknown
		if (!DirManEnabledLocal.Checked)
		{
			e.IsValid = true;
			return;
		}
		try
		{
			SPEWSUtil.ValidateADContainerValue(TxtADContainerObject.Text);
			e.IsValid = true;
			return;
		}
		catch (ADException ex)
		{
			ADException ex2 = ex;
			SPEWSUtil.LogException("EmailWSSettings::btnOk_Click", (Exception)(object)ex2);
		}
		catch (Exception ex3)
		{
			SPEWSUtil.LogException("EmailWSSettings::btnOk_Click", ex3);
		}
		e.IsValid = false;
	}

	protected void CusValEmailDropFolder_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		if (SPKillSwitch.IsActivated(s_notSupportAutomaticModeKillSwitch, "7/12/2018", "notSupportAutomaticMode"))
		{
			if (SettingsModeManual.Checked && !SPServer.IsValidAbsolutePath(TxtEmailDropFolder.Text))
			{
				e.IsValid = false;
				return;
			}
		}
		else if (!SPServer.IsValidAbsolutePath(TxtEmailDropFolder.Text))
		{
			e.IsValid = false;
			return;
		}
		e.IsValid = true;
	}

	public override void Validate()
	{
		if (SPKillSwitch.IsActivated(s_notSupportAutomaticModeKillSwitch, "7/12/2018", "notSupportAutomaticMode"))
		{
			ReqValEmailDropFolder.Enabled = IncomingEmailOn.Checked && SettingsModeManual.Checked;
		}
		else
		{
			ReqValEmailDropFolder.Enabled = IncomingEmailOn.Checked;
		}
		ReqValADContainerObject.Enabled = IncomingEmailOn.Checked && DirManEnabledLocal.Checked;
		ReqValDirManUrl.Enabled = IncomingEmailOn.Checked && DirManEnabledRemote.Checked;
		base.Validate();
	}

	protected void BtnSubmit_Click(object sender, EventArgs args)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		if (Page.IsValid)
		{
			SetConfigurationFromForm();
			RedirectToOperationsPage();
		}
	}
}
