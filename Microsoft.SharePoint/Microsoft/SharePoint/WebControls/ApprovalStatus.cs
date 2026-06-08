using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022D5 RID: 8917
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ApprovalStatus : FormComponent
	{
		// Token: 0x17006823 RID: 26659
		// (get) Token: 0x06015DEC RID: 89580 RVA: 0x008609D1 File Offset: 0x0085EBD1
		protected override string DefaultTemplateName
		{
			get
			{
				return "ApprovalStatus";
			}
		}

		// Token: 0x17006824 RID: 26660
		// (get) Token: 0x06015DED RID: 89581 RVA: 0x008609D8 File Offset: 0x0085EBD8
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006825 RID: 26661
		// (get) Token: 0x06015DEE RID: 89582 RVA: 0x008609DB File Offset: 0x0085EBDB
		// (set) Token: 0x06015DEF RID: 89583 RVA: 0x00860A12 File Offset: 0x0085EC12
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !base.ItemContext.InSavePostBack && (base.ControlMode == SPControlMode.Display && base.List != null && base.List.EnableModeration) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}
	}
}
