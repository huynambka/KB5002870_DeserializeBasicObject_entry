using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileLogOffCancelNavigation : SPMobileCancelNavigation
{
	public override string RedirectUrl
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			string sourceQueryString = SPMobileUtility.GetSourceQueryString();
			sourceQueryString = SPHttpUtility.UrlPathEncode(sourceQueryString, allowHashParameter: true, encodeUnicodeCharacters: true);
			sourceQueryString = SPMobileUtility.EncodeQueryStrings(sourceQueryString);
			base.RedirectUrl = sourceQueryString;
			return base.RedirectUrl;
		}
		set
		{
			base.RedirectUrl = value;
		}
	}
}
