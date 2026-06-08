using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200253D RID: 9533
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileFieldLabel : SPMobileFieldMetaData
	{
		// Token: 0x17007007 RID: 28679
		// (get) Token: 0x0601767B RID: 95867 RVA: 0x008EE2C4 File Offset: 0x008EC4C4
		public override string DefaultTemplateName
		{
			get
			{
				bool flag = this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM;
				if (!base.Required || !flag)
				{
					return "Adv_MobileDefaultFieldLabel";
				}
				return "Adv_MobileRequiredFieldLabel";
			}
		}
	}
}
