using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration;

internal class SPGlobalExtension : SPContentDatabaseExtension
{
	public override Type MainSequenceType => typeof(SPGlobalExtensionUpgradeSequence);

	public override string SiteDeletionStoredProcedureName => null;

	public override Version RestoredDatabaseVersion => new Version(16, 0, 4, 0);

	public override IEnumerable<SqlSchema> SchemasForVersion
	{
		get
		{
			List<SqlSchema> list = new List<SqlSchema>();
			list.Add(SPGlobalExtensionSchema.BuildSchemaLatest(null));
			return list;
		}
	}

	public override IEnumerable<SPContentDatabaseTestResult> ValidatePreMount(SPContentDatabase database, SPLog log)
	{
		return new List<SPContentDatabaseTestResult>();
	}

	public override void ProvisionLatestSchema(SPContentDatabase database)
	{
		ProvisionSchema(database);
	}

	public override void ProvisionRestoredDatabaseCompatibleSchema(SPContentDatabase database)
	{
		ProvisionSchema(database);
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

	public override void PostSiteMove(Guid originalSiteId, Guid siteId, PostOperationResult result)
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
		using MemoryStream memoryStream = new MemoryStream();
		using StreamWriter streamWriter = new StreamWriter(memoryStream, Encoding.UTF8);
		SPGlobalExtensionSchema.BuildSchemaLatest(streamWriter);
		streamWriter.Flush();
		memoryStream.Position = 0L;
		using TextReader textReader = new StreamReader(memoryStream);
		database.SqlSession.ExecuteScript(textReader, 300);
	}
}
