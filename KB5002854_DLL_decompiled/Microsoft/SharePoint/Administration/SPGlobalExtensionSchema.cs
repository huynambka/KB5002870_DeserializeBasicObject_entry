using System.Data;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration;

internal class SPGlobalExtensionSchema : SqlSchema
{
	internal const string s_GlobalSchemaName = "global";

	internal const string CreateBasicSchemaObjectSqlText = "IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = '{0}') EXEC('CREATE SCHEMA {0}')";

	internal static string GrantPermissionToDatabaseRolesSqlText => string.Format(CultureInfo.InvariantCulture, "GRANT SELECT,DELETE,UPDATE,EXECUTE,INSERT on SCHEMA :: {0} TO {1};\r\n                      GRANT SELECT on SCHEMA :: {0} TO {2};", new object[3] { "global", "SPDataAccess", "SPReadOnly" });

	public SPGlobalExtensionSchema()
		: base("global", foreignKeysEnforced: true)
	{
	}

	public static AddTableUpgradeAction AddSubscriptionMapTable()
	{
		Column[] columns = new Column[11]
		{
			new Column("SubscriptionId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("PartitionId", SqlDbType.NVarChar, 64, nullable: true),
			new Column("Project", SqlDbType.Int, nullable: true),
			new Column("BDC", SqlDbType.Int, nullable: true),
			new Column("SecureStore", SqlDbType.Int, nullable: true),
			new Column("AppManagement", SqlDbType.Int, nullable: true),
			new Column("UserProfile", SqlDbType.Int, nullable: true),
			new Column("Taxonomy", SqlDbType.Int, nullable: true),
			new Column("ExtendedServices", SqlDbType.Int, nullable: true),
			new Column("ExtendedFlags", SqlDbType.Int, nullable: true),
			new Column("Settings", SqlDbType.NVarChar, -1, nullable: true)
		};
		Table table = new Table("SubscriptionMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, columns);
		string[] columns2 = new string[1] { "SubscriptionId" };
		Index index = new Index("PK_SubscriptionMap", table, IndexType.ClusteredPrimaryKey, columns2);
		table.Indicies.Add(index.Name, index);
		return new AddTableUpgradeAction(table);
	}

	public static AddColumnsToTableUpgradeAction AddSiteSubscriptionToGlobal()
	{
		Column[] columns = new Column[1]
		{
			new Column("SiteSubscription", SqlDbType.Int, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("SubscriptionMap", columns);
	}

	public static AddColumnsToTableUpgradeAction AddSPSearchToGlobal()
	{
		Column[] columns = new Column[1]
		{
			new Column("SPSearch", SqlDbType.Int, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("SubscriptionMap", columns);
	}

	internal static SqlSchema BuildBaseSchema()
	{
		return new SPGlobalExtensionSchema();
	}

	internal static SqlSchema BuildSchemaLatest(TextWriter tw)
	{
		SqlSchema sqlSchema = new SPGlobalExtensionSchema();
		tw?.WriteLine(string.Format(CultureInfo.InvariantCulture, "IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = '{0}') EXEC('CREATE SCHEMA {0}')", new object[1] { "global" }));
		AddSubscriptionMapTable().UpdateSchema(sqlSchema, tw);
		AddSiteSubscriptionToGlobal().UpdateSchema(sqlSchema, tw);
		tw?.WriteLine(GrantPermissionToDatabaseRolesSqlText);
		tw?.WriteLine("GO");
		AddSPSearchToGlobal().UpdateSchemaNoDuplicate(sqlSchema, tw);
		return sqlSchema;
	}

	public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
	{
		return copyType == SqlPartitionType.SiteSubscriptionId;
	}
}
