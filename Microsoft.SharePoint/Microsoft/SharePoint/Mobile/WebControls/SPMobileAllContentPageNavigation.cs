using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025B0 RID: 9648
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileAllContentPageNavigation : SPMobileLinkNavigation
	{
		// Token: 0x17007112 RID: 28946
		// (get) Token: 0x06017906 RID: 96518 RVA: 0x008F8905 File Offset: 0x008F6B05
		protected override string PageFileName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return SPMobileUtility.GetHomePageFileNameForVersion(SPUtility.ContextCompatibilityLevel);
			}
		}

		// Token: 0x06017907 RID: 96519 RVA: 0x008F8914 File Offset: 0x008F6B14
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string text = SPMobileUtility.GetApplicationPath(this.Web) + this.PageFileName;
			return SPHttpUtility.UrlPathEncode(text, true, true);
		}
	}
}
