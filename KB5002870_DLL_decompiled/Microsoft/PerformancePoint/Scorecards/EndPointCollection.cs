using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(EndPoint))]
[Serializable]
public class EndPointCollection : CollectionBase, ICloneable, IDiffable
{
	private const int NotFound = -1;

	public EndPoint this[int index]
	{
		get
		{
			return base.InnerList[index] as EndPoint;
		}
		set
		{
			base.InnerList[index] = value;
		}
	}

	public EndPoint this[string uniqueName]
	{
		get
		{
			int num = IndexOf(uniqueName);
			if (num == -1)
			{
				return null;
			}
			return (EndPoint)base.InnerList[num];
		}
		set
		{
			int num = IndexOf(uniqueName);
			if (num != -1)
			{
				base.InnerList[num] = value;
			}
		}
	}

	public int Add(EndPoint value)
	{
		return base.InnerList.Add(value);
	}

	public virtual void AddRange(ICollection collection)
	{
		base.InnerList.AddRange(collection);
	}

	public int IndexOf(EndPoint value)
	{
		return base.InnerList.IndexOf(value);
	}

	public int IndexOf(string uniqueName)
	{
		for (int i = 0; i < base.InnerList.Count; i++)
		{
			if (((EndPoint)base.InnerList[i]).UniqueName == uniqueName)
			{
				return i;
			}
		}
		return -1;
	}

	public virtual EndPoint ItemAt(int index)
	{
		return base.InnerList[index] as EndPoint;
	}

	public void Insert(int index, EndPoint value)
	{
		base.InnerList.Insert(index, value);
	}

	public void Remove(EndPoint value)
	{
		base.InnerList.Remove(value);
	}

	public bool Contains(EndPoint value)
	{
		return base.InnerList.Contains(value);
	}

	public virtual object Clone()
	{
		EndPointCollection endPointCollection = new EndPointCollection();
		foreach (EndPoint inner in base.InnerList)
		{
			endPointCollection.Add(inner.Clone() as EndPoint);
		}
		return endPointCollection;
	}

	public virtual void CopyTo(EndPointCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((EndPoint)base.InnerList[i]);
		}
	}

	public DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is EndPointCollection endPointCollection))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		foreach (EndPoint inner in base.InnerList)
		{
			int num = ((inner.UniqueName == null) ? (-1) : endPointCollection.IndexOf(inner.UniqueName));
			if (-1 != num)
			{
				diffCollection.AddRange(inner.Diff(endPointCollection[num]));
			}
			else
			{
				diffCollection.Add(new Diff(Helper.GetString("EndPoint_UniqueName", Helper.GetCurrentUICulture()), Helper.GetString("NewValue", Helper.GetCurrentUICulture()), inner.UniqueName));
			}
		}
		foreach (EndPoint item in endPointCollection)
		{
			if (-1 == IndexOf(item.UniqueName))
			{
				diffCollection.Add(new Diff(Helper.GetString("EndPoint_UniqueName", Helper.GetCurrentUICulture()), item.UniqueName, Helper.GetString("ValueDeleted", Helper.GetCurrentUICulture())));
			}
		}
		return diffCollection;
	}
}
