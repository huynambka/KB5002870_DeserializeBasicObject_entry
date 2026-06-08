using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200267C RID: 9852
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileAllContentPageNavigation : SPMobileLinkNavigation
	{
		// Token: 0x17007313 RID: 29459
		// (get) Token: 0x06017D71 RID: 97649 RVA: 0x00908546 File Offset: 0x00906746
		protected override string PageFileName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return SPMobileUtility.GetHomePageFileNameForVersion(SPUtility.ContextCompatibilityLevel);
			}
		}

		// Token: 0x06017D72 RID: 97650 RVA: 0x00908554 File Offset: 0x00906754
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string text = SPMobileUtility.GetApplicationPath(this.Web) + this.PageFileName;
			return SPHttpUtility.UrlPathEncode(text, true, true);
		}
	}
}
