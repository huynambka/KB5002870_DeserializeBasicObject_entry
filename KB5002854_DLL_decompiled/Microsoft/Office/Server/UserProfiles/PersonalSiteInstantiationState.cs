namespace Microsoft.Office.Server.UserProfiles;

public enum PersonalSiteInstantiationState
{
	Created = 2,
	Deleted = 3,
	Enqueued = 1,
	ErrorGeneralFailure = 8192,
	ErrorLanguageNotInstalled = 8194,
	ErrorManagedPathDoesNotExist = 8193,
	ErrorPartialCreate = 8195,
	ErrorPersonalSiteAlreadyExists = 8196,
	ErrorRootSiteNotPresent = 8197,
	ErrorSelfServiceSiteCreateCallFailed = 8198,
	PermissionsEmptyHostUrl = 4101,
	PermissionsGeneralFailure = 4096,
	PermissionsHostFailedToInitializePersonalSiteContext = 4102,
	PermissionsNoMySitesInPeopleLight = 4100,
	PermissionsSelfServiceSiteCreationDisabled = 4099,
	PermissionsUPANotGranted = 4097,
	PermissionsUserNotLicensed = 4098,
	Uninitialized = 0
}
