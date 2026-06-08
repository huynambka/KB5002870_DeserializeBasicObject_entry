using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.Controls
{
	// Token: 0x02002568 RID: 9576
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class TextView : TextViewBase
	{
		// Token: 0x060177A4 RID: 96164 RVA: 0x008F22ED File Offset: 0x008F04ED
		public TextView()
		{
			base.Mode = LiteralMode.PassThrough;
		}
	}
}
