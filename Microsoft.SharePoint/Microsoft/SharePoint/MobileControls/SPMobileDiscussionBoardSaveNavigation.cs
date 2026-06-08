using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002690 RID: 9872
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileDiscussionBoardSaveNavigation : SPMobileSaveNavigation
	{
		// Token: 0x06017DD2 RID: 97746 RVA: 0x00909408 File Offset: 0x00907608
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
