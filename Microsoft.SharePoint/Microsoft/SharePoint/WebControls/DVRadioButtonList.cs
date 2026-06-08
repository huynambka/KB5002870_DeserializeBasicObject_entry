using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023FB RID: 9211
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DVRadioButtonList : RadioButtonList, IDesignerEventAccessor
	{
		// Token: 0x17006C63 RID: 27747
		// (get) Token: 0x060169CD RID: 92621 RVA: 0x008A4B19 File Offset: 0x008A2D19
		// (set) Token: 0x060169CE RID: 92622 RVA: 0x008A4B40 File Offset: 0x008A2D40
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

		// Token: 0x060169CF RID: 92623 RVA: 0x008A4B8C File Offset: 0x008A2D8C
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

		// Token: 0x060169D0 RID: 92624 RVA: 0x008A4BE8 File Offset: 0x008A2DE8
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

		// Token: 0x060169D1 RID: 92625 RVA: 0x008A4C57 File Offset: 0x008A2E57
		void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
		{
			this.OnLoad(e);
		}

		// Token: 0x060169D2 RID: 92626 RVA: 0x008A4C60 File Offset: 0x008A2E60
		void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
		{
			this.OnPreRender(e);
		}

		// Token: 0x0400E7CD RID: 59341
		private string _selectedValue;
	}
}
