using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022FF RID: 8959
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPRibbonPeripheralContent : RibbonPeripheralContent
	{
	}
}
