namespace Microsoft.SharePoint.WebPartPages;

internal interface IBinaryWebPartDatabaseSerializedData
{
	byte[] GetSharedData();

	byte[] GetUserData();

	string[] GetSharedDataLinks();
}
