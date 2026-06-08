using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class RemoveAccountPage : OperationsPage
{
	protected ManagedAccountPicker mapAccountPicker;

	protected Label LabelEmptyPicker;

	protected CheckBox cbChangePassword;

	protected PasswordTextBox txtNewPassword;

	protected PasswordTextBox txtConfirmPassword;

	protected RequiredFieldValidator reqvalNewPassword;

	protected RequiredFieldValidator reqvalConfirmPassword;

	protected CustomValidator ValPasswordMatch;

	protected override void OnLoad(EventArgs e)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		base.OnLoad(e);
		if (base.IsPostBack)
		{
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "User");
		if (!string.IsNullOrEmpty(value))
		{
			((ListControl)(object)mapAccountPicker).SelectedValue = value;
			mapAccountPicker.ManagedAccount.ThrowIfAccountInUse();
		}
		SPFarmManagedAccountCollection val = new SPFarmManagedAccountCollection(SPFarm.Local);
		ListItemCollection listItemCollection = new ListItemCollection();
		foreach (ListItem item2 in ((ListControl)(object)mapAccountPicker).Items)
		{
			SPManagedAccount val2 = val[item2.Value];
			if (val2.ComponentsUsingThisAccount.Count != 0)
			{
				listItemCollection.Add(item2);
			}
		}
		foreach (ListItem item3 in listItemCollection)
		{
			((ListControl)(object)mapAccountPicker).Items.Remove(item3);
		}
		bool flag = 0 == ((ListControl)(object)mapAccountPicker).Items.Count;
		LabelEmptyPicker.Visible = flag;
		((WebControl)(object)mapAccountPicker).Enabled = !flag;
		EnsurePasswordChangeState();
	}

	private void EnsurePasswordChangeState()
	{
		bool flag;
		if (((ListControl)(object)mapAccountPicker).Items.Count == 0)
		{
			flag = false;
		}
		else
		{
			SPManagedAccount managedAccount = mapAccountPicker.ManagedAccount;
			try
			{
				flag = managedAccount.CanChangePassword;
			}
			catch
			{
				flag = false;
			}
		}
		cbChangePassword.Enabled = flag;
		if (!flag)
		{
			cbChangePassword.Checked = false;
		}
		flag = cbChangePassword.Checked;
		((WebControl)(object)txtNewPassword).Enabled = flag;
		((WebControl)(object)txtConfirmPassword).Enabled = flag;
	}

	protected void SelectAccountChanged(object sender, EventArgs args)
	{
		EnsurePasswordChangeState();
	}

	protected void ValidatePasswordMatch(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = !cbChangePassword.Checked || txtNewPassword.Password == txtConfirmPassword.Password;
	}

	protected void BtnSubmit_Click(object sender, EventArgs args)
	{
		if (base.IsValid)
		{
			SPManagedAccount managedAccount = mapAccountPicker.ManagedAccount;
			if (cbChangePassword.Checked)
			{
				managedAccount.ChangePassword(txtNewPassword.SecurePassword, (EventProcessingOptions)7);
			}
			((SPPersistedObject)managedAccount).Delete();
			RedirectToOperationsPage();
		}
	}
}
