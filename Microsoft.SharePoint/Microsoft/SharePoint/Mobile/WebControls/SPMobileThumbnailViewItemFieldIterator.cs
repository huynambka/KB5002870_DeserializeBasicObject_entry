using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002576 RID: 9590
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileThumbnailViewItemFieldIterator : SPMobileItemFieldIterator
	{
		// Token: 0x170070B9 RID: 28857
		// (get) Token: 0x060177DC RID: 96220 RVA: 0x008F3374 File Offset: 0x008F1574
		public override string DefaultTemplateName
		{
			get
			{
				return "Adv_MobileThumbnailViewItemFieldIterator";
			}
		}

		// Token: 0x060177DD RID: 96221 RVA: 0x008F337C File Offset: 0x008F157C
		protected override void CreateChildControlsForListView()
		{
			SPField fieldByInternalName = this.List.Fields.GetFieldByInternalName("EncodedAbsThumbnailUrl", false);
			base.InstantiateFormField(fieldByInternalName);
		}
	}
}
