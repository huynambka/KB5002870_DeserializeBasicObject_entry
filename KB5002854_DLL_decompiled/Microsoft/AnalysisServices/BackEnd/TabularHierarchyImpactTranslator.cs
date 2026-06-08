using System.Collections.Generic;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class TabularHierarchyImpactTranslator : TabularObjectImpactTranslator
{
	private static readonly Dictionary<string, string> HierarchyPropertyMap = new Dictionary<string, string> { { "Description", "Description" } };

	public override ObjectPathImpactItem GetCreatedObjectImpact(MetadataObject metadataObject)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		Hierarchy val = (Hierarchy)metadataObject;
		return ObjectPathImpactItem.CreateImpactCreated(new ObjectPath(new string[4]
		{
			"Tables",
			((NamedMetadataObject)val.Table).Name,
			"Hierarchies",
			((NamedMetadataObject)val).Name
		}));
	}

	public override ObjectPathImpactItem GetDeletedObjectImpact(RemovedSubtreeEntry removedSubtreeEntry)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		Hierarchy val = (Hierarchy)removedSubtreeEntry.RemovedObject;
		Table val2 = (Table)removedSubtreeEntry.LastParent;
		return ObjectPathImpactItem.CreateImpactDeleted(new ObjectPath(new string[4]
		{
			"Tables",
			((NamedMetadataObject)val2).Name,
			"Hierarchies",
			((NamedMetadataObject)val).Name
		}));
	}

	public override ObjectPathImpactItem GetModifiedObjectImpact(PropertyChangeEntry propertyChangeEntry)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		ObjectPathImpactItem result = null;
		if (HierarchyPropertyMap.TryGetValue(propertyChangeEntry.PropertyName, out var value))
		{
			Column val = (Column)propertyChangeEntry.Object;
			result = ObjectPathImpactItem.CreateImpactUpdated(new ObjectPath(new string[5]
			{
				"Tables",
				((NamedMetadataObject)val.Table).Name,
				"Hierarchies",
				((NamedMetadataObject)val).Name,
				value
			}));
		}
		return result;
	}

	public override ObjectPathImpactItem GetMovedObjectImpact(PropertyChangeEntry propertyChangeEntry)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		Hierarchy val = (Hierarchy)propertyChangeEntry.Object;
		ObjectPath val2 = new ObjectPath(new string[4]
		{
			"Tables",
			((NamedMetadataObject)val.Table).Name,
			"Hierarchies",
			propertyChangeEntry.OriginalValue.ToString()
		});
		ObjectPath val3 = new ObjectPath(new string[4]
		{
			"Tables",
			((NamedMetadataObject)val.Table).Name,
			"Hierarchies",
			propertyChangeEntry.NewValue.ToString()
		});
		return ObjectPathImpactItem.CreateImpactMoved(val2, val3);
	}

	public override string GetProcessedTable(PropertyChangeEntry propertyChangeEntry)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((NamedMetadataObject)((Hierarchy)propertyChangeEntry.Object).Table).Name;
	}
}
