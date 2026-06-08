using System;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class TablePermissionCollection : NamedMetadataObjectCollection<TablePermission, ModelRole>
{
	internal override void CompareWith(MetadataObjectCollection<TablePermission, ModelRole> other, CopyContext copyContext, Action<TablePermission> invokeOnRemoved, Action<TablePermission> invokeOnAdded, Action<TablePermission, TablePermission> invokeOnMatching)
	{
		Utils.CompareCollections(this, other, (copyContext.Flags & CopyFlags.Incremental) == CopyFlags.Incremental, new GenericLinkBasedObjectComparer<TablePermission>(copyContext, (TablePermission p) => p.body.TableID, null), invokeOnRemoved, invokeOnAdded, invokeOnMatching);
	}

	internal TablePermissionCollection(ModelRole parent)
		: base(ObjectType.TablePermission, parent)
	{
	}

	internal TablePermissionCollection(ModelRole parent, StringComparerInfo comparerInfo)
		: base(ObjectType.TablePermission, parent, comparerInfo)
	{
	}
}
