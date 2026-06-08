using System;
using System.Collections;

namespace Microsoft.Office.Project.Server.Library;

public sealed class PropertyCollection : CollectionBase
{
	public Property this[int index] => (Property)base.InnerList[index];

	internal PropertyCollection()
	{
	}

	public bool Contains(Property property)
	{
		if (property == null)
		{
			throw new ArgumentNullException("property");
		}
		return base.InnerList.Contains(property);
	}

	public void CopyTo(Property[] array, int index)
	{
		base.InnerList.CopyTo(array, index);
	}

	public Property GetProperty(int winprojPropertyId)
	{
		int num = base.InnerList.BinarySearch(winprojPropertyId);
		if (num >= 0)
		{
			return this[num];
		}
		return null;
	}

	public int IndexOf(Property property)
	{
		if (property == null)
		{
			throw new ArgumentNullException("property");
		}
		return base.InnerList.IndexOf(property);
	}

	internal int Add(Property property)
	{
		if (property == null)
		{
			throw new ArgumentNullException("property");
		}
		return base.InnerList.Add(property);
	}
}
