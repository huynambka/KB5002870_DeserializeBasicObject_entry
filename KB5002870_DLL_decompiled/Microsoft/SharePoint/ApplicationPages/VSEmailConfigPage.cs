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

public class VSEmailConfigPage : DialogAdminPageBase
{
	protected TextBox TxtOutboundSMTPServer;

	protected TextBox TxtFromAddress;

	protected TextBox TxtReplyToAddress;

	protected DropDownList DdlCharSet;

	protected Button BtnSubmitVSEmailConfig;

	protected DropDownList DdOutboundSMTPServerEnableSsl;

	protected TextBox TxtOutboundSMTPServerPortNumber;

	protected RadioButton RadSmtpAnonymous;

	protected RadioButton RadSmtpAuthenticated;

	protected TextBox TxtUserName;

	protected InputFormRequiredFieldValidator ReqValTxtUserName;

	protected PasswordTextBox TxtPassword;

	protected RadioButton RadSmtpTlsYes;

	protected RadioButton RadSmtpTlsNo;

	protected WebApplicationSelector Selector;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		Page.SetFocus(TxtOutboundSMTPServer);
	}

	public void OnContextChange(object sender, EventArgs e)
	{
		TxtOutboundSMTPServer.Text = string.Empty;
		TxtFromAddress.Text = string.Empty;
		TxtReplyToAddress.Text = string.Empty;
		TxtOutboundSMTPServerPortNumber.Text = string.Empty;
		BtnSubmitVSEmailConfig.Enabled = (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null;
		if (!((SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null))
		{
			return;
		}
		SPOutboundMailServiceInstance outboundMailServiceInstance = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailServiceInstance;
		if ((SPPersistedObject)(object)outboundMailServiceInstance != (SPPersistedObject)null)
		{
			TxtOutboundSMTPServer.Text = ((SPServiceInstance)outboundMailServiceInstance).Server.Address;
		}
		TxtFromAddress.Text = SPHttpUtility.NoEncode(((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailSenderAddress);
		TxtReplyToAddress.Text = SPHttpUtility.NoEncode(((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailReplyToAddress);
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UIOutboundMailPortAndEnableSsl))
		{
			if (((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailPort == 0)
			{
				TxtOutboundSMTPServerPortNumber.Text = string.Empty;
			}
			else
			{
				TxtOutboundSMTPServerPortNumber.Text = SPHttpUtility.NoEncode((object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailPort);
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutboundMailSmtpAuthentication))
			{
				if (((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailEnableSsl.HasValue && !((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailEnableSsl.Value)
				{
					RadSmtpTlsNo.Checked = true;
				}
				else
				{
					RadSmtpTlsYes.Checked = true;
				}
			}
			else if (((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailEnableSsl.HasValue && !((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailEnableSsl.Value)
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
			if (((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailUserName == null)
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
				TxtUserName.Text = SPHttpUtility.NoEncode(((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailUserName);
				((WebControl)(object)ReqValTxtUserName).Enabled = true;
				try
				{
					SecureString outboundMailPassword = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailPassword;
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
		int num = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailCodePage;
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

	protected void VSEmailConfigConfirm_Click(object sender, EventArgs e)
	{
		if ((SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem == (SPPersistedObject)null)
		{
			return;
		}
		bool? flag = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailEnableSsl;
		int num = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailPort;
		string text = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailUserName;
		SecureString secureString = null;
		try
		{
			secureString = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailPassword;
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
		((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.UpdateMailSettings(TxtOutboundSMTPServer.Text, TxtFromAddress.Text, TxtReplyToAddress.Text, int.Parse(DdlCharSet.SelectedItem.Value), flag, num, text, secureString);
		EndOperation(0);
	}
}
