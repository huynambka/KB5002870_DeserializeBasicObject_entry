using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(NamedSetSetting))]
[Serializable]
public class NamedSetSettingCollection : CollectionBase, ICloneable, IDiffable
{
	public virtual NamedSetSetting this[int index]
	{
		get
		{
			return base.InnerList[index] as NamedSetSetting;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public virtual object Clone()
	{
		NamedSetSettingCollection namedSetSettingCollection = new NamedSetSettingCollection();
		foreach (NamedSetSetting inner in base.InnerList)
		{
			namedSetSettingCollection.Add((NamedSetSetting)inner.Clone());
		}
		return namedSetSettingCollection;
	}

	public virtual void Add(NamedSetSetting value)
	{
		base.InnerList.Add(value);
	}

	public virtual NamedSetSetting ItemAt(int index)
	{
		return base.InnerList[index] as NamedSetSetting;
	}

	public virtual int IndexOf(NamedSetSetting value)
	{
		return base.InnerList.IndexOf(value);
	}

	public virtual void AddRange(ICollection collection)
	{
		if (collection == null)
		{
			return;
		}
		foreach (NamedSetSetting item in collection)
		{
			Add(item);
		}
	}

	public virtual void Insert(int index, NamedSetSetting value)
	{
		base.InnerList.Insert(index, value);
	}

	public virtual bool Contains(NamedSetSetting value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual void Remove(NamedSetSetting value)
	{
		base.InnerList.Remove(value);
	}

	public virtual void CopyTo(NamedSetSettingCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((NamedSetSetting)base.InnerList[i]);
		}
	}

	public DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is NamedSetSettingCollection namedSetSettingCollection))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		int i;
		for (i = 0; i < base.Count; i++)
		{
			NamedSetSetting namedSetSetting = this[i];
			NamedSetSetting namedSetSetting2 = ((namedSetSettingCollection.Count > i) ? namedSetSettingCollection[i] : null);
			Helper.CheckDiff(diffCollection, ClientResources.GetString("NamedSetSetting_Name"), (namedSetSetting2 == null) ? ClientResources.GetString("OldValueMissing") : namedSetSetting2.ToString(), namedSetSetting.ToString());
		}
		for (; i < namedSetSettingCollection.Count; i++)
		{
			NamedSetSetting namedSetSetting3 = namedSetSettingCollection[i];
			Helper.CheckDiff(diffCollection, ClientResources.GetString("NamedSetSetting_Name"), namedSetSetting3.ToString(), ClientResources.GetString("NewValueMissing"));
		}
		return diffCollection;
	}
}
