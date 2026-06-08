using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class TabularPerspectiveHierarchyImpactTranslator : TabularObjectImpactTranslator
{
	public override ObjectPathImpactItem GetCreatedObjectImpact(MetadataObject metadataObject)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		PerspectiveHierarchy val = (PerspectiveHierarchy)metadataObject;
		Perspective val2 = (Perspective)((MetadataObject)val).Parent.Parent;
		return ObjectPathImpactItem.CreateImpactCreated(new ObjectPath(new string[6]
		{
			"Perspectives",
			((NamedMetadataObject)val2).Name,
			"Tables",
			((NamedMetadataObject)val.PerspectiveTable).Name,
			"Hierarchies",
			((NamedMetadataObject)val).Name
		}));
	}

	public override ObjectPathImpactItem GetDeletedObjectImpact(RemovedSubtreeEntry removedSubtreeEntry)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		PerspectiveHierarchy val = (PerspectiveHierarchy)removedSubtreeEntry.RemovedObject;
		string perspectiveName = TabularPerspectiveImpactTranslator.GetPerspectiveName(removedSubtreeEntry);
		return ObjectPathImpactItem.CreateImpactDeleted(new ObjectPath(new string[6]
		{
			"Perspectives",
			perspectiveName,
			"Tables",
			((NamedMetadataObject)(PerspectiveTable)removedSubtreeEntry.LastParent).Name,
			"Hierarchies",
			((NamedMetadataObject)val).Name
		}));
	}
}
