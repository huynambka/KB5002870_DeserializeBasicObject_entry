using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.DatabaseProvider;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IDatabaseProvider
{
	string GetServerName(Guid serverReferenceId);

	ServerContext GetAvailableServer(SqlAuthenticationMode authMode, PackageSource source);

	DatabaseContext GetReservedDatabase(SqlAuthenticationMode authMode, PackageSource source);

	ProvisionedDatabaseContext ProvisionDatabase(DatabaseContext databaseContext, Stream dacFile);

	void UnprovisionDatabase(DatabaseContext databaseContext, bool dropLogin, DateTime? cutoffDate);

	void RecycleDatabase(DatabaseContext databaseContext);

	void RestoreDatabase(DatabaseContext databaseContext);

	void ExecuteDacIncrementalUpgrade(DatabaseContext databaseContext, string loginName, Stream dacFile);

	ProvisionedDatabaseContext CopyDatabase(DatabaseContext originalDatabaseContext, string copyDatabaseName);

	byte CheckCopyStatus(DatabaseContext originalDatabaseContext, DatabaseContext copyDatabaseContext);

	void RenameDatabase(DatabaseContext currentDatabaseContext, string newDatabaseName);

	bool DatabaseExists(DatabaseContext databaseContext);

	void SetReadWrite(DatabaseContext databaseContext, DatabaseReadWriteState readWriteState);

	void SetEnableDisableDatabase(DatabaseContext databaseContext, DatabaseEnableDisableState enableDisableState);

	void UpdateDatabaseConfiguration(DatabaseContext databaseContext, string databaseSize);
}
