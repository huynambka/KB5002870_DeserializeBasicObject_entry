using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025F5 RID: 9717
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileCompositeField : SPMobileFieldMetaData
	{
		// Token: 0x170071FD RID: 29181
		// (get) Token: 0x06017AD4 RID: 96980 RVA: 0x008FEFB0 File Offset: 0x008FD1B0
		public override string DefaultTemplateName
		{
			get
			{
				SPFieldLookup spfieldLookup = this.Field as SPFieldLookup;
				if (spfieldLookup != null && spfieldLookup.AllowMultipleValues && this.IsForm && this.PageType != PAGETYPE.PAGE_DISPLAYFORM)
				{
					return "MobileMultiValueCompositeField";
				}
				return "MobileCompositeField";
			}
		}
	}
}
