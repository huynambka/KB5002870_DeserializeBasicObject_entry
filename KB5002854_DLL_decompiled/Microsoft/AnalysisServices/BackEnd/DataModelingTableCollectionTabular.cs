using System.Collections.Generic;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataModelingTableCollectionTabular : DataModelingTable.DataModelingTableCollection, ITabularDataModelingObjectCollection<Table, DataModelingTableTabular>
{
	private TabularObjectCollectionImpl<Table, Model, DataModelingTableTabular> impl;

	internal Model Model => ((DataModelingSandboxTabular)sandbox.Impl).Model;

	public override DataModelingTable this[string name] => impl.FindByName(name);

	public override int Count
	{
		get
		{
			lock (this)
			{
				return impl.Count;
			}
		}
	}

	internal DataModelingTableCollectionTabular(DataModelingSandboxTabular sandbox)
	{
		base.sandbox = sandbox.Sandbox;
		impl = new TabularObjectCollectionImpl<Table, Model, DataModelingTableTabular>(this, (NamedMetadataObjectCollection<Table, Model>)(object)sandbox.Model.Tables, sandbox);
	}

	internal DataModelingTableTabular Add(Table table)
	{
		DataModelingTableTabular dataModelingTableTabular = new DataModelingTableTabular((DataModelingSandboxTabular)sandbox.Impl, table);
		impl.AddToCollection(dataModelingTableTabular);
		return dataModelingTableTabular;
	}

	public override DataModelingTable GetTableByID(string tableId)
	{
		if (string.IsNullOrEmpty(tableId))
		{
			return null;
		}
		return impl.FindByName(tableId);
	}

	public override string GetNewName(string name)
	{
		return impl.GetNewName(name);
	}

	internal static string GetNewName(string name, IEnumerable<string> existingNames)
	{
		return TabularObjectCollectionImpl<Table, Model, DataModelingTableTabular>.GetNewName(name, existingNames);
	}

	public override string GetSyntacticallyValidName(string name)
	{
		return TabularObjectCollectionImpl<Table, Model, DataModelingTableTabular>.GetSyntacticallyValidName(name);
	}

	protected override void Refresh(bool refreshPartitions)
	{
		lock (this)
		{
			HashSet<Table> hashSet = null;
			if (refreshPartitions)
			{
				hashSet = new HashSet<Table>();
				foreach (Table item in (MetadataObjectCollection<Table, Model>)(object)((DataModelingSandboxTabular)sandbox.Impl).Model.Tables)
				{
					hashSet.Add(item);
				}
			}
			impl.Refresh();
			if (!refreshPartitions)
			{
				return;
			}
			using IEnumerator<DataModelingTable> enumerator2 = GetEnumerator();
			while (enumerator2.MoveNext())
			{
				DataModelingTableTabular dataModelingTableTabular = (DataModelingTableTabular)enumerator2.Current;
				if (!hashSet.Contains(dataModelingTableTabular.Table))
				{
					dataModelingTableTabular.RefreshPartition();
				}
			}
		}
	}

	public override void Add(DataModelingTable item)
	{
		throw new TabularNotSupportedException("Use Add(TOM.Table) overload instead");
	}

	DataModelingTableTabular ITabularDataModelingObjectCollection<Table, DataModelingTableTabular>.CreateItem(Table table)
	{
		return new DataModelingTableTabular((DataModelingSandboxTabular)sandbox.Impl, table);
	}

	protected override void RemoveFromModel(DataModelingTable item, SandboxUpdateOptions updateOptions)
	{
		impl.RemoveFromModel((DataModelingTableTabular)item);
	}

	public override IEnumerator<DataModelingTable> GetEnumerator()
	{
		return (IEnumerator<DataModelingTable>)impl.GetEnumerator();
	}
}
