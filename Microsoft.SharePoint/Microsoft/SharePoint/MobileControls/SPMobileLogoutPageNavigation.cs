using System;
using System.Security.Permissions;
using System.Web;
using System.Web.Configuration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002684 RID: 9860
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileLogoutPageNavigation : SPMobileLinkNavigation
	{
		// Token: 0x17007321 RID: 29473
		// (get) Token: 0x06017D91 RID: 97681 RVA: 0x009089E0 File Offset: 0x00906BE0
		protected override string PageFileName
		{
			get
			{
				return "mbllogout.aspx";
			}
		}

		// Token: 0x06017D92 RID: 97682 RVA: 0x009089E7 File Offset: 0x00906BE7
		protected override string GenerateUrl()
		{
			return SPMobileUtility.AppendSourceQueryString(SPMobileUtility.GetPageUrl(this.PageFileName, this.Web), SPMobileUtility.GetCurrentUrl());
		}

		// Token: 0x17007322 RID: 29474
		// (get) Token: 0x06017D93 RID: 97683 RVA: 0x00908A04 File Offset: 0x00906C04
		protected override bool DisplayNavigation
		{
			get
			{
				return AuthenticationMode.Forms == SPSecurity.AuthenticationMode && !SPUtility.IsAnonymousAccess && !SPUtility.IsClaimsWindowsUser();
			}
		}
	}
}
