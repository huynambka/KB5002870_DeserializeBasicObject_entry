using System;
using System.Collections.Generic;
using System.Linq;

namespace AbsBlobStore;

internal class AzureCloudBlockBlob
{
	public Uri Uri { get; private set; }

	public string SASToken { get; private set; }

	public string StorageAccountName { get; private set; }

	public string ContainerName { get; private set; }

	public Dictionary<string, string> Metadata { get; private set; }

	public string ContentMD5 { get; internal set; }

	public long? ContentLength { get; internal set; }

	public DateTime? LastModifiedTimeUtc { get; internal set; }

	public AzureCloudBlockBlob(Uri uri, string sasToken)
	{
		Uri = uri;
		SASToken = sasToken;
		StorageAccountName = uri.GetAccountName();
		ContainerName = uri.GetResourceName();
		Metadata = new Dictionary<string, string>();
	}

	public bool IsKnownSoftDeleted()
	{
		if (Metadata != null)
		{
			return Metadata.Keys.Any((string key) => key == "SoftDeleted");
		}
		return false;
	}

	public bool IsIncrementalDeleted()
	{
		if (Metadata != null)
		{
			return Metadata.ContainsKey("IncrementalDeletedDate");
		}
		return false;
	}

	public Uri GetBlobUriUsingSASToken()
	{
		return new Uri(Uri.AbsoluteUri + "?" + SASToken.TrimStart('?'));
	}
}
