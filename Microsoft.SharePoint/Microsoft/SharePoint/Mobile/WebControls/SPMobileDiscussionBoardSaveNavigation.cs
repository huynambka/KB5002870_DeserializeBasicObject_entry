using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025C6 RID: 9670
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileDiscussionBoardSaveNavigation : SPMobileSaveNavigation
	{
		// Token: 0x06017959 RID: 96601 RVA: 0x008F9998 File Offset: 0x008F7B98
		public override bool TrySaveItem()
		{
			if (this.ListItem == null)
			{
				return false;
			}
			this.ListItem["ThreadIndex"] = SPUtility.CreateThreadIndex(null, this.Web.ServerNow);
			if (this.PageType == PAGETYPE.PAGE_NEWFORM)
			{
				this.ListItem.SetAsDiscussionRoot();
			}
			return base.TrySaveItem();
		}
	}
}
