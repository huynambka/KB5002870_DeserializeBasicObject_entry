using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x020034AA RID: 13482
	internal static class SPAppManagementSqlSchemaUpgradeActions
	{
		// Token: 0x0601F6EB RID: 128747 RVA: 0x00ACF440 File Offset: 0x00ACD640
		public static AddTableValuedTypeUpgradeAction AddArrayOfGuidsTVP()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpArrayOfGuids", new Column[]
			{
				new Column("GuidValue", SqlDbType.UniqueIdentifier, false)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F6EC RID: 128748 RVA: 0x00ACF478 File Offset: 0x00ACD678
		public static AddTableUpgradeAction AddAppPrincipalUserPermsTable()
		{
			Table table = SPAppManagementSqlSchemaUpgradeActions.CreateAppPrincipalUserPermsTable();
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x0601F6ED RID: 128749 RVA: 0x00ACF494 File Offset: 0x00ACD694
		public static AddTableUpgradeAction AddAppPrincipalUserRevocationsTable()
		{
			Table table = SPAppManagementSqlSchemaUpgradeActions.CreateAppPrincipalUserRevocationsTable();
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x0601F6EE RID: 128750 RVA: 0x00ACF4B0 File Offset: 0x00ACD6B0
		public static AddTableUpgradeAction AddApprovedAppsTable()
		{
			Table table = SPAppManagementSqlSchemaUpgradeActions.CreateApprovedAppsTable();
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x0601F6EF RID: 128751 RVA: 0x00ACF4CC File Offset: 0x00ACD6CC
		public static AddTableUpgradeAction AddAppSiteContextsTable()
		{
			Table table = SPAppManagementSqlSchemaUpgradeActions.CreateAppSiteContextsTable();
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x0601F6F0 RID: 128752 RVA: 0x00ACF4E8 File Offset: 0x00ACD6E8
		private static Table CreateAppPrincipalUserPermsTable()
		{
			string text = "AM_AppPrincipalUserPerms";
			Column[] array = new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 529, false),
				new Column("UserIdentity", SqlDbType.NVarChar, 255, false),
				new Column("ProviderTypeId", SqlDbType.UniqueIdentifier, false),
				new Column("Perm", SqlDbType.VarBinary, -1, false),
				new Column("Version", SqlDbType.Int, false),
				new Column("Created", SqlDbType.DateTime, true)
			};
			Table table = new Table(text, PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "CompositePartitionKey", array);
			string[] array2 = new string[] { "CompositePartitionKey", "UserIdentity", "ProviderTypeId" };
			Index index = new Index("AM_AppPrincipalUserPerms_CompositePartitionKey_UserIdentity_ProviderTypeId", table, IndexType.ClusteredPrimaryKey, array2);
			table.Indicies.Add(index.Name, index);
			string[] array3 = new string[] { "UserIdentity", "CompositePartitionKey" };
			Index index2 = new Index("AM_AppPrincipalUserPerms_UserIdentity_CompositePartitionKey", table, IndexType.NonClusteredNonUnique, array3);
			table.Indicies.Add(index2.Name, index2);
			table.TVFs.Add("TVF_AM_AppPrincipalUserPerms_CompositePartitionKey", new TVF(text, "CompositePartitionKey", index, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey")
			}));
			table.TVFs.Add("TVF_AM_AppPrincipalUserPerms_CompositePartitionKey_UserIdentity", new TVF(text, "CompositePartitionKey_UserIdentity", index, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("UserIdentity")
			}));
			table.TVFs.Add("TVF_AM_AppPrincipalUserPerms_CompositePartitionKey_UserIdentity_ProviderTypeId", new TVF(text, "CompositePartitionKey_UserIdentity_ProviderTypeId", index, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("UserIdentity"),
				new ParameterRestriction("ProviderTypeId")
			}));
			table.TVFs.Add("TVF_AM_AppPrincipalUserPerms_UserIdentity", new TVF(text, "UserIdentity", index2, new Restriction[]
			{
				new ParameterRestriction("UserIdentity")
			}));
			table.TVFs.Add("TVF_AM_AppPrincipalUserPerms_UserIdentity_CompositePartitionKey", new TVF(text, "UserIdentity_CompositePartitionKey", index2, new Restriction[]
			{
				new ParameterRestriction("UserIdentity"),
				new ParameterRestriction("CompositePartitionKey")
			}));
			table.TVFs.Add("TVF_AM_AppPrincipalUserPerms_UserIdentity_Range_CompositePartitionKey", new TVF(text, "UserIdentity_Range_CompositePartitionKey", index2, new Restriction[]
			{
				new ParameterRestriction("UserIdentity"),
				new ParameterGEQRestriction("CompositePartitionKey"),
				new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey")
			}));
			table.TVFs.Add("TVF_AM_AppPrincipalUserPerms_Range_CompositePartitionKey", new TVF(text, "Range_CompositePartitionKey", index, new Restriction[]
			{
				new ParameterGEQRestriction("CompositePartitionKey"),
				new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey")
			}));
			return table;
		}

		// Token: 0x0601F6F1 RID: 128753 RVA: 0x00ACF7F0 File Offset: 0x00ACD9F0
		private static Table CreateAppPrincipalUserRevocationsTable()
		{
			string text = "AM_AppPrincipalUserRevocations";
			Column[] array = new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 529, false),
				new Column("UserIdentity", SqlDbType.NVarChar, 255, false),
				new Column("Revoked", SqlDbType.DateTime, false)
			};
			Table table = new Table(text, PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", array);
			string[] array2 = new string[] { "CompositePartitionKey", "UserIdentity" };
			Index index = new Index("AM_AppPrincipalUserRevocations_CompositePartitionKey_UserIdentity", table, IndexType.ClusteredPrimaryKey, array2);
			table.Indicies.Add(index.Name, index);
			table.TVFs.Add("TVF_AM_AppPrincipalUserRevocations_CompositePartitionKey_UserIdentity", new TVF(text, "CompositePartitionKey_UserIdentity", index, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("UserIdentity")
			}));
			return table;
		}

		// Token: 0x0601F6F2 RID: 128754 RVA: 0x00ACF8E4 File Offset: 0x00ACDAE4
		private static Table CreateApprovedAppsTable()
		{
			string text = "AM_ApprovedApps";
			Column[] array = new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 529, false),
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("ProductId", SqlDbType.UniqueIdentifier, false),
				new Column("AssetId", SqlDbType.NVarChar, 14, true),
				new Column("Title", SqlDbType.NVarChar, 512, false),
				new Column("Justification", SqlDbType.NVarChar, 512, false),
				new Column("PermissionXml", SqlDbType.NVarChar, -1, false)
			};
			Table table = new Table(text, PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "CompositePartitionKey", array);
			string[] array2 = new string[] { "CompositePartitionKey", "Id" };
			Index index = new Index("AM_ApprovedApps_CompositePartitionKey_Id", table, IndexType.ClusteredPrimaryKey, array2);
			table.Indicies.Add(index.Name, index);
			string[] array3 = new string[] { "CompositePartitionKey", "ProductId" };
			Index index2 = new Index("AM_ApprovedApps_CompositePartitionKey_ProductId", table, IndexType.NonClusteredUnique, array3);
			table.Indicies.Add(index2.Name, index2);
			table.TVFs.Add("TVF_AM_ApprovedApps_CompositePartitionKey_Id", new TVF(text, "CompositePartitionKey_Id", index, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("Id")
			}));
			table.TVFs.Add("TVF_AM_ApprovedApps_CompositePartitionKey_ProductId", new TVF(text, "CompositePartitionKey_ProductId", index2, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("ProductId")
			}));
			table.TVFs.Add("TVF_AM_ApprovedApps_CompositePartitionKey", new TVF(text, "CompositePartitionKey", index, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey")
			}));
			return table;
		}

		// Token: 0x0601F6F3 RID: 128755 RVA: 0x00ACFAE0 File Offset: 0x00ACDCE0
		private static Table CreateAppSiteContextsTable()
		{
			string text = "AM_AppSiteContexts";
			Column[] array = new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 33, false),
				new Column("UserIdentity", SqlDbType.NVarChar, 255, false),
				new Column("SiteContexts", SqlDbType.NVarChar, -1, true)
			};
			Table table = new Table(text, PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "CompositePartitionKey", array);
			string[] array2 = new string[] { "CompositePartitionKey", "UserIdentity" };
			Index index = new Index("AM_AppSiteContexts_CompositePartitionKey_UserIdentity", table, IndexType.ClusteredPrimaryKey, array2);
			table.Indicies.Add(index.Name, index);
			table.TVFs.Add("TVF_AM_AppSiteContexts_CompositePartitionKey", new TVF(text, "CompositePartitionKey", index, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey")
			}));
			table.TVFs.Add("TVF_AM_AppSiteContexts_CompositePartitionKey_UserIdentity", new TVF(text, "CompositePartitionKey_UserIdentity", index, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("UserIdentity")
			}));
			return table;
		}
	}
}
