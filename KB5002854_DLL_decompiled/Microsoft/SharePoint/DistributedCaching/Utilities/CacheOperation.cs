namespace Microsoft.SharePoint.DistributedCaching.Utilities;

public enum CacheOperation
{
	Read,
	Write,
	Miss,
	ReadFailure,
	WriteFailure
}
