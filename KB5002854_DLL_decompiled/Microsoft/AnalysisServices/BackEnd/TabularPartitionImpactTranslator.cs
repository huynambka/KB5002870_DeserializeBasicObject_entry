using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class TabularPartitionImpactTranslator : TabularObjectImpactTranslator
{
	private const string PROPERTY_NAME_EXPRESSION = "Expression";

	public override ObjectPathImpactItem GetCreatedObjectImpact(MetadataObject metadataObject)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		Partition val = (Partition)metadataObject;
		return ObjectPathImpactItem.CreateImpactCreated(new ObjectPath(new string[4]
		{
			"Tables",
			((NamedMetadataObject)val.Table).Name,
			"Partitions",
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
		Partition val = (Partition)removedSubtreeEntry.RemovedObject;
		Table val2 = (Table)removedSubtreeEntry.LastParent;
		return ObjectPathImpactItem.CreateImpactDeleted(new ObjectPath(new string[4]
		{
			"Tables",
			((NamedMetadataObject)val2).Name,
			"Partitions",
			((NamedMetadataObject)val).Name
		}));
	}

	public override ObjectPathImpactItem GetModifiedObjectImpact(PropertyChangeEntry propertyChangeEntry)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		ObjectPathImpactItem result = null;
		Partition val = (Partition)propertyChangeEntry.Object;
		if (string.CompareOrdinal(propertyChangeEntry.PropertyName, "Expression") == 0)
		{
			result = ObjectPathImpactItem.CreateImpactUpdated(new ObjectPath(new string[3]
			{
				"Tables",
				((NamedMetadataObject)val.Table).Name,
				"Formula"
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
		Partition val = (Partition)propertyChangeEntry.Object;
		ObjectPath val2 = new ObjectPath(new string[4]
		{
			"Tables",
			((NamedMetadataObject)val.Table).Name,
			"Partitions",
			propertyChangeEntry.OriginalValue.ToString()
		});
		ObjectPath val3 = new ObjectPath(new string[4]
		{
			"Tables",
			((NamedMetadataObject)val.Table).Name,
			"Partitions",
			propertyChangeEntry.NewValue.ToString()
		});
		return ObjectPathImpactItem.CreateImpactMoved(val2, val3);
	}

	public override string GetProcessedTable(PropertyChangeEntry propertyChangeEntry)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((NamedMetadataObject)((Partition)propertyChangeEntry.Object).Table).Name;
	}
}
