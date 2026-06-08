using System;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class PerspectiveColumnCollection : NamedMetadataObjectCollection<PerspectiveColumn, PerspectiveTable>
{
	internal PerspectiveColumnCollection(PerspectiveTable parent)
		: base(ObjectType.PerspectiveColumn, parent)
	{
	}

	internal PerspectiveColumnCollection(PerspectiveTable parent, StringComparerInfo comparerInfo)
		: base(ObjectType.PerspectiveColumn, parent, comparerInfo)
	{
	}

	internal override void CompareWith(MetadataObjectCollection<PerspectiveColumn, PerspectiveTable> other, CopyContext copyContext, Action<PerspectiveColumn> invokeOnRemoved, Action<PerspectiveColumn> invokeOnAdded, Action<PerspectiveColumn, PerspectiveColumn> invokeOnMatching)
	{
		Utils.CompareCollections(this, other, (copyContext.Flags & CopyFlags.Incremental) == CopyFlags.Incremental, new GenericLinkBasedObjectComparer<PerspectiveColumn>(copyContext, (PerspectiveColumn p) => p.body.ColumnID, null), invokeOnRemoved, invokeOnAdded, invokeOnMatching);
	}
}
