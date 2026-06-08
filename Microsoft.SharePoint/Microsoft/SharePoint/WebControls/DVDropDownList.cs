using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023F9 RID: 9209
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DVDropDownList : DropDownList, IDesignerEventAccessor
	{
		// Token: 0x17006C60 RID: 27744
		// (get) Token: 0x060169BD RID: 92605 RVA: 0x008A4831 File Offset: 0x008A2A31
		// (set) Token: 0x060169BE RID: 92606 RVA: 0x008A4851 File Offset: 0x008A2A51
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Browsable(true)]
		public override string SelectedValue
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this._selectedValue != null && this.SelectedIndex == -1)
				{
					return this._selectedValue;
				}
				return base.SelectedValue;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				if (value == null)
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

		// Token: 0x17006C61 RID: 27745
		// (get) Token: 0x060169BF RID: 92607 RVA: 0x008A4890 File Offset: 0x008A2A90
		// (set) Token: 0x060169C0 RID: 92608 RVA: 0x008A48C9 File Offset: 0x008A2AC9
		public override int SelectedIndex
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				for (int i = 0; i < this.Items.Count; i++)
				{
					if (this.Items[i].Selected)
					{
						return i;
					}
				}
				return -1;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.SelectedIndex = value;
			}
		}

		// Token: 0x060169C1 RID: 92609 RVA: 0x008A48D4 File Offset: 0x008A2AD4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void PerformDataBinding(IEnumerable dataSource)
		{
			try
			{
				base.PerformDataBinding(dataSource);
			}
			catch (ArgumentOutOfRangeException)
			{
				if (this._selectedValue != null)
				{
					this.Items.Insert(0, new ListItem(this._selectedValue));
					this.SelectedIndex = 0;
					this._selectedValue = null;
				}
			}
		}

		// Token: 0x060169C2 RID: 92610 RVA: 0x008A492C File Offset: 0x008A2B2C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this._selectedValue != null)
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
					return;
				}
			}
			else if (this.SelectedIndex == -1)
			{
				this.SelectedIndex = 0;
			}
		}

		// Token: 0x060169C3 RID: 92611 RVA: 0x008A49A7 File Offset: 0x008A2BA7
		void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
		{
			this.OnLoad(e);
		}

		// Token: 0x060169C4 RID: 92612 RVA: 0x008A49B0 File Offset: 0x008A2BB0
		void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
		{
			this.OnPreRender(e);
		}

		// Token: 0x0400E7CB RID: 59339
		private string _selectedValue;
	}
}
