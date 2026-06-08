using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Upgrade;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.BusinessData.SharedService;

public sealed class BdcDatabaseExtension : SPContentDatabaseExtension
{
	public const string BdcDatabaseExtensionSchema = "bcs";

	private const string SqlScript = "Template\\sql\\BcsInContentDb.sql";

	private const string StoredProcedureName_CleanData = "proc_ar_CleanData";

	private const string StoredProcedureName_DeleteDataBySiteSubscriptionId = "proc_ar_DeleteDataBySiteSubscriptionId";

	public override Type MainSequenceType => typeof(BdcDatabaseExtensionUpgradeSequence);

	public override Version RestoredDatabaseVersion => new Version(16, 0, 1, 0);

	public override IEnumerable<SqlSchema> SchemasForVersion => new List<SqlSchema>();

	public override string SiteDeletionStoredProcedureName => null;

	public override string SiteSubscriptionDeletionStoredProcedureName => string.Format(CultureInfo.InvariantCulture, "[{0}].{1}", new object[2] { "bcs", "proc_ar_DeleteDataBySiteSubscriptionId" });

	public static bool IsExtensionEnabled()
	{
		return IsExtensionEnabled(Guid.Empty);
	}

	public static bool IsExtensionEnabled(Guid tenantId)
	{
		return SPGlobal.IsSPO;
	}

	public static void CleanData(SPContentDatabase database)
	{
		if (!(database != null))
		{
			return;
		}
		string s = string.Format(CultureInfo.InvariantCulture, "EXEC [{0}].{1}", new object[2] { "bcs", "proc_ar_CleanData" });
		ULS.SendTraceTag(5570979u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleting BDC data for the application from Content Database " + database.Name);
		byte[] bytes = Encoding.ASCII.GetBytes(s);
		using MemoryStream stream = new MemoryStream(bytes);
		using TextReader textReader = new StreamReader(stream);
		database.SqlSession.ExecuteScript(textReader, 300);
	}

	public static bool IsExtensionSchemaProvisioned(SPContentDatabase database)
	{
		if (database == null)
		{
			return false;
		}
		try
		{
			return database.TableExists("[bcs].[AR_MetadataObject]");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5805762u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Cannot check BDC extension for Content Database {0}.\nException message:\n{1}", database.Name, ex.Message);
			return false;
		}
	}

	private static bool IsExtensionRegistered()
	{
		SPWebService contentService = SPWebService.ContentService;
		if (contentService == null)
		{
			return false;
		}
		SPContentDatabaseExtensionTypeCollection registeredDatabaseExtensionTypes = contentService.RegisteredDatabaseExtensionTypes;
		if (registeredDatabaseExtensionTypes == null || !registeredDatabaseExtensionTypes.Where((Type t) => t == typeof(BdcDatabaseExtension)).Any())
		{
			return false;
		}
		return true;
	}

	internal static void EnsureRolePermissionsOnContentDatabase(SPContentDatabase database)
	{
		if (database == null)
		{
			ULS.SendTraceTag(6845509u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The target database is null; cannot check permissions.");
			return;
		}
		string cmdText = "\r\nSELECT [permission_name] FROM sys.database_permissions p\r\nINNER JOIN sys.all_objects o ON p.major_id = o.[object_id]\r\nINNER JOIN sys.schemas s ON o.schema_id = s.schema_id\r\nINNER JOIN sys.database_principals dp \r\n  ON p.grantee_principal_id = dp.principal_id \r\n  AND o.[name] = 'AR_MetadataObject'\r\n  AND s.name = 'bcs'\r\n  AND dp.[name] = 'SPDataAccess' ";
		using SqlCommand command = new SqlCommand(cmdText);
		using SqlDataReader sqlDataReader = database.SqlSession.ExecuteReader(command);
		if (!sqlDataReader.HasRows)
		{
			ULS.SendTraceTag(6845510u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Will add permissions to objects with BCS schema on database " + database.Name);
			BdcDatabaseRoleManager.AddBdcRolesToDatabase(database.SqlSession, isForMinDb: true);
			ULS.SendTraceTag(6845511u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Added permissions to objects with BCS schema on database " + database.Name);
		}
	}

	private static void GrantAccessOnContentDatabase(SPContentDatabase database)
	{
		try
		{
			if (database != null && IsExtensionRegistered())
			{
				EnsureRolePermissionsOnContentDatabase(database);
				BdcService.GrantApplicationPoolAccess(database);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6358236u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Got exception when grant access to database " + database.Name + ": " + ex);
		}
	}

	public override IEnumerable<SPContentDatabaseTestResult> ValidatePreMount(SPContentDatabase database, SPLog log)
	{
		return new List<SPContentDatabaseTestResult>();
	}

	public override void ProvisionLatestSchema(SPContentDatabase database)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "Provisioning BDC extension schema on database {0}, server {1}", new object[2] { database.DisplayName, database.Server });
		ULS.SendTraceTag(5571008u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, text);
		using (new SPMonitoredScope(text))
		{
			if (!IsExtensionSchemaProvisioned(database))
			{
				string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\sql\\BcsInContentDb.sql", 15);
				database.SqlSession.ExecuteScript(versionedGenericSetupPath);
			}
			else
			{
				string output = string.Format(CultureInfo.InvariantCulture, "BDC extension schema have already been provisioned on database {0}, server {1}", new object[2] { database.DisplayName, database.Server });
				ULS.SendTraceTag(5571009u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, output);
			}
			EnsureRolePermissionsOnContentDatabase(database);
		}
	}

	public override void ProvisionRestoredDatabaseCompatibleSchema(SPContentDatabase database)
	{
		ULS.SendTraceTag(5779809u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ProvisionRestoredDatabaseCompatibleSchema for BDC extension");
		ProvisionLatestSchema(database);
	}

	public override void PreDatabaseDelete(SPContentDatabase database)
	{
	}

	public override void PostDatabaseMount(SPContentDatabase database)
	{
		GrantAccessOnContentDatabase(database);
	}

	public override void PostDatabaseCreate(SPContentDatabase database)
	{
		GrantAccessOnContentDatabase(database);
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

	public override void PreSiteDelete(Guid siteId, Guid databaseId, Guid webAppId, bool gradualDelete, bool deleteForMigration)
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
}
