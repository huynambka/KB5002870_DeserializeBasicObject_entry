using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200266F RID: 9839
	[Obsolete("Use SPMobileHomePageNavigation class instead.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePostsHomePageNavigation : SPMobileHomePageNavigation
	{
		// Token: 0x170072F6 RID: 29430
		// (get) Token: 0x06017D38 RID: 97592 RVA: 0x00907A57 File Offset: 0x00905C57
		protected override string PageFileName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "bloghome.aspx";
			}
		}

		// Token: 0x06017D39 RID: 97593 RVA: 0x00907A60 File Offset: 0x00905C60
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string pageUrl = SPMobileUtility.GetPageUrl(this.PageFileName, this.Web);
			if (!string.IsNullOrEmpty(pageUrl))
			{
				return pageUrl;
			}
			return base.GenerateUrl();
		}
	}
}
