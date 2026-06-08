using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileCancelNavigation : SPMobileButtonNavigation
{
	public override string RedirectUrl
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (PageType == PAGETYPE.PAGE_EDITFORM || PageType == PAGETYPE.PAGE_EDITFORMDIALOG)
			{
				base.RedirectUrl = SPMobileUtility.GetDispFormUrl(View, Item, SharePointContext);
			}
			else if (string.IsNullOrEmpty(base.RedirectUrl))
			{
				string url = SPMobileUtility.GetViewUrl(List, View, SharePointContext, MobileContext.CurrentFolder);
				SPMobilePageViewMode viewMode = (SPMobilePageViewMode)SPMobileUtility.GetViewMode();
				if (viewMode != SPMobilePageViewMode.Simple)
				{
					url = SPMobileUtility.AppendViewModeQueryString(url, viewMode);
				}
				url = SPMobileUtility.TryAppendParentIdQueryStringsFromCurrentUrl(url);
				base.RedirectUrl = url;
			}
			return base.RedirectUrl;
		}
		set
		{
			base.RedirectUrl = value;
		}
	}
}
