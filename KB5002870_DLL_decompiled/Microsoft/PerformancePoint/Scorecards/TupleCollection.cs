using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(Tuple))]
[Serializable]
public class TupleCollection : CollectionBase, ICloneable
{
	public Tuple this[int index]
	{
		get
		{
			return (Tuple)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public Tuple this[string uniqueName] => FindByUniqueName(uniqueName);

	public int Add(Tuple value)
	{
		return base.List.Add(value);
	}

	public int IndexOf(Tuple value)
	{
		return base.List.IndexOf(value);
	}

	public void Insert(int index, Tuple value)
	{
		base.List.Insert(index, value);
	}

	public void Remove(Tuple value)
	{
		base.List.Remove(value);
	}

	public bool Contains(Tuple value)
	{
		return base.List.Contains(value);
	}

	public void AddRange(ICollection c)
	{
		base.InnerList.AddRange(c);
	}

	public Tuple FindByUniqueName(string uniqueName)
	{
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				Tuple tuple = (Tuple)enumerator.Current;
				if (string.Compare(tuple.UniqueName, uniqueName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return tuple;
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

	public virtual object Clone()
	{
		TupleCollection tupleCollection = new TupleCollection();
		foreach (Tuple inner in base.InnerList)
		{
			tupleCollection.Add((Tuple)inner.Clone());
		}
		return tupleCollection;
	}

	public virtual void CopyTo(TupleCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((Tuple)base.InnerList[i]);
		}
	}

	public static TupleCollection CrossProduct(TupleCollection rowTuples, TupleCollection colTuples)
	{
		TupleCollection tupleCollection = new TupleCollection();
		if (rowTuples == null || rowTuples.Count < 1)
		{
			if (colTuples != null)
			{
				tupleCollection = (TupleCollection)colTuples.Clone();
			}
			return tupleCollection;
		}
		if (colTuples == null || colTuples.Count < 1)
		{
			return (TupleCollection)rowTuples.Clone();
		}
		if (rowTuples != null && colTuples != null)
		{
			foreach (Tuple rowTuple in rowTuples)
			{
				foreach (Tuple colTuple in colTuples)
				{
					tupleCollection.Add(rowTuple + colTuple);
				}
			}
		}
		return tupleCollection;
	}

	public static TupleCollection CrossProductOfArray(TupleCollection[] tupleCollectionSet)
	{
		if (tupleCollectionSet == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("TupleCollectionSet"));
		}
		TupleCollection tupleCollection;
		if (tupleCollectionSet.Length == 0)
		{
			tupleCollection = new TupleCollection();
		}
		else if (tupleCollectionSet.Length == 1)
		{
			tupleCollection = (TupleCollection)tupleCollectionSet[0].Clone();
		}
		else
		{
			tupleCollection = (TupleCollection)tupleCollectionSet[0].Clone();
			for (int i = 1; i < tupleCollectionSet.Length; i++)
			{
				TupleCollection colTuples = tupleCollectionSet[i];
				tupleCollection = CrossProduct(tupleCollection, colTuples);
			}
		}
		return tupleCollection;
	}

	public static TupleCollection FromMemberCollection(MemberCollection members)
	{
		TupleCollection tupleCollection = new TupleCollection();
		if (members != null)
		{
			foreach (Member member in members)
			{
				tupleCollection.Add(new Tuple(member));
			}
		}
		return tupleCollection;
	}
}
