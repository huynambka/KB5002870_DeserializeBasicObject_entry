using System.Collections.Generic;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class TabularTableImpactTranslator : TabularObjectImpactTranslator
{
	private static readonly Dictionary<string, string> TablePropertyMap = new Dictionary<string, string>
	{
		{ "Description", "Description" },
		{ "IsHidden", "PrivateState" }
	};

	public override ObjectPathImpactItem GetCreatedObjectImpact(MetadataObject metadataObject)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		Table val = (Table)metadataObject;
		return ObjectPathImpactItem.CreateImpactCreated(new ObjectPath(new string[2]
		{
			"Tables",
			((NamedMetadataObject)val).Name
		}));
	}

	public override ObjectPathImpactItem GetDeletedObjectImpact(RemovedSubtreeEntry removedSubtreeEntry)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		Table val = (Table)removedSubtreeEntry.RemovedObject;
		return ObjectPathImpactItem.CreateImpactDeleted(new ObjectPath(new string[2]
		{
			"Tables",
			((NamedMetadataObject)val).Name
		}));
	}

	public override ObjectPathImpactItem GetModifiedObjectImpact(PropertyChangeEntry propertyChangeEntry)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		ObjectPathImpactItem result = null;
		if (TablePropertyMap.TryGetValue(propertyChangeEntry.PropertyName, out var value))
		{
			Table val = (Table)propertyChangeEntry.Object;
			result = ObjectPathImpactItem.CreateImpactUpdated(new ObjectPath(new string[3]
			{
				"Tables",
				((NamedMetadataObject)val).Name,
				value
			}));
		}
		return result;
	}

	public override ObjectPathImpactItem GetMovedObjectImpact(PropertyChangeEntry propertyChangeEntry)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		ObjectPath val = new ObjectPath(new string[2]
		{
			"Tables",
			propertyChangeEntry.OriginalValue.ToString()
		});
		ObjectPath val2 = new ObjectPath(new string[2]
		{
			"Tables",
			propertyChangeEntry.NewValue.ToString()
		});
		return ObjectPathImpactItem.CreateImpactMoved(val, val2);
	}
}
