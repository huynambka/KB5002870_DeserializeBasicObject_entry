using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileUploadPageNavigation : SPMobileListViewNavigation
{
	protected override string PageFileName
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return "upload.aspx";
		}
	}

	protected override bool DisplayNavigation
	{
		get
		{
			if (!AllowNew(List))
			{
				return false;
			}
			return true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		string text = SPMobileUtility.GetUrlWithListId(PageFileName, List);
		if (!string.IsNullOrEmpty(text) && View != null)
		{
			text = SPMobileUtility.AppendViewQueryString(text, View.ID);
		}
		SPContext context = SPContext.GetContext(HttpContext.Current);
		if (context != null && context.MobileContext != null && context.MobileContext.IsInSubFolder && context.MobileContext.CurrentFolder != null)
		{
			text = SPMobileUtility.AppendRootFolderQueryString(text, context.MobileContext.CurrentFolder.ServerRelativeUrl);
		}
		return text;
	}

	protected override bool AllowNew(SPList list)
	{
		SPBasePermissions permissionMask = SPBasePermissions.AddListItems;
		return list.DoesUserHavePermissionsForUI(permissionMask);
	}
}
