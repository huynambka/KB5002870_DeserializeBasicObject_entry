using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002573 RID: 9587
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileSimpleViewListFieldIterator : SPMobileComponent
	{
		// Token: 0x170070AF RID: 28847
		// (get) Token: 0x060177C3 RID: 96195 RVA: 0x008F2C50 File Offset: 0x008F0E50
		public override string TemplateName
		{
			get
			{
				bool flag = this.IsFolderItem();
				if (!this.IsView)
				{
					return base.TemplateName;
				}
				if (!flag)
				{
					return "Adv_MobileSimpleViewItemIterator";
				}
				return "Adv_MobileSimpleViewFolderIterator";
			}
		}
	}
}
