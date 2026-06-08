using System.Collections.Generic;
using System.Linq;

namespace Cobalt.BlobStorage;

public static class EnumerableBlobsExtensions
{
	public static ulong TotalEstimatedBlobsSize(this IEnumerable<BlobStore.Blob> blobs)
	{
		return blobs.Aggregate(0uL, (ulong acc, BlobStore.Blob blob) => checked(acc + (ulong)blob.Data.Length + 40));
	}

	public static ulong TotalBlobsSize(this IEnumerable<BlobStore.Blob> blobs)
	{
		return blobs.Aggregate(0uL, (ulong acc, BlobStore.Blob blob) => checked(acc + (ulong)blob.Data.Length));
	}
}
