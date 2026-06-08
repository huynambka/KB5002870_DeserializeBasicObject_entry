using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class MenuItemCollection : CollectionBase
{
	public MenuItem this[int index] => (MenuItem)base.List[index];

	internal MenuItemCollection()
	{
	}

	public void Add(MenuItem menuItem)
	{
		base.List.Add(menuItem);
	}

	public void AddRange(MenuItem[] menuItemsToAdd)
	{
		if (menuItemsToAdd == null)
		{
			throw new ArgumentNullException();
		}
		foreach (MenuItem value in menuItemsToAdd)
		{
			base.List.Add(value);
		}
	}

	public bool Contains(MenuItem menuItem)
	{
		return base.List.Contains(menuItem);
	}

	public int IndexOf(MenuItem menuItem)
	{
		return base.List.IndexOf(menuItem);
	}

	public void Remove(MenuItem menuItem)
	{
		base.List.Remove(menuItem);
	}

	public void Replace(MenuItem oldMenuItem, MenuItem newMenuItem)
	{
		int num = IndexOf(oldMenuItem);
		if (num != -1)
		{
			Insert(num, newMenuItem);
			base.List.Remove(oldMenuItem);
		}
		else
		{
			Add(newMenuItem);
		}
	}

	public MenuItem ItemFromID(string menuItemID)
	{
		foreach (MenuItem item in base.List)
		{
			if (item.MenuID == menuItemID)
			{
				return item;
			}
			if (item.IsParent)
			{
				MenuItem menuItem2 = item.MenuItems.ItemFromID(menuItemID);
				if (menuItem2 != null)
				{
					return menuItem2;
				}
			}
		}
		return null;
	}

	public void CopyTo(MenuItem[] array, int index)
	{
		base.InnerList.CopyTo(0, array, index, base.InnerList.Count);
	}

	public new IEnumerator GetEnumerator()
	{
		return base.GetEnumerator();
	}

	public void Insert(int index, MenuItem value)
	{
		base.InnerList.Insert(index, value);
	}
}
