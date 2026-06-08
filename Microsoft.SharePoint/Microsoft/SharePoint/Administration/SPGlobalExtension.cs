using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008F8 RID: 2296
	internal class SPGlobalExtension : SPContentDatabaseExtension
	{
		// Token: 0x17001AAA RID: 6826
		// (get) Token: 0x06005F06 RID: 24326 RVA: 0x002D4375 File Offset: 0x002D2575
		public override Type MainSequenceType
		{
			get
			{
				return typeof(SPGlobalExtensionUpgradeSequence);
			}
		}

		// Token: 0x17001AAB RID: 6827
		// (get) Token: 0x06005F07 RID: 24327 RVA: 0x002D4381 File Offset: 0x002D2581
		public override string SiteDeletionStoredProcedureName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001AAC RID: 6828
		// (get) Token: 0x06005F08 RID: 24328 RVA: 0x002D4384 File Offset: 0x002D2584
		public override Version RestoredDatabaseVersion
		{
			get
			{
				return new Version(16, 0, 4, 0);
			}
		}

		// Token: 0x17001AAD RID: 6829
		// (get) Token: 0x06005F09 RID: 24329 RVA: 0x002D4390 File Offset: 0x002D2590
		public override IEnumerable<SqlSchema> SchemasForVersion
		{
			get
			{
				return new List<SqlSchema> { SPGlobalExtensionSchema.BuildSchemaLatest(null) };
			}
		}

		// Token: 0x06005F0A RID: 24330 RVA: 0x002D43B0 File Offset: 0x002D25B0
		public override IEnumerable<SPContentDatabaseTestResult> ValidatePreMount(SPContentDatabase database, SPLog log)
		{
			return new List<SPContentDatabaseTestResult>();
		}

		// Token: 0x06005F0B RID: 24331 RVA: 0x002D43B7 File Offset: 0x002D25B7
		public override void ProvisionLatestSchema(SPContentDatabase database)
		{
			SPGlobalExtension.ProvisionSchema(database);
		}

		// Token: 0x06005F0C RID: 24332 RVA: 0x002D43BF File Offset: 0x002D25BF
		public override void ProvisionRestoredDatabaseCompatibleSchema(SPContentDatabase database)
		{
			SPGlobalExtension.ProvisionSchema(database);
		}

		// Token: 0x06005F0D RID: 24333 RVA: 0x002D43C7 File Offset: 0x002D25C7
		public override void PreDatabaseDelete(SPContentDatabase database)
		{
		}

		// Token: 0x06005F0E RID: 24334 RVA: 0x002D43C9 File Offset: 0x002D25C9
		public override void PostDatabaseMount(SPContentDatabase database)
		{
		}

		// Token: 0x06005F0F RID: 24335 RVA: 0x002D43CB File Offset: 0x002D25CB
		public override void PostDatabaseCreate(SPContentDatabase database)
		{
		}

		// Token: 0x06005F10 RID: 24336 RVA: 0x002D43CD File Offset: 0x002D25CD
		public override void PostSiteRestore(SPSite site)
		{
		}

		// Token: 0x06005F11 RID: 24337 RVA: 0x002D43CF File Offset: 0x002D25CF
		public override void PreSiteDelete(Guid siteId, Guid databaseId, Guid webAppId, bool gradualDelete, bool deleteForMigration)
		{
		}

		// Token: 0x06005F12 RID: 24338 RVA: 0x002D43D1 File Offset: 0x002D25D1
		public override void PreSiteCopy(Guid originalSiteId)
		{
		}

		// Token: 0x06005F13 RID: 24339 RVA: 0x002D43D3 File Offset: 0x002D25D3
		public override void PostSiteCopy(Guid originalSiteId, Guid newSiteId, SPContentDatabaseExtension.PostOperationResult result)
		{
		}

		// Token: 0x06005F14 RID: 24340 RVA: 0x002D43D5 File Offset: 0x002D25D5
		public override void PreSiteMove(Guid originalSiteId)
		{
		}

		// Token: 0x06005F15 RID: 24341 RVA: 0x002D43D7 File Offset: 0x002D25D7
		public override void PostSiteMove(Guid originalSiteId, Guid siteId, SPContentDatabaseExtension.PostOperationResult result)
		{
		}

		// Token: 0x06005F16 RID: 24342 RVA: 0x002D43D9 File Offset: 0x002D25D9
		public override void PreDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId, SPDatabaseMigrationOptions migrationOptions)
		{
		}

		// Token: 0x06005F17 RID: 24343 RVA: 0x002D43DB File Offset: 0x002D25DB
		public override void PostDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId)
		{
		}

		// Token: 0x06005F18 RID: 24344 RVA: 0x002D43E0 File Offset: 0x002D25E0
		private static void ProvisionSchema(SPContentDatabase database)
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (StreamWriter streamWriter = new StreamWriter(memoryStream, Encoding.UTF8))
				{
					SPGlobalExtensionSchema.BuildSchemaLatest(streamWriter);
					streamWriter.Flush();
					memoryStream.Position = 0L;
					using (TextReader textReader = new StreamReader(memoryStream))
					{
						database.SqlSession.ExecuteScript(textReader, 300);
					}
				}
			}
		}
	}
}
