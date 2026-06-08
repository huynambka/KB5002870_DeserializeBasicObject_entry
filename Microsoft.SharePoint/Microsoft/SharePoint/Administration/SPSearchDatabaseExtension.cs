using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200062A RID: 1578
	public class SPSearchDatabaseExtension : SPContentDatabaseExtension
	{
		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x06003EAA RID: 16042 RVA: 0x001FE184 File Offset: 0x001FC384
		public override Type MainSequenceType
		{
			get
			{
				return typeof(SPSearchDatabaseSequence);
			}
		}

		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x06003EAB RID: 16043 RVA: 0x001FE190 File Offset: 0x001FC390
		public override string SiteDeletionStoredProcedureName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x06003EAC RID: 16044 RVA: 0x001FE193 File Offset: 0x001FC393
		public override Version RestoredDatabaseVersion
		{
			get
			{
				return new Version(16, 0, 1, 0);
			}
		}

		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x06003EAD RID: 16045 RVA: 0x001FE1A0 File Offset: 0x001FC3A0
		public override IEnumerable<SqlSchema> SchemasForVersion
		{
			get
			{
				return new List<SqlSchema> { SPSearchDatabaseSchema.SchemaLatest };
			}
		}

		// Token: 0x06003EAE RID: 16046 RVA: 0x001FE1BF File Offset: 0x001FC3BF
		public override IEnumerable<SPContentDatabaseTestResult> ValidatePreMount(SPContentDatabase database, SPLog log)
		{
			return new List<SPContentDatabaseTestResult>();
		}

		// Token: 0x06003EAF RID: 16047 RVA: 0x001FE1C6 File Offset: 0x001FC3C6
		public override void ProvisionLatestSchema(SPContentDatabase database)
		{
			SPSearchDatabaseExtension.ProvisionBaseSchema(database, "Template\\sql\\spsearch.sql");
		}

		// Token: 0x06003EB0 RID: 16048 RVA: 0x001FE1D3 File Offset: 0x001FC3D3
		public override void ProvisionRestoredDatabaseCompatibleSchema(SPContentDatabase database)
		{
			SPSearchDatabaseExtension.ProvisionBaseSchema(database, "Template\\sql\\spsearch.sql");
		}

		// Token: 0x06003EB1 RID: 16049 RVA: 0x001FE1E0 File Offset: 0x001FC3E0
		private static void ProvisionBaseSchema(SPContentDatabase database, string filePath)
		{
			using (SqlConnection sqlConnection = new SqlConnection(database.DatabaseConnectionString))
			{
				sqlConnection.Open();
				using (sqlConnection.CreateCommand())
				{
					SqlSession sessionForProvisioning = SPDatabaseServiceInstance.GetSessionForProvisioning(database.DatabaseConnectionString);
					using (StreamReader fullSchemaStreamReader = SPSearchDatabaseExtension.GetFullSchemaStreamReader(filePath))
					{
						sessionForProvisioning.ExecuteScript(fullSchemaStreamReader, 300);
					}
				}
			}
		}

		// Token: 0x06003EB2 RID: 16050 RVA: 0x001FE274 File Offset: 0x001FC474
		internal static StreamReader GetFullSchemaStreamReader(string filePath)
		{
			string currentGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath(filePath);
			return new StreamReader(currentGenericSetupPath);
		}

		// Token: 0x06003EB3 RID: 16051 RVA: 0x001FE28E File Offset: 0x001FC48E
		public override void PreDatabaseDelete(SPContentDatabase database)
		{
		}

		// Token: 0x06003EB4 RID: 16052 RVA: 0x001FE290 File Offset: 0x001FC490
		public override void PostDatabaseMount(SPContentDatabase database)
		{
		}

		// Token: 0x06003EB5 RID: 16053 RVA: 0x001FE292 File Offset: 0x001FC492
		public override void PostDatabaseCreate(SPContentDatabase database)
		{
		}

		// Token: 0x06003EB6 RID: 16054 RVA: 0x001FE294 File Offset: 0x001FC494
		public override void PostSiteRestore(SPSite site)
		{
		}

		// Token: 0x06003EB7 RID: 16055 RVA: 0x001FE296 File Offset: 0x001FC496
		public override void PreSiteDelete(Guid siteId, Guid databaseId, Guid webAppId, bool gradualDelete, bool deleteForMigration)
		{
		}

		// Token: 0x06003EB8 RID: 16056 RVA: 0x001FE298 File Offset: 0x001FC498
		public override void PreSiteCopy(Guid originalSiteId)
		{
		}

		// Token: 0x06003EB9 RID: 16057 RVA: 0x001FE29A File Offset: 0x001FC49A
		public override void PostSiteCopy(Guid originalSiteId, Guid newSiteId, SPContentDatabaseExtension.PostOperationResult result)
		{
		}

		// Token: 0x06003EBA RID: 16058 RVA: 0x001FE29C File Offset: 0x001FC49C
		public override void PreSiteMove(Guid originalSiteId)
		{
		}

		// Token: 0x06003EBB RID: 16059 RVA: 0x001FE29E File Offset: 0x001FC49E
		public override void PostSiteMove(Guid originalSiteId, Guid newSiteId, SPContentDatabaseExtension.PostOperationResult result)
		{
		}

		// Token: 0x06003EBC RID: 16060 RVA: 0x001FE2A0 File Offset: 0x001FC4A0
		public override void PreDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId, SPDatabaseMigrationOptions migrationOptions)
		{
		}

		// Token: 0x06003EBD RID: 16061 RVA: 0x001FE2A2 File Offset: 0x001FC4A2
		public override void PostDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId)
		{
		}

		// Token: 0x06003EBE RID: 16062 RVA: 0x001FE2A4 File Offset: 0x001FC4A4
		public override void PostDatabaseSplitOnTarget(SPContentDatabase database)
		{
			int i = 3;
			using (SqlConnection sqlConnection = new SqlConnection(database.DatabaseConnectionString))
			{
				sqlConnection.Open();
				string text = string.Format(CultureInfo.InvariantCulture, "EXEC [{0}].{1};", new object[] { "spsearch", "proc_MSS_DeleteAllSPSearchData" });
				while (i > 0)
				{
					try
					{
						SqlCommand sqlCommand = new SqlCommand(text, sqlConnection);
						sqlCommand.ExecuteNonQuery();
						i = 0;
					}
					catch (Exception ex)
					{
						i--;
						ULS.SendTraceTag(23966805U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error executing [{0}].{1} (retry {2}) on content database [{3}]: {4}", new object[]
						{
							"spsearch",
							"proc_MSS_DeleteAllSPSearchData",
							i,
							database.Name,
							ex.ToString()
						});
					}
				}
			}
		}

		// Token: 0x04002706 RID: 9990
		public const string SchemaName = "spsearch";

		// Token: 0x04002707 RID: 9991
		private const string PostDatabaseSplitOnTargetStoredProcedureName = "proc_MSS_DeleteAllSPSearchData";
	}
}
