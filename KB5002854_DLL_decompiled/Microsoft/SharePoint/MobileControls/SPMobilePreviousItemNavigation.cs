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
public class SPMobilePreviousItemNavigation : SPMobileDispFormNavigation
{
	private SPListItem m_previousItem;

	protected override bool DisplayNavigation => AllowView(PreviousItem);

	internal SPListItem PreviousItem
	{
		get
		{
			if (m_previousItem == null && base.CurrentItemIndex > 0)
			{
				SPListItem sPListItem = base.ListItems[base.CurrentItemIndex - 1];
				string serverRelativeUrlFromUrl = List.ParentWeb.GetServerRelativeUrlFromUrl(sPListItem.Url);
				int num = serverRelativeUrlFromUrl.LastIndexOf('/');
				if (num != -1)
				{
					string str = serverRelativeUrlFromUrl.Remove(num);
					string currentFolderUrl = SharePointContext.MobileContext.CurrentFolderUrl;
					if (SPUtility.StsCompareStrings(str, currentFolderUrl))
					{
						m_previousItem = sPListItem;
					}
				}
			}
			return m_previousItem;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		string dispFormUrl = SPMobileUtility.GetDispFormUrl(View, PreviousItem, SharePointContext);
		return SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(dispFormUrl);
	}
}
