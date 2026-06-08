namespace AzureJobs.RemoteFunctions;

public enum BlobDeleteError
{
	Unknown,
	SourceLastModifiedLater,
	SizeMismatch,
	HashMismatch,
	SamePool
}
