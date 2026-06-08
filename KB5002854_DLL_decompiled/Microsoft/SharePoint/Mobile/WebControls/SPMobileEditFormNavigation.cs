using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileEditFormNavigation : SPMobileLinkNavigation
{
	protected override bool DisplayNavigation
	{
		get
		{
			if (List.HasExternalDataSource && !List.DataSource.SupportsUpdate)
			{
				return false;
			}
			return AllowEdit(ListItem);
		}
	}

	protected override string ContentTypeUrl
	{
		get
		{
			if (ListItem == null || ListItem.ContentType == null)
			{
				return base.ContentTypeUrl;
			}
			return ListItem.ContentType.MobileEditFormUrl;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		return SPMobileUtility.GetEditFormUrl(View, Item, SharePointContext);
	}
}
