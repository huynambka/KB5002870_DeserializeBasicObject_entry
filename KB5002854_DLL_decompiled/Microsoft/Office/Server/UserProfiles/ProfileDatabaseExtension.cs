using System;
using System.Collections.Generic;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.Office.Server.UserProfiles;

public sealed class ProfileDatabaseExtension : SPContentDatabaseExtension
{
	internal const string SchemaName = "upa";

	public override Type MainSequenceType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override Version RestoredDatabaseVersion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override IEnumerable<SqlSchema> SchemasForVersion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string SiteDeletionStoredProcedureName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string SiteSubscriptionDeletionStoredProcedureName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string SqlScriptFilePath
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override IEnumerable<SPContentDatabaseTestResult> ValidatePreMount(SPContentDatabase database, SPLog log)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void ProvisionLatestSchema(SPContentDatabase database)
	{
	}

	public override void ProvisionRestoredDatabaseCompatibleSchema(SPContentDatabase database)
	{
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

	internal static void ProvisionSchema(SPContentDatabase database)
	{
	}
}
