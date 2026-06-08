using System;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class PerspectiveMeasureCollection : NamedMetadataObjectCollection<PerspectiveMeasure, PerspectiveTable>
{
	internal PerspectiveMeasureCollection(PerspectiveTable parent)
		: base(ObjectType.PerspectiveMeasure, parent)
	{
	}

	internal PerspectiveMeasureCollection(PerspectiveTable parent, StringComparerInfo comparerInfo)
		: base(ObjectType.PerspectiveMeasure, parent, comparerInfo)
	{
	}

	internal override void CompareWith(MetadataObjectCollection<PerspectiveMeasure, PerspectiveTable> other, CopyContext copyContext, Action<PerspectiveMeasure> invokeOnRemoved, Action<PerspectiveMeasure> invokeOnAdded, Action<PerspectiveMeasure, PerspectiveMeasure> invokeOnMatching)
	{
		Utils.CompareCollections(this, other, (copyContext.Flags & CopyFlags.Incremental) == CopyFlags.Incremental, new GenericLinkBasedObjectComparer<PerspectiveMeasure>(copyContext, (PerspectiveMeasure p) => p.body.MeasureID, null), invokeOnRemoved, invokeOnAdded, invokeOnMatching);
	}
}
