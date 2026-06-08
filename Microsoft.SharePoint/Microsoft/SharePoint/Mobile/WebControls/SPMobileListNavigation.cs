using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025D2 RID: 9682
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileListNavigation : SPMobileListTemplateSelector
	{
		// Token: 0x17007164 RID: 29028
		// (get) Token: 0x060179B3 RID: 96691 RVA: 0x008FB23C File Offset: 0x008F943C
		public override string Suffix
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.Suffix + this.ElementSeparator + "Navigation";
			}
		}
	}
}
