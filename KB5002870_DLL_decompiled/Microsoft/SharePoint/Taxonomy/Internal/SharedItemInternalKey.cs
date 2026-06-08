using System;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class SharedItemInternalKey : IEquatable<SharedItemInternalKey>
{
	private readonly Guid partitionId;

	private readonly int internalId;

	public Guid PartitionId => partitionId;

	public int InternalId => internalId;

	public SharedItemInternalKey(Guid partitionId, int internalId)
	{
		this.partitionId = partitionId;
		this.internalId = internalId;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as SharedItemInternalKey);
	}

	public bool Equals(SharedItemInternalKey other)
	{
		if (other == null)
		{
			return false;
		}
		if (InternalId == other.InternalId)
		{
			return PartitionId == other.PartitionId;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return CommonUtilities.CombineHashCodes(partitionId.GetHashCode(), internalId.GetHashCode());
	}
}
