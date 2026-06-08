using System;
using System.Collections;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class ImageDropdownListDisplayElementCollection : CollectionBase
{
	public virtual ImageDropdownListDisplayElement this[int index]
	{
		get
		{
			return base.InnerList[index] as ImageDropdownListDisplayElement;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public virtual object Clone()
	{
		ImageDropdownListDisplayElementCollection imageDropdownListDisplayElementCollection = new ImageDropdownListDisplayElementCollection();
		foreach (ImageDropdownListDisplayElement inner in base.InnerList)
		{
			imageDropdownListDisplayElementCollection.Add((ImageDropdownListDisplayElement)inner.Clone());
		}
		return imageDropdownListDisplayElementCollection;
	}

	public virtual void Add(ImageDropdownListDisplayElement value)
	{
		base.InnerList.Add(value);
	}

	public virtual ImageDropdownListDisplayElement ItemAt(int index)
	{
		return base.InnerList[index] as ImageDropdownListDisplayElement;
	}

	public virtual int IndexOf(ImageDropdownListDisplayElement value)
	{
		return base.InnerList.IndexOf(value);
	}

	public virtual void AddRange(ICollection collection)
	{
		base.InnerList.AddRange(collection);
	}

	public virtual void Insert(int index, ImageDropdownListDisplayElement value)
	{
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(ImageDropdownListDisplayElement value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(ImageDropdownListDisplayElement value)
	{
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(ImageDropdownListDisplayElementCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((ImageDropdownListDisplayElement)base.InnerList[i]);
		}
	}
}
