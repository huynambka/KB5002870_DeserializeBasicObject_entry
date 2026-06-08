using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000626 RID: 1574
	internal class SPAppManagementExtension : SPContentDatabaseExtension
	{
		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x06003E6E RID: 15982 RVA: 0x001FD040 File Offset: 0x001FB240
		public override Type MainSequenceType
		{
			get
			{
				return typeof(SPAppManagementExtensionUpgradeSequence);
			}
		}

		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x06003E6F RID: 15983 RVA: 0x001FD04C File Offset: 0x001FB24C
		public override string SiteDeletionStoredProcedureName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x06003E70 RID: 15984 RVA: 0x001FD04F File Offset: 0x001FB24F
		public override string SiteSubscriptionDeletionStoredProcedureName
		{
			get
			{
				return string.Format("[{0}].proc_AM_DeleteSiteSubscriptionData", "am");
			}
		}

		// Token: 0x1700114A RID: 4426
		// (get) Token: 0x06003E71 RID: 15985 RVA: 0x001FD060 File Offset: 0x001FB260
		public override Version RestoredDatabaseVersion
		{
			get
			{
				return SPAppManagementExtension.GetRestoredDatabaseVersion();
			}
		}

		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x06003E72 RID: 15986 RVA: 0x001FD068 File Offset: 0x001FB268
		public override IEnumerable<SqlSchema> SchemasForVersion
		{
			get
			{
				return new List<SqlSchema> { SPAppManagementDatabaseExtensionSchema.BuildSchemaLatest() };
			}
		}

		// Token: 0x06003E73 RID: 15987 RVA: 0x001FD087 File Offset: 0x001FB287
		public override IEnumerable<SPContentDatabaseTestResult> ValidatePreMount(SPContentDatabase database, SPLog log)
		{
			return new List<SPContentDatabaseTestResult>();
		}

		// Token: 0x06003E74 RID: 15988 RVA: 0x001FD08E File Offset: 0x001FB28E
		public override void PreDatabaseDelete(SPContentDatabase database)
		{
		}

		// Token: 0x06003E75 RID: 15989 RVA: 0x001FD090 File Offset: 0x001FB290
		public override void PostDatabaseMount(SPContentDatabase database)
		{
		}

		// Token: 0x06003E76 RID: 15990 RVA: 0x001FD092 File Offset: 0x001FB292
		public override void PostDatabaseCreate(SPContentDatabase database)
		{
		}

		// Token: 0x06003E77 RID: 15991 RVA: 0x001FD094 File Offset: 0x001FB294
		public override void PostSiteRestore(SPSite site)
		{
		}

		// Token: 0x06003E78 RID: 15992 RVA: 0x001FD096 File Offset: 0x001FB296
		public override void PostSiteCopy(Guid originalSiteId, Guid newSiteId, SPContentDatabaseExtension.PostOperationResult result)
		{
		}

		// Token: 0x06003E79 RID: 15993 RVA: 0x001FD098 File Offset: 0x001FB298
		public override void PostSiteMove(Guid originalSiteId, Guid newSiteId, SPContentDatabaseExtension.PostOperationResult result)
		{
		}

		// Token: 0x06003E7A RID: 15994 RVA: 0x001FD09A File Offset: 0x001FB29A
		public override void PreSiteMove(Guid originalSiteId)
		{
		}

		// Token: 0x06003E7B RID: 15995 RVA: 0x001FD09C File Offset: 0x001FB29C
		public override void PreSiteDelete(Guid siteId, Guid databaseId, Guid webAppId, bool gradualDelete, bool deleteForMigration)
		{
		}

		// Token: 0x06003E7C RID: 15996 RVA: 0x001FD09E File Offset: 0x001FB29E
		public override void PreDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId, SPDatabaseMigrationOptions migrationOptions)
		{
		}

		// Token: 0x06003E7D RID: 15997 RVA: 0x001FD0A0 File Offset: 0x001FB2A0
		public override void PostDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId)
		{
		}

		// Token: 0x06003E7E RID: 15998 RVA: 0x001FD0A2 File Offset: 0x001FB2A2
		public override void PreSiteCopy(Guid originalSiteId)
		{
		}

		// Token: 0x06003E7F RID: 15999 RVA: 0x001FD0A4 File Offset: 0x001FB2A4
		public override void ProvisionLatestSchema(SPContentDatabase database)
		{
			SPAppManagementExtension.ProvisionBaseSchema(database, "Template\\sql\\appmngext.sql");
		}

		// Token: 0x06003E80 RID: 16000 RVA: 0x001FD0B1 File Offset: 0x001FB2B1
		public override void ProvisionRestoredDatabaseCompatibleSchema(SPContentDatabase database)
		{
			SPAppManagementExtension.ProvisionBaseSchema(database, "Template\\sql\\appmngextgu.sql");
		}

		// Token: 0x06003E81 RID: 16001 RVA: 0x001FD0C0 File Offset: 0x001FB2C0
		private static void ProvisionBaseSchema(SPContentDatabase database, string filePath)
		{
			ULS.SendTraceTag(5771926U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Preparing to provision app management extension schema in database with file: {0} in database: {1}", new object[]
			{
				(filePath == null) ? "null" : filePath,
				(database == null) ? "null" : database.Id.ToString()
			});
			using (SqlConnection sqlConnection = new SqlConnection(database.DatabaseConnectionString))
			{
				sqlConnection.Open();
				using (sqlConnection.CreateCommand())
				{
					SqlSession sessionForProvisioning = SPDatabaseServiceInstance.GetSessionForProvisioning(database.DatabaseConnectionString);
					using (StreamReader fullSchemaStreamReader = SPAppManagementExtension.GetFullSchemaStreamReader(filePath))
					{
						sessionForProvisioning.ExecuteScript(fullSchemaStreamReader, 300);
					}
				}
			}
		}

		// Token: 0x06003E82 RID: 16002 RVA: 0x001FD1AC File Offset: 0x001FB3AC
		internal static Version GetRestoredDatabaseVersion()
		{
			Version version;
			try
			{
				using (StreamReader fullSchemaStreamReader = SPAppManagementExtension.GetFullSchemaStreamReader("Template\\sql\\appmngextgu.sql"))
				{
					string text = fullSchemaStreamReader.ReadLine();
					text = text.Trim(new char[] { '-', ' ' });
					ULS.SendTraceTag(5771927U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Got restored app management database version: {0} from file {1} ", new object[]
					{
						(text == null) ? "null" : text,
						"Template\\sql\\appmngextgu.sql"
					});
					version = new Version(text);
				}
			}
			catch (Exception ex)
			{
				throw new SPException("Failed to extract the schema version from appmngextgu.sql backcompat sql script", ex);
			}
			return version;
		}

		// Token: 0x06003E83 RID: 16003 RVA: 0x001FD260 File Offset: 0x001FB460
		internal static StreamReader GetFullSchemaStreamReader(string filePath)
		{
			string currentGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath(filePath);
			return new StreamReader(currentGenericSetupPath);
		}

		// Token: 0x040026FE RID: 9982
		internal const string SchemaName = "am";

		// Token: 0x040026FF RID: 9983
		internal const string CreateBasicSchemaObjectSqlText = "IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = '{0}') EXEC('CREATE SCHEMA {0}')";
	}
}
