using System;
using System.Collections.Generic;
using System.Security.Principal;
using Microsoft.Office.SecureStoreService.Server.Upgrade;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.Office.SecureStoreService.Server;

public sealed class SecureStoreServiceDatabaseExtension : SPContentDatabaseExtension
{
	private const string SprocNameDeleteAllDataForPartition = "sss.proc_sss_DeleteAllDataForPartition";

	public override Type MainSequenceType => typeof(SecureStoreServiceExtensionSequence);

	public override Version RestoredDatabaseVersion => new Version(16, 0, 1, 0);

	public override IEnumerable<SqlSchema> SchemasForVersion => new List<SqlSchema>();

	public override string SiteDeletionStoredProcedureName => string.Empty;

	public override string SiteSubscriptionDeletionStoredProcedureName => "sss.proc_sss_DeleteAllDataForPartition";

	public override IEnumerable<SPContentDatabaseTestResult> ValidatePreMount(SPContentDatabase database, SPLog log)
	{
		return new List<SPContentDatabaseTestResult>();
	}

	public override void ProvisionLatestSchema(SPContentDatabase database)
	{
		ProvisionLatestSchemaInternal(database);
	}

	public override void ProvisionRestoredDatabaseCompatibleSchema(SPContentDatabase database)
	{
		ProvisionLatestSchemaInternal(database);
	}

	public override void PreDatabaseDelete(SPContentDatabase database)
	{
	}

	public override void PostDatabaseMount(SPContentDatabase database)
	{
		GrantAccess(database);
	}

	public override void PostDatabaseCreate(SPContentDatabase database)
	{
		GrantAccess(database);
	}

	public override void PreDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId, SPDatabaseMigrationOptions migrationOptions)
	{
	}

	public override void PostDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId)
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

	internal static void ProvisionLatestSchemaInternal(SPContentDatabase database)
	{
		ULS.SendTraceTag(6160645u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Provision latest secure store service database extension schema for database {0}", ((SPPersistedObject)database).Name);
		SqlSession sqlSession = new SqlSession(((SPDatabase)database).DatabaseConnectionString, SPFeatureId.SPDatabase_SecureStore);
		sqlSession.ExecuteScript(SPUtility.GetCurrentGenericSetupPath("Template\\sql\\SecureStoreContentDb.sql"));
	}

	internal static void ProvisionStartSchema(SPContentDatabase database)
	{
		ULS.SendTraceTag(6603329u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Provision start secure store service database extension schema for database {0}", ((SPPersistedObject)database).Name);
		SqlSession sqlSession = new SqlSession(((SPDatabase)database).DatabaseConnectionString, SPFeatureId.SPDatabase_SecureStore);
		sqlSession.ExecuteScript(SPUtility.GetCurrentGenericSetupPath("Template\\sql\\SecureStoreContentDbStart.sql"));
	}

	internal static void ProvisionStartSchemaUnpartitioned(SPContentDatabase database)
	{
		ULS.SendTraceTag(6603330u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Provision start secure store service database extension unpartitioned schema for database {0}", ((SPPersistedObject)database).Name);
		SqlSession sqlSession = new SqlSession(((SPDatabase)database).DatabaseConnectionString, SPFeatureId.SPDatabase_SecureStore);
		sqlSession.ExecuteScript(SPUtility.GetCurrentGenericSetupPath("Template\\sql\\SecureStoreContentDbStartU.sql"));
	}

	internal static void ProvisionUpdateSchema(SPContentDatabase database)
	{
		ULS.SendTraceTag(25191427u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Provision updated secure store service database extension schema for database {0}", ((SPPersistedObject)database).Name);
		SqlSession sqlSession = new SqlSession(((SPDatabase)database).DatabaseConnectionString, SPFeatureId.SPDatabase_SecureStore);
		sqlSession.ExecuteScript(SPUtility.GetCurrentGenericSetupPath("Template\\sql\\SecureStoreContentDbUpdate.sql"));
	}

	private void GrantAccess(SPContentDatabase database)
	{
		if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(6645121u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Found no local farm when granting access on database {0}", ((SPPersistedObject)database).Name);
			return;
		}
		SecureStoreService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SecureStoreService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(6645122u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Found no secure store serivce when granting access on database {0}", ((SPPersistedObject)database).Name);
			return;
		}
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications)
		{
			SecureStoreServiceApplication secureStoreServiceApplication = item as SecureStoreServiceApplication;
			if ((SPPersistedObject)(object)secureStoreServiceApplication != (SPPersistedObject)null && secureStoreServiceApplication.DatabaseProvider is SSContentDatabaseProvider sSContentDatabaseProvider)
			{
				SecurityIdentifier securityIdentifier = ((SPIisWebServiceApplication)secureStoreServiceApplication).ApplicationPool.GetSecurityIdentifier();
				NTAccount nTAccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
				sSContentDatabaseProvider.GrantAccess(nTAccount.Value, database);
			}
		}
	}
}
