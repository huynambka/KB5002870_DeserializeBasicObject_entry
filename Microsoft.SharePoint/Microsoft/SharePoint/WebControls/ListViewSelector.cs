using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200236F RID: 9071
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ListViewSelector : TemplateBasedControl
	{
		// Token: 0x170069EA RID: 27114
		// (get) Token: 0x06016313 RID: 90899 RVA: 0x00880E53 File Offset: 0x0087F053
		protected override string DefaultTemplateName
		{
			get
			{
				return "ViewSelector";
			}
		}

		// Token: 0x170069EB RID: 27115
		// (get) Token: 0x06016314 RID: 90900 RVA: 0x00880E5C File Offset: 0x0087F05C
		// (set) Token: 0x06016315 RID: 90901 RVA: 0x00880EC4 File Offset: 0x0087F0C4
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				SPList parentList = base.RenderContext.ViewContext.View.ParentList;
				if (parentList != null && !parentList.DoesUserHavePermissionsForUI(SPBasePermissions.ViewFormPages, true))
				{
					return false;
				}
				SPView view = base.RenderContext.ViewContext.View;
				return view != null && !string.IsNullOrEmpty(view.Title) && view.IsListView && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}
	}
}
