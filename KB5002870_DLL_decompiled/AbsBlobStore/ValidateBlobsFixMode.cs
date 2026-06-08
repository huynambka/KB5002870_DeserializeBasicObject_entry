namespace AbsBlobStore;

public enum ValidateBlobsFixMode
{
	None,
	TouchBlobsUsingAltCreds,
	DownloadAndUploadBlobsToSameContainerIndex,
	SendWorkToGAPI,
	ForcedDownloadAndUploadBlobsToSameContainerIndex
}
