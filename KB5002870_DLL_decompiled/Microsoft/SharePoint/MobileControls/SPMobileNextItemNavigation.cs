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
public class SPMobileNextItemNavigation : SPMobileDispFormNavigation
{
	private SPListItem m_nextItem;

	protected override bool DisplayNavigation => AllowView(NextItem);

	private SPListItem NextItem
	{
		get
		{
			if (m_nextItem == null && base.CurrentItemIndex >= 0)
			{
				int num = base.CurrentItemIndex + 1;
				if (num < base.ListItems.Count)
				{
					SPListItem sPListItem = base.ListItems[num];
					string serverRelativeUrlFromUrl = List.ParentWeb.GetServerRelativeUrlFromUrl(sPListItem.Url);
					int num2 = serverRelativeUrlFromUrl.LastIndexOf('/');
					if (num2 != -1)
					{
						string str = serverRelativeUrlFromUrl.Remove(num2);
						string currentFolderUrl = SharePointContext.MobileContext.CurrentFolderUrl;
						if (SPUtility.StsCompareStrings(str, currentFolderUrl))
						{
							m_nextItem = sPListItem;
						}
					}
				}
			}
			return m_nextItem;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		string dispFormUrl = SPMobileUtility.GetDispFormUrl(View, NextItem, SharePointContext);
		return SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(dispFormUrl);
	}
}
