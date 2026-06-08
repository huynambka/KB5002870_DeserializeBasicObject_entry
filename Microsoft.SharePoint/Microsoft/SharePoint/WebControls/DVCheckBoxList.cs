using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023F8 RID: 9208
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DVCheckBoxList : CheckBoxList, IDesignerEventAccessor
	{
		// Token: 0x17006C5F RID: 27743
		// (get) Token: 0x060169B6 RID: 92598 RVA: 0x008A46D9 File Offset: 0x008A28D9
		// (set) Token: 0x060169B7 RID: 92599 RVA: 0x008A4700 File Offset: 0x008A2900
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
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

		// Token: 0x060169B8 RID: 92600 RVA: 0x008A474C File Offset: 0x008A294C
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

		// Token: 0x060169B9 RID: 92601 RVA: 0x008A47A8 File Offset: 0x008A29A8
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

		// Token: 0x060169BA RID: 92602 RVA: 0x008A4817 File Offset: 0x008A2A17
		void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
		{
			this.OnLoad(e);
		}

		// Token: 0x060169BB RID: 92603 RVA: 0x008A4820 File Offset: 0x008A2A20
		void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
		{
			this.OnPreRender(e);
		}

		// Token: 0x0400E7CA RID: 59338
		private string _selectedValue;
	}
}
