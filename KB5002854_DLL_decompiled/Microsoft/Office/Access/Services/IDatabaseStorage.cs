using System.Collections.Generic;
using Microsoft.Office.Access.Services.Database;

namespace Microsoft.Office.Access.Services;

internal interface IDatabaseStorage
{
	void Import(IDatabaseConfiguration databaseConfiguration);

	void Import(IDatabaseConfiguration databaseConfiguration, string storageId, DatabaseBlobProperties properties);

	void Export(IDatabaseConfiguration databaseConfiguration);

	void Export(IDatabaseConfiguration databaseConfiguration, string storageId);

	IEnumerable<DatabaseBlobProperties> GetDatabaseProperties();

	bool Exists(string storageId);

	void Delete(string storageId);

	void Backup(string storageId);

	void Recycle(string storageId);

	void Cleanup();

	bool BackupExists(string storageId);

	bool IsRecycled(string storageId);
}
