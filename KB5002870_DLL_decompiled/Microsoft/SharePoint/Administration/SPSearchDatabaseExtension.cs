using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration;

public class SPSearchDatabaseExtension : SPContentDatabaseExtension
{
	public const string SchemaName = "spsearch";

	private const string PostDatabaseSplitOnTargetStoredProcedureName = "proc_MSS_DeleteAllSPSearchData";

	public override Type MainSequenceType => typeof(SPSearchDatabaseSequence);

	public override string SiteDeletionStoredProcedureName => null;

	public override Version RestoredDatabaseVersion => new Version(16, 0, 1, 0);

	public override IEnumerable<SqlSchema> SchemasForVersion
	{
		get
		{
			List<SqlSchema> list = new List<SqlSchema>();
			list.Add(SPSearchDatabaseSchema.SchemaLatest);
			return list;
		}
	}

	public override IEnumerable<SPContentDatabaseTestResult> ValidatePreMount(SPContentDatabase database, SPLog log)
	{
		return new List<SPContentDatabaseTestResult>();
	}

	public override void ProvisionLatestSchema(SPContentDatabase database)
	{
		ProvisionBaseSchema(database, "Template\\sql\\spsearch.sql");
	}

	public override void ProvisionRestoredDatabaseCompatibleSchema(SPContentDatabase database)
	{
		ProvisionBaseSchema(database, "Template\\sql\\spsearch.sql");
	}

	private static void ProvisionBaseSchema(SPContentDatabase database, string filePath)
	{
		using SqlConnection sqlConnection = new SqlConnection(database.DatabaseConnectionString);
		sqlConnection.Open();
		using (sqlConnection.CreateCommand())
		{
			SqlSession sessionForProvisioning = SPDatabaseServiceInstance.GetSessionForProvisioning(database.DatabaseConnectionString);
			using StreamReader textReader = GetFullSchemaStreamReader(filePath);
			sessionForProvisioning.ExecuteScript(textReader, 300);
		}
	}

	internal static StreamReader GetFullSchemaStreamReader(string filePath)
	{
		string currentGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath(filePath);
		return new StreamReader(currentGenericSetupPath);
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

	public override void PreSiteDelete(Guid siteId, Guid databaseId, Guid webAppId, bool gradualDelete, bool deleteForMigration)
	{
	}

	public override void PreSiteCopy(Guid originalSiteId)
	{
	}

	public override void PostSiteCopy(Guid originalSiteId, Guid newSiteId, PostOperationResult result)
	{
	}

	public override void PreSiteMove(Guid originalSiteId)
	{
	}

	public override void PostSiteMove(Guid originalSiteId, Guid newSiteId, PostOperationResult result)
	{
	}

	public override void PreDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId, SPDatabaseMigrationOptions migrationOptions)
	{
	}

	public override void PostDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId)
	{
	}

	public override void PostDatabaseSplitOnTarget(SPContentDatabase database)
	{
		int num = 3;
		using SqlConnection sqlConnection = new SqlConnection(database.DatabaseConnectionString);
		sqlConnection.Open();
		string cmdText = string.Format(CultureInfo.InvariantCulture, "EXEC [{0}].{1};", new object[2] { "spsearch", "proc_MSS_DeleteAllSPSearchData" });
		while (num > 0)
		{
			try
			{
				SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
				sqlCommand.ExecuteNonQuery();
				num = 0;
			}
			catch (Exception ex)
			{
				num--;
				ULS.SendTraceTag(23966805u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error executing [{0}].{1} (retry {2}) on content database [{3}]: {4}", "spsearch", "proc_MSS_DeleteAllSPSearchData", num, database.Name, ex.ToString());
			}
		}
	}
}
