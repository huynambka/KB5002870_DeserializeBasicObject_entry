using System;
using System.Data;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x020034A9 RID: 13481
	[Serializable]
	internal class SPAppManagementSqlSchema : SPScaleOutDatabaseSqlSchema
	{
		// Token: 0x1700A207 RID: 41479
		// (get) Token: 0x0601F6DE RID: 128734 RVA: 0x00ACE18E File Offset: 0x00ACC38E
		public static SPAppManagementSqlSchema Schema15
		{
			get
			{
				if (SPAppManagementSqlSchema.s_schema15 == null)
				{
					SPAppManagementSqlSchema.s_schema15 = new SPAppManagementSqlSchema(SqlDbType.VarBinary);
					SPAppManagementSqlSchema.BuildSchema15(SPAppManagementSqlSchema.s_schema15);
				}
				return SPAppManagementSqlSchema.s_schema15;
			}
		}

		// Token: 0x1700A208 RID: 41480
		// (get) Token: 0x0601F6DF RID: 128735 RVA: 0x00ACE1B2 File Offset: 0x00ACC3B2
		public static SPAppManagementSqlSchema SchemaUpgraded
		{
			get
			{
				if (SPAppManagementSqlSchema.s_schemaUpgraded == null)
				{
					SPAppManagementSqlSchema.s_schemaUpgraded = SPAppManagementSqlSchema.BuildSchemaUpgraded();
				}
				return SPAppManagementSqlSchema.s_schemaUpgraded;
			}
		}

		// Token: 0x1700A209 RID: 41481
		// (get) Token: 0x0601F6E0 RID: 128736 RVA: 0x00ACE1CA File Offset: 0x00ACC3CA
		public static SPAppManagementSqlSchema SchemaLatest
		{
			get
			{
				if (SPAppManagementSqlSchema.s_schemaLatest == null)
				{
					SPAppManagementSqlSchema.s_schemaLatest = SPAppManagementSqlSchema.BuildSchemaLatest();
				}
				return SPAppManagementSqlSchema.s_schemaLatest;
			}
		}

		// Token: 0x0601F6E1 RID: 128737 RVA: 0x00ACE1E2 File Offset: 0x00ACC3E2
		internal static SqlSchema ApplyUpgradeActions(SqlSchema schema, TextWriter tw)
		{
			SPAppManagementSqlSchemaUpgradeActions.AddArrayOfGuidsTVP().UpdateSchema(schema, tw);
			SPAppManagementSqlSchemaUpgradeActions.AddAppPrincipalUserPermsTable().UpdateSchema(schema, tw);
			SPAppManagementSqlSchemaUpgradeActions.AddAppPrincipalUserRevocationsTable().UpdateSchema(schema, tw);
			SPAppManagementSqlSchemaUpgradeActions.AddApprovedAppsTable().UpdateSchema(schema, tw);
			SPAppManagementSqlSchemaUpgradeActions.AddAppSiteContextsTable().UpdateSchema(schema, tw);
			return schema;
		}

		// Token: 0x0601F6E2 RID: 128738 RVA: 0x00ACE224 File Offset: 0x00ACC424
		private static SPAppManagementSqlSchema BuildSchemaUpgraded()
		{
			SPAppManagementSqlSchema spappManagementSqlSchema = (SPAppManagementSqlSchema)SPAppManagementSqlSchema.Schema15.Copy();
			SPAppManagementSqlSchema.ApplyUpgradeActions(spappManagementSqlSchema, null);
			return spappManagementSqlSchema;
		}

		// Token: 0x0601F6E3 RID: 128739 RVA: 0x00ACE24C File Offset: 0x00ACC44C
		private static SPAppManagementSqlSchema BuildSchemaLatest()
		{
			SPAppManagementSqlSchema spappManagementSqlSchema = SPAppManagementSqlSchema.BuildSchemaUpgraded();
			spappManagementSqlSchema.AddDefaultRoles();
			return spappManagementSqlSchema;
		}

		// Token: 0x0601F6E4 RID: 128740 RVA: 0x00ACE266 File Offset: 0x00ACC466
		internal static void BuildUpgradedLegacySchema(SqlSchema schema, TextWriter tw)
		{
			SPAppManagementSqlSchema.BuildSchema15(schema);
			SPAppManagementSqlSchema.ApplyUpgradeActions(schema, tw);
		}

		// Token: 0x0601F6E5 RID: 128741 RVA: 0x00ACE278 File Offset: 0x00ACC478
		internal static void BuildSchema15(SqlSchema schema)
		{
			Table table = schema.AddTable("AM_AppPrincipals", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "CompositePartitionKey", new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 529, false),
				new Column("Title", SqlDbType.NVarChar, 255, false),
				new Column("RedirectUrl", SqlDbType.NVarChar, 255, true),
				new Column("Realm", SqlDbType.NVarChar, 4000, true),
				new Column("Flag", SqlDbType.Int, false),
				new Column("AppInstanceId", SqlDbType.UniqueIdentifier, true),
				new Column("DeploymentData", SqlDbType.NVarChar, -1, true),
				new Column("DelegateAppPartitionKey", SqlDbType.VarBinary, 529, true)
			});
			Index index = schema.AddIndex("AM_AppPrincipals_CompositePartitionKey", table, IndexType.ClusteredPrimaryKey, new string[] { "CompositePartitionKey" });
			schema.AddTVF("TVF_AM_AppPrincipals_CompositePartitionKey", index, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey")
			});
			Table table2 = schema.AddTable("AM_AppPrincipalPerms", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "CompositePartitionKey", new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 529, false),
				new Column("ProviderTypeId", SqlDbType.UniqueIdentifier, false),
				new Column("Perm", SqlDbType.VarBinary, -1, false),
				new Column("Version", SqlDbType.Int, false)
			});
			Index index2 = schema.AddIndex("AM_AppPrincipalPerms_CompositePartitionKey_ProviderTypeId", table2, IndexType.ClusteredPrimaryKey, new string[] { "CompositePartitionKey", "ProviderTypeId" });
			schema.AddTVF("TVF_AM_AppPrincipalPerms_CompositePartitionKey", index2, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey")
			});
			schema.AddTVF("TVF_AM_AppPrincipalPerms_CompositePartitionKey_ProviderTypeId", index2, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("ProviderTypeId")
			});
			schema.AddTVF("TVF_AM_AppPrincipalPerms_Range_CompositePartitionKey", index2, new Restriction[]
			{
				new ParameterGEQRestriction("CompositePartitionKey"),
				new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey")
			});
			Table table3 = schema.AddTable("AM_AppPrincipalAppInstances", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 529, false),
				new Column("AppInstanceId", SqlDbType.UniqueIdentifier, false),
				new Column("ProductId", SqlDbType.UniqueIdentifier, true),
				new Column("AssetId", SqlDbType.NVarChar, 16, true),
				new Column("ContentMarket", SqlDbType.NVarChar, 10, true),
				new Column("AppSource", SqlDbType.TinyInt, false)
			});
			Index index3 = schema.AddIndex("AM_AppPrincipalInstances_CompositePartitionKey_AppInstanceId", table3, IndexType.ClusteredPrimaryKey, new string[] { "CompositePartitionKey", "AppInstanceId" });
			schema.AddTVF("TVF_AM_AppPrincipalAppInstances_CompositePartitionKey", index3, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey")
			});
			schema.AddTVF("TVF_AM_AppPrincipalAppInstances_CompositePartitionKey_AppInstanceId", index3, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("AppInstanceId")
			});
			Table table4 = schema.AddTable("AM_LicensedAppInfo", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 33, false),
				new Column("AppName", SqlDbType.NVarChar, 1024, false),
				new Column("IconUrl", SqlDbType.NVarChar, 255, true),
				new Column("ProviderName", SqlDbType.NVarChar, 255, false),
				new Column("AppSubType", SqlDbType.BigInt, false)
			});
			Index index4 = schema.AddIndex("AM_LicensedAppInfo_CompositePartitionKey", table4, IndexType.ClusteredPrimaryKey, new string[] { "CompositePartitionKey" });
			schema.AddTVF("TVF_AM_LicensedAppInfo_CompositePartitionKey", index4, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey")
			});
			schema.AddTVF("TVF_AM_LicensedAppInfo_Range_CompositePartitionKey", index4, new Restriction[]
			{
				new ParameterGEQRestriction("CompositePartitionKey"),
				new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey")
			});
			Table table5 = schema.AddTable("AM_Licenses", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 33, false),
				new Column("LicenseId", SqlDbType.UniqueIdentifier, false),
				new Column("LicenseType", SqlDbType.TinyInt, false),
				new Column("OmexLicenseType", SqlDbType.TinyInt, false),
				new Column("PurchaserIdentity", SqlDbType.NVarChar, 16, false),
				new Column("MaxUserCount", SqlDbType.Int, true),
				new Column("CurrentUserCount", SqlDbType.Int, true),
				new Column("ExpirationDate", SqlDbType.DateTime, true),
				new Column("AssetId", SqlDbType.NVarChar, 14, false),
				new Column("DeploymentId", SqlDbType.UniqueIdentifier, false),
				new Column("PurchaserSPIdentity", SqlDbType.NVarChar, 255, false),
				new Column("PurchaserSPKey", SqlDbType.NVarChar, 255, false),
				new Column("LicenseAcquisitionDate", SqlDbType.DateTime, false),
				new Column("TokenExpiryDate", SqlDbType.DateTime, false),
				new Column("RetryRenewalAfter", SqlDbType.DateTime, false),
				new Column("IsPending", SqlDbType.Bit, false),
				new Column("ContentMarket", SqlDbType.NVarChar, 10, false),
				new Column("BillingMarket", SqlDbType.NVarChar, 2, false),
				new Column("IsTestLicense", SqlDbType.Bit, false),
				new Column("RawXMLEntitlementToken", SqlDbType.NVarChar, 512, false)
			});
			Index index5 = schema.AddIndex("AM_Licenses_CompositePartitionKey_LicenseId", table5, IndexType.ClusteredPrimaryKey, new string[] { "CompositePartitionKey", "LicenseId" });
			Index index6 = schema.AddIndex("AM_Licenses_CompositePartitionKey_PurchaserIdentity", table5, IndexType.NonClusteredUnique, new string[] { "CompositePartitionKey", "PurchaserIdentity" });
			Index index7 = schema.AddIndex("AM_Licenses_LicenseType_CompositePartitionKey_TokenExpiryDate_RetryRenewalAfter", table5, IndexType.NonClusteredNonUnique, new string[] { "LicenseType", "CompositePartitionKey", "TokenExpiryDate", "RetryRenewalAfter" });
			Index index8 = schema.AddIndex("AM_Licenses_CompositePartitionKey_IsTestLicense", table5, IndexType.NonClusteredNonUnique, new string[] { "CompositePartitionKey", "IsTestLicense" });
			schema.AddTVF("TVF_AM_Licenses_CompositePartitionKey", index5, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey")
			});
			schema.AddTVF("TVF_AM_Licenses_Range_CompositePartitionKey", index5, new Restriction[]
			{
				new ParameterGEQRestriction("CompositePartitionKey"),
				new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey")
			});
			schema.AddTVF("TVF_AM_Licenses_Range_CompositePartitionKey_IndexedOnIsTestLicense", index8, new Restriction[]
			{
				new ParameterGEQRestriction("CompositePartitionKey"),
				new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey")
			});
			schema.AddTVF("TVF_AM_Licenses_CompositePartitionKey_IsTestLicense", index8, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("IsTestLicense")
			});
			schema.AddTVF("TVF_AM_Licenses_ExclusiveRange_CompositePartitionKey", index5, new Restriction[]
			{
				new ParameterGTRestriction("CompositePartitionKey"),
				new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey")
			});
			schema.AddTVF("TVF_AM_Licenses_CompositePartitionKey_LicenseId", index5, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("LicenseId")
			});
			schema.AddTVF("TVF_AM_Licenses_CompositePartitionKey_GT_LicenseId", index5, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterGTRestriction("LicenseId")
			});
			schema.AddTVF("TVF_AM_Licenses_CompositePartitionKey_PurchaserIdentity", index6, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("PurchaserIdentity")
			});
			schema.AddTVF("TVF_AM_Licenses_LicenseType_CompositePartitionKey", index7, new Restriction[]
			{
				new ParameterRestriction("LicenseType"),
				new ParameterRestriction("CompositePartitionKey")
			});
			schema.AddTVF("TVF_AM_Licenses_LicenseType_CompositePartitionKey_GEQ_TokenExpiryDate_LT_RetryRenewalAfter", index7, new Restriction[]
			{
				new ParameterRestriction("LicenseType"),
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterGEQRestriction("TokenExpiryDate"),
				new ParameterLTRestriction("RetryRenewalAfter")
			});
			schema.AddTVF("TVF_AM_Licenses_LicenseType_Range_CompositePartitionKey", index7, new Restriction[]
			{
				new ParameterRestriction("LicenseType"),
				new ParameterGEQRestriction("CompositePartitionKey"),
				new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey")
			});
			Table table6 = schema.AddTable("AM_ProductOAuthRegistration", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 33, false),
				new Column("AppId", SqlDbType.NVarChar, 256, false),
				new Column("AppInstanceId", SqlDbType.UniqueIdentifier, false)
			});
			Index index9 = schema.AddIndex("AM_ProductOAuthRegistration_CompositePartitionKey_AppId_AppInstanceId", table6, IndexType.ClusteredPrimaryKey, new string[] { "CompositePartitionKey", "AppId", "AppInstanceId" });
			schema.AddTVF("TVF_AM_ProductOAuthRegistration_CompositePartitionKey_AppId_AppInstanceId", index9, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("AppId"),
				new ParameterRestriction("AppInstanceId")
			});
			schema.AddTVF("TVF_AM_ProductOAuthRegistration_CompositePartitionKey_AppId", index9, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("AppId")
			});
			Table table7 = schema.AddTable("AM_DeploymentIds", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 17, false),
				new Column("DeploymentId", SqlDbType.UniqueIdentifier, false)
			});
			Index index10 = schema.AddIndex("AM_DeploymentIds_CompositePartitionKey", table7, IndexType.ClusteredPrimaryKey, new string[] { "CompositePartitionKey" });
			schema.AddTVF("TVF_AM_DeploymentIds_CompositePartitionKey", index10, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey")
			});
			Table table8 = schema.AddTable("AM_UserAssignments", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 33, false),
				new Column("LicenseId", SqlDbType.UniqueIdentifier, false),
				new Column("UserIdentity", SqlDbType.NVarChar, 255, false),
				new Column("UserKey", SqlDbType.NVarChar, 255, false),
				new Column("AssignmentDate", SqlDbType.DateTime, false)
			});
			Index index11 = schema.AddIndex("AM_UserAssignments_CompositePartitionKey_LicenseId_UserKey", table8, IndexType.ClusteredPrimaryKey, new string[] { "CompositePartitionKey", "LicenseId", "UserKey" });
			Index index12 = schema.AddIndex("AM_UserAssignments_CompositePartitionKey_LicenseId_AssignmentDate", table8, IndexType.NonClusteredNonUnique, new string[] { "CompositePartitionKey", "LicenseId", "AssignmentDate" });
			schema.AddTVF("TVF_AM_UserAssignments_CompositePartitionKey_LicenseId_IndexedOnAssignmentDate", index12, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("LicenseId")
			});
			schema.AddTVF("TVF_AM_UserAssignments_CompositePartitionKey_LicenseId_AssignmentDate", index12, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("LicenseId"),
				new ParameterRestriction("AssignmentDate")
			});
			schema.AddTVF("TVF_AM_UserAssignments_CompositePartitionKey_LicenseId", index11, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("LicenseId")
			});
			schema.AddTVF("TVF_AM_UserAssignments_CompositePartitionKey_LicenseId_UserKey", index11, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("LicenseId"),
				new ParameterRestriction("UserKey")
			});
			Table table9 = schema.AddTable("AM_LicenseDirectors", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 33, false),
				new Column("LicenseId", SqlDbType.UniqueIdentifier, false),
				new Column("LicenseDirectorIdentity", SqlDbType.NVarChar, 255, false),
				new Column("LicenseDirectorKey", SqlDbType.NVarChar, 255, false),
				new Column("RightsLevel", SqlDbType.TinyInt, false)
			});
			Index index13 = schema.AddIndex("AM_LicenseDirectors_LicenseDirectorKey_CompositePartitionKey_LicenseId", table9, IndexType.ClusteredPrimaryKey, new string[] { "LicenseDirectorKey", "CompositePartitionKey", "LicenseId" });
			Index index14 = schema.AddIndex("AM_LicenseDirectors_CompositePartitionKey_LicenseId", table9, IndexType.NonClusteredNonUnique, new string[] { "CompositePartitionKey", "LicenseId" });
			schema.AddTVF("TVF_AM_LicenseDirectors_CompositePartitionKey_LicenseId", index14, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("LicenseId")
			});
			schema.AddTVF("TVF_AM_LicenseDirectors_LicenseDirectorKey_CompositePartitionKey_LicenseId", index13, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("LicenseDirectorKey"),
				new ParameterRestriction("CompositePartitionKey"),
				new ParameterRestriction("LicenseId")
			});
			schema.AddTVF("TVF_AM_LicenseDirectors_LicenseDirectorKey_Range_CompositePartitionKey", index13, new Restriction[]
			{
				new ParameterRestriction("LicenseDirectorKey"),
				new ParameterGEQRestriction("CompositePartitionKey"),
				new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey")
			});
			schema.AddTVF("TVF_AM_LicenseDirectors_LicenseDirectorKey_CompositePartitionKey", index13, new Restriction[]
			{
				new ParameterRestriction("LicenseDirectorKey"),
				new ParameterRestriction("CompositePartitionKey")
			});
			Table table10 = schema.AddTable("AM_SiteSubscriptionAppSeatData", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 17, false),
				new Column("AppSeatQuota", SqlDbType.Float, true),
				new Column("AppInstanceCountQuota", SqlDbType.Float, true),
				new Column("AppInstanceCounter", SqlDbType.Int, true)
			});
			Index index15 = schema.AddIndex("AM_SiteSubscriptionAppSeatData_CompositePartitionKey", table10, IndexType.ClusteredPrimaryKey, new string[] { "CompositePartitionKey" });
			schema.AddTVF("TVF_AM_SiteSubscriptionAppSeatData_CompositePartitionKey", index15, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("CompositePartitionKey")
			});
			schema.AddTableValuedType("tvpUserList", new Column[]
			{
				new Column("UserIdentity", SqlDbType.NVarChar, 255, false),
				new Column("UserKey", SqlDbType.NVarChar, 255, false)
			});
			schema.AddTableValuedType("tvpCompositePartitionKeyList", new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 529, false)
			});
			schema.AddTableValuedType("tvpUniqueLicenseIdentifiersList", new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 33, false),
				new Column("PurchaserIdentity", SqlDbType.NVarChar, 16, false)
			});
			schema.AddTableValuedType("tvpLicenseList", new Column[]
			{
				new Column("CompositePartitionKey", SqlDbType.VarBinary, 33, false),
				new Column("LicenseId", SqlDbType.UniqueIdentifier, false),
				new Column("LicenseType", SqlDbType.TinyInt, false),
				new Column("OmexLicenseType", SqlDbType.TinyInt, false),
				new Column("PurchaserIdentity", SqlDbType.NVarChar, 16, false),
				new Column("MaxUserCount", SqlDbType.Int, true),
				new Column("ExpirationDate", SqlDbType.DateTime, true),
				new Column("AssetId", SqlDbType.NVarChar, 14, false),
				new Column("DeploymentId", SqlDbType.UniqueIdentifier, false),
				new Column("LicenseAcquisitionDate", SqlDbType.DateTime, false),
				new Column("TokenExpiryDate", SqlDbType.DateTime, false),
				new Column("ContentMarket", SqlDbType.NVarChar, 10, false),
				new Column("BillingMarket", SqlDbType.NVarChar, 2, false),
				new Column("IsTestLicense", SqlDbType.Bit, false),
				new Column("RawXMLEntitlementToken", SqlDbType.NVarChar, 512, false)
			});
			if (schema is SPAppManagementSqlSchema)
			{
				((SPAppManagementSqlSchema)schema).AddScaleOutDatabaseStoredProceduresAndTvps();
			}
		}

		// Token: 0x0601F6E6 RID: 128742 RVA: 0x00ACF324 File Offset: 0x00ACD524
		public SPAppManagementSqlSchema(SqlDbType partitionType)
			: base(partitionType, 529, new string[] { "AM_ProductOAuthRegistration", "AM_AppPrincipalPerms", "AM_AppPrincipals", "AM_AppPrincipalAppInstances", "AM_DeploymentIds", "AM_LicensedAppInfo", "AM_Licenses", "AM_LicenseDirectors", "AM_UserAssignments", "AM_SiteSubscriptionAppSeatData" }, "fn_GetAllPartitions()", "CompositePartitionKey")
		{
		}

		// Token: 0x0601F6E7 RID: 128743 RVA: 0x00ACF3A1 File Offset: 0x00ACD5A1
		internal override void GenerateTables(TextWriter tw, bool dropExisting, bool createIfNotExists)
		{
			tw.WriteLine();
			tw.WriteLine("#ifdef CLEAN_INSTALL");
			base.GenerateTables(tw, dropExisting, createIfNotExists);
			tw.WriteLine();
			tw.WriteLine("#endif");
			tw.WriteLine();
		}

		// Token: 0x0601F6E8 RID: 128744 RVA: 0x00ACF3D4 File Offset: 0x00ACD5D4
		internal override void GenerateSchemaForClean(TextWriter sw)
		{
			this.GenerateSchemaForClean(sw, true);
		}

		// Token: 0x0601F6E9 RID: 128745 RVA: 0x00ACF3E0 File Offset: 0x00ACD5E0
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

		// Token: 0x0601F6EA RID: 128746 RVA: 0x00ACF439 File Offset: 0x00ACD639
		internal override void GenerateSchemaForUpgrade(TextWriter tw)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04019CCF RID: 105679
		private static SPAppManagementSqlSchema s_schema15;

		// Token: 0x04019CD0 RID: 105680
		private static SPAppManagementSqlSchema s_schemaUpgraded;

		// Token: 0x04019CD1 RID: 105681
		private static SPAppManagementSqlSchema s_schemaLatest;
	}
}
