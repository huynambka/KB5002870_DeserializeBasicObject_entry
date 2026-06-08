using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingFilteredColumnCollection : DataModelingFilteredCollection<DataModelingColumn, IDataModelingColumnCollection>, IDataModelingColumnCollection, ICollection<DataModelingColumn>, IEnumerable<DataModelingColumn>, IEnumerable
{
	private IList<IDataModelingColumn> columnsView;

	private object columnsViewLock = new object();

	private bool isColumnsViewDirty;

	public DataModelingColumn this[int index] => base.Filtered[index];

	public DataModelingColumn this[string name] => base.Source[name];

	public DataModelingTable Table => base.Source.Table;

	public IList<IDataModelingColumn> ColumnsView
	{
		get
		{
			lock (columnsViewLock)
			{
				if (columnsView == null || isColumnsViewDirty)
				{
					columnsView = new List<IDataModelingColumn>();
					foreach (DataModelingColumn item in base.Filtered)
					{
						if (!item.IsRowNumber)
						{
							columnsView.Add(item);
						}
					}
					isColumnsViewDirty = false;
				}
				return columnsView;
			}
		}
	}

	public int Count => base.Filtered.Count;

	public bool IsReadOnly => base.Source.IsReadOnly;

	internal DataModelingFilteredColumnCollection(IDataModelingCompatibilityFilter filter, IDataModelingColumnCollection source)
		: base(filter, source)
	{
		columnsView = null;
	}

	protected override void ResetFilteredList()
	{
		lock (columnsViewLock)
		{
			base.ResetFilteredList();
			isColumnsViewDirty = true;
		}
	}

	public bool ContainsID(string columnID)
	{
		return base.Source.ContainsID(columnID);
	}

	public bool ContainsName(string columnName)
	{
		return base.Source.ContainsName(columnName);
	}

	public DataModelingColumn GetByDBColumnName(string dbColumnName)
	{
		return base.Source.GetByDBColumnName(dbColumnName);
	}

	public DataModelingColumn GetByID(string columnId)
	{
		return base.Source.GetByID(columnId);
	}

	public string GetNewName(string name)
	{
		return base.Source.GetNewName(name);
	}

	public void RemoveColumnUnsafe(DataModelingColumn column)
	{
		ExecuteAndReset(delegate
		{
			base.Source.RemoveColumnUnsafe(column);
		});
	}

	public void RefreshFromMetadata()
	{
		ExecuteAndReset(delegate
		{
			base.Source.RefreshFromMetadata();
		});
	}

	public void ColumnRenamed(string oldName, string value)
	{
		ExecuteAndReset(delegate
		{
			base.Source.ColumnRenamed(oldName, value);
		});
	}

	public bool Remove(IEnumerable<DataModelingColumn> items)
	{
		return ExecuteAndReset(() => base.Source.Remove(items));
	}

	public bool Remove(DataModelingColumn column, bool fromFailedAdd)
	{
		return ExecuteAndReset(() => base.Source.Remove(column, fromFailedAdd));
	}

	public IEnumerable<string> GetAllExistingNames()
	{
		return base.Source.GetAllExistingNames();
	}

	public void Add(DataModelingColumn column)
	{
		ExecuteAndReset(delegate
		{
			base.Source.Add(column);
		});
	}

	public void Clear()
	{
		ExecuteAndReset(delegate
		{
			base.Source.Clear();
		});
	}

	public bool Contains(DataModelingColumn column)
	{
		return base.Source.Contains(column);
	}

	public void CopyTo(DataModelingColumn[] array, int index)
	{
		base.Filtered.CopyTo(array, index);
	}

	public bool Remove(DataModelingColumn column)
	{
		return ExecuteAndReset(() => base.Source.Remove(column));
	}

	public IEnumerator<DataModelingColumn> GetEnumerator()
	{
		return base.Filtered.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return base.Filtered.GetEnumerator();
	}
}
