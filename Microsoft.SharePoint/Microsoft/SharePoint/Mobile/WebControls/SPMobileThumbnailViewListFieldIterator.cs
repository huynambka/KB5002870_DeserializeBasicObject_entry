using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002574 RID: 9588
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileThumbnailViewListFieldIterator : SPMobileComponent
	{
		// Token: 0x170070B0 RID: 28848
		// (get) Token: 0x060177C5 RID: 96197 RVA: 0x008F2C89 File Offset: 0x008F0E89
		public override string TemplateName
		{
			get
			{
				if (this.IsView)
				{
					return "Adv_MobileThumbnailViewItemIterator";
				}
				return base.TemplateName;
			}
		}
	}
}
