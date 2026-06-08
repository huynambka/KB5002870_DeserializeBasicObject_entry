using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileEventsCancelNavigation : SPMobileCancelNavigation
{
	protected override bool DisplayNavigation
	{
		get
		{
			if (base.DisplayNavigation)
			{
				return !SPMobileUtility.NeedRecurrenceId(Item, SharePointContext);
			}
			return base.DisplayNavigation;
		}
	}
}
