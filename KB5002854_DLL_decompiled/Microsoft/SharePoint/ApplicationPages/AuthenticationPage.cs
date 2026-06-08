using System;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AuthenticationPage : DialogAdminPageBase
{
	private SPWebApplication webApp;

	private SPUrlZone zone;

	protected Label lb_Zone;

	protected InputFormSection sctAuthenticationType;

	protected RadioButton rdo_authWindows;

	protected RadioButton rdo_authForms;

	protected RadioButton rdo_authWebSSO;

	protected InputFormCustomValidator disForms;

	protected InputFormCustomValidator disSSO;

	protected InputFormSection sctClientIntegration;

	protected RadioButton rdo_ClientYes;

	protected RadioButton rdo_ClientNo;

	protected InputFormSection sctAnonymous;

	protected InputFormCheckBox chkAnonymousEnabled;

	protected InputFormSection sctClientServicePerm;

	protected InputFormCheckBox chkClientServicePermRequired;

	protected InputFormSection sctIisSettings;

	protected InputFormCheckBox chkWindowsIntegrated;

	protected RadioButton rdo_ProvidersNTLM;

	protected RadioButton rdo_ProvidersKerberos;

	protected InputFormCheckBox chkWindowsBasic;

	protected InputFormSection sctMembershipProvider;

	protected InputFormTextBox txtMembership;

	protected InputFormRequiredFieldValidator reqMembership;

	protected InputFormCustomValidator cusMembership;

	protected InputFormSection sctRoleManager;

	protected InputFormTextBox txtRoleManager;

	protected InputFormCustomValidator cusRoleManager;

	protected IdentityProviderSettingSection IdentityProviderSettingSection;

	public override string PageToRedirectOnCancel => "/_admin/authenticationproviders.aspx";

	private void ToggleVisibility(SPIisSettings iisSettings)
	{
		bool flag = webApp is SPAdministrationWebApplication;
		bool useClaimsAuthentication = webApp.UseClaimsAuthentication;
		bool flag2 = rdo_authWindows.Checked || flag;
		((Control)(object)sctIisSettings).Visible = flag2;
		((Control)(object)IdentityProviderSettingSection).Visible = useClaimsAuthentication;
		((Control)(object)sctAuthenticationType).Visible = !flag && !useClaimsAuthentication;
		((Control)(object)sctAnonymous).Visible = !flag;
		bool flag3 = !flag2 && !useClaimsAuthentication;
		((Control)(object)sctMembershipProvider).Visible = flag3;
		((WebControl)(object)reqMembership).Enabled = flag3;
		((WebControl)(object)cusMembership).Enabled = flag3;
		((Control)(object)sctRoleManager).Visible = flag3;
		((WebControl)(object)cusRoleManager).Enabled = flag3;
	}

	protected void CheckChanged_Authentication(object sender, EventArgs e)
	{
		bool visible = ((Control)(object)sctIisSettings).Visible;
		if (visible)
		{
			if (!rdo_authForms.Enabled && rdo_authForms.Checked)
			{
				rdo_authForms.Checked = false;
			}
			if (!rdo_authWebSSO.Enabled && rdo_authWebSSO.Checked)
			{
				rdo_authWebSSO.Checked = false;
			}
		}
		rdo_ClientYes.Checked = visible;
		rdo_ClientNo.Checked = !visible;
	}

	protected void AuthenticationForms_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (rdo_authForms.Checked)
		{
			e.IsValid = false;
		}
	}

	protected void AuthenticationSSO_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (rdo_authWebSSO.Checked)
		{
			e.IsValid = false;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		Guid value = SPRequestParameterUtility.GetValue<Guid>(base.Request, "WebAppId");
		webApp = (SPWebApplication)SPConfigurationDatabase.Local.GetObject(value);
		zone = SPRequestParameterUtility.GetValue<SPUrlZone>(base.Request, "Zone");
		lb_Zone.Text = SPHttpUtility.HtmlEncode(SPAlternateUrl.GetZoneName(zone));
		SPIisSettings val = webApp.IisSettings[zone];
		if (!base.IsPostBack)
		{
			rdo_authForms.Enabled = false;
			rdo_authWebSSO.Enabled = false;
			((WebControl)(object)txtMembership).Enabled = false;
			((WebControl)(object)txtRoleManager).Enabled = false;
			((CheckBox)(object)chkAnonymousEnabled).Checked = val.AllowAnonymous;
			((CheckBox)(object)chkClientServicePermRequired).Checked = val.ClientObjectModelRequiresUseRemoteAPIsPermission;
			if (val.UseWindowsIntegratedAuthentication)
			{
				((CheckBox)(object)chkWindowsIntegrated).Checked = true;
				rdo_ProvidersNTLM.Checked = val.DisableKerberos;
				rdo_ProvidersKerberos.Checked = !val.DisableKerberos;
			}
			else
			{
				rdo_ProvidersNTLM.Checked = true;
			}
			((CheckBox)(object)chkWindowsBasic).Checked = val.UseBasicAuthentication;
			((TextBox)(object)txtMembership).Text = SPHttpUtility.NoEncode(val.MembershipProviderName);
			((TextBox)(object)txtRoleManager).Text = SPHttpUtility.NoEncode(val.RoleManagerName);
			if (AuthenticationMode.Windows == val.AuthenticationMode)
			{
				rdo_authWindows.Checked = true;
			}
			else if (AuthenticationMode.Forms == val.AuthenticationMode)
			{
				rdo_authForms.Checked = true;
			}
			else
			{
				rdo_authWebSSO.Checked = true;
			}
			rdo_ClientYes.Checked = val.EnableClientIntegration;
			rdo_ClientNo.Checked = !val.EnableClientIntegration;
			if (webApp.UseClaimsAuthentication)
			{
				IdentityProviderSettingSection.InitializeIdentityProviderSettings(val);
			}
		}
		ToggleVisibility(val);
	}

	protected void Membership_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		((TextBox)(object)txtMembership).Text = SPHttpUtility.NoEncode(((TextBox)(object)txtMembership).Text.Trim());
		try
		{
			SPIisSettings.ValidateProviderName(((TextBox)(object)txtMembership).Text);
		}
		catch (ArgumentException)
		{
			e.IsValid = false;
		}
	}

	protected void RoleManager_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		((TextBox)(object)txtRoleManager).Text = SPHttpUtility.NoEncode(((TextBox)(object)txtRoleManager).Text.Trim());
		if (string.IsNullOrEmpty(((TextBox)(object)txtRoleManager).Text))
		{
			return;
		}
		try
		{
			SPIisSettings.ValidateProviderName(((TextBox)(object)txtRoleManager).Text);
		}
		catch (ArgumentException)
		{
			e.IsValid = false;
		}
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected O, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected O, but got Unknown
		if (!base.IsValid)
		{
			return;
		}
		SPIisSettings val = new SPIisSettings();
		SPIisSettings val2 = webApp.IisSettings[zone];
		bool flag = webApp is SPAdministrationWebApplication;
		if (webApp.UseClaimsAuthentication)
		{
			val.CopyFrom(val2);
		}
		val.AllowAnonymous = ((CheckBox)(object)chkAnonymousEnabled).Checked && !flag;
		val.ClientObjectModelRequiresUseRemoteAPIsPermission = ((CheckBox)(object)chkClientServicePermRequired).Checked || flag;
		if (!webApp.UseClaimsAuthentication)
		{
			if (rdo_authWindows.Checked || flag)
			{
				val.AuthenticationMode = AuthenticationMode.Windows;
				val.UseBasicAuthentication = ((CheckBox)(object)chkWindowsBasic).Checked;
				val.UseWindowsIntegratedAuthentication = ((CheckBox)(object)chkWindowsIntegrated).Checked;
				if (val.UseWindowsIntegratedAuthentication)
				{
					val.DisableKerberos = rdo_ProvidersNTLM.Checked;
				}
			}
			else if (rdo_authForms.Checked)
			{
				val.AuthenticationMode = AuthenticationMode.Forms;
			}
			else
			{
				val.AuthenticationMode = AuthenticationMode.None;
			}
		}
		else
		{
			IdentityProviderSettingSection.ApplySettings(val);
		}
		val.EnableClientIntegration = rdo_ClientYes.Checked;
		bool flag2 = false;
		if (val.UseClaimsAuthentication != val2.UseClaimsAuthentication && (val.UseClaimsAuthentication || val2.UseClaimsAuthentication))
		{
			flag2 = true;
		}
		webApp.UpdateAuthenticationSettings(zone, val);
		if (flag2)
		{
			SPWebApplicationMigrateUsersJobDefinition val3 = new SPWebApplicationMigrateUsersJobDefinition(webApp, val.UseClaimsAuthentication);
			((SPJobDefinition)val3).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
			((SPPersistedObject)val3).Update();
		}
		string text = "/_admin/authenticationproviders.aspx";
		SPUtility.Redirect(text, (SPRedirectFlags)1, Context);
	}
}
