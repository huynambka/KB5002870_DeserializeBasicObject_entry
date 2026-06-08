using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PWADropdownItemList : NameObjectCollectionBase, IStateManager
{
	private bool _trackviewstate;

	public PWADropdownItem this[int index]
	{
		get
		{
			if (index >= 0 && index < Count)
			{
				return (PWADropdownItem)BaseGet(index);
			}
			return null;
		}
	}

	public PWADropdownItem this[string value] => BaseGet(value) as PWADropdownItem;

	public bool IsTrackingViewState => _trackviewstate;

	public PWADropdownItem Add(string value, string text)
	{
		PWADropdownItem pWADropdownItem = new PWADropdownItem(text, value, Count);
		BaseAdd(value, pWADropdownItem);
		return pWADropdownItem;
	}

	public PWADropdownItem Add(PWADropdownItem item)
	{
		if (item == null)
		{
			throw new ArgumentException();
		}
		item.Index = Count;
		BaseAdd(item.Value, item);
		return item;
	}

	public void Clear()
	{
		BaseClear();
	}

	public void LoadViewState(object state)
	{
		object[] array = (object[])state;
		string[] array2 = (string[])array[0];
		object[] array3 = (object[])array[1];
		BaseClear();
		for (int i = 0; i < array2.Length; i++)
		{
			Add((PWADropdownItem)array3[i]);
		}
	}

	public object SaveViewState()
	{
		return new object[2]
		{
			BaseGetAllKeys(),
			BaseGetAllValues()
		};
	}

	public void TrackViewState()
	{
		_trackviewstate = true;
	}
}
