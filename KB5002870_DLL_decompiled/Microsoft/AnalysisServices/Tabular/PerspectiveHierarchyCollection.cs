using System;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class PerspectiveHierarchyCollection : NamedMetadataObjectCollection<PerspectiveHierarchy, PerspectiveTable>
{
	internal PerspectiveHierarchyCollection(PerspectiveTable parent)
		: base(ObjectType.PerspectiveHierarchy, parent)
	{
	}

	internal PerspectiveHierarchyCollection(PerspectiveTable parent, StringComparerInfo comparerInfo)
		: base(ObjectType.PerspectiveHierarchy, parent, comparerInfo)
	{
	}

	internal override void CompareWith(MetadataObjectCollection<PerspectiveHierarchy, PerspectiveTable> other, CopyContext copyContext, Action<PerspectiveHierarchy> invokeOnRemoved, Action<PerspectiveHierarchy> invokeOnAdded, Action<PerspectiveHierarchy, PerspectiveHierarchy> invokeOnMatching)
	{
		Utils.CompareCollections(this, other, (copyContext.Flags & CopyFlags.Incremental) == CopyFlags.Incremental, new GenericLinkBasedObjectComparer<PerspectiveHierarchy>(copyContext, (PerspectiveHierarchy p) => p.body.HierarchyID, null), invokeOnRemoved, invokeOnAdded, invokeOnMatching);
	}
}
