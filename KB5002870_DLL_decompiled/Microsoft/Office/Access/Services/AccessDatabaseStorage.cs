using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal class AccessDatabaseStorage : DatabaseStorage
{
	internal AccessDatabaseStorage(IBlobStorage blobStorage, string containerName)
		: base(blobStorage, containerName)
	{
	}

	internal override void Export(string databaseName, int localeId, IServer server, string storageId)
	{
		base.Export(databaseName, localeId, server, storageId);
		try
		{
			using IDatabase database = server.Databases.Get(databaseName, localeId);
			RecreateDatabaseUsers(database);
			EnableDatabaseEncryption(database);
			MoveDatabaseToElasticPool(database);
		}
		catch
		{
			server.Databases.DeleteAll(databaseName);
			throw;
		}
	}

	private static void RecreateDatabaseUsers(IDatabase database)
	{
		ULS.SendTraceTag(6635861u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessDatabaseStorage.RecreateDatabaseUsers: DatabaseName='{0}'. Start", database.Name);
		database.Users.Recreate("DatabaseProvider", LoginConfiguration.DboLoginNameFromDatabaseName(database.Name));
		database.Users.Recreate("AccessExternalReader", LoginConfiguration.CustomLoginNameFromDatabaseName(database.Name));
		database.Users.ConfigureProxy();
		ULS.SendTraceTag(6635862u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessDatabaseStorage.RecreateDatabaseUsers: DatabaseName='{0}'. End", database.Name);
	}

	private static void EnableDatabaseEncryption(IDatabase database)
	{
		ULS.SendTraceTag(22397788u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessDatabaseStorage.EnableDatabaseEncryption: DatabaseName='{0}'. Start", database.Name);
		database.SetEncryption(off: false);
		ULS.SendTraceTag(22397789u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessDatabaseStorage.EnableDatabaseEncryption: DatabaseName='{0}'. End", database.Name);
	}

	private static void MoveDatabaseToElasticPool(IDatabase database)
	{
		ULS.SendTraceTag(22397906u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessDatabaseStorage.MoveDatabaseToElasticPool: DatabaseName='{0}'. Start", database.Name);
		string sterlingSLO = ApplicationHost.SessionHostInstance.GetServiceConfiguration().SterlingSLO;
		database.MoveToElasticPool(sterlingSLO);
		ULS.SendTraceTag(22397907u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessDatabaseStorage.MoveDatabaseToElasticPool: DatabaseName='{0}'. End", database.Name);
	}
}
