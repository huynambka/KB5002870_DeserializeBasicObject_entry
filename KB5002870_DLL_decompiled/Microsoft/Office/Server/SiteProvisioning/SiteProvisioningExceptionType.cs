namespace Microsoft.Office.Server.SiteProvisioning;

internal enum SiteProvisioningExceptionType
{
	Deserialization = 10,
	ElevatedRootSiteNotFound = 2,
	FeatureLock = 15,
	FlightConfigNotSupported = 14,
	LanguageNotInstalled = 4,
	NoContentDatabaseAvailable = 13,
	NoUserInRootSite = 9,
	PostCreationException = 8,
	PreCreationException = 7,
	ReconnectFailure = 12,
	RootSiteEmpty = 1,
	SelfServiceSiteCreate = 5,
	SelfServiceSiteCreationNotEnabled = 6,
	SiteNamingConflict = 3,
	Unknown = 0,
	WorkItemReconstruction = 11
}
