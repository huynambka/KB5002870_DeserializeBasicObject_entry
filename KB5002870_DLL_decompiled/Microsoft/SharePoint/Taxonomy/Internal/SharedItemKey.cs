using System;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class SharedItemKey : IEquatable<SharedItemKey>
{
	private readonly Guid partitionId;

	private readonly Guid uniqueId;

	public Guid PartitionId => partitionId;

	public Guid UniqueId => uniqueId;

	public SharedItemKey(Guid partitionId, Guid uniqueId)
	{
		this.partitionId = partitionId;
		this.uniqueId = uniqueId;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as SharedItemKey);
	}

	public bool Equals(SharedItemKey other)
	{
		if (other == null)
		{
			return false;
		}
		if (UniqueId == other.UniqueId)
		{
			return PartitionId == other.PartitionId;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return CommonUtilities.CombineHashCodes(partitionId.GetHashCode(), uniqueId.GetHashCode());
	}
}
