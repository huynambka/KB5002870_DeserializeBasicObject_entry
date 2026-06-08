using System.Linq;
using Microsoft.Azure.Storage.Blob;

namespace AbsBlobStore;

internal static class CloudBlockBlobContainerExtensions
{
	public static string StorageAccountName(this CloudBlobContainer container)
	{
		return container.Uri.GetAccountName();
	}

	public static bool IsKnownSoftDeleted(this CloudBlockBlob blob)
	{
		if (((CloudBlob)blob).Metadata != null)
		{
			return ((CloudBlob)blob).Metadata.Keys.Any((string key) => key == "SoftDeleted");
		}
		return false;
	}

	public static bool IsIncrementalDeleted(this CloudBlockBlob blob)
	{
		if (((CloudBlob)blob).Metadata != null)
		{
			return ((CloudBlob)blob).Metadata.ContainsKey("IncrementalDeletedDate");
		}
		return false;
	}
}
