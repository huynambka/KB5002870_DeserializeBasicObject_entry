using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql;

internal static class SPAppManagementSqlSchemaUpgradeActions
{
	public static AddTableValuedTypeUpgradeAction AddArrayOfGuidsTVP()
	{
		TableValuedParameter tvp = new TableValuedParameter("tvpArrayOfGuids", new Column("GuidValue", SqlDbType.UniqueIdentifier, nullable: false));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddTableUpgradeAction AddAppPrincipalUserPermsTable()
	{
		Table table = CreateAppPrincipalUserPermsTable();
		return new AddTableUpgradeAction(table);
	}

	public static AddTableUpgradeAction AddAppPrincipalUserRevocationsTable()
	{
		Table table = CreateAppPrincipalUserRevocationsTable();
		return new AddTableUpgradeAction(table);
	}

	public static AddTableUpgradeAction AddApprovedAppsTable()
	{
		Table table = CreateApprovedAppsTable();
		return new AddTableUpgradeAction(table);
	}

	public static AddTableUpgradeAction AddAppSiteContextsTable()
	{
		Table table = CreateAppSiteContextsTable();
		return new AddTableUpgradeAction(table);
	}

	private static Table CreateAppPrincipalUserPermsTable()
	{
		string text = "AM_AppPrincipalUserPerms";
		Column[] columns = new Column[6]
		{
			new Column("CompositePartitionKey", SqlDbType.VarBinary, 529, nullable: false),
			new Column("UserIdentity", SqlDbType.NVarChar, 255, nullable: false),
			new Column("ProviderTypeId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("Perm", SqlDbType.VarBinary, -1, nullable: false),
			new Column("Version", SqlDbType.Int, nullable: false),
			new Column("Created", SqlDbType.DateTime, nullable: true)
		};
		Table table = new Table(text, PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "CompositePartitionKey", columns);
		string[] columns2 = new string[3] { "CompositePartitionKey", "UserIdentity", "ProviderTypeId" };
		Index index = new Index("AM_AppPrincipalUserPerms_CompositePartitionKey_UserIdentity_ProviderTypeId", table, IndexType.ClusteredPrimaryKey, columns2);
		table.Indicies.Add(index.Name, index);
		string[] columns3 = new string[2] { "UserIdentity", "CompositePartitionKey" };
		Index index2 = new Index("AM_AppPrincipalUserPerms_UserIdentity_CompositePartitionKey", table, IndexType.NonClusteredNonUnique, columns3);
		table.Indicies.Add(index2.Name, index2);
		table.TVFs.Add("TVF_AM_AppPrincipalUserPerms_CompositePartitionKey", new TVF(text, "CompositePartitionKey", index, new ParameterRestriction("CompositePartitionKey")));
		table.TVFs.Add("TVF_AM_AppPrincipalUserPerms_CompositePartitionKey_UserIdentity", new TVF(text, "CompositePartitionKey_UserIdentity", index, TVF.LockHint.UpdHoldLock, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("UserIdentity")));
		table.TVFs.Add("TVF_AM_AppPrincipalUserPerms_CompositePartitionKey_UserIdentity_ProviderTypeId", new TVF(text, "CompositePartitionKey_UserIdentity_ProviderTypeId", index, TVF.LockHint.UpdHoldLock, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("UserIdentity"), new ParameterRestriction("ProviderTypeId")));
		table.TVFs.Add("TVF_AM_AppPrincipalUserPerms_UserIdentity", new TVF(text, "UserIdentity", index2, new ParameterRestriction("UserIdentity")));
		table.TVFs.Add("TVF_AM_AppPrincipalUserPerms_UserIdentity_CompositePartitionKey", new TVF(text, "UserIdentity_CompositePartitionKey", index2, new ParameterRestriction("UserIdentity"), new ParameterRestriction("CompositePartitionKey")));
		table.TVFs.Add("TVF_AM_AppPrincipalUserPerms_UserIdentity_Range_CompositePartitionKey", new TVF(text, "UserIdentity_Range_CompositePartitionKey", index2, new ParameterRestriction("UserIdentity"), new ParameterGEQRestriction("CompositePartitionKey"), new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey")));
		table.TVFs.Add("TVF_AM_AppPrincipalUserPerms_Range_CompositePartitionKey", new TVF(text, "Range_CompositePartitionKey", index, new ParameterGEQRestriction("CompositePartitionKey"), new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey")));
		return table;
	}

	private static Table CreateAppPrincipalUserRevocationsTable()
	{
		string text = "AM_AppPrincipalUserRevocations";
		Column[] columns = new Column[3]
		{
			new Column("CompositePartitionKey", SqlDbType.VarBinary, 529, nullable: false),
			new Column("UserIdentity", SqlDbType.NVarChar, 255, nullable: false),
			new Column("Revoked", SqlDbType.DateTime, nullable: false)
		};
		Table table = new Table(text, PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", columns);
		string[] columns2 = new string[2] { "CompositePartitionKey", "UserIdentity" };
		Index index = new Index("AM_AppPrincipalUserRevocations_CompositePartitionKey_UserIdentity", table, IndexType.ClusteredPrimaryKey, columns2);
		table.Indicies.Add(index.Name, index);
		table.TVFs.Add("TVF_AM_AppPrincipalUserRevocations_CompositePartitionKey_UserIdentity", new TVF(text, "CompositePartitionKey_UserIdentity", index, TVF.LockHint.UpdHoldLock, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("UserIdentity")));
		return table;
	}

	private static Table CreateApprovedAppsTable()
	{
		string text = "AM_ApprovedApps";
		Column[] columns = new Column[7]
		{
			new Column("CompositePartitionKey", SqlDbType.VarBinary, 529, nullable: false),
			new Column("Id", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("ProductId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("AssetId", SqlDbType.NVarChar, 14, nullable: true),
			new Column("Title", SqlDbType.NVarChar, 512, nullable: false),
			new Column("Justification", SqlDbType.NVarChar, 512, nullable: false),
			new Column("PermissionXml", SqlDbType.NVarChar, -1, nullable: false)
		};
		Table table = new Table(text, PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "CompositePartitionKey", columns);
		string[] columns2 = new string[2] { "CompositePartitionKey", "Id" };
		Index index = new Index("AM_ApprovedApps_CompositePartitionKey_Id", table, IndexType.ClusteredPrimaryKey, columns2);
		table.Indicies.Add(index.Name, index);
		string[] columns3 = new string[2] { "CompositePartitionKey", "ProductId" };
		Index index2 = new Index("AM_ApprovedApps_CompositePartitionKey_ProductId", table, IndexType.NonClusteredUnique, columns3);
		table.Indicies.Add(index2.Name, index2);
		table.TVFs.Add("TVF_AM_ApprovedApps_CompositePartitionKey_Id", new TVF(text, "CompositePartitionKey_Id", index, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("Id")));
		table.TVFs.Add("TVF_AM_ApprovedApps_CompositePartitionKey_ProductId", new TVF(text, "CompositePartitionKey_ProductId", index2, TVF.LockHint.UpdHoldLock, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("ProductId")));
		table.TVFs.Add("TVF_AM_ApprovedApps_CompositePartitionKey", new TVF(text, "CompositePartitionKey", index, new ParameterRestriction("CompositePartitionKey")));
		return table;
	}

	private static Table CreateAppSiteContextsTable()
	{
		string text = "AM_AppSiteContexts";
		Column[] columns = new Column[3]
		{
			new Column("CompositePartitionKey", SqlDbType.VarBinary, 33, nullable: false),
			new Column("UserIdentity", SqlDbType.NVarChar, 255, nullable: false),
			new Column("SiteContexts", SqlDbType.NVarChar, -1, nullable: true)
		};
		Table table = new Table(text, PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "CompositePartitionKey", columns);
		string[] columns2 = new string[2] { "CompositePartitionKey", "UserIdentity" };
		Index index = new Index("AM_AppSiteContexts_CompositePartitionKey_UserIdentity", table, IndexType.ClusteredPrimaryKey, columns2);
		table.Indicies.Add(index.Name, index);
		table.TVFs.Add("TVF_AM_AppSiteContexts_CompositePartitionKey", new TVF(text, "CompositePartitionKey", index, new ParameterRestriction("CompositePartitionKey")));
		table.TVFs.Add("TVF_AM_AppSiteContexts_CompositePartitionKey_UserIdentity", new TVF(text, "CompositePartitionKey_UserIdentity", index, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("UserIdentity")));
		return table;
	}
}
