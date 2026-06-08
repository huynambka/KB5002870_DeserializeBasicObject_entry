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
public sealed class SPMobilePicLibNavigation : SPMobileComponent
{
	public string FirstAccessKey { get; set; }

	public string SecondAccessKey { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		SPMobileSwitchPageViewNavigation sPMobileSwitchPageViewNavigation = new SPMobileSwitchPageViewNavigation();
		if (sPMobileSwitchPageViewNavigation != null)
		{
			sPMobileSwitchPageViewNavigation.ViewMode = SPMobilePageViewMode.Simple;
			sPMobileSwitchPageViewNavigation.AccessKey = FirstAccessKey;
			Controls.Add(sPMobileSwitchPageViewNavigation);
		}
		sPMobileSwitchPageViewNavigation = new SPMobileSwitchPageViewNavigation();
		if (sPMobileSwitchPageViewNavigation != null)
		{
			sPMobileSwitchPageViewNavigation.ViewMode = SPMobilePageViewMode.Detail;
			if (SPMobileUtility.GetViewMode() == SPMobilePageViewMode.Thumbnail)
			{
				sPMobileSwitchPageViewNavigation.AccessKey = SecondAccessKey;
			}
			else
			{
				sPMobileSwitchPageViewNavigation.AccessKey = FirstAccessKey;
			}
			Controls.Add(sPMobileSwitchPageViewNavigation);
		}
		sPMobileSwitchPageViewNavigation = new SPMobileSwitchPageViewNavigation();
		if (sPMobileSwitchPageViewNavigation != null)
		{
			sPMobileSwitchPageViewNavigation.ViewMode = SPMobilePageViewMode.Thumbnail;
			sPMobileSwitchPageViewNavigation.AccessKey = SecondAccessKey;
			Controls.Add(sPMobileSwitchPageViewNavigation);
		}
	}
}
