using System;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.Library;

internal class PDPListItem
{
	private PDPSharePointItem spItem;

	public string DisplayName => spItem.DisplayName;

	public string Url => spItem.Url;

	public string UrlName => spItem.UrlName;

	public Guid UniqueId => spItem.PDPUniqueId;

	public ProjectDetailPages.PageType PageType => spItem.PageType;

	public int ID => spItem.ID;

	public static PDPListItem[] GetAllPdpListItems(SPList pdpList)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		if (pdpList == null)
		{
			return new PDPListItem[0];
		}
		List<PDPListItem> list = new List<PDPListItem>();
		string text = null;
		int num = 0;
		do
		{
			SPQuery val = new SPQuery();
			val.RowLimit = 2000u;
			val.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"ContentType\"/><FieldRef Name=\"PageType\"/><FieldRef Name=\"TitlePDP\" />";
			val.ViewAttributes = "Scope=\"Recursive\"";
			val.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\"/></OrderBy>";
			if (text != null)
			{
				val.ListItemCollectionPosition = new SPListItemCollectionPosition(text);
			}
			SPListItemCollection items = pdpList.GetItems(val);
			if (items != null)
			{
				if (items.ListItemCollectionPosition != null)
				{
					text = items.ListItemCollectionPosition.PagingInfo;
				}
				num = ((SPBaseCollection)items).Count;
				foreach (SPListItem item in (SPBaseCollection)items)
				{
					SPListItem pdpListItem = item;
					PDPListItem instance = GetInstance(pdpListItem);
					if (instance != null)
					{
						list.Add(instance);
					}
				}
			}
			else
			{
				num = 0;
			}
		}
		while (num == 2000);
		return list.ToArray();
	}

	public static PDPListItem GetInstance(SPList pdpsList, Guid pdpUniqueId)
	{
		try
		{
			return GetInstance(pdpsList.Items[pdpUniqueId]);
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	public static PDPListItem GetInstance(SPListItemCollection pdpItems, Guid pdpUniqueId)
	{
		try
		{
			if (pdpItems == null || ((SPBaseCollection)pdpItems).Count == 0)
			{
				return null;
			}
			return GetInstance(pdpItems[pdpUniqueId]);
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	public static PDPListItem GetInstance(SPListItem pdpListItem)
	{
		return GetInstance(PDPListItemValidator.GetSharePointListItem(pdpListItem));
	}

	internal static PDPListItem GetInstance(PDPSharePointItem sharePointItem)
	{
		if (sharePointItem == null)
		{
			return null;
		}
		return new PDPListItem(sharePointItem);
	}

	protected PDPListItem(PDPSharePointItem sharePointItem)
	{
		spItem = sharePointItem;
	}
}
