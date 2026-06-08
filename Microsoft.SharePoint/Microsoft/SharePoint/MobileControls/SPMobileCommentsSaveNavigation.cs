using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200266A RID: 9834
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileCommentsSaveNavigation : SPMobileSaveNavigation
	{
		// Token: 0x06017D2A RID: 97578 RVA: 0x009078A8 File Offset: 0x00905AA8
		public override bool TrySaveItem()
		{
			int postId = MoblogUtility.GetPostId();
			if (postId != -1 || this.ListItem != null)
			{
				this.ListItem["PostTitle"] = postId;
			}
			return base.TrySaveItem();
		}

		// Token: 0x170072F2 RID: 29426
		// (get) Token: 0x06017D2B RID: 97579 RVA: 0x009078E4 File Offset: 0x00905AE4
		public override string RedirectUrl
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				string text = "viewcomment.aspx";
				string text2 = SPMobileUtility.GetUrlWithListId(text, this.List);
				if (!string.IsNullOrEmpty(text2))
				{
					text2 = MoblogUtility.AppendPostId(text2);
					text2 = SPMobileUtility.AppendViewModeQueryString(text2, SPMobilePageViewMode.Detail);
				}
				return text2;
			}
		}
	}
}
