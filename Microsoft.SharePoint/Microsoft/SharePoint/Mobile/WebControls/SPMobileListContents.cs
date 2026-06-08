using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025D1 RID: 9681
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileListContents : SPMobileListTemplateSelector
	{
		// Token: 0x17007163 RID: 29027
		// (get) Token: 0x060179B1 RID: 96689 RVA: 0x008FB21C File Offset: 0x008F941C
		public override string Suffix
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.Suffix + this.ElementSeparator + "Contents";
			}
		}
	}
}
