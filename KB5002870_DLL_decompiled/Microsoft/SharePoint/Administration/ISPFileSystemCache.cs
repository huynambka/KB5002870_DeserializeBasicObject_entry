namespace Microsoft.SharePoint.Administration;

internal interface ISPFileSystemCache
{
	bool Enabled { get; set; }

	bool Initialized { get; }

	string CacheDirectory { get; }
}
