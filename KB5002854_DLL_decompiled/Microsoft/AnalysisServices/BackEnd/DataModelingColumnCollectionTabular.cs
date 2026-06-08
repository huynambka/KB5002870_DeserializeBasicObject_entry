using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataModelingColumnCollectionTabular : DataModelingColumnCollection, ITabularDataModelingObjectCollection<Column, DataModelingColumnTabular>
{
	private TabularObjectCollectionImpl<Column, Table, DataModelingColumnTabular> impl;

	private List<IDataModelingColumn> viewList;

	public override DataModelingColumn this[int index] => impl[index];

	public override DataModelingColumn this[string name] => impl.FindByName(name);

	public override int Count => impl.Count;

	public override IList<IDataModelingColumn> ColumnsView => viewList;

	internal new DataModelingTableTabular Table => (DataModelingTableTabular)base.Table;

	public DataModelingColumnCollectionTabular(DataModelingTableTabular table)
		: base(table)
	{
		impl = new TabularObjectCollectionImpl<Column, Table, DataModelingColumnTabular>(this, (NamedMetadataObjectCollection<Column, Table>)(object)table.Table.Columns, table.SandboxImpl);
		viewList = new List<IDataModelingColumn>((IEnumerable<IDataModelingColumn>)this.Where((DataModelingColumn col) => !col.IsRowNumber));
	}

	public override DataModelingColumn GetByID(string columnId)
	{
		return impl.FindByName(columnId);
	}

	public override void RefreshFromMetadata()
	{
		impl.Refresh();
		viewList = new List<IDataModelingColumn>((IEnumerable<IDataModelingColumn>)this.Where((DataModelingColumn col) => !col.IsRowNumber));
	}

	public override void ColumnRenamed(string oldName, string value)
	{
		impl.ItemRenamed(oldName, value);
	}

	public override string GetNewName(string name)
	{
		return impl.GetNewName(name);
	}

	protected override void RemoveFromCollection(DataModelingColumn column)
	{
		impl.RemoveFromCollection((DataModelingColumnTabular)column);
		viewList.Remove(column);
	}

	protected override void RemoveFromSandboxAndMetadata(DataModelingColumn column)
	{
		RemoveFromSandbox(column);
		((MetadataObjectCollection<Column, Table>)(object)Table.Table.Columns).Remove(((DataModelingColumnTabular)column).TabularColumn);
	}

	public override void Add(DataModelingColumn column)
	{
		impl.AddToCollection((DataModelingColumnTabular)column);
		if (!column.IsRowNumber)
		{
			viewList.Add(column);
		}
	}

	public override void Clear()
	{
		throw new NotSupportedException();
	}

	public override IEnumerator<DataModelingColumn> GetEnumerator()
	{
		return (IEnumerator<DataModelingColumn>)impl.GetEnumerator();
	}

	DataModelingColumnTabular ITabularDataModelingObjectCollection<Column, DataModelingColumnTabular>.CreateItem(Column column)
	{
		return new DataModelingColumnTabular(Table, column);
	}
}
