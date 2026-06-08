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

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003874 RID: 14452
	public sealed class BdcDatabaseExtension : SPContentDatabaseExtension
	{
		// Token: 0x060216D5 RID: 136917 RVA: 0x00BA193A File Offset: 0x00B9FB3A
		public static bool IsExtensionEnabled()
		{
			return BdcDatabaseExtension.IsExtensionEnabled(Guid.Empty);
		}

		// Token: 0x060216D6 RID: 136918 RVA: 0x00BA1946 File Offset: 0x00B9FB46
		public static bool IsExtensionEnabled(Guid tenantId)
		{
			return SPGlobal.IsSPO;
		}

		// Token: 0x060216D7 RID: 136919 RVA: 0x00BA1950 File Offset: 0x00B9FB50
		public static void CleanData(SPContentDatabase database)
		{
			if (database != null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "EXEC [{0}].{1}", new object[] { "bcs", "proc_ar_CleanData" });
				ULS.SendTraceTag(5570979U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleting BDC data for the application from Content Database " + database.Name);
				byte[] bytes = Encoding.ASCII.GetBytes(text);
				using (MemoryStream memoryStream = new MemoryStream(bytes))
				{
					using (TextReader textReader = new StreamReader(memoryStream))
					{
						database.SqlSession.ExecuteScript(textReader, 300);
					}
				}
			}
		}

		// Token: 0x060216D8 RID: 136920 RVA: 0x00BA1A18 File Offset: 0x00B9FC18
		public static bool IsExtensionSchemaProvisioned(SPContentDatabase database)
		{
			if (database == null)
			{
				return false;
			}
			bool flag;
			try
			{
				flag = database.TableExists("[bcs].[AR_MetadataObject]");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5805762U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Cannot check BDC extension for Content Database {0}.\nException message:\n{1}", new object[] { database.Name, ex.Message });
				flag = false;
			}
			return flag;
		}

		// Token: 0x060216D9 RID: 136921 RVA: 0x00BA1A98 File Offset: 0x00B9FC98
		private static bool IsExtensionRegistered()
		{
			SPWebService contentService = SPWebService.ContentService;
			if (contentService == null)
			{
				return false;
			}
			SPContentDatabaseExtensionTypeCollection registeredDatabaseExtensionTypes = contentService.RegisteredDatabaseExtensionTypes;
			if (registeredDatabaseExtensionTypes != null)
			{
				if (registeredDatabaseExtensionTypes.Where<Type>((Type t) => t == typeof(BdcDatabaseExtension)).Any<Type>())
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060216DA RID: 136922 RVA: 0x00BA1AF0 File Offset: 0x00B9FCF0
		internal static void EnsureRolePermissionsOnContentDatabase(SPContentDatabase database)
		{
			if (database == null)
			{
				ULS.SendTraceTag(6845509U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The target database is null; cannot check permissions.");
				return;
			}
			string text = "\r\nSELECT [permission_name] FROM sys.database_permissions p\r\nINNER JOIN sys.all_objects o ON p.major_id = o.[object_id]\r\nINNER JOIN sys.schemas s ON o.schema_id = s.schema_id\r\nINNER JOIN sys.database_principals dp \r\n  ON p.grantee_principal_id = dp.principal_id \r\n  AND o.[name] = 'AR_MetadataObject'\r\n  AND s.name = 'bcs'\r\n  AND dp.[name] = 'SPDataAccess' ";
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				using (SqlDataReader sqlDataReader = database.SqlSession.ExecuteReader(sqlCommand))
				{
					if (!sqlDataReader.HasRows)
					{
						ULS.SendTraceTag(6845510U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Will add permissions to objects with BCS schema on database " + database.Name);
						BdcDatabaseRoleManager.AddBdcRolesToDatabase(database.SqlSession, true);
						ULS.SendTraceTag(6845511U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Added permissions to objects with BCS schema on database " + database.Name);
					}
				}
			}
		}

		// Token: 0x060216DB RID: 136923 RVA: 0x00BA1BC4 File Offset: 0x00B9FDC4
		private static void GrantAccessOnContentDatabase(SPContentDatabase database)
		{
			try
			{
				if (database != null && BdcDatabaseExtension.IsExtensionRegistered())
				{
					BdcDatabaseExtension.EnsureRolePermissionsOnContentDatabase(database);
					BdcService.GrantApplicationPoolAccess(database);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6358236U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Concat(new object[] { "Got exception when grant access to database ", database.Name, ": ", ex }));
			}
		}

		// Token: 0x1700A878 RID: 43128
		// (get) Token: 0x060216DC RID: 136924 RVA: 0x00BA1C40 File Offset: 0x00B9FE40
		public override Type MainSequenceType
		{
			get
			{
				return typeof(BdcDatabaseExtensionUpgradeSequence);
			}
		}

		// Token: 0x1700A879 RID: 43129
		// (get) Token: 0x060216DD RID: 136925 RVA: 0x00BA1C4C File Offset: 0x00B9FE4C
		public override Version RestoredDatabaseVersion
		{
			get
			{
				return new Version(16, 0, 1, 0);
			}
		}

		// Token: 0x1700A87A RID: 43130
		// (get) Token: 0x060216DE RID: 136926 RVA: 0x00BA1C58 File Offset: 0x00B9FE58
		public override IEnumerable<SqlSchema> SchemasForVersion
		{
			get
			{
				return new List<SqlSchema>();
			}
		}

		// Token: 0x1700A87B RID: 43131
		// (get) Token: 0x060216DF RID: 136927 RVA: 0x00BA1C5F File Offset: 0x00B9FE5F
		public override string SiteDeletionStoredProcedureName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700A87C RID: 43132
		// (get) Token: 0x060216E0 RID: 136928 RVA: 0x00BA1C64 File Offset: 0x00B9FE64
		public override string SiteSubscriptionDeletionStoredProcedureName
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "[{0}].{1}", new object[] { "bcs", "proc_ar_DeleteDataBySiteSubscriptionId" });
			}
		}

		// Token: 0x060216E1 RID: 136929 RVA: 0x00BA1C98 File Offset: 0x00B9FE98
		public override IEnumerable<SPContentDatabaseTestResult> ValidatePreMount(SPContentDatabase database, SPLog log)
		{
			return new List<SPContentDatabaseTestResult>();
		}

		// Token: 0x060216E2 RID: 136930 RVA: 0x00BA1CA0 File Offset: 0x00B9FEA0
		public override void ProvisionLatestSchema(SPContentDatabase database)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Provisioning BDC extension schema on database {0}, server {1}", new object[] { database.DisplayName, database.Server });
			ULS.SendTraceTag(5571008U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, text);
			using (new SPMonitoredScope(text))
			{
				if (!BdcDatabaseExtension.IsExtensionSchemaProvisioned(database))
				{
					string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\sql\\BcsInContentDb.sql", 15);
					database.SqlSession.ExecuteScript(versionedGenericSetupPath);
				}
				else
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "BDC extension schema have already been provisioned on database {0}, server {1}", new object[] { database.DisplayName, database.Server });
					ULS.SendTraceTag(5571009U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, text2);
				}
				BdcDatabaseExtension.EnsureRolePermissionsOnContentDatabase(database);
			}
		}

		// Token: 0x060216E3 RID: 136931 RVA: 0x00BA1D78 File Offset: 0x00B9FF78
		public override void ProvisionRestoredDatabaseCompatibleSchema(SPContentDatabase database)
		{
			ULS.SendTraceTag(5779809U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ProvisionRestoredDatabaseCompatibleSchema for BDC extension");
			this.ProvisionLatestSchema(database);
		}

		// Token: 0x060216E4 RID: 136932 RVA: 0x00BA1D97 File Offset: 0x00B9FF97
		public override void PreDatabaseDelete(SPContentDatabase database)
		{
		}

		// Token: 0x060216E5 RID: 136933 RVA: 0x00BA1D99 File Offset: 0x00B9FF99
		public override void PostDatabaseMount(SPContentDatabase database)
		{
			BdcDatabaseExtension.GrantAccessOnContentDatabase(database);
		}

		// Token: 0x060216E6 RID: 136934 RVA: 0x00BA1DA1 File Offset: 0x00B9FFA1
		public override void PostDatabaseCreate(SPContentDatabase database)
		{
			BdcDatabaseExtension.GrantAccessOnContentDatabase(database);
		}

		// Token: 0x060216E7 RID: 136935 RVA: 0x00BA1DA9 File Offset: 0x00B9FFA9
		public override void PostSiteRestore(SPSite site)
		{
		}

		// Token: 0x060216E8 RID: 136936 RVA: 0x00BA1DAB File Offset: 0x00B9FFAB
		public override void PreSiteCopy(Guid originalSiteId)
		{
		}

		// Token: 0x060216E9 RID: 136937 RVA: 0x00BA1DAD File Offset: 0x00B9FFAD
		public override void PostSiteCopy(Guid originalSiteId, Guid newSiteId, SPContentDatabaseExtension.PostOperationResult result)
		{
		}

		// Token: 0x060216EA RID: 136938 RVA: 0x00BA1DAF File Offset: 0x00B9FFAF
		public override void PreSiteDelete(Guid siteId, Guid databaseId, Guid webAppId, bool gradualDelete, bool deleteForMigration)
		{
		}

		// Token: 0x060216EB RID: 136939 RVA: 0x00BA1DB1 File Offset: 0x00B9FFB1
		public override void PreSiteMove(Guid originalSiteId)
		{
		}

		// Token: 0x060216EC RID: 136940 RVA: 0x00BA1DB3 File Offset: 0x00B9FFB3
		public override void PostSiteMove(Guid originalSiteId, Guid newSiteId, SPContentDatabaseExtension.PostOperationResult result)
		{
		}

		// Token: 0x060216ED RID: 136941 RVA: 0x00BA1DB5 File Offset: 0x00B9FFB5
		public override void PreDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId, SPDatabaseMigrationOptions migrationOptions)
		{
		}

		// Token: 0x060216EE RID: 136942 RVA: 0x00BA1DB7 File Offset: 0x00B9FFB7
		public override void PostDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId)
		{
		}

		// Token: 0x0401AFF9 RID: 110585
		public const string BdcDatabaseExtensionSchema = "bcs";

		// Token: 0x0401AFFA RID: 110586
		private const string SqlScript = "Template\\sql\\BcsInContentDb.sql";

		// Token: 0x0401AFFB RID: 110587
		private const string StoredProcedureName_CleanData = "proc_ar_CleanData";

		// Token: 0x0401AFFC RID: 110588
		private const string StoredProcedureName_DeleteDataBySiteSubscriptionId = "proc_ar_DeleteDataBySiteSubscriptionId";
	}
}
