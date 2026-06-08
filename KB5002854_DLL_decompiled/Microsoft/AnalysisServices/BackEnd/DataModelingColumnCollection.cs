using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingColumnCollection : IDataModelingColumnCollection, ICollection<DataModelingColumn>, IEnumerable<DataModelingColumn>, IEnumerable, IDisposable
{
	private DataModelingTable table;

	private bool disposed;

	public abstract DataModelingColumn this[int index] { get; }

	public abstract DataModelingColumn this[string name] { get; }

	public DataModelingTable Table => table;

	public abstract IList<IDataModelingColumn> ColumnsView { get; }

	private bool IsTabularMetadata => table.Sandbox.IsTabularMetadata;

	public abstract int Count { get; }

	public bool IsReadOnly => false;

	protected DataModelingColumnCollection(DataModelingTable table)
	{
		this.table = table;
	}

	public bool ContainsID(string columnID)
	{
		return GetByID(columnID) != null;
	}

	public bool ContainsName(string columnName)
	{
		return this[columnName] != null;
	}

	public DataModelingColumn GetByDBColumnName(string dbColumnName)
	{
		using (IEnumerator<DataModelingColumn> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DataModelingColumn current = enumerator.Current;
				if (string.Compare(current.DBColumnName, dbColumnName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return current;
				}
			}
		}
		return null;
	}

	public abstract DataModelingColumn GetByID(string columnId);

	public abstract string GetNewName(string name);

	public abstract void RefreshFromMetadata();

	public abstract void ColumnRenamed(string oldName, string value);

	public void RemoveColumnUnsafe(DataModelingColumn column)
	{
		RemoveFromSandbox(column);
	}

	private void CleanupPerspectiveReferences(DataModelingColumn dataModelingColumn)
	{
		foreach (DataModelingPerspective item in table.Sandbox.Perspectives.Where((DataModelingPerspective p) => p.Contains(dataModelingColumn)))
		{
			item.Remove(dataModelingColumn);
		}
	}

	public abstract void Add(DataModelingColumn item);

	public abstract void Clear();

	public bool Contains(DataModelingColumn item)
	{
		if (item == null)
		{
			return false;
		}
		return GetByID(item.Id) == item;
	}

	public void CopyTo(DataModelingColumn[] array, int arrayIndex)
	{
		using IEnumerator<DataModelingColumn> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			DataModelingColumn current = enumerator.Current;
			array[arrayIndex++] = current;
		}
	}

	protected abstract void RemoveFromCollection(DataModelingColumn column);

	protected abstract void RemoveFromSandboxAndMetadata(DataModelingColumn column);

	public virtual bool Remove(IEnumerable<DataModelingColumn> items)
	{
		bool result = true;
		foreach (DataModelingColumn item in items)
		{
			if (!Contains(item))
			{
				result = false;
				continue;
			}
			Util.DebugVerify(object.ReferenceEquals(item.Table, table));
			if (!item.IsRowNumber)
			{
				continue;
			}
			throw new StorageException(StorageSR.RenameDeleteRowNumberColumnNotAllowed);
		}
		try
		{
			table.Hierarchies.SuspendUpdate();
			table.Measures.Implicit().SuspendUpdate();
			table.Sandbox.Perspectives.SuspendUpdate();
			foreach (DataModelingColumn item2 in items)
			{
				item2.ClearAllSortsByColumn();
				CleanupPerspectiveReferences(item2);
				RemoveFromSandboxAndMetadata(item2);
			}
			table.Measures.Implicit().ResumeUpdate();
			table.Hierarchies.ResumeUpdate();
			table.Sandbox.Perspectives.ResumeUpdate();
			table.Sandbox.RequireProcessRecalc();
			table.Sandbox.RequireMetadataDirty();
			return result;
		}
		catch (StorageOperationCancelledException)
		{
			throw;
		}
		catch (Exception innerException)
		{
			throw new StorageException(StorageSR.FailToDeleteColumns, innerException);
		}
	}

	public bool Remove(DataModelingColumn item)
	{
		return Remove(item, fromFailedAdd: false);
	}

	public bool Remove(DataModelingColumn column, bool fromFailedAdd)
	{
		CleanupPerspectiveReferences(column);
		if (fromFailedAdd)
		{
			if (Contains(column))
			{
				RemoveAfterFailedAdd(column);
				return true;
			}
			return false;
		}
		DataModelingColumn[] items = new DataModelingColumn[1] { column };
		return Remove(items);
	}

	public IEnumerable<string> GetAllExistingNames()
	{
		return this.Select((DataModelingColumn column) => column.Name);
	}

	protected void RemoveFromSandbox(DataModelingColumn column)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		DataModelingSandbox sandbox = table.Sandbox;
		if (sandbox.CurrentTransaction != null && !column.IsCalculated)
		{
			sandbox.CurrentTransaction.DataSourceAnnotationUpdate(column.Table.Id);
		}
		List<DataModelingColumn> list = new List<DataModelingColumn>();
		list.Add(column);
		List<DataModelingColumn> columns = list;
		sandbox.Relationships.RefreshRelationshipGraph();
		sandbox.Relationships.DeleteRelationshipInvolving(columns);
		Table.Hierarchies.RemoveLevelsInvolving(column);
		Table.Measures.Implicit().RemoveImplicitMeasuresInvolving(column);
		if (column.TableIdentifier)
		{
			column.TableIdentifier = false;
		}
		string name = column.Name;
		if (!DataModelingSandbox.IsCalledFromExcel)
		{
			sandbox.RegisterImpactDelete(new ObjectPath(new string[4] { "Tables", Table.Name, "Columns", name }));
		}
		else
		{
			table.Sandbox.TransactionImpact.ColumnDeleted(table.Name, name);
		}
		RemoveFromCollection(column);
	}

	protected virtual void RemoveAfterFailedAdd(DataModelingColumn column)
	{
		RemoveFromSandbox(column);
	}

	public abstract IEnumerator<DataModelingColumn> GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing)
			{
				table = null;
			}
			disposed = true;
		}
	}
}
