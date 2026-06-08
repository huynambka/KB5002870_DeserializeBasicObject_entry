using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardWhereaboutListMyEditFormNavigation : SPMobileEditFormNavigation
{
	public override SPItem Item
	{
		get
		{
			Control control = SPMobileUtility.FindControl("__Whereabout_SharedComponent", base.Form);
			if (!(control is SPMobileWhereaboutSharedComponent sPMobileWhereaboutSharedComponent))
			{
				return null;
			}
			return sPMobileWhereaboutSharedComponent.LoginUserItem;
		}
	}

	protected override bool DisplayNavigation
	{
		get
		{
			if (Item == null)
			{
				return false;
			}
			return base.DisplayNavigation;
		}
	}
}
