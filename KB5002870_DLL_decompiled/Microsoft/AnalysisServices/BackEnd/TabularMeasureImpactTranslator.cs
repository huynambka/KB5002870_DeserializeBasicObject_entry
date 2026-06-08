using System.Collections.Generic;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class TabularMeasureImpactTranslator : TabularObjectImpactTranslator
{
	private static readonly Dictionary<string, string> MeasurePropertyMap = new Dictionary<string, string>
	{
		{ "Description", "Description" },
		{ "Expression", "Formula" },
		{ "FormatString", "Format" },
		{ "IsHidden", "PrivateState" }
	};

	public override ObjectPathImpactItem GetCreatedObjectImpact(MetadataObject metadataObject)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		Measure val = (Measure)metadataObject;
		return ObjectPathImpactItem.CreateImpactCreated(new ObjectPath(new string[4]
		{
			"Tables",
			((NamedMetadataObject)val.Table).Name,
			"Measures",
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
		Measure val = (Measure)removedSubtreeEntry.RemovedObject;
		Table val2 = (Table)removedSubtreeEntry.LastParent;
		return ObjectPathImpactItem.CreateImpactDeleted(new ObjectPath(new string[4]
		{
			"Tables",
			((NamedMetadataObject)val2).Name,
			"Measures",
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
		if (MeasurePropertyMap.TryGetValue(propertyChangeEntry.PropertyName, out var value))
		{
			Measure val = (Measure)propertyChangeEntry.Object;
			result = ObjectPathImpactItem.CreateImpactUpdated(new ObjectPath(new string[5]
			{
				"Tables",
				((NamedMetadataObject)val.Table).Name,
				"Measures",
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
		Measure val = (Measure)propertyChangeEntry.Object;
		ObjectPath val2 = new ObjectPath(new string[4]
		{
			"Tables",
			((NamedMetadataObject)val.Table).Name,
			"Measures",
			propertyChangeEntry.OriginalValue.ToString()
		});
		ObjectPath val3 = new ObjectPath(new string[4]
		{
			"Tables",
			((NamedMetadataObject)val.Table).Name,
			"Measures",
			propertyChangeEntry.NewValue.ToString()
		});
		return ObjectPathImpactItem.CreateImpactMoved(val2, val3);
	}
}
