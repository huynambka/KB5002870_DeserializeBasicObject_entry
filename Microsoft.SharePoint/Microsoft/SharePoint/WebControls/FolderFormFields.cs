using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022DC RID: 8924
	[PersistChildren(false)]
	[ParseChildren(true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class FolderFormFields : FormComponent
	{
		// Token: 0x17006835 RID: 26677
		// (get) Token: 0x06015E0B RID: 89611 RVA: 0x00860D13 File Offset: 0x0085EF13
		protected override string DefaultTemplateName
		{
			get
			{
				return "FolderFormFields";
			}
		}

		// Token: 0x17006836 RID: 26678
		// (get) Token: 0x06015E0C RID: 89612 RVA: 0x00860D1A File Offset: 0x0085EF1A
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006837 RID: 26679
		// (get) Token: 0x06015E0D RID: 89613 RVA: 0x00860D20 File Offset: 0x0085EF20
		// (set) Token: 0x06015E0E RID: 89614 RVA: 0x00860D6C File Offset: 0x0085EF6C
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !base.ItemContext.InSavePostBack && (base.ItemContext.FormContext.IsFolder || base.List == null || base.List.BaseType == SPBaseType.DocumentLibrary) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}
	}
}
