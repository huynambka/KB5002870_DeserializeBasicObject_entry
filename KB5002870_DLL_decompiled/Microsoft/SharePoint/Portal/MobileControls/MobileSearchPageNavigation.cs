using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MobileSearchPageNavigation : SPMobileLinkNavigation
{
	protected override string PageFileName
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return "mobilesearch.aspx";
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		return SPMobileUtility.GetApplicationPath(((SPMobileComponent)this).Web) + ((SPMobileLinkNavigation)this).PageFileName;
	}
}
