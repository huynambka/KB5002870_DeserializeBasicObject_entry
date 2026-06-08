using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200253B RID: 9531
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileListFieldRendering : SPMobileComponent
	{
		// Token: 0x17007005 RID: 28677
		// (get) Token: 0x06017677 RID: 95863 RVA: 0x008EE240 File Offset: 0x008EC440
		public override string DefaultTemplateName
		{
			get
			{
				string text = string.Empty;
				if (this.IsView)
				{
					text = "Adv_MobileListFieldViewRendering";
				}
				else if (this.IsForm)
				{
					text = "Adv_MobileListFieldFormRendering";
				}
				return text;
			}
		}
	}
}
