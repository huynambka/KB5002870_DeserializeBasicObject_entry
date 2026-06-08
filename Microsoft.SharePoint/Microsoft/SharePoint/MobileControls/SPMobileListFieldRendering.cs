using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025F4 RID: 9716
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileListFieldRendering : SPMobileComponent
	{
		// Token: 0x170071FC RID: 29180
		// (get) Token: 0x06017AD2 RID: 96978 RVA: 0x008FEF74 File Offset: 0x008FD174
		public override string DefaultTemplateName
		{
			get
			{
				string text = string.Empty;
				if (this.IsView)
				{
					text = "MobileListFieldViewRendering";
				}
				else if (this.IsForm)
				{
					text = "MobileListFieldFormRendering";
				}
				return text;
			}
		}
	}
}
