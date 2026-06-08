using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(TargetValue))]
[Serializable]
public class TargetValueCollection : CollectionBase, ICloneable
{
	public TargetValue this[int index]
	{
		get
		{
			return (TargetValue)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public TargetValue this[string name]
	{
		get
		{
			IEnumerator enumerator = GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					TargetValue targetValue = (TargetValue)enumerator.Current;
					if (string.Compare(targetValue.Name, name, StringComparison.Ordinal) == 0)
					{
						return targetValue;
					}
				}
			}
			finally
			{
				IDisposable disposable = enumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			return null;
		}
	}

	public int Add(TargetValue value)
	{
		return base.List.Add(value);
	}

	public int IndexOf(TargetValue value)
	{
		return base.List.IndexOf(value);
	}

	public void Insert(int index, TargetValue value)
	{
		base.List.Insert(index, value);
	}

	public void Remove(TargetValue value)
	{
		base.List.Remove(value);
	}

	public bool Contains(TargetValue value)
	{
		return base.List.Contains(value);
	}

	public void AddRange(ICollection c)
	{
		base.InnerList.AddRange(c);
	}

	public virtual object Clone()
	{
		TargetValueCollection targetValueCollection = new TargetValueCollection();
		foreach (TargetValue inner in base.InnerList)
		{
			targetValueCollection.Add((TargetValue)inner.Clone());
		}
		return targetValueCollection;
	}

	public virtual void CopyTo(TargetValueCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((TargetValue)base.InnerList[i]);
		}
	}

	public virtual void Validate()
	{
		foreach (TargetValue inner in base.InnerList)
		{
			inner?.Validate();
		}
	}
}
