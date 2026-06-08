using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingFilteredTableCollection : DataModelingFilteredCollection<DataModelingTable, IDataModelingTableCollection>, IDataModelingTableCollection, IEnumerable<DataModelingTable>, IEnumerable
{
	public DataModelingTable this[string name] => base.Source[name];

	public int Count => base.Filtered.Count;

	internal DataModelingFilteredTableCollection(IDataModelingCompatibilityFilter filter, IDataModelingTableCollection source)
		: base(filter, source)
	{
	}

	public bool ContainsName(string tableName)
	{
		return base.Source.ContainsName(tableName);
	}

	public bool ContainsID(string tableId)
	{
		return base.Source.ContainsID(tableId);
	}

	public DataModelingTable GetTableByID(string tableId)
	{
		return base.Source.GetTableByID(tableId);
	}

	public string GetNewName(string name)
	{
		return base.Source.GetNewName(name);
	}

	public string GetSyntacticallyValidName(string name)
	{
		return base.Source.GetSyntacticallyValidName(name);
	}

	public void Refresh()
	{
		ExecuteAndReset(delegate
		{
			base.Source.Refresh();
		});
	}

	public void Add(DataModelingTable item)
	{
		ExecuteAndReset(delegate
		{
			base.Source.Add(item);
		});
	}

	public bool RemoveByExcel(DataModelingTable item)
	{
		return ExecuteAndReset(() => base.Source.RemoveByExcel(item), takeLock: false);
	}

	public bool Remove(DataModelingTable item)
	{
		return ExecuteAndReset(() => base.Source.Remove(item));
	}

	public bool Remove(DataModelingTable item, SandboxUpdateOptions updateOptions)
	{
		return ExecuteAndReset(() => base.Source.Remove(item, updateOptions));
	}

	public IEnumerable<string> GetAllExistingNames()
	{
		return base.Source.GetAllExistingNames();
	}

	public IEnumerator<DataModelingTable> GetEnumerator()
	{
		return base.Filtered.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return base.Filtered.GetEnumerator();
	}
}
