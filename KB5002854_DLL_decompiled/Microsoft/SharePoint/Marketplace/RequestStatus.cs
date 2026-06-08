namespace Microsoft.SharePoint.Marketplace;

internal enum RequestStatus
{
	None = 0,
	OK = 1,
	AssetUnknown = 2,
	Removed = 3,
	NoEntitlement = 4,
	DownloadsExceeded = 5,
	ExpiredToken = 6,
	Malformed = 7,
	Revoked = 8,
	ServerError = 9,
	BadRequest = 10,
	LimitedTrial = 11,
	TrialNotSupported = 12,
	EntitlementDeactivated = 13,
	VersionMismatch = 14,
	WrongClientVersion = 15,
	Max = 15
}
