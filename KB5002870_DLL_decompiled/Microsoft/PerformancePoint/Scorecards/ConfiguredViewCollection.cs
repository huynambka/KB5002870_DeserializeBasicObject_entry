using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(ConfiguredView))]
[Serializable]
public class ConfiguredViewCollection : CollectionBase, ICloneable
{
	public ConfiguredView this[int index]
	{
		get
		{
			return (ConfiguredView)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public ConfiguredView this[Guid guid]
	{
		get
		{
			foreach (ConfiguredView inner in base.InnerList)
			{
				if (inner.Guid == guid)
				{
					return inner;
				}
			}
			return null;
		}
	}

	public int Add(ConfiguredView value)
	{
		return base.List.Add(value);
	}

	public int IndexOf(ConfiguredView value)
	{
		return base.List.IndexOf(value);
	}

	public int IndexOfGuid(Guid guid)
	{
		for (int i = 0; i < base.InnerList.Count; i++)
		{
			if (((ConfiguredView)base.InnerList[i]).Guid == guid)
			{
				return i;
			}
		}
		return -1;
	}

	public void Insert(int index, ConfiguredView value)
	{
		base.List.Insert(index, value);
	}

	public void Remove(ConfiguredView value)
	{
		base.List.Remove(value);
	}

	public bool Contains(ConfiguredView value)
	{
		return base.List.Contains(value);
	}

	public void AddRange(ICollection c)
	{
		base.InnerList.AddRange(c);
	}

	public virtual object Clone()
	{
		ConfiguredViewCollection configuredViewCollection = new ConfiguredViewCollection();
		foreach (ConfiguredView inner in base.InnerList)
		{
			configuredViewCollection.Add((ConfiguredView)inner.Clone());
		}
		return configuredViewCollection;
	}

	public virtual void CopyTo(ConfiguredViewCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((ConfiguredView)base.InnerList[i]);
		}
	}
}
