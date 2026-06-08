using System;
using System.Collections;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(DefaultDimensionSetting))]
[Serializable]
public class DefaultDimensionSettingCollection : CollectionBase, ICloneable, IDiffable
{
	public DefaultDimensionSetting this[int index]
	{
		get
		{
			return (DefaultDimensionSetting)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public DefaultDimensionSetting this[string uniqueName]
	{
		get
		{
			int num = IndexOf(uniqueName);
			if (num == -1)
			{
				return null;
			}
			return (DefaultDimensionSetting)base.List[num];
		}
		set
		{
			int num = IndexOf(uniqueName);
			if (num != -1)
			{
				base.List[num] = value;
			}
		}
	}

	public int Add(DefaultDimensionSetting value)
	{
		return base.List.Add(value);
	}

	public int IndexOf(DefaultDimensionSetting value)
	{
		return base.List.IndexOf(value);
	}

	public int IndexOf(string uniqueName)
	{
		for (int i = 0; i < base.List.Count; i++)
		{
			if (((DefaultDimensionSetting)base.List[i]).UniqueName == uniqueName)
			{
				return i;
			}
		}
		return -1;
	}

	public void Insert(int index, DefaultDimensionSetting value)
	{
		base.List.Insert(index, value);
	}

	public void Remove(DefaultDimensionSetting value)
	{
		base.List.Remove(value);
	}

	public bool Contains(DefaultDimensionSetting value)
	{
		return base.List.Contains(value);
	}

	public virtual object Clone()
	{
		DefaultDimensionSettingCollection defaultDimensionSettingCollection = new DefaultDimensionSettingCollection();
		foreach (DefaultDimensionSetting inner in base.InnerList)
		{
			defaultDimensionSettingCollection.Add((DefaultDimensionSetting)inner.Clone());
		}
		return defaultDimensionSettingCollection;
	}

	public virtual void CopyTo(DefaultDimensionSettingCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((DefaultDimensionSetting)base.InnerList[i]);
		}
	}

	public virtual void Validate()
	{
		foreach (DefaultDimensionSetting inner in base.InnerList)
		{
			inner?.Validate();
		}
	}

	public DiffCollection Diff(object oldValue)
	{
		DefaultDimensionSettingCollection defaultDimensionSettingCollection = oldValue as DefaultDimensionSettingCollection;
		Helper.GetCurrentUICulture();
		if (defaultDimensionSettingCollection == null)
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Hashtable hashtable = new Hashtable();
		foreach (DefaultDimensionSetting item in base.List)
		{
			int num = defaultDimensionSettingCollection.IndexOf(item.UniqueName);
			if (num != -1)
			{
				DefaultDimensionSetting oldValue2 = defaultDimensionSettingCollection[num];
				diffCollection.AddRange(item.Diff(oldValue2));
			}
			else
			{
				diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, Helper.GetString("ConfiguredViewDimension_Dimension", Helper.GetCurrentUICulture()), new object[1] { item.DisplayName }), Helper.GetString("OldValueMissing", Helper.GetCurrentUICulture()), Helper.GetString("SeeItem", Helper.GetCurrentUICulture())));
			}
			hashtable.Add(item.UniqueName, item.UniqueName);
		}
		foreach (DefaultDimensionSetting item2 in defaultDimensionSettingCollection)
		{
			object obj = hashtable[item2.UniqueName];
			if (obj == null)
			{
				diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, Helper.GetString("ConfiguredViewDimension_Dimension", Helper.GetCurrentUICulture()), new object[1] { item2.DisplayName }), Helper.GetString("SeeItem", Helper.GetCurrentUICulture()), Helper.GetString("NewValueMissing", Helper.GetCurrentUICulture())));
			}
		}
		return diffCollection;
	}
}
