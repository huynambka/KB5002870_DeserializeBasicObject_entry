using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023FA RID: 9210
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DVListBox : ListBox, IDesignerEventAccessor
	{
		// Token: 0x17006C62 RID: 27746
		// (get) Token: 0x060169C6 RID: 92614 RVA: 0x008A49C1 File Offset: 0x008A2BC1
		// (set) Token: 0x060169C7 RID: 92615 RVA: 0x008A49E8 File Offset: 0x008A2BE8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Browsable(true)]
		public override string SelectedValue
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (!string.IsNullOrEmpty(this._selectedValue) && this.SelectedIndex == -1)
				{
					return this._selectedValue;
				}
				return base.SelectedValue;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.ClearSelection();
					this._selectedValue = null;
					return;
				}
				if (this.Items.Count == 0 || this.Items.FindByValue(value) != null)
				{
					base.SelectedValue = value;
				}
				this._selectedValue = value;
			}
		}

		// Token: 0x060169C8 RID: 92616 RVA: 0x008A4A34 File Offset: 0x008A2C34
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void PerformDataBinding(IEnumerable dataSource)
		{
			try
			{
				base.PerformDataBinding(dataSource);
			}
			catch (ArgumentOutOfRangeException)
			{
				if (!string.IsNullOrEmpty(this._selectedValue))
				{
					this.Items.Insert(0, new ListItem(this._selectedValue));
					this.SelectedIndex = 0;
					this._selectedValue = null;
				}
			}
		}

		// Token: 0x060169C9 RID: 92617 RVA: 0x008A4A90 File Offset: 0x008A2C90
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!string.IsNullOrEmpty(this._selectedValue))
			{
				if (this.Items.FindByValue(this._selectedValue) == null)
				{
					this.Items.Insert(0, new ListItem(this._selectedValue));
					this.SelectedIndex++;
					return;
				}
				if (this.SelectedIndex == -1)
				{
					base.SelectedValue = this._selectedValue;
				}
			}
		}

		// Token: 0x060169CA RID: 92618 RVA: 0x008A4AFF File Offset: 0x008A2CFF
		void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
		{
			this.OnLoad(e);
		}

		// Token: 0x060169CB RID: 92619 RVA: 0x008A4B08 File Offset: 0x008A2D08
		void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
		{
			this.OnPreRender(e);
		}

		// Token: 0x0400E7CC RID: 59340
		private string _selectedValue;
	}
}
