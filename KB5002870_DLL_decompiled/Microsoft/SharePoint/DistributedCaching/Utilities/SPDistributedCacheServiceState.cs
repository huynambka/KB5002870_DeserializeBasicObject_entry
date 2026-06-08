namespace Microsoft.SharePoint.DistributedCaching.Utilities;

internal enum SPDistributedCacheServiceState
{
	Invalid,
	ReadyToConfigure,
	ConfiguredForDifferentProvider,
	ConfiguredForSPProvider
}
