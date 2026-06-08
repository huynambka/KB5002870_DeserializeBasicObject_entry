using System;

namespace Cobalt;

public static class BlobTagExcludeFilterExt
{
	public static bool ShouldExcludeBlobWithTag(this BlobTagExcludeFilter excludeFilter, BlobTag tag)
	{
		switch (excludeFilter)
		{
		case BlobTagExcludeFilter.None:
			return false;
		case BlobTagExcludeFilter.ExcludeHashedData:
			return tag.HasFlag(BlobTag.HashedData);
		case BlobTagExcludeFilter.ExcludeLeafOrOdbData:
			return tag.HasFlag(BlobTag.LeafOrOdbData);
		case BlobTagExcludeFilter.ExcludeHashedAndLeafOrOdbData:
			if (!tag.HasFlag(BlobTag.HashedData))
			{
				return tag.HasFlag(BlobTag.LeafOrOdbData);
			}
			return true;
		default:
			throw new NotSupportedException();
		}
	}

	public static bool Contains(this BlobTagExcludeFilter excludeFilter, BlobTagExcludeFilter other)
	{
		if (excludeFilter != other && other != BlobTagExcludeFilter.None && (excludeFilter != BlobTagExcludeFilter.ExcludeHashedAndLeafOrOdbData || other != BlobTagExcludeFilter.ExcludeHashedData))
		{
			if (excludeFilter == BlobTagExcludeFilter.ExcludeHashedAndLeafOrOdbData)
			{
				return other == BlobTagExcludeFilter.ExcludeLeafOrOdbData;
			}
			return false;
		}
		return true;
	}
}
