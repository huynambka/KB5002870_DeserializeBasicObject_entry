using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026B3 RID: 9907
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileListTitle : SPMobileListTemplateSelector
	{
		// Token: 0x170073AB RID: 29611
		// (get) Token: 0x06017EA9 RID: 97961 RVA: 0x0090C794 File Offset: 0x0090A994
		public override string Suffix
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.Suffix + this.ElementSeparator + "Title";
			}
		}
	}
}
