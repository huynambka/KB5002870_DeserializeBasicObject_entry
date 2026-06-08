namespace Microsoft.SharePoint.Administration;

public enum SPPersistedObjectOperation
{
	DeleteObject,
	StoreObject,
	FetchObject,
	FetchObjectFromFileSystem,
	PutObjectInFileSystem,
	RefreshCache,
	FetchCollection,
	FetchCollectionFromFile,
	PutCollectionInFile
}
