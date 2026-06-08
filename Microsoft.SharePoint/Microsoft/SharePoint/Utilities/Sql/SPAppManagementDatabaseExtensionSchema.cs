using System;
using System.Data;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x020034A7 RID: 13479
	[Serializable]
	internal class SPAppManagementDatabaseExtensionSchema : SqlSchema
	{
		// Token: 0x1700A206 RID: 41478
		// (get) Token: 0x0601F6D2 RID: 128722 RVA: 0x00ACE025 File Offset: 0x00ACC225
		internal override bool UseSchemaNameInTypeAndTvpDropScript
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601F6D3 RID: 128723 RVA: 0x00ACE028 File Offset: 0x00ACC228
		private static void ApplyUpgradeActions(SqlSchema schema, TextWriter tw)
		{
			if (tw != null)
			{
			}
		}

		// Token: 0x0601F6D4 RID: 128724 RVA: 0x00ACE030 File Offset: 0x00ACC230
		private static SPAppManagementDatabaseExtensionSchema BuildSchemaUpgraded()
		{
			SPAppManagementDatabaseExtensionSchema spappManagementDatabaseExtensionSchema = SPAppManagementDatabaseExtensionSchema.BuildUpgradedLegacySchema();
			SPAppManagementDatabaseExtensionSchema.ApplyUpgradeActions(spappManagementDatabaseExtensionSchema, null);
			return spappManagementDatabaseExtensionSchema;
		}

		// Token: 0x0601F6D5 RID: 128725 RVA: 0x00ACE04C File Offset: 0x00ACC24C
		internal static SPAppManagementDatabaseExtensionSchema BuildSchemaLatest()
		{
			SPAppManagementDatabaseExtensionSchema spappManagementDatabaseExtensionSchema = SPAppManagementDatabaseExtensionSchema.BuildSchemaUpgraded();
			spappManagementDatabaseExtensionSchema.AddDefaultRoles();
			return spappManagementDatabaseExtensionSchema;
		}

		// Token: 0x0601F6D6 RID: 128726 RVA: 0x00ACE068 File Offset: 0x00ACC268
		internal static SPAppManagementDatabaseExtensionSchema BuildUpgradedLegacySchema()
		{
			SPAppManagementDatabaseExtensionSchema spappManagementDatabaseExtensionSchema = new SPAppManagementDatabaseExtensionSchema();
			SPAppManagementSqlSchema.BuildUpgradedLegacySchema(spappManagementDatabaseExtensionSchema, null);
			return spappManagementDatabaseExtensionSchema;
		}

		// Token: 0x0601F6D7 RID: 128727 RVA: 0x00ACE084 File Offset: 0x00ACC284
		internal static SPAppManagementDatabaseExtensionSchema BuildBaseMinDbSchema()
		{
			SPAppManagementDatabaseExtensionSchema spappManagementDatabaseExtensionSchema = new SPAppManagementDatabaseExtensionSchema();
			SPAppManagementSqlSchema.BuildSchema15(spappManagementDatabaseExtensionSchema);
			SPAppManagementSqlSchemaUpgradeActions.AddArrayOfGuidsTVP().UpdateSchema(spappManagementDatabaseExtensionSchema, null);
			SPAppManagementSqlSchemaUpgradeActions.AddAppPrincipalUserPermsTable().UpdateSchema(spappManagementDatabaseExtensionSchema, null);
			SPAppManagementSqlSchemaUpgradeActions.AddAppPrincipalUserRevocationsTable().UpdateSchema(spappManagementDatabaseExtensionSchema, null);
			SPAppManagementSqlSchemaUpgradeActions.AddApprovedAppsTable().UpdateSchema(spappManagementDatabaseExtensionSchema, null);
			return spappManagementDatabaseExtensionSchema;
		}

		// Token: 0x0601F6D8 RID: 128728 RVA: 0x00ACE0CE File Offset: 0x00ACC2CE
		public SPAppManagementDatabaseExtensionSchema()
			: base(new SqlDbType?(SqlDbType.VarBinary), "am", "dbo", true)
		{
		}

		// Token: 0x0601F6D9 RID: 128729 RVA: 0x00ACE0E8 File Offset: 0x00ACC2E8
		internal override void GenerateTables(TextWriter tw, bool dropExisting, bool createIfNotExists)
		{
			tw.WriteLine();
			tw.WriteLine("#ifdef CLEAN_INSTALL");
			base.GenerateTables(tw, dropExisting, createIfNotExists);
			tw.WriteLine();
			tw.WriteLine("#endif");
			tw.WriteLine();
		}

		// Token: 0x0601F6DA RID: 128730 RVA: 0x00ACE11B File Offset: 0x00ACC31B
		internal override void GenerateSchemaForClean(TextWriter sw)
		{
			this.GenerateSchemaForClean(sw, true);
		}

		// Token: 0x0601F6DB RID: 128731 RVA: 0x00ACE128 File Offset: 0x00ACC328
		internal void GenerateSchemaForClean(TextWriter sw, bool includeTables)
		{
			base.GenerateSchemaForClean(sw);
			this.GenerateDropStoredProceduresWithTVP(sw);
			this.GenerateCustomTypes(sw, true);
			if (includeTables)
			{
				this.GenerateTables(sw, false, true);
				this.GenerateTableOptions(sw);
				this.GenerateIndicies(sw, false, true);
			}
			this.GenerateTVFs(sw, true);
			this.GenerateConstraints(sw, true, false);
			this.GenerateStoredProcedures(sw, false, true);
		}

		// Token: 0x0601F6DC RID: 128732 RVA: 0x00ACE181 File Offset: 0x00ACC381
		internal override void GenerateSchemaForUpgrade(TextWriter tw)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601F6DD RID: 128733 RVA: 0x00ACE188 File Offset: 0x00ACC388
		public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
		{
			return copyType == SqlPartitionType.SiteSubscriptionId;
		}

		// Token: 0x04019CCC RID: 105676
		internal const string AppManagementSchema = "am";

		// Token: 0x04019CCD RID: 105677
		internal const string PartitionKeyName = "CompositePartitionKey";

		// Token: 0x04019CCE RID: 105678
		internal const int PartitionKeySize = 529;
	}
}
