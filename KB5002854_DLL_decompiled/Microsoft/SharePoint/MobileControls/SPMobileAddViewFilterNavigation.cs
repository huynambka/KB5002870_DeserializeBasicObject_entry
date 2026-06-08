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
public sealed class SPMobileAddViewFilterNavigation : SPMobileListViewNavigation
{
	protected override bool DisplayNavigation
	{
		get
		{
			string filterFieldQueryString = SPMobileUtility.GetFilterFieldQueryString();
			string filterValueQueryString = SPMobileUtility.GetFilterValueQueryString();
			if (!string.IsNullOrEmpty(filterFieldQueryString))
			{
				return string.IsNullOrEmpty(filterValueQueryString);
			}
			return true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		string urlWithListId = SPMobileUtility.GetUrlWithListId("viewfilter.aspx", List);
		urlWithListId = SPMobileUtility.AppendViewQueryString(urlWithListId, ViewId);
		SPMobilePageViewMode viewMode = SPMobileUtility.GetViewMode();
		if (viewMode != SPMobilePageViewMode.Simple)
		{
			urlWithListId = SPMobileUtility.AppendViewModeQueryString(urlWithListId, viewMode);
		}
		string urlKeyValue = SPMobileUtility.GetUrlKeyValue(Context, "RootFolder");
		return SPMobileUtility.AppendRootFolderQueryString(urlWithListId, urlKeyValue);
	}
}
