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
		string editFormUrl = SPMobileUtility.GetEditFormUrl(View, Item, SharePointContext);
		return SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(editFormUrl);
	}
}
