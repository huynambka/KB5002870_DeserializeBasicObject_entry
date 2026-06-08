using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration;

internal class SPAppManagementExtension : SPContentDatabaseExtension
{
	internal const string SchemaName = "am";

	internal const string CreateBasicSchemaObjectSqlText = "IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = '{0}') EXEC('CREATE SCHEMA {0}')";

	public override Type MainSequenceType => typeof(SPAppManagementExtensionUpgradeSequence);

	public override string SiteDeletionStoredProcedureName => null;

	public override string SiteSubscriptionDeletionStoredProcedureName => string.Format("[{0}].proc_AM_DeleteSiteSubscriptionData", "am");

	public override Version RestoredDatabaseVersion => GetRestoredDatabaseVersion();

	public override IEnumerable<SqlSchema> SchemasForVersion
	{
		get
		{
			List<SqlSchema> list = new List<SqlSchema>();
			list.Add(SPAppManagementDatabaseExtensionSchema.BuildSchemaLatest());
			return list;
		}
	}

	public override IEnumerable<SPContentDatabaseTestResult> ValidatePreMount(SPContentDatabase database, SPLog log)
	{
		return new List<SPContentDatabaseTestResult>();
	}

	public override void PreDatabaseDelete(SPContentDatabase database)
	{
	}

	public override void PostDatabaseMount(SPContentDatabase database)
	{
	}

	public override void PostDatabaseCreate(SPContentDatabase database)
	{
	}

	public override void PostSiteRestore(SPSite site)
	{
	}

	public override void PostSiteCopy(Guid originalSiteId, Guid newSiteId, PostOperationResult result)
	{
	}

	public override void PostSiteMove(Guid originalSiteId, Guid newSiteId, PostOperationResult result)
	{
	}

	public override void PreSiteMove(Guid originalSiteId)
	{
	}

	public override void PreSiteDelete(Guid siteId, Guid databaseId, Guid webAppId, bool gradualDelete, bool deleteForMigration)
	{
	}

	public override void PreDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId, SPDatabaseMigrationOptions migrationOptions)
	{
	}

	public override void PostDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId)
	{
	}

	public override void PreSiteCopy(Guid originalSiteId)
	{
	}

	public override void ProvisionLatestSchema(SPContentDatabase database)
	{
		ProvisionBaseSchema(database, "Template\\sql\\appmngext.sql");
	}

	public override void ProvisionRestoredDatabaseCompatibleSchema(SPContentDatabase database)
	{
		ProvisionBaseSchema(database, "Template\\sql\\appmngextgu.sql");
	}

	private static void ProvisionBaseSchema(SPContentDatabase database, string filePath)
	{
		ULS.SendTraceTag(5771926u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Preparing to provision app management extension schema in database with file: {0} in database: {1}", (filePath == null) ? "null" : filePath, (database == null) ? "null" : database.Id.ToString());
		using SqlConnection sqlConnection = new SqlConnection(database.DatabaseConnectionString);
		sqlConnection.Open();
		using (sqlConnection.CreateCommand())
		{
			SqlSession sessionForProvisioning = SPDatabaseServiceInstance.GetSessionForProvisioning(database.DatabaseConnectionString);
			using StreamReader textReader = GetFullSchemaStreamReader(filePath);
			sessionForProvisioning.ExecuteScript(textReader, 300);
		}
	}

	internal static Version GetRestoredDatabaseVersion()
	{
		try
		{
			using StreamReader streamReader = GetFullSchemaStreamReader("Template\\sql\\appmngextgu.sql");
			string text = streamReader.ReadLine();
			text = text.Trim('-', ' ');
			ULS.SendTraceTag(5771927u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Got restored app management database version: {0} from file {1} ", (text == null) ? "null" : text, "Template\\sql\\appmngextgu.sql");
			return new Version(text);
		}
		catch (Exception innerEx)
		{
			throw new SPException("Failed to extract the schema version from appmngextgu.sql backcompat sql script", innerEx);
		}
	}

	internal static StreamReader GetFullSchemaStreamReader(string filePath)
	{
		string currentGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath(filePath);
		return new StreamReader(currentGenericSetupPath);
	}
}
