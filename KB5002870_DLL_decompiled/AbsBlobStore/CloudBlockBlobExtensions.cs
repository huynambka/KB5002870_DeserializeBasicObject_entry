using Microsoft.Azure.Storage.Blob;

namespace AbsBlobStore;

internal static class CloudBlockBlobExtensions
{
	public static AzureCloudBlockBlob GetAzureCloudBlockBlob(this CloudBlockBlob blob)
	{
		return new AzureCloudBlockBlob(((CloudBlob)blob).Uri, ((CloudBlob)blob).ServiceClient.Credentials.SASToken.TrimStart('?'));
	}
}
