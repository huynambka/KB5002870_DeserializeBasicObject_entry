using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D2D RID: 3373
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class AccountPickerAndLink : UserControl
	{
		// Token: 0x06008FC2 RID: 36802 RVA: 0x003E5FE4 File Offset: 0x003E41E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
		}

		// Token: 0x06008FC3 RID: 36803 RVA: 0x003E5FF0 File Offset: 0x003E41F0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!base.IsPostBack)
			{
				bool flag = 0 == this.Picker.Items.Count;
				this.LabelEmptyPicker.Visible = flag;
				this.Enabled = !flag;
			}
		}

		// Token: 0x17002B14 RID: 11028
		// (get) Token: 0x06008FC4 RID: 36804 RVA: 0x003E6036 File Offset: 0x003E4236
		public ManagedAccountPicker Picker
		{
			get
			{
				return this.AccountPicker;
			}
		}

		// Token: 0x17002B15 RID: 11029
		// (get) Token: 0x06008FC5 RID: 36805 RVA: 0x003E603E File Offset: 0x003E423E
		// (set) Token: 0x06008FC6 RID: 36806 RVA: 0x003E604B File Offset: 0x003E424B
		public bool Enabled
		{
			get
			{
				return this.AccountPicker.Enabled;
			}
			set
			{
				if (value && this.Picker.Items.Count == 0)
				{
					this.AccountPicker.Enabled = false;
				}
				else
				{
					this.AccountPicker.Enabled = value;
				}
				this.ValManagedAccountSelection.Enabled = value;
			}
		}

		// Token: 0x06008FC7 RID: 36807 RVA: 0x003E6088 File Offset: 0x003E4288
		protected void ValidateManagedAccountSelection(object sender, ServerValidateEventArgs e)
		{
			e.IsValid = !string.IsNullOrEmpty(this.AccountPicker.SelectedValue);
		}

		// Token: 0x04005053 RID: 20563
		protected ManagedAccountPicker AccountPicker;

		// Token: 0x04005054 RID: 20564
		protected CustomValidator ValManagedAccountSelection;

		// Token: 0x04005055 RID: 20565
		protected Label LabelEmptyPicker;
	}
}
