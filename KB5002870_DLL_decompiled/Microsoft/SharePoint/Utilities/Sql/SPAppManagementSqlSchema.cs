using System;
using System.Data;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class SPAppManagementSqlSchema : SPScaleOutDatabaseSqlSchema
{
	private static SPAppManagementSqlSchema s_schema15;

	private static SPAppManagementSqlSchema s_schemaUpgraded;

	private static SPAppManagementSqlSchema s_schemaLatest;

	public static SPAppManagementSqlSchema Schema15
	{
		get
		{
			if (s_schema15 == null)
			{
				s_schema15 = new SPAppManagementSqlSchema(SqlDbType.VarBinary);
				BuildSchema15(s_schema15);
			}
			return s_schema15;
		}
	}

	public static SPAppManagementSqlSchema SchemaUpgraded
	{
		get
		{
			if (s_schemaUpgraded == null)
			{
				s_schemaUpgraded = BuildSchemaUpgraded();
			}
			return s_schemaUpgraded;
		}
	}

	public static SPAppManagementSqlSchema SchemaLatest
	{
		get
		{
			if (s_schemaLatest == null)
			{
				s_schemaLatest = BuildSchemaLatest();
			}
			return s_schemaLatest;
		}
	}

	internal static SqlSchema ApplyUpgradeActions(SqlSchema schema, TextWriter tw)
	{
		SPAppManagementSqlSchemaUpgradeActions.AddArrayOfGuidsTVP().UpdateSchema(schema, tw);
		SPAppManagementSqlSchemaUpgradeActions.AddAppPrincipalUserPermsTable().UpdateSchema(schema, tw);
		SPAppManagementSqlSchemaUpgradeActions.AddAppPrincipalUserRevocationsTable().UpdateSchema(schema, tw);
		SPAppManagementSqlSchemaUpgradeActions.AddApprovedAppsTable().UpdateSchema(schema, tw);
		SPAppManagementSqlSchemaUpgradeActions.AddAppSiteContextsTable().UpdateSchema(schema, tw);
		return schema;
	}

	private static SPAppManagementSqlSchema BuildSchemaUpgraded()
	{
		SPAppManagementSqlSchema sPAppManagementSqlSchema = (SPAppManagementSqlSchema)Schema15.Copy();
		ApplyUpgradeActions(sPAppManagementSqlSchema, null);
		return sPAppManagementSqlSchema;
	}

	private static SPAppManagementSqlSchema BuildSchemaLatest()
	{
		SPAppManagementSqlSchema sPAppManagementSqlSchema = BuildSchemaUpgraded();
		sPAppManagementSqlSchema.AddDefaultRoles();
		return sPAppManagementSqlSchema;
	}

	internal static void BuildUpgradedLegacySchema(SqlSchema schema, TextWriter tw)
	{
		BuildSchema15(schema);
		ApplyUpgradeActions(schema, tw);
	}

	internal static void BuildSchema15(SqlSchema schema)
	{
		Table tbl = schema.AddTable("AM_AppPrincipals", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "CompositePartitionKey", new Column("CompositePartitionKey", SqlDbType.VarBinary, 529, nullable: false), new Column("Title", SqlDbType.NVarChar, 255, nullable: false), new Column("RedirectUrl", SqlDbType.NVarChar, 255, nullable: true), new Column("Realm", SqlDbType.NVarChar, 4000, nullable: true), new Column("Flag", SqlDbType.Int, nullable: false), new Column("AppInstanceId", SqlDbType.UniqueIdentifier, nullable: true), new Column("DeploymentData", SqlDbType.NVarChar, -1, nullable: true), new Column("DelegateAppPartitionKey", SqlDbType.VarBinary, 529, nullable: true));
		Index idx = schema.AddIndex("AM_AppPrincipals_CompositePartitionKey", tbl, IndexType.ClusteredPrimaryKey, "CompositePartitionKey");
		schema.AddTVF("TVF_AM_AppPrincipals_CompositePartitionKey", idx, TVF.LockHint.UpdHoldLock, new ParameterRestriction("CompositePartitionKey"));
		Table tbl2 = schema.AddTable("AM_AppPrincipalPerms", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "CompositePartitionKey", new Column("CompositePartitionKey", SqlDbType.VarBinary, 529, nullable: false), new Column("ProviderTypeId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Perm", SqlDbType.VarBinary, -1, nullable: false), new Column("Version", SqlDbType.Int, nullable: false));
		Index idx2 = schema.AddIndex("AM_AppPrincipalPerms_CompositePartitionKey_ProviderTypeId", tbl2, IndexType.ClusteredPrimaryKey, "CompositePartitionKey", "ProviderTypeId");
		schema.AddTVF("TVF_AM_AppPrincipalPerms_CompositePartitionKey", idx2, new ParameterRestriction("CompositePartitionKey"));
		schema.AddTVF("TVF_AM_AppPrincipalPerms_CompositePartitionKey_ProviderTypeId", idx2, TVF.LockHint.UpdHoldLock, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("ProviderTypeId"));
		schema.AddTVF("TVF_AM_AppPrincipalPerms_Range_CompositePartitionKey", idx2, new ParameterGEQRestriction("CompositePartitionKey"), new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey"));
		Table tbl3 = schema.AddTable("AM_AppPrincipalAppInstances", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", new Column("CompositePartitionKey", SqlDbType.VarBinary, 529, nullable: false), new Column("AppInstanceId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ProductId", SqlDbType.UniqueIdentifier, nullable: true), new Column("AssetId", SqlDbType.NVarChar, 16, nullable: true), new Column("ContentMarket", SqlDbType.NVarChar, 10, nullable: true), new Column("AppSource", SqlDbType.TinyInt, nullable: false));
		Index idx3 = schema.AddIndex("AM_AppPrincipalInstances_CompositePartitionKey_AppInstanceId", tbl3, IndexType.ClusteredPrimaryKey, "CompositePartitionKey", "AppInstanceId");
		schema.AddTVF("TVF_AM_AppPrincipalAppInstances_CompositePartitionKey", idx3, TVF.LockHint.UpdHoldLock, new ParameterRestriction("CompositePartitionKey"));
		schema.AddTVF("TVF_AM_AppPrincipalAppInstances_CompositePartitionKey_AppInstanceId", idx3, TVF.LockHint.UpdHoldLock, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("AppInstanceId"));
		Table tbl4 = schema.AddTable("AM_LicensedAppInfo", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", new Column("CompositePartitionKey", SqlDbType.VarBinary, 33, nullable: false), new Column("AppName", SqlDbType.NVarChar, 1024, nullable: false), new Column("IconUrl", SqlDbType.NVarChar, 255, nullable: true), new Column("ProviderName", SqlDbType.NVarChar, 255, nullable: false), new Column("AppSubType", SqlDbType.BigInt, nullable: false));
		Index idx4 = schema.AddIndex("AM_LicensedAppInfo_CompositePartitionKey", tbl4, IndexType.ClusteredPrimaryKey, "CompositePartitionKey");
		schema.AddTVF("TVF_AM_LicensedAppInfo_CompositePartitionKey", idx4, TVF.LockHint.UpdLock, new ParameterRestriction("CompositePartitionKey"));
		schema.AddTVF("TVF_AM_LicensedAppInfo_Range_CompositePartitionKey", idx4, new ParameterGEQRestriction("CompositePartitionKey"), new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey"));
		Table tbl5 = schema.AddTable("AM_Licenses", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", new Column("CompositePartitionKey", SqlDbType.VarBinary, 33, nullable: false), new Column("LicenseId", SqlDbType.UniqueIdentifier, nullable: false), new Column("LicenseType", SqlDbType.TinyInt, nullable: false), new Column("OmexLicenseType", SqlDbType.TinyInt, nullable: false), new Column("PurchaserIdentity", SqlDbType.NVarChar, 16, nullable: false), new Column("MaxUserCount", SqlDbType.Int, nullable: true), new Column("CurrentUserCount", SqlDbType.Int, nullable: true), new Column("ExpirationDate", SqlDbType.DateTime, nullable: true), new Column("AssetId", SqlDbType.NVarChar, 14, nullable: false), new Column("DeploymentId", SqlDbType.UniqueIdentifier, nullable: false), new Column("PurchaserSPIdentity", SqlDbType.NVarChar, 255, nullable: false), new Column("PurchaserSPKey", SqlDbType.NVarChar, 255, nullable: false), new Column("LicenseAcquisitionDate", SqlDbType.DateTime, nullable: false), new Column("TokenExpiryDate", SqlDbType.DateTime, nullable: false), new Column("RetryRenewalAfter", SqlDbType.DateTime, nullable: false), new Column("IsPending", SqlDbType.Bit, nullable: false), new Column("ContentMarket", SqlDbType.NVarChar, 10, nullable: false), new Column("BillingMarket", SqlDbType.NVarChar, 2, nullable: false), new Column("IsTestLicense", SqlDbType.Bit, nullable: false), new Column("RawXMLEntitlementToken", SqlDbType.NVarChar, 512, nullable: false));
		Index idx5 = schema.AddIndex("AM_Licenses_CompositePartitionKey_LicenseId", tbl5, IndexType.ClusteredPrimaryKey, "CompositePartitionKey", "LicenseId");
		Index idx6 = schema.AddIndex("AM_Licenses_CompositePartitionKey_PurchaserIdentity", tbl5, IndexType.NonClusteredUnique, "CompositePartitionKey", "PurchaserIdentity");
		Index idx7 = schema.AddIndex("AM_Licenses_LicenseType_CompositePartitionKey_TokenExpiryDate_RetryRenewalAfter", tbl5, IndexType.NonClusteredNonUnique, "LicenseType", "CompositePartitionKey", "TokenExpiryDate", "RetryRenewalAfter");
		Index idx8 = schema.AddIndex("AM_Licenses_CompositePartitionKey_IsTestLicense", tbl5, IndexType.NonClusteredNonUnique, "CompositePartitionKey", "IsTestLicense");
		schema.AddTVF("TVF_AM_Licenses_CompositePartitionKey", idx5, new ParameterRestriction("CompositePartitionKey"));
		schema.AddTVF("TVF_AM_Licenses_Range_CompositePartitionKey", idx5, new ParameterGEQRestriction("CompositePartitionKey"), new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey"));
		schema.AddTVF("TVF_AM_Licenses_Range_CompositePartitionKey_IndexedOnIsTestLicense", idx8, new ParameterGEQRestriction("CompositePartitionKey"), new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey"));
		schema.AddTVF("TVF_AM_Licenses_CompositePartitionKey_IsTestLicense", idx8, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("IsTestLicense"));
		schema.AddTVF("TVF_AM_Licenses_ExclusiveRange_CompositePartitionKey", idx5, new ParameterGTRestriction("CompositePartitionKey"), new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey"));
		schema.AddTVF("TVF_AM_Licenses_CompositePartitionKey_LicenseId", idx5, TVF.LockHint.UpdLock, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("LicenseId"));
		schema.AddTVF("TVF_AM_Licenses_CompositePartitionKey_GT_LicenseId", idx5, new ParameterRestriction("CompositePartitionKey"), new ParameterGTRestriction("LicenseId"));
		schema.AddTVF("TVF_AM_Licenses_CompositePartitionKey_PurchaserIdentity", idx6, TVF.LockHint.UpdLock, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("PurchaserIdentity"));
		schema.AddTVF("TVF_AM_Licenses_LicenseType_CompositePartitionKey", idx7, new ParameterRestriction("LicenseType"), new ParameterRestriction("CompositePartitionKey"));
		schema.AddTVF("TVF_AM_Licenses_LicenseType_CompositePartitionKey_GEQ_TokenExpiryDate_LT_RetryRenewalAfter", idx7, new ParameterRestriction("LicenseType"), new ParameterRestriction("CompositePartitionKey"), new ParameterGEQRestriction("TokenExpiryDate"), new ParameterLTRestriction("RetryRenewalAfter"));
		schema.AddTVF("TVF_AM_Licenses_LicenseType_Range_CompositePartitionKey", idx7, new ParameterRestriction("LicenseType"), new ParameterGEQRestriction("CompositePartitionKey"), new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey"));
		Table tbl6 = schema.AddTable("AM_ProductOAuthRegistration", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", new Column("CompositePartitionKey", SqlDbType.VarBinary, 33, nullable: false), new Column("AppId", SqlDbType.NVarChar, 256, nullable: false), new Column("AppInstanceId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx9 = schema.AddIndex("AM_ProductOAuthRegistration_CompositePartitionKey_AppId_AppInstanceId", tbl6, IndexType.ClusteredPrimaryKey, "CompositePartitionKey", "AppId", "AppInstanceId");
		schema.AddTVF("TVF_AM_ProductOAuthRegistration_CompositePartitionKey_AppId_AppInstanceId", idx9, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("AppId"), new ParameterRestriction("AppInstanceId"));
		schema.AddTVF("TVF_AM_ProductOAuthRegistration_CompositePartitionKey_AppId", idx9, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("AppId"));
		Table tbl7 = schema.AddTable("AM_DeploymentIds", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", new Column("CompositePartitionKey", SqlDbType.VarBinary, 17, nullable: false), new Column("DeploymentId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx10 = schema.AddIndex("AM_DeploymentIds_CompositePartitionKey", tbl7, IndexType.ClusteredPrimaryKey, "CompositePartitionKey");
		schema.AddTVF("TVF_AM_DeploymentIds_CompositePartitionKey", idx10, TVF.LockHint.UpdLock, new ParameterRestriction("CompositePartitionKey"));
		Table tbl8 = schema.AddTable("AM_UserAssignments", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", new Column("CompositePartitionKey", SqlDbType.VarBinary, 33, nullable: false), new Column("LicenseId", SqlDbType.UniqueIdentifier, nullable: false), new Column("UserIdentity", SqlDbType.NVarChar, 255, nullable: false), new Column("UserKey", SqlDbType.NVarChar, 255, nullable: false), new Column("AssignmentDate", SqlDbType.DateTime, nullable: false));
		Index idx11 = schema.AddIndex("AM_UserAssignments_CompositePartitionKey_LicenseId_UserKey", tbl8, IndexType.ClusteredPrimaryKey, "CompositePartitionKey", "LicenseId", "UserKey");
		Index idx12 = schema.AddIndex("AM_UserAssignments_CompositePartitionKey_LicenseId_AssignmentDate", tbl8, IndexType.NonClusteredNonUnique, "CompositePartitionKey", "LicenseId", "AssignmentDate");
		schema.AddTVF("TVF_AM_UserAssignments_CompositePartitionKey_LicenseId_IndexedOnAssignmentDate", idx12, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("LicenseId"));
		schema.AddTVF("TVF_AM_UserAssignments_CompositePartitionKey_LicenseId_AssignmentDate", idx12, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("LicenseId"), new ParameterRestriction("AssignmentDate"));
		schema.AddTVF("TVF_AM_UserAssignments_CompositePartitionKey_LicenseId", idx11, TVF.LockHint.UpdLock, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("LicenseId"));
		schema.AddTVF("TVF_AM_UserAssignments_CompositePartitionKey_LicenseId_UserKey", idx11, TVF.LockHint.UpdLock, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("LicenseId"), new ParameterRestriction("UserKey"));
		Table tbl9 = schema.AddTable("AM_LicenseDirectors", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", new Column("CompositePartitionKey", SqlDbType.VarBinary, 33, nullable: false), new Column("LicenseId", SqlDbType.UniqueIdentifier, nullable: false), new Column("LicenseDirectorIdentity", SqlDbType.NVarChar, 255, nullable: false), new Column("LicenseDirectorKey", SqlDbType.NVarChar, 255, nullable: false), new Column("RightsLevel", SqlDbType.TinyInt, nullable: false));
		Index idx13 = schema.AddIndex("AM_LicenseDirectors_LicenseDirectorKey_CompositePartitionKey_LicenseId", tbl9, IndexType.ClusteredPrimaryKey, "LicenseDirectorKey", "CompositePartitionKey", "LicenseId");
		Index idx14 = schema.AddIndex("AM_LicenseDirectors_CompositePartitionKey_LicenseId", tbl9, IndexType.NonClusteredNonUnique, "CompositePartitionKey", "LicenseId");
		schema.AddTVF("TVF_AM_LicenseDirectors_CompositePartitionKey_LicenseId", idx14, TVF.LockHint.UpdLock, new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("LicenseId"));
		schema.AddTVF("TVF_AM_LicenseDirectors_LicenseDirectorKey_CompositePartitionKey_LicenseId", idx13, TVF.LockHint.UpdLock, new ParameterRestriction("LicenseDirectorKey"), new ParameterRestriction("CompositePartitionKey"), new ParameterRestriction("LicenseId"));
		schema.AddTVF("TVF_AM_LicenseDirectors_LicenseDirectorKey_Range_CompositePartitionKey", idx13, new ParameterRestriction("LicenseDirectorKey"), new ParameterGEQRestriction("CompositePartitionKey"), new ParameterScaleOutPartitionKeyLTRestriction("CompositePartitionKey"));
		schema.AddTVF("TVF_AM_LicenseDirectors_LicenseDirectorKey_CompositePartitionKey", idx13, new ParameterRestriction("LicenseDirectorKey"), new ParameterRestriction("CompositePartitionKey"));
		Table tbl10 = schema.AddTable("AM_SiteSubscriptionAppSeatData", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "CompositePartitionKey", new Column("CompositePartitionKey", SqlDbType.VarBinary, 17, nullable: false), new Column("AppSeatQuota", SqlDbType.Float, nullable: true), new Column("AppInstanceCountQuota", SqlDbType.Float, nullable: true), new Column("AppInstanceCounter", SqlDbType.Int, nullable: true));
		Index idx15 = schema.AddIndex("AM_SiteSubscriptionAppSeatData_CompositePartitionKey", tbl10, IndexType.ClusteredPrimaryKey, "CompositePartitionKey");
		schema.AddTVF("TVF_AM_SiteSubscriptionAppSeatData_CompositePartitionKey", idx15, TVF.LockHint.UpdLock, new ParameterRestriction("CompositePartitionKey"));
		schema.AddTableValuedType("tvpUserList", new Column("UserIdentity", SqlDbType.NVarChar, 255, nullable: false), new Column("UserKey", SqlDbType.NVarChar, 255, nullable: false));
		schema.AddTableValuedType("tvpCompositePartitionKeyList", new Column("CompositePartitionKey", SqlDbType.VarBinary, 529, nullable: false));
		schema.AddTableValuedType("tvpUniqueLicenseIdentifiersList", new Column("CompositePartitionKey", SqlDbType.VarBinary, 33, nullable: false), new Column("PurchaserIdentity", SqlDbType.NVarChar, 16, nullable: false));
		schema.AddTableValuedType("tvpLicenseList", new Column("CompositePartitionKey", SqlDbType.VarBinary, 33, nullable: false), new Column("LicenseId", SqlDbType.UniqueIdentifier, nullable: false), new Column("LicenseType", SqlDbType.TinyInt, nullable: false), new Column("OmexLicenseType", SqlDbType.TinyInt, nullable: false), new Column("PurchaserIdentity", SqlDbType.NVarChar, 16, nullable: false), new Column("MaxUserCount", SqlDbType.Int, nullable: true), new Column("ExpirationDate", SqlDbType.DateTime, nullable: true), new Column("AssetId", SqlDbType.NVarChar, 14, nullable: false), new Column("DeploymentId", SqlDbType.UniqueIdentifier, nullable: false), new Column("LicenseAcquisitionDate", SqlDbType.DateTime, nullable: false), new Column("TokenExpiryDate", SqlDbType.DateTime, nullable: false), new Column("ContentMarket", SqlDbType.NVarChar, 10, nullable: false), new Column("BillingMarket", SqlDbType.NVarChar, 2, nullable: false), new Column("IsTestLicense", SqlDbType.Bit, nullable: false), new Column("RawXMLEntitlementToken", SqlDbType.NVarChar, 512, nullable: false));
		if (schema is SPAppManagementSqlSchema)
		{
			((SPAppManagementSqlSchema)schema).AddScaleOutDatabaseStoredProceduresAndTvps();
		}
	}

	public SPAppManagementSqlSchema(SqlDbType partitionType)
		: base(partitionType, 529, new string[10] { "AM_ProductOAuthRegistration", "AM_AppPrincipalPerms", "AM_AppPrincipals", "AM_AppPrincipalAppInstances", "AM_DeploymentIds", "AM_LicensedAppInfo", "AM_Licenses", "AM_LicenseDirectors", "AM_UserAssignments", "AM_SiteSubscriptionAppSeatData" }, "fn_GetAllPartitions()", "CompositePartitionKey")
	{
	}

	internal override void GenerateTables(TextWriter tw, bool dropExisting, bool createIfNotExists)
	{
		tw.WriteLine();
		tw.WriteLine("#ifdef CLEAN_INSTALL");
		base.GenerateTables(tw, dropExisting, createIfNotExists);
		tw.WriteLine();
		tw.WriteLine("#endif");
		tw.WriteLine();
	}

	internal override void GenerateSchemaForClean(TextWriter sw)
	{
		GenerateSchemaForClean(sw, includeTables: true);
	}

	internal void GenerateSchemaForClean(TextWriter sw, bool includeTables)
	{
		base.GenerateSchemaForClean(sw);
		GenerateDropStoredProceduresWithTVP(sw);
		GenerateCustomTypes(sw, dropExisting: true);
		if (includeTables)
		{
			GenerateTables(sw, dropExisting: false, createIfNotExists: true);
			GenerateTableOptions(sw);
			GenerateIndicies(sw, dropExisting: false, createIfNotExists: true);
		}
		GenerateTVFs(sw, dropExisting: true);
		GenerateConstraints(sw, dropExisting: true, createIfNotExists: false);
		GenerateStoredProcedures(sw, dropExistingWithTVP: false, dropExistingWithoutTVP: true);
	}

	internal override void GenerateSchemaForUpgrade(TextWriter tw)
	{
		throw new NotImplementedException();
	}
}
