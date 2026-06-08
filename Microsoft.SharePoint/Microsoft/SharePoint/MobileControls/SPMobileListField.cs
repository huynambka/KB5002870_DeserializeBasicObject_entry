using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025FF RID: 9727
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileListField : SPMobileBaseFieldControl
	{
		// Token: 0x06017AFF RID: 97023 RVA: 0x008FF60D File Offset: 0x008FD80D
		protected override void RegisterFieldControl()
		{
		}

		// Token: 0x06017B00 RID: 97024 RVA: 0x008FF610 File Offset: 0x008FD810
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

		// Token: 0x1700720C RID: 29196
		// (get) Token: 0x06017B01 RID: 97025 RVA: 0x008FF673 File Offset: 0x008FD873
		internal SPMobileBaseFieldControl FieldRenderingControl
		{
			get
			{
				if (this.m_FieldRenderingControl == null && this.Field != null)
				{
					this.m_FieldRenderingControl = this.Field.FieldRenderingMobileControl;
				}
				return this.m_FieldRenderingControl;
			}
		}

		// Token: 0x0400F2AA RID: 62122
		private SPMobileBaseFieldControl m_FieldRenderingControl;
	}
}
