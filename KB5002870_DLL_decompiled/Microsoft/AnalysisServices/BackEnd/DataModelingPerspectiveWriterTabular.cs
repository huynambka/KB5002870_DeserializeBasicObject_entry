using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class DataModelingPerspectiveWriterTabular : IDataModelingPerspectiveWriter
{
	private DataModelingSandbox _sandbox;

	public void Write(DataModelingSandbox sandbox)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		_sandbox = sandbox;
		Model model = ((DataModelingSandboxTabular)_sandbox.Impl).Model;
		foreach (DataModelingPerspective perspective in _sandbox.Perspectives)
		{
			Perspective val = ((DataModelingPerspectiveTabular)perspective).TabularPerspective;
			if (val == null)
			{
				val = new Perspective();
			}
			BuildTOMPerspective(perspective, val);
			if (!((MetadataObjectCollection<Perspective, Model>)(object)model.Perspectives).Contains(val))
			{
				((MetadataObjectCollection<Perspective, Model>)(object)model.Perspectives).Add(val);
			}
		}
	}

	private void BuildTOMPerspective(DataModelingPerspective dataModelingPerspective, Perspective tomPerspective)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		((NamedMetadataObject)tomPerspective).Name = dataModelingPerspective.Name;
		tomPerspective.Description = dataModelingPerspective.Description;
		IEnumerable<DataModelingTable> perspectiveTables = dataModelingPerspective.GetPerspectiveTables();
		foreach (DataModelingTable item in perspectiveTables)
		{
			PerspectiveTable val = (PerspectiveTable)(((NamedMetadataObjectCollection<PerspectiveTable, Perspective>)(object)tomPerspective.PerspectiveTables).ContainsName(item.Name) ? ((object)((NamedMetadataObjectCollection<PerspectiveTable, Perspective>)(object)tomPerspective.PerspectiveTables)[item.Name]) : ((object)new PerspectiveTable()));
			val.Table = ((DataModelingTableTabular)item).Table;
			List<IDataModelingObjectReference> referencesByTable = dataModelingPerspective.GetReferencesByTable(item.Name);
			foreach (MeasureRef item2 in referencesByTable.OfType<MeasureRef>())
			{
				if (item2.IsValid(_sandbox))
				{
					DataModelingMeasure dataModelingMeasure = item2.Resolve(_sandbox);
					PerspectiveMeasure val2 = (PerspectiveMeasure)(((NamedMetadataObjectCollection<PerspectiveMeasure, PerspectiveTable>)(object)val.PerspectiveMeasures).ContainsName(dataModelingMeasure.Name) ? ((object)((NamedMetadataObjectCollection<PerspectiveMeasure, PerspectiveTable>)(object)val.PerspectiveMeasures)[dataModelingMeasure.Name]) : ((object)new PerspectiveMeasure()));
					val2.Measure = dataModelingMeasure.TabularMeasure;
					if (!((MetadataObjectCollection<PerspectiveMeasure, PerspectiveTable>)(object)val.PerspectiveMeasures).Contains(val2))
					{
						((MetadataObjectCollection<PerspectiveMeasure, PerspectiveTable>)(object)val.PerspectiveMeasures).Add(val2);
					}
				}
				else if (((NamedMetadataObjectCollection<PerspectiveMeasure, PerspectiveTable>)(object)val.PerspectiveMeasures).ContainsName(item2.MeasureName))
				{
					((NamedMetadataObjectCollection<PerspectiveMeasure, PerspectiveTable>)(object)val.PerspectiveMeasures).Remove(item2.MeasureName);
				}
			}
			foreach (ColumnRef item3 in referencesByTable.OfType<ColumnRef>())
			{
				if (item3.IsValid(_sandbox))
				{
					DataModelingColumn dataModelingColumn = item3.Resolve(_sandbox);
					PerspectiveColumn val3 = (PerspectiveColumn)(((NamedMetadataObjectCollection<PerspectiveColumn, PerspectiveTable>)(object)val.PerspectiveColumns).ContainsName(dataModelingColumn.Name) ? ((object)((NamedMetadataObjectCollection<PerspectiveColumn, PerspectiveTable>)(object)val.PerspectiveColumns)[dataModelingColumn.Name]) : ((object)new PerspectiveColumn()));
					val3.Column = ((DataModelingColumnTabular)dataModelingColumn).TabularColumn;
					if (!((MetadataObjectCollection<PerspectiveColumn, PerspectiveTable>)(object)val.PerspectiveColumns).Contains(val3))
					{
						((MetadataObjectCollection<PerspectiveColumn, PerspectiveTable>)(object)val.PerspectiveColumns).Add(val3);
					}
				}
				else if (((NamedMetadataObjectCollection<PerspectiveColumn, PerspectiveTable>)(object)val.PerspectiveColumns).ContainsName(item3.ColumnName))
				{
					((NamedMetadataObjectCollection<PerspectiveColumn, PerspectiveTable>)(object)val.PerspectiveColumns).Remove(item3.ColumnName);
				}
			}
			foreach (HierarchyRef item4 in referencesByTable.OfType<HierarchyRef>())
			{
				if (item4.IsValid(_sandbox))
				{
					DataModelingHierarchy dataModelingHierarchy = item4.Resolve(_sandbox);
					PerspectiveHierarchy val4 = (PerspectiveHierarchy)(((NamedMetadataObjectCollection<PerspectiveHierarchy, PerspectiveTable>)(object)val.PerspectiveHierarchies).ContainsName(dataModelingHierarchy.Name) ? ((object)((NamedMetadataObjectCollection<PerspectiveHierarchy, PerspectiveTable>)(object)val.PerspectiveHierarchies)[dataModelingHierarchy.Name]) : ((object)new PerspectiveHierarchy()));
					val4.Hierarchy = dataModelingHierarchy.TabularHierarchy;
					if (!((MetadataObjectCollection<PerspectiveHierarchy, PerspectiveTable>)(object)val.PerspectiveHierarchies).Contains(val4))
					{
						((MetadataObjectCollection<PerspectiveHierarchy, PerspectiveTable>)(object)val.PerspectiveHierarchies).Add(val4);
					}
				}
				else if (((NamedMetadataObjectCollection<PerspectiveHierarchy, PerspectiveTable>)(object)val.PerspectiveHierarchies).ContainsName(item4.HierarchyName))
				{
					((NamedMetadataObjectCollection<PerspectiveHierarchy, PerspectiveTable>)(object)val.PerspectiveHierarchies).Remove(item4.HierarchyName);
				}
			}
			if (!((MetadataObjectCollection<PerspectiveTable, Perspective>)(object)tomPerspective.PerspectiveTables).Contains(val) && (((IEnumerable<PerspectiveColumn>)val.PerspectiveColumns).Any() || ((IEnumerable<PerspectiveHierarchy>)val.PerspectiveHierarchies).Any() || ((IEnumerable<PerspectiveMeasure>)val.PerspectiveMeasures).Any()))
			{
				((MetadataObjectCollection<PerspectiveTable, Perspective>)(object)tomPerspective.PerspectiveTables).Add(val);
			}
		}
	}
}
