using System;
using System.ComponentModel;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[Designer(typeof(UserControlContainerDesigner))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RegisterAccountControl : UserControl
{
	protected TextBox txtUserName;

	protected PasswordTextBox txtPassword;

	protected TextBox txtPreExpiry;

	protected TextBox txtEmail;

	protected RequiredFieldValidator reqvalPreExpiry;

	protected RequiredFieldValidator reqvalEmail;

	protected InputFormCustomValidator ValUserLogon;

	protected CheckBox cbEnable;

	protected CheckBox cbEmail;

	protected SchedulePicker spChangeSchedule;

	protected Button BtnSubmit;

	internal string UrlReferrer
	{
		get
		{
			object obj = ViewState["UrlReferrer"];
			return obj as string;
		}
	}

	public event AccountCreatedEventHandler AccountCreated;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			txtPreExpiry.Text = 2.ToString();
			txtEmail.Text = "5";
			spChangeSchedule.Schedule = SPSchedule.FromString("monthly between 7 02:00:00 and 7 03:00:00");
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, "Source");
			Uri uri = (string.IsNullOrEmpty(value) ? base.Request.UrlReferrer : new Uri(value));
			if (null != uri)
			{
				ViewState["UrlReferrer"] = uri.ToString();
			}
		}
	}

	public void Validate()
	{
		bool flag = cbEnable.Checked;
		reqvalPreExpiry.Enabled = flag;
		reqvalEmail.Enabled = flag && cbEmail.Checked;
		spChangeSchedule.Enabled = cbEnable.Checked;
	}

	private static bool IsValidUserLogon(string username, SecureString password)
	{
		try
		{
			SPFarm.ValidateLogonAccount(ref username, password);
			return true;
		}
		catch
		{
			return false;
		}
	}

	protected void ValidateUserLogon(object sender, ServerValidateEventArgs e)
	{
		bool flag = true;
		string text = txtUserName.Text.Trim();
		int num = 0;
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				num = SPManagedAccount.GetUserAccountControl(text);
			}
		}
		catch (IdentityNotMappedException ex)
		{
			flag = false;
			string valueToEncode = SPResource.GetString("UserCouldNotBeFound", text) + " " + ex.Message;
			ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(valueToEncode);
		}
		catch (Exception ex2)
		{
			flag = false;
			ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(ex2.Message);
		}
		if (!flag)
		{
			e.IsValid = flag;
			return;
		}
		if (SPServerRole.SingleServer != SPServer.LocalServerRole && SPUserUtility.IsLocalAccount(text))
		{
			e.IsValid = false;
			ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("NoLocalAccountsForMultipleMachines", text));
			return;
		}
		if ((2uL & (ulong)num) != 0)
		{
			flag = false;
			ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("AccountDisabled", text));
		}
		else if ((0x800000uL & (ulong)num) != 0)
		{
			flag = false;
			ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("AccountPasswordExpired", text));
		}
		else if (!IsValidUserLogon(text, txtPassword.SecurePassword))
		{
			flag = false;
			ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("PasswordIncorrect", text));
		}
		e.IsValid = flag;
	}

	protected void BtnSubmit_Click(object sender, EventArgs args)
	{
		if (!Page.IsValid)
		{
			return;
		}
		string text = txtUserName.Text.Trim();
		SPManagedAccount sPManagedAccount = null;
		SPFarm local = SPFarm.Local;
		SPFarmManagedAccountCollection sPFarmManagedAccountCollection = new SPFarmManagedAccountCollection(local);
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				sPManagedAccount = sPFarmManagedAccountCollection.FindOrCreateAccount(text, out var alreadyExists);
				if (alreadyExists)
				{
					throw new InvalidOperationException(SPResource.GetString("AccountAlreadyRegistered", text));
				}
				sPManagedAccount.SetPassword(txtPassword.SecurePassword);
				if (cbEnable.Checked)
				{
					sPManagedAccount.AutomaticChange = true;
					sPManagedAccount.DaysBeforeExpiryToChange = int.Parse(txtPreExpiry.Text.Trim());
					sPManagedAccount.Update();
					sPManagedAccount.ChangeSchedule = spChangeSchedule.Schedule;
				}
				if (cbEmail.Checked)
				{
					sPManagedAccount.EnableEmailBeforePasswordChange = true;
					sPManagedAccount.DaysBeforeChangeToEmail = int.Parse(txtEmail.Text.Trim());
				}
				sPManagedAccount.Update();
			}
		}
		catch
		{
			throw;
		}
		if (this.AccountCreated != null)
		{
			this.AccountCreated();
		}
	}
}
