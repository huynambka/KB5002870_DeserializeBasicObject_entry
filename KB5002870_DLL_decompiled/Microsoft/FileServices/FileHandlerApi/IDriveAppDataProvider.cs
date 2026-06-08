namespace Microsoft.FileServices.FileHandlerApi;

internal interface IDriveAppDataProvider
{
	object ReadObject(string path, out string etag);

	void WriteObject(object obj, string path, string etag);

	void DeleteObject(string path, string etag);

	object GetCacheStoreWithElevatedPrivileges(bool provisionIfMissing = false);

	object GetCacheStore(bool provisionIfMissing = false, string mySiteUrl = null);
}
