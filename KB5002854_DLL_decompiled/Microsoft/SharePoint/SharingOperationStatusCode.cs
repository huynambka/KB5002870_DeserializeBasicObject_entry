using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(IsBeta = true)]
internal enum SharingOperationStatusCode
{
	CompletedSuccessfully = 0,
	AccessRequestsQueued = 1,
	NoResolvedUsers = -1,
	AccessDenied = -2,
	CrossSiteRequestNotSupported = -3,
	UnknowError = -4,
	EmailBodyTooLong = -5,
	ListUniqueScopesExceeded = -6,
	CapabilityDisabled = -7,
	ObjectNotSupported = -8,
	NestedGroupsNotSupported = -9,
	QuotaExceeded = -10,
	InvalidValue = -11,
	UserDoesNotExist = -12,
	TooManyChildItemsWithUniqueScopes = -13
}
