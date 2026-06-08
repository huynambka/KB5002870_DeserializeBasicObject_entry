namespace Microsoft.Office.Server.UserProfiles;

internal enum SiteSyncProvisioningState
{
	Created = 0,
	Creating = 3,
	NamingConflict = 8,
	NoDatabaseAvailable = 4,
	NoSiteMaster = 6,
	NoWorkItemFound = 7,
	NonRetryableException = 2,
	RetryableException = 1,
	ThresholdReached = 5
}
