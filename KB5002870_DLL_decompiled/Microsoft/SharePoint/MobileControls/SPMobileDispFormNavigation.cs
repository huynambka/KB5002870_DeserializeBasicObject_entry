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
public class SPMobileDispFormNavigation : SPMobileLinkNavigation
{
	private int m_currentItemIndex = -1;

	private SPListItemCollection m_listItems;

	protected override bool DisplayNavigation => AllowView(ListItem);

	protected override string ContentTypeUrl
	{
		get
		{
			if (ListItem == null || ListItem.ContentType == null)
			{
				return base.ContentTypeUrl;
			}
			return ListItem.ContentType.MobileDisplayFormUrl;
		}
	}

	protected int CurrentItemIndex
	{
		get
		{
			if (-1 == m_currentItemIndex)
			{
				m_currentItemIndex = ListItems.GetItemIndexById(ItemId);
			}
			return m_currentItemIndex;
		}
	}

	internal SPListItemCollection ListItems
	{
		get
		{
			if (m_listItems == null && List != null)
			{
				SPQuery sPQuery = new SPQuery();
				sPQuery.RowLimit = (uint)SPMobileUtility.GetRowLimit(Web);
				sPQuery.ViewFields = "<FieldRef Name=\"ID\"/>";
				SPQuery query = sPQuery;
				m_listItems = List.GetItems(query);
			}
			return m_listItems;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		string dispFormUrl = SPMobileUtility.GetDispFormUrl(View, Item, SharePointContext);
		return SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(dispFormUrl);
	}
}
