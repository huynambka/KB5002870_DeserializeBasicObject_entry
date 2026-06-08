using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200236A RID: 9066
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class TempMenu : ToolBarMenuButton
	{
		// Token: 0x170069E4 RID: 27108
		// (get) Token: 0x06016301 RID: 90881 RVA: 0x00880939 File Offset: 0x0087EB39
		// (set) Token: 0x06016302 RID: 90882 RVA: 0x00880949 File Offset: 0x0087EB49
		public override bool Visible
		{
			get
			{
				return this.Web.UIVersion > 3;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
			}
		}
	}
}
