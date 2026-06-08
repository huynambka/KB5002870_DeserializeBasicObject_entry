using System;

namespace AbsBlobStore;

internal class AzureCloudBlobContainer
{
	public string Name { get; private set; }

	public Uri Uri { get; private set; }

	public string SASToken { get; private set; }

	public string StorageAccountName { get; private set; }

	public AzureCloudBlobContainer(Uri uri, string sasToken)
	{
		Uri = uri;
		Name = uri.GetResourceName();
		SASToken = sasToken;
		StorageAccountName = Uri.GetAccountName();
	}

	public AzureCloudBlockBlob GetBlockBlobReference(string blobAddress)
	{
		return new AzureCloudBlockBlob(new Uri(Uri.AbsoluteUri + "/" + blobAddress), SASToken);
	}
}
