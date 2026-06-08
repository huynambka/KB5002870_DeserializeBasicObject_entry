using System;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class PerspectiveTableCollection : NamedMetadataObjectCollection<PerspectiveTable, Perspective>
{
	internal PerspectiveTableCollection(Perspective parent)
		: base(ObjectType.PerspectiveTable, parent)
	{
	}

	internal PerspectiveTableCollection(Perspective parent, StringComparerInfo comparerInfo)
		: base(ObjectType.PerspectiveTable, parent, comparerInfo)
	{
	}

	internal override void CompareWith(MetadataObjectCollection<PerspectiveTable, Perspective> other, CopyContext copyContext, Action<PerspectiveTable> invokeOnRemoved, Action<PerspectiveTable> invokeOnAdded, Action<PerspectiveTable, PerspectiveTable> invokeOnMatching)
	{
		Utils.CompareCollections(this, other, (copyContext.Flags & CopyFlags.Incremental) == CopyFlags.Incremental, new GenericLinkBasedObjectComparer<PerspectiveTable>(copyContext, (PerspectiveTable p) => p.body.TableID, null), invokeOnRemoved, invokeOnAdded, invokeOnMatching);
	}
}
