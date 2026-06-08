using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200257A RID: 9594
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileFolderFieldIterator : SPMobileItemFieldIterator
	{
		// Token: 0x170070C0 RID: 28864
		// (get) Token: 0x060177F0 RID: 96240 RVA: 0x008F3B88 File Offset: 0x008F1D88
		public override string DefaultTemplateName
		{
			get
			{
				return "Adv_MobileFolderFieldIterator";
			}
		}

		// Token: 0x060177F1 RID: 96241 RVA: 0x008F3B8F File Offset: 0x008F1D8F
		protected override bool IsFormFieldExcluded(SPField field)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			return !field.InternalName.Equals("FileLeafRef");
		}
	}
}
