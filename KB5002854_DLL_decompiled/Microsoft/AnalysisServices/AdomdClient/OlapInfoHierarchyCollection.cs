using System;
using System.Collections;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class OlapInfoHierarchyCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private int currentIndex;

		private OlapInfoHierarchyCollection hierarchies;

		public OlapInfoHierarchy Current
		{
			get
			{
				try
				{
					return hierarchies[currentIndex];
				}
				catch (ArgumentException)
				{
					throw new InvalidOperationException();
				}
			}
		}

		object IEnumerator.Current => Current;

		internal Enumerator(OlapInfoHierarchyCollection hierarchies)
		{
			this.hierarchies = hierarchies;
			currentIndex = -1;
		}

		public bool MoveNext()
		{
			if (++currentIndex >= hierarchies.Count)
			{
				return false;
			}
			return true;
		}

		public void Reset()
		{
			currentIndex = -1;
		}
	}

	private const string cachedObjectPropertyName = "$CachedOlapInfoHierarchy";

	private IDSFDataSet hierarchiesDataSet;

	private Hashtable namesHash;

	public OlapInfoHierarchy this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataTable dataTable = hierarchiesDataSet[index];
			if (dataTable.ExtendedProperties["$CachedOlapInfoHierarchy"] == null)
			{
				dataTable.ExtendedProperties["$CachedOlapInfoHierarchy"] = new OlapInfoHierarchy(dataTable);
			}
			return (OlapInfoHierarchy)dataTable.ExtendedProperties["$CachedOlapInfoHierarchy"];
		}
	}

	public OlapInfoHierarchy this[string name]
	{
		get
		{
			OlapInfoHierarchy olapInfoHierarchy = Find(name);
			if (olapInfoHierarchy == null)
			{
				throw new ArgumentException(SR.ICollection_ItemWithThisNameDoesNotExistInTheCollection, "name");
			}
			return olapInfoHierarchy;
		}
	}

	public bool IsSynchronized => false;

	public object SyncRoot => hierarchiesDataSet.SyncRoot;

	public int Count => hierarchiesDataSet.Count;

	internal OlapInfoHierarchyCollection(IDSFDataSet hierarchiesDataSet)
	{
		this.hierarchiesDataSet = hierarchiesDataSet;
	}

	public OlapInfoHierarchy Find(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (namesHash == null)
		{
			namesHash = new Hashtable(Count);
			for (int i = 0; i < hierarchiesDataSet.Count; i++)
			{
				string tableName = hierarchiesDataSet[i].TableName;
				if (namesHash[tableName] == null)
				{
					namesHash[tableName] = i;
				}
			}
		}
		if (!namesHash.ContainsKey(name))
		{
			return null;
		}
		int index = (int)namesHash[name];
		return this[index];
	}

	public void CopyTo(OlapInfoHierarchy[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		AdomdUtils.CheckCopyToParameters(array, index, Count);
		for (int i = 0; i < Count; i++)
		{
			array.SetValue(this[i], index + i);
		}
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
