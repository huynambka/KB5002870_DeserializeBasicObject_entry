using System;
using System.Data;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008FB RID: 2299
	internal class SPGlobalExtensionSchema : SqlSchema
	{
		// Token: 0x17001ABC RID: 6844
		// (get) Token: 0x06005F85 RID: 24453 RVA: 0x002D7F8C File Offset: 0x002D618C
		internal static string GrantPermissionToDatabaseRolesSqlText
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "GRANT SELECT,DELETE,UPDATE,EXECUTE,INSERT on SCHEMA :: {0} TO {1};\r\n                      GRANT SELECT on SCHEMA :: {0} TO {2};", new object[] { "global", "SPDataAccess", "SPReadOnly" });
			}
		}

		// Token: 0x06005F86 RID: 24454 RVA: 0x002D7FC8 File Offset: 0x002D61C8
		public SPGlobalExtensionSchema()
			: base("global", true)
		{
		}

		// Token: 0x06005F87 RID: 24455 RVA: 0x002D7FD8 File Offset: 0x002D61D8
		public static AddTableUpgradeAction AddSubscriptionMapTable()
		{
			Column[] array = new Column[]
			{
				new Column("SubscriptionId", SqlDbType.UniqueIdentifier, false),
				new Column("PartitionId", SqlDbType.NVarChar, 64, true),
				new Column("Project", SqlDbType.Int, true),
				new Column("BDC", SqlDbType.Int, true),
				new Column("SecureStore", SqlDbType.Int, true),
				new Column("AppManagement", SqlDbType.Int, true),
				new Column("UserProfile", SqlDbType.Int, true),
				new Column("Taxonomy", SqlDbType.Int, true),
				new Column("ExtendedServices", SqlDbType.Int, true),
				new Column("ExtendedFlags", SqlDbType.Int, true),
				new Column("Settings", SqlDbType.NVarChar, -1, true)
			};
			Table table = new Table("SubscriptionMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, array);
			string[] array2 = new string[] { "SubscriptionId" };
			Index index = new Index("PK_SubscriptionMap", table, IndexType.ClusteredPrimaryKey, array2);
			table.Indicies.Add(index.Name, index);
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x06005F88 RID: 24456 RVA: 0x002D80F4 File Offset: 0x002D62F4
		public static AddColumnsToTableUpgradeAction AddSiteSubscriptionToGlobal()
		{
			Column[] array = new Column[]
			{
				new Column("SiteSubscription", SqlDbType.Int, true)
			};
			return new AddColumnsToTableUpgradeAction("SubscriptionMap", array);
		}

		// Token: 0x06005F89 RID: 24457 RVA: 0x002D8124 File Offset: 0x002D6324
		public static AddColumnsToTableUpgradeAction AddSPSearchToGlobal()
		{
			Column[] array = new Column[]
			{
				new Column("SPSearch", SqlDbType.Int, true)
			};
			return new AddColumnsToTableUpgradeAction("SubscriptionMap", array);
		}

		// Token: 0x06005F8A RID: 24458 RVA: 0x002D8154 File Offset: 0x002D6354
		internal static SqlSchema BuildBaseSchema()
		{
			return new SPGlobalExtensionSchema();
		}

		// Token: 0x06005F8B RID: 24459 RVA: 0x002D8168 File Offset: 0x002D6368
		internal static SqlSchema BuildSchemaLatest(TextWriter tw)
		{
			SqlSchema sqlSchema = new SPGlobalExtensionSchema();
			if (tw != null)
			{
				tw.WriteLine(string.Format(CultureInfo.InvariantCulture, "IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = '{0}') EXEC('CREATE SCHEMA {0}')", new object[] { "global" }));
			}
			SPGlobalExtensionSchema.AddSubscriptionMapTable().UpdateSchema(sqlSchema, tw);
			SPGlobalExtensionSchema.AddSiteSubscriptionToGlobal().UpdateSchema(sqlSchema, tw);
			if (tw != null)
			{
				tw.WriteLine(SPGlobalExtensionSchema.GrantPermissionToDatabaseRolesSqlText);
			}
			if (tw != null)
			{
				tw.WriteLine("GO");
			}
			SPGlobalExtensionSchema.AddSPSearchToGlobal().UpdateSchemaNoDuplicate(sqlSchema, tw);
			return sqlSchema;
		}

		// Token: 0x06005F8C RID: 24460 RVA: 0x002D81E4 File Offset: 0x002D63E4
		public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
		{
			return copyType == SqlPartitionType.SiteSubscriptionId;
		}

		// Token: 0x04003962 RID: 14690
		internal const string s_GlobalSchemaName = "global";

		// Token: 0x04003963 RID: 14691
		internal const string CreateBasicSchemaObjectSqlText = "IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = '{0}') EXEC('CREATE SCHEMA {0}')";
	}
}
