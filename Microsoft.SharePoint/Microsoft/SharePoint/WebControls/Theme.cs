using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002232 RID: 8754
	[Obsolete("This control applies to SharePoint 2007 theming and is no longer functional", false)]
	[ToolboxData("<{0}:Theme runat=\"server\" />")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class Theme : SPControl
	{
		// Token: 0x1700660A RID: 26122
		// (get) Token: 0x060157AA RID: 87978 RVA: 0x00840E44 File Offset: 0x0083F044
		[Obsolete("This property applies to SharePoint 2007 theming and is no longer functional", false)]
		public string Name
		{
			get
			{
				return null;
			}
		}
	}
}
