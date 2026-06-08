namespace Microsoft.SharePoint.TrackedItem;

internal interface ITrackedItemStorageProvider
{
	string GetStorageSiteUrl();

	string EnsureStorageForUser(string login, SPServiceContext serviceContext, out TrackedItemStorageProvisionStatus provisionStatus);

	string EnsureStorageForUserWithEmail(string email, SPServiceContext serviceContext, out TrackedItemStorageProvisionStatus provisionStatus);
}
