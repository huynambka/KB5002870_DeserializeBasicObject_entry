using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002664 RID: 9828
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileCommentsNewFormNavigation : SPMobileCommentsNavigation
	{
		// Token: 0x170072E8 RID: 29416
		// (get) Token: 0x06017D0D RID: 97549 RVA: 0x0090726B File Offset: 0x0090546B
		protected override string PageFileName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "newcomment.aspx";
			}
		}

		// Token: 0x06017D0E RID: 97550 RVA: 0x00907274 File Offset: 0x00905474
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			int postId = MoblogUtility.GetPostId();
			if (postId == -1)
			{
				return base.GenerateUrl();
			}
			string text = SPMobileUtility.GetUrlWithListId(this.PageFileName, this.List);
			text = SPMobileUtility.AppendListItemId(text, this.ListItem, this.SharePointContext);
			return MoblogUtility.AppendPostId(text);
		}

		// Token: 0x170072E9 RID: 29417
		// (get) Token: 0x06017D0F RID: 97551 RVA: 0x009072BF File Offset: 0x009054BF
		protected override bool DisplayNavigation
		{
			get
			{
				return this.AllowNew(this.List);
			}
		}
	}
}
