using System.Collections.Generic;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class TabularKpiImpactTranslator : TabularObjectImpactTranslator
{
	private static readonly Dictionary<string, string> KpiPropertyMap = new Dictionary<string, string>
	{
		{ "TargetDescription", "GoalDescription" },
		{ "TargetExpression", "Goal" },
		{ "StatusExpression", "Status" },
		{ "StatusDescription", "StatusDescription" },
		{ "StatusGraphic", "StatusGraphics" },
		{ "TargetFormatString", "Format" },
		{ "TrendDescription", "TrendDescription" },
		{ "TrendGraphic", "TrendGraphics" }
	};

	public override ObjectPathImpactItem GetCreatedObjectImpact(MetadataObject metadataObject)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		KPI val = (KPI)metadataObject;
		return ObjectPathImpactItem.CreateImpactCreated(new ObjectPath(new string[5]
		{
			"Tables",
			((NamedMetadataObject)val.Measure.Table).Name,
			"Measures",
			((NamedMetadataObject)val.Measure).Name,
			"KPI"
		}));
	}

	public override ObjectPathImpactItem GetDeletedObjectImpact(RemovedSubtreeEntry removedSubtreeEntry)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		Measure val = (Measure)removedSubtreeEntry.LastParent;
		return ObjectPathImpactItem.CreateImpactDeleted(new ObjectPath(new string[5]
		{
			"Tables",
			((NamedMetadataObject)val.Table).Name,
			"Measures",
			((NamedMetadataObject)val).Name,
			"KPI"
		}));
	}

	public override ObjectPathImpactItem GetModifiedObjectImpact(PropertyChangeEntry propertyChangeEntry)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		ObjectPathImpactItem result = null;
		if (KpiPropertyMap.TryGetValue(propertyChangeEntry.PropertyName, out var _))
		{
			KPI val = (KPI)propertyChangeEntry.Object;
			result = ObjectPathImpactItem.CreateImpactUpdated(new ObjectPath(new string[5]
			{
				"Tables",
				((NamedMetadataObject)val.Measure.Table).Name,
				"Measures",
				((NamedMetadataObject)val.Measure).Name,
				"KPI"
			}));
		}
		return result;
	}
}
