using System;
using System.Globalization;
using System.Net;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services;

internal static class DatabaseStorageFactory
{
	private const string ColdContainer = "archived";

	private const string OrphanContainer = "orphan";

	private static NetworkCredential PrimaryStorageAccountCredential => ApplicationHost.GetSecureStoreManager(LoginType.StorageAccountLogon).GetLogin(StorageAccountKey.Primary.ToString());

	private static NetworkCredential SecondaryStorageAccountCredential => ApplicationHost.GetSecureStoreManager(LoginType.StorageAccountLogon).GetLogin(StorageAccountKey.Secondary.ToString());

	internal static IDatabaseStorage Create(DatabaseStorageType storageType)
	{
		IBlobStorage blobStorage = BlobStorageFactory.Create(BlobStorageType.Azure, PrimaryStorageAccountCredential, SecondaryStorageAccountCredential);
		return Create(storageType, blobStorage);
	}

	private static IDatabaseStorage Create(DatabaseStorageType storageType, IBlobStorage blobStorage)
	{
		return storageType switch
		{
			DatabaseStorageType.Cold => new AccessDatabaseStorage(blobStorage, "archived"), 
			DatabaseStorageType.Orphan => new DatabaseStorage(blobStorage, "orphan"), 
			_ => throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The database storage type '{0}' is invalid for Database Storage creation", new object[1] { storageType.ToString() })), 
		};
	}
}
