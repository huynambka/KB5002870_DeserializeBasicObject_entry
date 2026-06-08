using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AccountPickerAndLink : UserControl
{
	protected ManagedAccountPicker AccountPicker;

	protected CustomValidator ValManagedAccountSelection;

	protected Label LabelEmptyPicker;

	public ManagedAccountPicker Picker => AccountPicker;

	public bool Enabled
	{
		get
		{
			return AccountPicker.Enabled;
		}
		set
		{
			if (value && Picker.Items.Count == 0)
			{
				AccountPicker.Enabled = false;
			}
			else
			{
				AccountPicker.Enabled = value;
			}
			ValManagedAccountSelection.Enabled = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			bool flag = 0 == Picker.Items.Count;
			LabelEmptyPicker.Visible = flag;
			Enabled = !flag;
		}
	}

	protected void ValidateManagedAccountSelection(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = !string.IsNullOrEmpty(AccountPicker.SelectedValue);
	}
}
