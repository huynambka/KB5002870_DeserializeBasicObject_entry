namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverLockResourceType
{
	UNKNOWNLOCKRESOURCE,
	NULLRESOURCE,
	DATABASE,
	FILE,
	UNUSED1,
	OBJECT,
	PAGE,
	KEY,
	EXTENT,
	RID,
	APPLICATION,
	METADATA,
	HOBT,
	ALLOCATIONUNIT,
	LASTRESOURCE
}
