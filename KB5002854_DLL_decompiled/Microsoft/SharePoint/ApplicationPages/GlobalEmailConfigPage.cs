using System;
using System.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class GlobalEmailConfigPage : OperationsPage
{
	protected TextBox TxtOutboundSMTPServer;

	protected TextBox TxtFromAddress;

	protected TextBox TxtReplyToAddress;

	protected DropDownList DdlCharSet;

	protected Button BtnSubmitGlobalEmailConfig;

	protected DropDownList DdOutboundSMTPServerEnableSsl;

	protected TextBox TxtOutboundSMTPServerPortNumber;

	protected RadioButton RadSmtpAnonymous;

	protected RadioButton RadSmtpAuthenticated;

	protected TextBox TxtUserName;

	protected InputFormRequiredFieldValidator ReqValTxtUserName;

	protected PasswordTextBox TxtPassword;

	protected RadioButton RadSmtpTlsYes;

	protected RadioButton RadSmtpTlsNo;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Page.IsPostBack)
		{
			return;
		}
		if ((SPPersistedObject)(object)((SPWebApplication)base.CentralAdmin).OutboundMailServiceInstance == (SPPersistedObject)null)
		{
			TxtOutboundSMTPServer.Text = string.Empty;
		}
		else
		{
			TxtOutboundSMTPServer.Text = SPHttpUtility.NoEncode(((SPServiceInstance)((SPWebApplication)base.CentralAdmin).OutboundMailServiceInstance).Server.Address);
		}
		TxtFromAddress.Text = SPHttpUtility.NoEncode(((SPWebApplication)base.CentralAdmin).OutboundMailSenderAddress);
		TxtReplyToAddress.Text = SPHttpUtility.NoEncode(((SPWebApplication)base.CentralAdmin).OutboundMailReplyToAddress);
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UIOutboundMailPortAndEnableSsl))
		{
			if (((SPWebApplication)base.CentralAdmin).OutboundMailPort == 0)
			{
				TxtOutboundSMTPServerPortNumber.Text = string.Empty;
			}
			else
			{
				TxtOutboundSMTPServerPortNumber.Text = SPHttpUtility.NoEncode((object)((SPWebApplication)base.CentralAdmin).OutboundMailPort);
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutboundMailSmtpAuthentication))
			{
				if (((SPWebApplication)base.CentralAdmin).OutboundMailEnableSsl.HasValue && !((SPWebApplication)base.CentralAdmin).OutboundMailEnableSsl.Value)
				{
					RadSmtpTlsNo.Checked = true;
				}
				else
				{
					RadSmtpTlsYes.Checked = true;
				}
			}
			else if (((SPWebApplication)base.CentralAdmin).OutboundMailEnableSsl.HasValue && !((SPWebApplication)base.CentralAdmin).OutboundMailEnableSsl.Value)
			{
				DdOutboundSMTPServerEnableSsl.SelectedIndex = 1;
			}
			else
			{
				DdOutboundSMTPServerEnableSsl.SelectedIndex = 0;
			}
		}
		else
		{
			TxtOutboundSMTPServerPortNumber.Visible = false;
			DdOutboundSMTPServerEnableSsl.Visible = false;
			RadSmtpTlsNo.Visible = false;
			RadSmtpTlsYes.Visible = false;
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutboundMailSmtpAuthentication))
		{
			if (((SPWebApplication)base.CentralAdmin).OutboundMailUserName == null)
			{
				RadSmtpAnonymous.Checked = true;
				TxtUserName.Text = null;
				TxtUserName.Enabled = false;
				((WebControl)(object)ReqValTxtUserName).Enabled = false;
				TxtPassword.EditingPreviouslySavedPassword = false;
				((WebControl)(object)TxtPassword).Enabled = false;
			}
			else
			{
				RadSmtpAuthenticated.Checked = true;
				TxtUserName.Text = SPHttpUtility.NoEncode(((SPWebApplication)base.CentralAdmin).OutboundMailUserName);
				((WebControl)(object)ReqValTxtUserName).Enabled = true;
				try
				{
					SecureString outboundMailPassword = ((SPWebApplication)base.CentralAdmin).OutboundMailPassword;
					if (outboundMailPassword != null)
					{
						TxtPassword.EditingPreviouslySavedPassword = true;
					}
					else
					{
						TxtPassword.EditingPreviouslySavedPassword = false;
					}
				}
				catch
				{
					TxtPassword.EditingPreviouslySavedPassword = false;
				}
			}
		}
		else
		{
			RadSmtpAnonymous.Visible = false;
			RadSmtpAuthenticated.Visible = false;
			TxtUserName.Visible = false;
			((Control)(object)TxtPassword).Visible = false;
		}
		int num = ((SPWebApplication)base.CentralAdmin).OutboundMailCodePage;
		if (num <= 0)
		{
			num = 65001;
		}
		for (int i = 0; i < DdlCharSet.Items.Count; i++)
		{
			int num2 = int.Parse(DdlCharSet.Items[i].Value);
			if (num2 == num)
			{
				DdlCharSet.SelectedIndex = i;
				break;
			}
		}
	}

	protected void GlobalEmailConfigConfirm_Click(object sender, EventArgs e)
	{
		bool? flag = ((SPWebApplication)base.CentralAdmin).OutboundMailEnableSsl;
		int num = ((SPWebApplication)base.CentralAdmin).OutboundMailPort;
		string text = ((SPWebApplication)base.CentralAdmin).OutboundMailUserName;
		SecureString secureString = null;
		try
		{
			secureString = ((SPWebApplication)base.CentralAdmin).OutboundMailPassword;
		}
		catch
		{
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UIOutboundMailPortAndEnableSsl))
		{
			num = ((!string.IsNullOrWhiteSpace(TxtOutboundSMTPServerPortNumber.Text)) ? int.Parse(TxtOutboundSMTPServerPortNumber.Text) : 0);
			flag = ((!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutboundMailSmtpAuthentication)) ? new bool?(bool.Parse(DdOutboundSMTPServerEnableSsl.SelectedItem.Value)) : new bool?(RadSmtpTlsYes.Checked));
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutboundMailSmtpAuthentication))
		{
			if (RadSmtpAuthenticated.Checked)
			{
				text = TxtUserName.Text;
				if (TxtPassword.PasswordWasChanged)
				{
					secureString = TxtPassword.SecurePassword;
				}
			}
			else
			{
				text = null;
				secureString = null;
			}
		}
		((SPWebApplication)base.CentralAdmin).UpdateMailSettings(TxtOutboundSMTPServer.Text, TxtFromAddress.Text, TxtReplyToAddress.Text, int.Parse(DdlCharSet.SelectedItem.Value), flag, num, text, secureString);
		RedirectToOperationsPage();
	}
}
