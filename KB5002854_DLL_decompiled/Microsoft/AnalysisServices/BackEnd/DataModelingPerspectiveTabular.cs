using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class DataModelingPerspectiveTabular : DataModelingPerspective
{
	internal Perspective TabularPerspective { get; set; }

	public DataModelingPerspectiveTabular(DataModelingSandbox sandbox, IDataModelingObjectCollection<DataModelingPerspective> collection)
		: base(sandbox, collection)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		TabularPerspective = new Perspective();
	}

	protected override void OnItemRemoved(IDataModelingObjectReference objRef)
	{
		base.OnItemRemoved(objRef);
		string parentTableName = DataModelingPerspective.GetParentTableName(objRef);
		PerspectiveTable val = ((NamedMetadataObjectCollection<PerspectiveTable, Perspective>)(object)TabularPerspective.PerspectiveTables)[parentTableName];
		if (objRef is MeasureRef)
		{
			MeasureRef measureRef = (MeasureRef)objRef;
			if (((NamedMetadataObjectCollection<PerspectiveMeasure, PerspectiveTable>)(object)val.PerspectiveMeasures).ContainsName(measureRef.MeasureName))
			{
				((NamedMetadataObjectCollection<PerspectiveMeasure, PerspectiveTable>)(object)val.PerspectiveMeasures).Remove(measureRef.MeasureName);
			}
		}
		else if (objRef is ColumnRef)
		{
			ColumnRef columnRef = (ColumnRef)objRef;
			if (((NamedMetadataObjectCollection<PerspectiveColumn, PerspectiveTable>)(object)val.PerspectiveColumns).ContainsName(columnRef.ColumnName))
			{
				((NamedMetadataObjectCollection<PerspectiveColumn, PerspectiveTable>)(object)val.PerspectiveColumns).Remove(columnRef.ColumnName);
			}
		}
		else if (objRef is HierarchyRef)
		{
			HierarchyRef hierarchyRef = (HierarchyRef)objRef;
			if (((NamedMetadataObjectCollection<PerspectiveHierarchy, PerspectiveTable>)(object)val.PerspectiveHierarchies).ContainsName(hierarchyRef.HierarchyName))
			{
				((NamedMetadataObjectCollection<PerspectiveHierarchy, PerspectiveTable>)(object)val.PerspectiveHierarchies).Remove(hierarchyRef.HierarchyName);
			}
		}
		if (GetReferencesByTable(parentTableName).Count == 0)
		{
			((NamedMetadataObjectCollection<PerspectiveTable, Perspective>)(object)TabularPerspective.PerspectiveTables).Remove(parentTableName);
		}
	}
}
