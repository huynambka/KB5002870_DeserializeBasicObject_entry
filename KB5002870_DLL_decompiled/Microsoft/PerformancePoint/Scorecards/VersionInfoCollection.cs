using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(VersionInfo))]
[Serializable]
public class VersionInfoCollection : CollectionBase, ICloneable
{
	private Hashtable table = new Hashtable();

	public virtual VersionInfo this[int index]
	{
		get
		{
			return (VersionInfo)base.InnerList[index];
		}
		set
		{
			if (value != null)
			{
				VersionInfo versionInfo = (VersionInfo)base.InnerList[index];
				if (versionInfo.Location == value.Location)
				{
					table[value.Location] = value;
					base.InnerList[index] = value;
				}
			}
		}
	}

	public virtual VersionInfo this[RepositoryLocation loc]
	{
		get
		{
			return table[loc] as VersionInfo;
		}
		set
		{
			Add(value);
		}
	}

	public virtual object Clone()
	{
		VersionInfoCollection versionInfoCollection = new VersionInfoCollection();
		foreach (VersionInfo inner in base.InnerList)
		{
			versionInfoCollection.Add((VersionInfo)inner.Clone());
		}
		return versionInfoCollection;
	}

	public virtual void Add(VersionInfo value)
	{
		if (value != null)
		{
			if (!(table[value.Location] is VersionInfo versionInfo))
			{
				table.Add(value.Location, value);
				base.InnerList.Add(value);
			}
			else
			{
				versionInfo.CopyFrom(value);
			}
		}
	}

	public virtual VersionInfo ItemAt(int index)
	{
		return (VersionInfo)base.InnerList[index];
	}

	public virtual int IndexOf(VersionInfo value)
	{
		if (value != null)
		{
			return IndexOfLocation(value.Location);
		}
		return -1;
	}

	public virtual int IndexOfLocation(RepositoryLocation loc)
	{
		for (int i = 0; i < base.InnerList.Count; i++)
		{
			if (((VersionInfo)base.InnerList[i]).Location == loc)
			{
				return i;
			}
		}
		return -1;
	}

	public virtual void AddRange(ICollection collection)
	{
		if (collection == null)
		{
			return;
		}
		foreach (VersionInfo item in collection)
		{
			Add(item);
		}
	}

	public virtual void Insert(int index, VersionInfo value)
	{
		if (value != null)
		{
			base.InnerList.Insert(index, value);
			table[value.Location] = value;
		}
	}

	public virtual bool Contains(VersionInfo value)
	{
		if (value != null)
		{
			return table.ContainsKey(value.Location);
		}
		return false;
	}

	public virtual void Remove(VersionInfo value)
	{
		if (value != null)
		{
			Remove(value.Location);
		}
	}

	public virtual void Remove(RepositoryLocation loc)
	{
		table.Remove(loc);
		for (int i = 0; i < base.InnerList.Count; i++)
		{
			if (((VersionInfo)base.InnerList[i]).Location == loc)
			{
				base.InnerList.RemoveAt(i);
				break;
			}
		}
	}

	protected override void OnRemove(int index, object value)
	{
		table.Remove(((VersionInfo)value).Location);
	}

	public virtual void CopyTo(VersionInfoCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((VersionInfo)base.InnerList[i]);
		}
	}

	public virtual void Validate()
	{
		foreach (VersionInfo inner in base.InnerList)
		{
			inner?.Validate();
		}
	}
}
