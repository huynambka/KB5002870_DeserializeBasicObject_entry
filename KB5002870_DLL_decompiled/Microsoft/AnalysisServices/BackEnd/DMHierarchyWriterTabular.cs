using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DMHierarchyWriterTabular : IWriter<ICollection<DataModelingHierarchy>, DataModelingHierarchy>
{
	private DataModelingSandbox _sandbox;

	private DataModelingTableTabular _dataModelingTable;

	public DMHierarchyWriterTabular(DataModelingTable table)
	{
		_dataModelingTable = (DataModelingTableTabular)table;
	}

	public void WriteToServer(ICollection<DataModelingHierarchy> dataModelingHierarchies, DataModelingSandbox sandbox)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		_sandbox = sandbox;
		foreach (DataModelingHierarchy dataModelingHierarchy in dataModelingHierarchies)
		{
			BuildTOMHierarchy(dataModelingHierarchy);
		}
		sandbox.RequireProcessRecalc();
		sandbox.RequireMetadataDirty();
	}

	private void BuildTOMHierarchy(DataModelingHierarchy dataModelingHierarchy)
	{
		((NamedMetadataObject)dataModelingHierarchy.TabularHierarchy).Name = dataModelingHierarchy.Name;
		dataModelingHierarchy.TabularHierarchy.Description = dataModelingHierarchy.Description;
		dataModelingHierarchy.TabularHierarchy.IsHidden = false;
		dataModelingHierarchy.TabularHierarchy.DisplayFolder = dataModelingHierarchy.DisplayFolder;
		if (!((MetadataObjectCollection<Hierarchy, Table>)(object)_dataModelingTable.Table.Hierarchies).Contains(dataModelingHierarchy.TabularHierarchy))
		{
			((MetadataObjectCollection<Hierarchy, Table>)(object)_dataModelingTable.Table.Hierarchies).Add(dataModelingHierarchy.TabularHierarchy);
		}
		for (int i = 0; i < dataModelingHierarchy.Levels.Count(); i++)
		{
			DataModelingHierarchyLevel dataModelingHierarchyLevel = dataModelingHierarchy.Levels.ElementAt(i);
			dataModelingHierarchyLevel.TabularLevel.Ordinal = i;
			((NamedMetadataObject)dataModelingHierarchyLevel.TabularLevel).Name = dataModelingHierarchyLevel.Name;
			dataModelingHierarchyLevel.TabularLevel.Description = dataModelingHierarchyLevel.Description;
			dataModelingHierarchyLevel.TabularLevel.Column = ((NamedMetadataObjectCollection<Column, Table>)(object)dataModelingHierarchy.TabularHierarchy.Table.Columns)[dataModelingHierarchyLevel.ColumnRef.ColumnName];
			if (!((MetadataObjectCollection<Level, Hierarchy>)(object)dataModelingHierarchy.TabularHierarchy.Levels).Contains(dataModelingHierarchyLevel.TabularLevel))
			{
				((MetadataObjectCollection<Level, Hierarchy>)(object)dataModelingHierarchy.TabularHierarchy.Levels).Add(dataModelingHierarchyLevel.TabularLevel);
			}
		}
	}
}
