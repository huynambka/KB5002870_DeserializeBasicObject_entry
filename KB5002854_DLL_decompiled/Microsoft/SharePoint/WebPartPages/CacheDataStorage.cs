namespace Microsoft.SharePoint.WebPartPages;

public enum CacheDataStorage
{
	[Resources("", "", "DataViewWebPartCacheDataStorageOff")]
	eCDSOff,
	[Resources("", "", "DataViewWebPartCacheDataStoragePerUser")]
	eCDSPerUser,
	[Resources("", "", "DataViewWebPartCacheDataStorageShared")]
	eCDSShared,
	[Resources("", "", "DataViewWebPartCacheDataStorageDefault")]
	eCDSDefault
}
