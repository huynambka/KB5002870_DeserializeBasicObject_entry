using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SeriesDataBindingCollection : CollectionBase
{
	public SeriesDataBinding this[int index]
	{
		get
		{
			return (SeriesDataBinding)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public SeriesDataBinding this[string name]
	{
		get
		{
			return Find(name);
		}
		set
		{
			SeriesDataBinding value2 = Find(name);
			base.List[base.List.IndexOf(value2)] = value;
		}
	}

	public void Add(SeriesDataBinding binding)
	{
		base.List.Add(binding);
	}

	public void Insert(int index, SeriesDataBinding binding)
	{
		base.List.Insert(index, binding);
	}

	public int IndexOf(SeriesDataBinding binding)
	{
		return base.List.IndexOf(binding);
	}

	public SeriesDataBinding Find(string name)
	{
		foreach (SeriesDataBinding item in base.List)
		{
			if (string.Compare(item.SeriesName, name, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return item;
			}
		}
		return null;
	}

	public void Remove(SeriesDataBinding binding)
	{
		base.List.Remove(binding);
	}

	public void Remove(string name)
	{
		base.List.Remove(Find(name));
	}
}
