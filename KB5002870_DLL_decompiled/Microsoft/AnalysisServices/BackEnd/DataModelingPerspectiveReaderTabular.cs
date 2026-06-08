using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class DataModelingPerspectiveReaderTabular : IDataModelingPerspectiveReader
{
	private DataModelingSandbox _sandbox;

	public IEnumerable<DataModelingPerspective> Read(DataModelingSandbox sandbox)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		_sandbox = sandbox;
		Model model = ((DataModelingSandboxTabular)_sandbox.Impl).Model;
		return ((IEnumerable<Perspective>)model.Perspectives).Select(CreateDataModelingPerspective);
	}

	private DataModelingPerspective CreateDataModelingPerspective(Perspective perspective)
	{
		DataModelingPerspectiveTabular dataModelingPerspectiveTabular = new DataModelingPerspectiveTabular(_sandbox, _sandbox.Perspectives);
		dataModelingPerspectiveTabular.Name = ((NamedMetadataObject)perspective).Name;
		dataModelingPerspectiveTabular.Description = perspective.Description;
		DataModelingPerspectiveTabular dataModelingPerspectiveTabular2 = dataModelingPerspectiveTabular;
		foreach (PerspectiveTable item in (MetadataObjectCollection<PerspectiveTable, Perspective>)(object)perspective.PerspectiveTables)
		{
			foreach (PerspectiveMeasure item2 in (MetadataObjectCollection<PerspectiveMeasure, PerspectiveTable>)(object)item.PerspectiveMeasures)
			{
				DataModelingMeasure measure = _sandbox.Measures[((NamedMetadataObject)item2).Name];
				dataModelingPerspectiveTabular2.Add(new MeasureRef(measure));
			}
			foreach (PerspectiveColumn item3 in (MetadataObjectCollection<PerspectiveColumn, PerspectiveTable>)(object)item.PerspectiveColumns)
			{
				DataModelingColumn column = _sandbox.Tables[((NamedMetadataObject)item).Name].Columns[((NamedMetadataObject)item3).Name];
				dataModelingPerspectiveTabular2.Add(new ColumnRef(column));
			}
			foreach (PerspectiveHierarchy item4 in (MetadataObjectCollection<PerspectiveHierarchy, PerspectiveTable>)(object)item.PerspectiveHierarchies)
			{
				DataModelingHierarchy hierarchy = _sandbox.Tables[((NamedMetadataObject)item).Name].Hierarchies[((NamedMetadataObject)item4).Name];
				dataModelingPerspectiveTabular2.Add(new HierarchyRef(hierarchy));
			}
		}
		dataModelingPerspectiveTabular2.TabularPerspective = perspective;
		return dataModelingPerspectiveTabular2;
	}
}
