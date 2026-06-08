using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.Controls
{
	// Token: 0x02002569 RID: 9577
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class Label : TextViewBase
	{
		// Token: 0x060177A5 RID: 96165 RVA: 0x008F22FC File Offset: 0x008F04FC
		public Label()
		{
			base.Mode = LiteralMode.Encode;
		}
	}
}
