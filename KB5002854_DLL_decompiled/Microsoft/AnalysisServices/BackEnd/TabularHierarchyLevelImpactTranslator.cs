using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class TabularHierarchyLevelImpactTranslator : TabularObjectImpactTranslator
{
	private const string PROPERTY_NAME_ORDINAL = "Ordinal";

	public override ObjectPathImpactItem GetCreatedObjectImpact(MetadataObject metadataObject)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		Level val = (Level)metadataObject;
		return ObjectPathImpactItem.CreateImpactCreated(new ObjectPath(new string[6]
		{
			"Tables",
			((NamedMetadataObject)val.Hierarchy.Table).Name,
			"Hierarchies",
			((NamedMetadataObject)val.Hierarchy).Name,
			"HierarchyLevel",
			((NamedMetadataObject)val).Name
		}));
	}

	public override ObjectPathImpactItem GetDeletedObjectImpact(RemovedSubtreeEntry removedSubtreeEntry)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		Level val = (Level)removedSubtreeEntry.RemovedObject;
		Hierarchy val2 = (Hierarchy)removedSubtreeEntry.LastParent;
		return ObjectPathImpactItem.CreateImpactDeleted(new ObjectPath(new string[6]
		{
			"Tables",
			((NamedMetadataObject)(Table)((MetadataObject)val2).Parent).Name,
			"Hierarchies",
			((NamedMetadataObject)val2).Name,
			"HierarchyLevel",
			((NamedMetadataObject)val).Name
		}));
	}

	public override ObjectPathImpactItem GetModifiedObjectImpact(PropertyChangeEntry propertyChangeEntry)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		ObjectPathImpactItem result = null;
		if (propertyChangeEntry.PropertyName == "Ordinal")
		{
			Level val = (Level)propertyChangeEntry.Object;
			result = ObjectPathImpactItem.CreateImpactUpdated(new ObjectPath(new string[6]
			{
				"Tables",
				((NamedMetadataObject)val.Hierarchy.Table).Name,
				"Hierarchies",
				((NamedMetadataObject)val.Hierarchy).Name,
				"HierarchyLevel",
				((NamedMetadataObject)val).Name
			}));
		}
		return result;
	}

	public override ObjectPathImpactItem GetMovedObjectImpact(PropertyChangeEntry propertyChangeEntry)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		Level val = (Level)propertyChangeEntry.Object;
		ObjectPath val2 = new ObjectPath(new string[6]
		{
			"Tables",
			((NamedMetadataObject)val.Hierarchy.Table).Name,
			"Hierarchies",
			((NamedMetadataObject)val.Hierarchy).Name,
			"HierarchyLevel",
			propertyChangeEntry.OriginalValue.ToString()
		});
		ObjectPath val3 = new ObjectPath(new string[6]
		{
			"Tables",
			((NamedMetadataObject)val.Hierarchy.Table).Name,
			"Hierarchies",
			((NamedMetadataObject)val.Hierarchy).Name,
			"HierarchyLevel",
			propertyChangeEntry.NewValue.ToString()
		});
		return ObjectPathImpactItem.CreateImpactMoved(val2, val3);
	}
}
