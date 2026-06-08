using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobilePicLibNavigation : SPMobileComponent
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		SPMobileSwitchPageViewNavigation sPMobileSwitchPageViewNavigation = new SPMobileSwitchPageViewNavigation();
		if (sPMobileSwitchPageViewNavigation != null)
		{
			sPMobileSwitchPageViewNavigation.ViewMode = SPMobilePageViewMode.Simple;
			Controls.Add(sPMobileSwitchPageViewNavigation);
		}
		sPMobileSwitchPageViewNavigation = new SPMobileSwitchPageViewNavigation();
		if (sPMobileSwitchPageViewNavigation != null)
		{
			sPMobileSwitchPageViewNavigation.ViewMode = SPMobilePageViewMode.Detail;
			Controls.Add(sPMobileSwitchPageViewNavigation);
		}
		sPMobileSwitchPageViewNavigation = new SPMobileSwitchPageViewNavigation();
		if (sPMobileSwitchPageViewNavigation != null)
		{
			sPMobileSwitchPageViewNavigation.ViewMode = SPMobilePageViewMode.Thumbnail;
			Controls.Add(sPMobileSwitchPageViewNavigation);
		}
	}
}
