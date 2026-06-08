using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileLogoutPageNavigation : SPMobileLinkNavigation
{
	protected override string PageFileName
	{
		get
		{
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				return "mbllogout.aspx";
			}
			return "authn_signout.aspx";
		}
	}

	public override string Text => (string)HttpContext.GetGlobalResourceObject("wss", "mobile_logout_text", CultureInfo.CurrentUICulture);

	protected override bool DisplayNavigation => !SPUtility.IsAnonymousAccess;

	protected override string GenerateUrl()
	{
		return SPMobileUtility.AppendSourceQueryString(SPMobileUtility.GetPageUrl(PageFileName, Web), SPMobileUtility.GetCurrentUrl());
	}
}
