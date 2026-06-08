using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class CellPropertyCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private int currentIndex;

		private CellPropertyCollection cellProps;

		public CellProperty Current
		{
			get
			{
				try
				{
					return cellProps[currentIndex];
				}
				catch (ArgumentException)
				{
					throw new InvalidOperationException();
				}
			}
		}

		object IEnumerator.Current => Current;

		internal Enumerator(CellPropertyCollection cellProps)
		{
			this.cellProps = cellProps;
			currentIndex = -1;
		}

		public bool MoveNext()
		{
			if (++currentIndex >= cellProps.Count)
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

	private const string namesHashtablePropertyName = "CellPropertiesNamesHash";

	private DataColumnCollection internalCollection;

	private Hashtable namesHash;

	private DataTable cellTable;

	private DataRow cellRow;

	private Cell parentCell;

	private Collection<int> indexMap;

	public CellProperty this[int index]
	{
		get
		{
			if (index < 0 && index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return new CellProperty(cellTable, cellRow, indexMap[index], parentCell);
		}
	}

	public CellProperty this[string propertyName]
	{
		get
		{
			CellProperty cellProperty = Find(propertyName);
			if (null == cellProperty)
			{
				throw new ArgumentException(SR.Cellset_propertyIsUnknown(propertyName), "propertyName");
			}
			return cellProperty;
		}
	}

	public bool IsSynchronized => false;

	public object SyncRoot => internalCollection.SyncRoot;

	public int Count
	{
		get
		{
			if (internalCollection != null)
			{
				return indexMap.Count;
			}
			return 0;
		}
	}

	internal CellPropertyCollection(DataTable cellTable, DataRow cellRow, Cell parentCell)
	{
		this.parentCell = parentCell;
		this.cellTable = cellTable;
		this.cellRow = cellRow;
		internalCollection = cellTable.Columns;
		indexMap = cellTable.ExtendedProperties["MemberProperties"] as Collection<int>;
		if (this.cellTable.ExtendedProperties["CellPropertiesNamesHash"] is Hashtable)
		{
			namesHash = this.cellTable.ExtendedProperties["CellPropertiesNamesHash"] as Hashtable;
			return;
		}
		namesHash = GetNamesHash(this.cellTable);
		this.cellTable.ExtendedProperties["CellPropertiesNamesHash"] = namesHash;
	}

	public CellProperty Find(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (!namesHash.ContainsKey(name))
		{
			return null;
		}
		int propOrdinal = (int)namesHash[name];
		return new CellProperty(cellTable, cellRow, propOrdinal, parentCell);
	}

	public void CopyTo(CellProperty[] array, int index)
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

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	private static Hashtable GetNamesHash(DataTable table)
	{
		Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
		if (table == null)
		{
			return hashtable;
		}
		AdomdUtils.FillNamesHashTable(table, hashtable);
		return hashtable;
	}
}
