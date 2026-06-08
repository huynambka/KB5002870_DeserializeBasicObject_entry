using System;
using System.Collections.Specialized;
using System.Security.Principal;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageAccountPage : OperationsPage
{
	protected ManagedAccountPicker mapAccountPicker;

	protected CheckBox cbChangePassword;

	protected CheckBox cbEnable;

	protected CheckBox cbEmail;

	protected InputFormRadioButton radGeneratePassword;

	protected InputFormRadioButton radNewPassword;

	protected InputFormRadioButton radExistingPassword;

	protected PasswordTextBox txtNewPassword;

	protected PasswordTextBox txtConfirmPassword;

	protected PasswordTextBox txtExistingPassword;

	protected RequiredFieldValidator reqvalNewPassword;

	protected RequiredFieldValidator reqvalConfirmPassword;

	protected RequiredFieldValidator reqvalExistingPassword;

	protected RequiredFieldValidator reqvalPreExpiry;

	protected RequiredFieldValidator reqvalEmail;

	protected TextBox txtPreExpiry;

	protected TextBox txtEmail;

	protected SchedulePicker spChangeSchedule;

	protected Label lblLastChange;

	protected Label lblNextChange;

	protected Label lblComponentList;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, "User");
			if (!string.IsNullOrEmpty(value))
			{
				((ListControl)(object)mapAccountPicker).SelectedValue = value;
			}
			PopulateAccountDetails();
		}
	}

	public override void Validate()
	{
		bool flag = cbChangePassword.Checked;
		reqvalNewPassword.Enabled = flag && ((CheckBox)(object)radNewPassword).Checked;
		reqvalConfirmPassword.Enabled = flag && ((CheckBox)(object)radNewPassword).Checked;
		reqvalExistingPassword.Enabled = flag && ((CheckBox)(object)radExistingPassword).Checked;
		bool flag2 = cbEnable.Checked;
		reqvalPreExpiry.Enabled = flag2;
		reqvalEmail.Enabled = flag2 && cbEmail.Checked;
		spChangeSchedule.Enabled = cbEnable.Checked;
		base.Validate();
	}

	protected void ValidatePasswordMatch(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = !cbChangePassword.Checked || !((CheckBox)(object)radNewPassword).Checked || txtNewPassword.Password == txtConfirmPassword.Password;
	}

	protected void ValidateUserLogon(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = !cbChangePassword.Checked || !((CheckBox)(object)radExistingPassword).Checked || AdminUtil.IsValidUserLogon(((ListControl)(object)mapAccountPicker).SelectedValue, txtExistingPassword.SecurePassword);
	}

	protected void SelectAccountChanged(object sender, EventArgs args)
	{
		PopulateAccountDetails();
	}

	protected void BtnSubmit_Click(object sender, EventArgs args)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		if (!base.IsValid)
		{
			return;
		}
		SPLongOperation val = new SPLongOperation((Page)this);
		val.Begin();
		SPManagedAccount managedAccount = mapAccountPicker.ManagedAccount;
		if (cbEnable.Checked)
		{
			managedAccount.ChangeSchedule = spChangeSchedule.Schedule;
			managedAccount.AutomaticChange = true;
			managedAccount.DaysBeforeExpiryToChange = int.Parse(txtPreExpiry.Text.Trim());
		}
		else
		{
			managedAccount.AutomaticChange = false;
		}
		if (cbEmail.Checked)
		{
			managedAccount.EnableEmailBeforePasswordChange = true;
			managedAccount.DaysBeforeChangeToEmail = int.Parse(txtEmail.Text.Trim());
		}
		else
		{
			managedAccount.EnableEmailBeforePasswordChange = false;
		}
		if (cbChangePassword.Checked)
		{
			if (((CheckBox)(object)radGeneratePassword).Checked)
			{
				managedAccount.GeneratePassword((EventProcessingOptions)0);
			}
			else if (((CheckBox)(object)radNewPassword).Checked)
			{
				managedAccount.ChangePassword(txtNewPassword.SecurePassword, (EventProcessingOptions)0);
			}
			else if (((CheckBox)(object)radExistingPassword).Checked)
			{
				managedAccount.PropagatePassword(txtExistingPassword.SecurePassword, (EventProcessingOptions)0);
			}
		}
		else
		{
			((SPPersistedObject)managedAccount).Update();
		}
		val.End(PageToRedirectOnOK, (SPRedirectFlags)16, Context, (string)null);
	}

	private void PopulateAccountDetails()
	{
		SPManagedAccount managedAccount = mapAccountPicker.ManagedAccount;
		bool flag = false;
		bool flag2 = false;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)managedAccount)
		{
			try
			{
				flag = managedAccount.CanChangePassword;
			}
			catch (IdentityNotMappedException)
			{
				flag = false;
				flag2 = true;
			}
		}
		if ((SPPersistedObject)null != (SPPersistedObject)(object)managedAccount && managedAccount.AutomaticChange && flag)
		{
			cbEnable.Checked = true;
			txtPreExpiry.Text = managedAccount.DaysBeforeExpiryToChange.ToString();
			spChangeSchedule.Schedule = managedAccount.ChangeSchedule;
			SPSchedule schedule = ((SPJobDefinition)managedAccount.PasswordChangeJob).Schedule;
			SPOneTimeSchedule val = (SPOneTimeSchedule)(object)((schedule is SPOneTimeSchedule) ? schedule : null);
			DateTime time = val.Time;
			lblNextChange.Text = SPHttpUtility.HtmlEncode(time.ToString());
		}
		else
		{
			cbEnable.Checked = false;
			txtPreExpiry.Text = 2.ToString();
			spChangeSchedule.Schedule = SPSchedule.FromString("monthly between 7 02:00:00 and 7 03:00:00");
			lblNextChange.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("NA", new object[0]));
		}
		cbEnable.Enabled = flag;
		cbChangePassword.Enabled = flag;
		if (!flag)
		{
			cbChangePassword.Checked = false;
		}
		if ((SPPersistedObject)null != (SPPersistedObject)(object)managedAccount)
		{
			cbEmail.Checked = managedAccount.EnableEmailBeforePasswordChange;
			txtEmail.Text = managedAccount.DaysBeforeChangeToEmail.ToString();
		}
		string text = "";
		if ((SPPersistedObject)null != (SPPersistedObject)(object)managedAccount)
		{
			StringCollection componentsUsingThisAccount = managedAccount.ComponentsUsingThisAccount;
			StringEnumerator enumerator = componentsUsingThisAccount.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					text = text + SPHttpUtility.HtmlEncode(current) + "<br/>";
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		lblComponentList.Text = text;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)managedAccount || flag2)
		{
			lblLastChange.Text = null;
		}
		else
		{
			lblLastChange.Text = SPHttpUtility.HtmlEncode(managedAccount.PasswordLastChanged.ToLocalTime().ToString());
		}
	}
}
