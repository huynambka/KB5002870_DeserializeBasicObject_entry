using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class TabularPerpectiveTableImpactTranslator : TabularObjectImpactTranslator
{
	public override ObjectPathImpactItem GetCreatedObjectImpact(MetadataObject metadataObject)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		PerspectiveTable val = (PerspectiveTable)metadataObject;
		return ObjectPathImpactItem.CreateImpactCreated(new ObjectPath(new string[4]
		{
			"Perspectives",
			((NamedMetadataObject)(Perspective)((MetadataObject)val).Parent).Name,
			"Tables",
			((NamedMetadataObject)val).Name
		}));
	}

	public override ObjectPathImpactItem GetDeletedObjectImpact(RemovedSubtreeEntry removedSubtreeEntry)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		PerspectiveTable val = (PerspectiveTable)removedSubtreeEntry.RemovedObject;
		return ObjectPathImpactItem.CreateImpactDeleted(new ObjectPath(new string[4]
		{
			"Perspectives",
			((NamedMetadataObject)(Perspective)removedSubtreeEntry.LastParent).Name,
			"Tables",
			((NamedMetadataObject)val).Name
		}));
	}
}
