using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025F6 RID: 9718
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileFieldLabel : SPMobileFieldMetaData
	{
		// Token: 0x170071FE RID: 29182
		// (get) Token: 0x06017AD6 RID: 96982 RVA: 0x008FEFF8 File Offset: 0x008FD1F8
		public override string DefaultTemplateName
		{
			get
			{
				bool flag = this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM;
				if (!base.Required || !flag)
				{
					return "MobileDefaultFieldLabel";
				}
				return "MobileRequiredFieldLabel";
			}
		}
	}
}
