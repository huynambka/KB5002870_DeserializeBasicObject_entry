using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002546 RID: 9542
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileListField : SPMobileBaseFieldControl
	{
		// Token: 0x0601769A RID: 95898 RVA: 0x008EE59D File Offset: 0x008EC79D
		protected override void RegisterFieldControl()
		{
		}

		// Token: 0x0601769B RID: 95899 RVA: 0x008EE5A0 File Offset: 0x008EC7A0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.Field == null)
			{
				return;
			}
			this.Controls.Clear();
			if (this.FieldRenderingControl == null)
			{
				base.CreateChildControls();
				return;
			}
			this.FieldRenderingControl.BreakAfter = this.BreakAfter;
			this.FieldRenderingControl.EllipsisEnabled = this.EllipsisEnabled;
			this.Controls.Add(this.FieldRenderingControl);
		}

		// Token: 0x17007013 RID: 28691
		// (get) Token: 0x0601769C RID: 95900 RVA: 0x008EE603 File Offset: 0x008EC803
		internal SPMobileBaseFieldControl FieldRenderingControl
		{
			get
			{
				if (this.m_FieldRenderingControl == null && this.Field != null)
				{
					this.m_FieldRenderingControl = this.Field.FieldRenderingMobileWebControl;
				}
				return this.m_FieldRenderingControl;
			}
		}

		// Token: 0x0400F1AB RID: 61867
		private SPMobileBaseFieldControl m_FieldRenderingControl;
	}
}
