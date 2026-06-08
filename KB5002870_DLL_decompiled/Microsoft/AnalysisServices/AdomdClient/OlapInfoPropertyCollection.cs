using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class OlapInfoPropertyCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private int currentIndex;

		private OlapInfoPropertyCollection properties;

		public OlapInfoProperty Current
		{
			get
			{
				try
				{
					return properties[currentIndex];
				}
				catch (ArgumentException)
				{
					throw new InvalidOperationException();
				}
			}
		}

		object IEnumerator.Current => Current;

		internal Enumerator(OlapInfoPropertyCollection properties)
		{
			this.properties = properties;
			currentIndex = -1;
		}

		public bool MoveNext()
		{
			if (++currentIndex >= properties.Count)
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

	private DataTable propertiesDataTable;

	private OlapInfoProperty[] propertiesCach;

	private Hashtable namesHash;

	private Collection<int> indexMap;

	public OlapInfoProperty this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (propertiesCach[index] == null)
			{
				propertiesCach[index] = new OlapInfoProperty(propertiesDataTable.Columns[indexMap[index]]);
			}
			return propertiesCach[index];
		}
	}

	public OlapInfoProperty this[string name]
	{
		get
		{
			OlapInfoProperty olapInfoProperty = Find(name);
			if (olapInfoProperty == null)
			{
				throw new ArgumentException(SR.ICollection_ItemWithThisNameDoesNotExistInTheCollection, "name");
			}
			return olapInfoProperty;
		}
	}

	public bool IsSynchronized => false;

	public object SyncRoot => propertiesCach.SyncRoot;

	public int Count => propertiesCach.Length;

	internal OlapInfoPropertyCollection(DataTable propertiesDataTable)
	{
		this.propertiesDataTable = propertiesDataTable;
		indexMap = propertiesDataTable.ExtendedProperties["MemberProperties"] as Collection<int>;
		propertiesCach = new OlapInfoProperty[indexMap.Count];
		for (int i = 0; i < propertiesCach.Length; i++)
		{
			propertiesCach[i] = null;
		}
		if (this.propertiesDataTable.ExtendedProperties["MemberPropertiesNamesHash"] is Hashtable)
		{
			namesHash = this.propertiesDataTable.ExtendedProperties["MemberPropertiesNamesHash"] as Hashtable;
			return;
		}
		namesHash = GetNamesHash(this.propertiesDataTable);
		this.propertiesDataTable.ExtendedProperties["MemberPropertiesNamesHash"] = namesHash;
	}

	public OlapInfoProperty Find(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (!namesHash.ContainsKey(name))
		{
			return null;
		}
		int index = (int)namesHash[name];
		return this[index];
	}

	private static Hashtable GetNamesHash(DataTable table)
	{
		Hashtable hashtable = new Hashtable();
		if (table == null)
		{
			return hashtable;
		}
		AdomdUtils.FillPropertiesNamesHashTable(table, hashtable, 0);
		return hashtable;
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
