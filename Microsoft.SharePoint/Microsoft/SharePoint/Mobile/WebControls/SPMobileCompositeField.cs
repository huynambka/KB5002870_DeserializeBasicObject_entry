using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200253C RID: 9532
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileCompositeField : SPMobileFieldMetaData
	{
		// Token: 0x17007006 RID: 28678
		// (get) Token: 0x06017679 RID: 95865 RVA: 0x008EE27C File Offset: 0x008EC47C
		public override string DefaultTemplateName
		{
			get
			{
				SPFieldLookup spfieldLookup = this.Field as SPFieldLookup;
				if (spfieldLookup != null && spfieldLookup.AllowMultipleValues && this.IsForm && this.PageType != PAGETYPE.PAGE_DISPLAYFORM)
				{
					return "Adv_MobileMultiValueCompositeField";
				}
				return "Adv_MobileCompositeField";
			}
		}
	}
}
