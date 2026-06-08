using System;
using System.Security.Permissions;
using System.Web;
using System.Web.Configuration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileLogoutPageNavigation : SPMobileLinkNavigation
{
	protected override string PageFileName => "mbllogout.aspx";

	protected override bool DisplayNavigation
	{
		get
		{
			if (AuthenticationMode.Forms == SPSecurity.AuthenticationMode && !SPUtility.IsAnonymousAccess)
			{
				return !SPUtility.IsClaimsWindowsUser();
			}
			return false;
		}
	}

	protected override string GenerateUrl()
	{
		return SPMobileUtility.AppendSourceQueryString(SPMobileUtility.GetPageUrl(PageFileName, Web), SPMobileUtility.GetCurrentUrl());
	}
}
