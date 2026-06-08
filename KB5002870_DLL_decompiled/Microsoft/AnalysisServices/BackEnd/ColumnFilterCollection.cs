using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class ColumnFilterCollection : ICollection<ColumnFilter>, IEnumerable<ColumnFilter>, IEnumerable, IDisposable
{
	private ITableDataView tableData;

	private Dictionary<string, ColumnFilter> columnFilterDict;

	public ColumnFilter this[IDataModelingColumn column]
	{
		get
		{
			if (columnFilterDict.ContainsKey(column.Id))
			{
				return columnFilterDict[column.Id];
			}
			return null;
		}
	}

	public int Count => columnFilterDict.Count;

	public bool IsReadOnly => false;

	public ColumnFilterCollection(ITableDataView tableData)
	{
		this.tableData = tableData;
		columnFilterDict = new Dictionary<string, ColumnFilter>();
	}

	public ColumnFilterCollection(ColumnFilterCollection filterCollection)
	{
		tableData = filterCollection.tableData;
		columnFilterDict = new Dictionary<string, ColumnFilter>();
		AddRange(filterCollection);
	}

	public void Add(ColumnFilter item)
	{
		if (columnFilterDict.ContainsKey(item.Column.Id))
		{
			throw new ArgumentException(StorageSR.FilterAlreadyAddedToColumn(item.Column.Name));
		}
		if (!tableData.ContainsColumn(item.Column))
		{
			throw new ArgumentException(StorageSR.ColumnNotPartOfTable(item.Column.Name, tableData.TableName));
		}
		columnFilterDict.Add(item.Column.Id, item);
		tableData.Refresh();
	}

	public void AddRange(ColumnFilterCollection collection)
	{
		foreach (ColumnFilter item in collection)
		{
			Add(item);
		}
	}

	public void Clear()
	{
		if (Count > 0)
		{
			columnFilterDict.Clear();
			tableData.Refresh();
		}
	}

	public bool Contains(ColumnFilter item)
	{
		if (item == null)
		{
			return false;
		}
		if (columnFilterDict.ContainsKey(item.Column.Id))
		{
			return item == columnFilterDict[item.Column.Id];
		}
		return false;
	}

	public void CopyTo(ColumnFilter[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public bool Remove(ColumnFilter item)
	{
		if (item == null)
		{
			return false;
		}
		if (Contains(item))
		{
			columnFilterDict.Remove(item.Column.Id);
			tableData.Refresh();
			return true;
		}
		return false;
	}

	public IEnumerator<ColumnFilter> GetEnumerator()
	{
		return columnFilterDict.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return columnFilterDict.Values.GetEnumerator();
	}

	public string GetDAXClause()
	{
		if (Count > 0)
		{
			return (from filter in this
				let dax = filter.GetDAXClause()
				orderby dax
				select dax).Aggregate(string.Empty, (string result, string newClause) => result + ", " + newClause, (string result) => result.Substring(2));
		}
		return string.Empty;
	}

	public void Dispose()
	{
		tableData = null;
		if (columnFilterDict != null)
		{
			columnFilterDict.Clear();
		}
	}
}
