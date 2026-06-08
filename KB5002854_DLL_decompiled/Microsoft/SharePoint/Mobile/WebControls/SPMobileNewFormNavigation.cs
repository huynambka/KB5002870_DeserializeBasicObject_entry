using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileNewFormNavigation : SPMobileLinkNavigation
{
	protected override bool DisplayNavigation
	{
		get
		{
			if (List.HasExternalDataSource && !List.DataSource.SupportsCreate)
			{
				return false;
			}
			return AllowNew(List);
		}
	}

	protected override string ContentTypeUrl
	{
		get
		{
			SPContentType defaultContentType = SPMobileUtility.GetDefaultContentType(List);
			if (defaultContentType == null)
			{
				return base.ContentTypeUrl;
			}
			return defaultContentType.MobileNewFormUrl;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		string newFormUrl = SPMobileUtility.GetNewFormUrl(View, SharePointContext);
		return SPMobileUtility.TryAppendParentIdQueryStringsFromCurrentUrl(newFormUrl);
	}
}
