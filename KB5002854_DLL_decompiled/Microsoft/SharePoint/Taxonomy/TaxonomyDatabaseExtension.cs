using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.Upgrade;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Taxonomy;

public sealed class TaxonomyDatabaseExtension : SPContentDatabaseExtension
{
	private const int DefaultGroupsPerPartition = 1000;

	private const int DefaultTermSetsPerPartition = 1000;

	private const int DefaultTermsPerPartition = 200000;

	private const int DefaultLabelsPerPartition = 1000000;

	private const int DefaultPropertiesPerPartition = 1000000;

	internal const int DefaultScriptCommandTimeout = 300;

	public override Type MainSequenceType => typeof(TaxonomyDatabaseExtensionSequence);

	public override Version RestoredDatabaseVersion => new Version(16, 0, 6, 0);

	public override IEnumerable<SqlSchema> SchemasForVersion => (IEnumerable<SqlSchema>)(object)new SqlSchema[0];

	public override string SiteDeletionStoredProcedureName => null;

	public override string SiteSubscriptionDeletionStoredProcedureName => "[tax].[proc_ECM_ClearPartitionData]";

	internal static string SqlScriptFilePath => Path.Combine(MetadataWebServiceDatabase.SqlScriptFolder, "TaxonomyExtension.sql");

	public override IEnumerable<SPContentDatabaseTestResult> ValidatePreMount(SPContentDatabase database, SPLog log)
	{
		return (IEnumerable<SPContentDatabaseTestResult>)(object)new SPContentDatabaseTestResult[0];
	}

	public override void ProvisionLatestSchema(SPContentDatabase database)
	{
		ULS.SendTraceTag(7135708u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "TaxonomyDatabaseExtension.ProvisionLatestSchema called");
		ProvisionSchema(database);
		TaxonomyDatabaseAdapter adapterForContentDatabase = TaxonomyDatabaseMapperBase.GetAdapterForContentDatabase(database);
		SetDefaultQuotaValues(adapterForContentDatabase);
	}

	public override void ProvisionRestoredDatabaseCompatibleSchema(SPContentDatabase database)
	{
		ULS.SendTraceTag(7135709u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "TaxonomyDatabaseExtension.ProvisionRestoredDatabaseCompatibleSchema called");
		ProvisionSchema(database);
		TaxonomyDatabaseAdapter adapterForContentDatabase = TaxonomyDatabaseMapperBase.GetAdapterForContentDatabase(database);
		SetDefaultQuotaValues(adapterForContentDatabase);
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

	public override void PreSiteDelete(Guid siteId, Guid databaseId, Guid webAppId, bool gradualDelete, bool deleteForMigration)
	{
	}

	public override void PreDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId, SPDatabaseMigrationOptions migrationOptions)
	{
	}

	public override void PostDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId)
	{
	}

	private static void ProvisionSchema(SPContentDatabase database)
	{
		ULS.SendTraceTag(7135710u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "TaxonomyDatabaseExtension.ProvisionSchema() called");
		TaxonomyDatabaseAdapter adapterForContentDatabase = TaxonomyDatabaseMapperBase.GetAdapterForContentDatabase(database);
		using (TaxonomyTransactionalSqlSession taxonomyTransactionalSqlSession = adapterForContentDatabase.CreateTransactionalSqlSession(TaxonomyDatabaseConnectionType.ReadCommitted))
		{
			ProvisionSchema(adapterForContentDatabase, (ISqlSession)(object)taxonomyTransactionalSqlSession);
			taxonomyTransactionalSqlSession.CommitTransaction();
		}
		ULS.SendTraceTag(7135711u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "TaxonomyDatabaseExtension.ProvisionSchema() completed successfully");
	}

	internal static void ProvisionSchema(TaxonomyDatabaseAdapter databaseAdapter, ISqlSession sqlSession)
	{
		sqlSession.ExecuteScript(SqlScriptFilePath, 300);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = databaseAdapter.GetScopedProcedureName("proc_ECM_SetServiceSettings");
		sqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier);
		sqlCommand.Parameters["@PartitionId"].Value = Guid.Empty;
		int defaultCacheCheckInterval = PartitionSettings.DefaultCacheCheckInterval;
		int defaultCacheChannelSize = PartitionSettings.DefaultCacheChannelSize;
		sqlCommand.Parameters.AddWithValue("@Settings", HttpUtility.HtmlEncode(PartitionSettings.GenerateServiceSettingsXml(Guid.NewGuid(), "", isSyndicationErrorReportEnabled: false, defaultCacheCheckInterval, defaultCacheChannelSize, isSearchNotified: false, null)));
		sqlSession.ExecuteNonQuery(sqlCommand);
	}

	internal static void SetDefaultQuotaValues(TaxonomyDatabaseAdapter databaseAdapter)
	{
		ULS.SendTraceTag(7354328u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Enabling partition quota defaults.");
		databaseAdapter.EnableAndUpdatePartitionQuota(1000, 1000, 200000, 1000000, 1000000);
	}
}
