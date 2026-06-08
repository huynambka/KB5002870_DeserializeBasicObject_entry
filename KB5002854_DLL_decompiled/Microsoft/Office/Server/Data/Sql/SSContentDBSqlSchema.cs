using System;
using System.Data;
using System.Globalization;
using System.IO;

namespace Microsoft.Office.Server.Data.Sql;

internal class SSContentDBSqlSchema : SqlSchema
{
	private const int CLAIM_VALUE_LENGTH = 2048;

	private const int ENCRYPTED_CLAIM_HASH_LENGTH = 2048;

	private const int FIELD_LENGTH = 256;

	private const int APPLICATION_NAME_LENGTH = 256;

	private const int FRIENDLY_NAME_LENGTH = 256;

	private const int EMAIL_LENGTH = 128;

	private const int CREDENTIAL_MANAGEMENT_URL_LENGTH = 2084;

	private const int CLAIM_VALUE_HASH_LENGTH = 32;

	private const int VAR_MAX = -1;

	private const int CLAIM_TYPE_LENGTH = 2084;

	private const int CLAIM_ISSUER_LENGTH = 2084;

	private const int ENCRYPTED_KEY_LENGTH = 48;

	private const int IV_LENGTH = 48;

	private const int CHECKSUM_LENGTH = 96;

	private const int CHANGEKEYSTATUS_KEYID_LENGTH = 48;

	private const int CHANGEKEYSTATUS_STATE_LENGTH = 48;

	private const int CHANGEKEYSTATUS_MESSAGE_LENGTH = 512;

	private const int CHANGEKEYSTATUS_DETAILS_LENGTH = 2084;

	private const int KEYEXCHANGE_PUBLICKEY_LENGTH = 2048;

	private const int KEYEXCHANGE_ENCRYPTEDKEY_LENGTH = 256;

	private const int CONNECTIONSETTINGS_NAME_LENGTH = 256;

	private const int CONNECTIONSETTINGS_DESCRIPTION_LENGTH = 1024;

	private const int CONNECTIONSETTINGS_TARGET_LENGTH = 2084;

	private const int CONNECTIONSETTINGS_TYPE_LENGTH = 256;

	private const int CONNECTIONSETTINGS_AUTHENTICATIONMODE_LENGTH = 256;

	private const int CONNECTIONSETTINGS_PROPERTIES_LENGTH = 4000;

	private const int CONNECTIONSETTINGS_SSOID_LENGTH = 1024;

	private static SSContentDBSqlSchema s_schema;

	public static SSContentDBSqlSchema Schema
	{
		get
		{
			if (s_schema == null)
			{
				s_schema = BuildSchema();
			}
			return s_schema;
		}
	}

	public static SSContentDBSqlSchema BuildSchema()
	{
		SSContentDBSqlSchema sSContentDBSqlSchema = new SSContentDBSqlSchema();
		sSContentDBSqlSchema.AddDefaultRoles();
		Table tbl = sSContentDBSqlSchema.AddTable("SSSApplication", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "PartitionId", new Column("ApplicationId", SqlDbType.UniqueIdentifier, nullable: false), new Column("PartitionId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ApplicationName", SqlDbType.NVarChar, 256, nullable: false), new Column("FriendlyName", SqlDbType.NVarChar, 256, nullable: false), new Column("ApplicationType", SqlDbType.TinyInt, nullable: false), new Column("TicketTimeout", SqlDbType.Int, nullable: true), new Column("ContactEmail", SqlDbType.NVarChar, 128, nullable: true), new Column("CredentialManagementUrl", SqlDbType.NVarChar, 2084, nullable: true));
		Index idx = sSContentDBSqlSchema.AddIndex("PK_SSSApplication", tbl, IndexType.ClusteredPrimaryKey, "PartitionId", "ApplicationId");
		Index idx2 = sSContentDBSqlSchema.AddIndex("SSSApplication_NCI_AppName", tbl, IndexType.NonClusteredUnique, "PartitionId", "ApplicationName");
		sSContentDBSqlSchema.AddTVF("TVF_SSSApplication_PartId", idx, new ParameterRestriction("PartitionId"));
		sSContentDBSqlSchema.AddTVF("TVF_SSSApplication_PartIdAppId", idx, new ParameterRestriction("PartitionId"), new ParameterRestriction("ApplicationId"));
		sSContentDBSqlSchema.AddTVF("TVF_SSSApplication_PartIdAppName", idx2, new ParameterRestriction("PartitionId"), new ParameterRestriction("ApplicationName"));
		Table table = sSContentDBSqlSchema.AddTable("SSSApplicationAdministratorClaim", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "PartitionId", new Column("ApplicationId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ClaimTypeId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ClaimValue", SqlDbType.NVarChar, 2048, nullable: false), new Column("PartitionId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx3 = sSContentDBSqlSchema.AddIndex("SSSApplicationAdministratorClaim_CI", table, IndexType.ClusteredNonUnique, "PartitionId", "ApplicationId");
		sSContentDBSqlSchema.AddTVF("TVF_SSSApplicationAdministratorClaim_PartIdAppId", idx3, new ParameterRestriction("PartitionId"), new ParameterRestriction("ApplicationId"));
		sSContentDBSqlSchema.AddFKConstraint("FK_SSSApplicationAdministratorClaim_SSSApplication", table, new string[2] { "PartitionId", "ApplicationId" }, "SSSApplication", new string[2] { "PartitionId", "ApplicationId" }, ForeignKeyConstraint.FKOptions.OnUpdateCascade | ForeignKeyConstraint.FKOptions.OnDeleteCascade);
		sSContentDBSqlSchema.AddFKConstraint("FK_SSSApplicationAdministratorClaim_SSSClaims", table, new string[1] { "ClaimTypeId" }, "SSSClaims", new string[1] { "ClaimTypeId" }, ForeignKeyConstraint.FKOptions.None);
		Table table2 = sSContentDBSqlSchema.AddTable("SSSApplicationGroupClaim", PartitionOptions.AlwaysBRAndMWithIdentity, LargeValueTypesOffRowOption.NotApplicable, "PartitionId", new IdentityColumn("ClaimsId", SqlDbType.BigInt, "1,1", nullable: false), new Column("ApplicationId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ClaimTypeId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ClaimValue", SqlDbType.NVarChar, 2048, nullable: false), new Column("ClaimValueHash", SqlDbType.VarBinary, 2048, nullable: false), new Column("PartitionId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx4 = sSContentDBSqlSchema.AddIndex("SSSApplicationGroupClaim_CI", table2, IndexType.ClusteredNonUnique, "PartitionId", "ApplicationId");
		sSContentDBSqlSchema.AddTVF("TVF_SSSApplicationGroupClaim_PartIdAppId", idx4, new ParameterRestriction("PartitionId"), new ParameterRestriction("ApplicationId"));
		sSContentDBSqlSchema.AddFKConstraint("FK_SSSApplicationGroupClaim_SSSApplication", table2, new string[2] { "PartitionId", "ApplicationId" }, "SSSApplication", new string[2] { "PartitionId", "ApplicationId" }, ForeignKeyConstraint.FKOptions.OnUpdateCascade | ForeignKeyConstraint.FKOptions.OnDeleteCascade);
		sSContentDBSqlSchema.AddFKConstraint("FK_SSSApplicationGroupClaim_SSSClaims", table2, new string[1] { "ClaimTypeId" }, "SSSClaims", new string[1] { "ClaimTypeId" }, ForeignKeyConstraint.FKOptions.None);
		Table tbl2 = sSContentDBSqlSchema.AddTable("SSSApplicationGroupClaim_Secondary", PartitionOptions.AlwaysBRAndMWithIdentity, LargeValueTypesOffRowOption.NotApplicable, "PartitionId", new IdentityColumn("ClaimsId", SqlDbType.BigInt, "1,1", nullable: false), new Column("ApplicationId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ClaimTypeId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ClaimValue", SqlDbType.NVarChar, 2048, nullable: false), new Column("ClaimValueHash", SqlDbType.VarBinary, 2048, nullable: false), new Column("PartitionId", SqlDbType.UniqueIdentifier, nullable: false));
		sSContentDBSqlSchema.AddIndex("SSSApplicationGroupClaim_Secondary_CI", tbl2, IndexType.ClusteredNonUnique, "PartitionId", "ApplicationId");
		Table table3 = sSContentDBSqlSchema.AddTable("SSSApplicationTicketRedeemerClaim", PartitionOptions.AlwaysBRAndMWithIdentity, LargeValueTypesOffRowOption.NotApplicable, "PartitionId", new IdentityColumn("ClaimsId", SqlDbType.BigInt, "1,1", nullable: false), new Column("ApplicationId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ClaimTypeId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ClaimValue", SqlDbType.NVarChar, 2048, nullable: false), new Column("ClaimValueHash", SqlDbType.VarBinary, 2048, nullable: false), new Column("PartitionId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx5 = sSContentDBSqlSchema.AddIndex("SSSApplicationTicketRedeemerClaim_CI", table3, IndexType.ClusteredNonUnique, "PartitionId", "ApplicationId");
		sSContentDBSqlSchema.AddTVF("TVF_SSSApplicationTicketRedeemerClaim_PartIdAppId", idx5, new ParameterRestriction("PartitionId"), new ParameterRestriction("ApplicationId"));
		sSContentDBSqlSchema.AddFKConstraint("FK_SSSApplicationTicketRedeemerClaim_SSSApplication", table3, new string[2] { "PartitionId", "ApplicationId" }, "SSSApplication", new string[2] { "PartitionId", "ApplicationId" }, ForeignKeyConstraint.FKOptions.OnUpdateCascade | ForeignKeyConstraint.FKOptions.OnDeleteCascade);
		sSContentDBSqlSchema.AddFKConstraint("FK_SSSApplicationTicketRedeemerClaim_SSSClaims", table3, new string[1] { "ClaimTypeId" }, "SSSClaims", new string[1] { "ClaimTypeId" }, ForeignKeyConstraint.FKOptions.None);
		Table tbl3 = sSContentDBSqlSchema.AddTable("SSSApplicationTicketRedeemerClaim_Secondary", PartitionOptions.AlwaysBRAndMWithIdentity, LargeValueTypesOffRowOption.NotApplicable, "PartitionId", new IdentityColumn("ClaimsId", SqlDbType.BigInt, "1,1", nullable: false), new Column("ApplicationId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ClaimTypeId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ClaimValue", SqlDbType.NVarChar, 2048, nullable: false), new Column("ClaimValueHash", SqlDbType.VarBinary, 2048, nullable: false), new Column("PartitionId", SqlDbType.UniqueIdentifier, nullable: false));
		sSContentDBSqlSchema.AddIndex("SSSApplicationTicketRedeemerClaim_Secondary_CI", tbl3, IndexType.ClusteredNonUnique, "PartitionId", "ApplicationId");
		Table table4 = sSContentDBSqlSchema.AddTable("SSSApplicationFields", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "PartitionId", new Column("ApplicationId", SqlDbType.UniqueIdentifier, nullable: false), new Column("FieldId", SqlDbType.TinyInt, nullable: false), new Column("IsMasked", SqlDbType.Bit, nullable: false), new Column("CredentialType", SqlDbType.Int, nullable: false), new Column("FieldName", SqlDbType.NVarChar, 256, nullable: false), new Column("PartitionId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx6 = sSContentDBSqlSchema.AddIndex("SSSApplicationFields_CI", table4, IndexType.ClusteredNonUnique, "PartitionId", "ApplicationId", "FieldId");
		sSContentDBSqlSchema.AddTVF("TVF_SSSApplicationFields_PartIdAppId", idx6, new ParameterRestriction("PartitionId"), new ParameterRestriction("ApplicationId"));
		sSContentDBSqlSchema.AddFKConstraint("FK_SSSApplicationFields_SSSApplication", table4, new string[2] { "PartitionId", "ApplicationId" }, "SSSApplication", new string[2] { "PartitionId", "ApplicationId" }, ForeignKeyConstraint.FKOptions.OnUpdateCascade | ForeignKeyConstraint.FKOptions.OnDeleteCascade);
		Table table5 = sSContentDBSqlSchema.AddTable("SSSCredentials", PartitionOptions.AlwaysBRAndMWithIdentity, LargeValueTypesOffRowOption.Off, "PartitionId", new IdentityColumn("CredentialsId", SqlDbType.BigInt, "1,1", nullable: false), new Column("ApplicationId", SqlDbType.UniqueIdentifier, nullable: false), new Column("IdentityClaimTypeId", SqlDbType.UniqueIdentifier, nullable: false), new Column("IdentityClaimValueHash", SqlDbType.VarBinary, 32, nullable: false), new Column("Credentials", SqlDbType.VarBinary, -1, nullable: false), new Column("PartitionId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx7 = sSContentDBSqlSchema.AddIndex("SSSCredentials_PK", table5, IndexType.ClusteredPrimaryKey, "PartitionId", "ApplicationId", "IdentityClaimValueHash", "IdentityClaimTypeId");
		sSContentDBSqlSchema.AddTVF("TVF_SSSCredentials_PartIdAppId", idx7, new ParameterRestriction("PartitionId"), new ParameterRestriction("ApplicationId"));
		sSContentDBSqlSchema.AddTVF("TVF_SSSCredentials_PartIdAppIdClaimHash", idx7, new ParameterRestriction("PartitionId"), new ParameterRestriction("ApplicationId"), new ParameterRestriction("IdentityClaimValueHash"));
		sSContentDBSqlSchema.AddTVF("TVF_SSSCredentials_PartIdAppIdClaimHashClaimType", idx7, new ParameterRestriction("PartitionId"), new ParameterRestriction("ApplicationId"), new ParameterRestriction("IdentityClaimValueHash"), new ParameterRestriction("IdentityClaimTypeId"));
		sSContentDBSqlSchema.AddFKConstraint("FK_SSSCredentials_SSSApplication", table5, new string[2] { "PartitionId", "ApplicationId" }, "SSSApplication", new string[2] { "PartitionId", "ApplicationId" }, ForeignKeyConstraint.FKOptions.OnUpdateCascade | ForeignKeyConstraint.FKOptions.OnDeleteCascade);
		sSContentDBSqlSchema.AddFKConstraint("FK_SSSCredentials_SSSClaims", table5, new string[1] { "IdentityClaimTypeId" }, "SSSClaims", new string[1] { "ClaimTypeId" }, ForeignKeyConstraint.FKOptions.None);
		Table tbl4 = sSContentDBSqlSchema.AddTable("SSSCredentials_Secondary", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "PartitionId", new Column("CredentialsId", SqlDbType.BigInt, nullable: true), new Column("ApplicationId", SqlDbType.UniqueIdentifier, nullable: false), new Column("IdentityClaimTypeId", SqlDbType.UniqueIdentifier, nullable: false), new Column("IdentityClaimValue", SqlDbType.NVarChar, 2048, nullable: false), new Column("Credentials", SqlDbType.VarBinary, -1, nullable: false), new Column("PartitionId", SqlDbType.UniqueIdentifier, nullable: false));
		sSContentDBSqlSchema.AddIndex("SSSCredentials_Secondary_CI", tbl4, IndexType.ClusteredNonUnique, "PartitionId", "ApplicationId", "IdentityClaimTypeId");
		Table tbl5 = sSContentDBSqlSchema.AddTable("SSSClaims", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("ClaimTypeId", SqlDbType.UniqueIdentifier, nullable: false, "NEWID()"), new Column("ClaimType", SqlDbType.NVarChar, 2084, nullable: false), new Column("ClaimIssuer", SqlDbType.NVarChar, 2084, nullable: false));
		Index idx8 = sSContentDBSqlSchema.AddIndex("SSSClaims_PK", tbl5, IndexType.ClusteredPrimaryKey, "ClaimTypeId");
		sSContentDBSqlSchema.AddTVF("TVF_SSSClaims_ClaimTypeId", idx8, new ParameterRestriction("ClaimTypeId"));
		Table tbl6 = sSContentDBSqlSchema.AddTable("SSSTicket", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "PartitionId", new Column("TicketID", SqlDbType.UniqueIdentifier, nullable: false, "NEWID()"), new Column("PartitionId", SqlDbType.UniqueIdentifier, nullable: false), new Column("UserTicket", SqlDbType.VarBinary, 300, nullable: false), new Column("UtcTimeStamp", SqlDbType.DateTime, nullable: false, "GETUTCDATE()"));
		sSContentDBSqlSchema.AddIndex("SSSTicket_PK", tbl6, IndexType.ClusteredPrimaryKey, "PartitionId", "TicketID");
		Table tbl7 = sSContentDBSqlSchema.AddTable("SSSAudit", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "PartitionId", new Column("AuditId", SqlDbType.UniqueIdentifier, nullable: false, "NEWID()"), new Column("UserIdentityClaimType", SqlDbType.NVarChar, 1028, nullable: true), new Column("UserIdentityClaimValue", SqlDbType.NVarChar, 1028, nullable: true), new Column("UserIdentityClaimIssuer", SqlDbType.NVarChar, 1028, nullable: true), new Column("ActionType", SqlDbType.Int, nullable: false), new Column("ActionResultCode", SqlDbType.Int, nullable: false), new Column("ApplicationName", SqlDbType.NVarChar, 256, nullable: true), new Column("PartitionId", SqlDbType.UniqueIdentifier, nullable: true), new Column("SubscriptionId", SqlDbType.UniqueIdentifier, nullable: true), new Column("Info1", SqlDbType.NVarChar, 1028, nullable: true), new Column("Info2", SqlDbType.NVarChar, 1028, nullable: true), new Column("Info3", SqlDbType.NVarChar, 1028, nullable: true), new Column("Info4", SqlDbType.NVarChar, 1028, nullable: true), new Column("Info5", SqlDbType.NVarChar, 1028, nullable: true), new Column("Machine", SqlDbType.NVarChar, 256, nullable: false), new Column("AuditDateTime", SqlDbType.DateTime, nullable: false, "GETUTCDATE()"));
		Index idx9 = sSContentDBSqlSchema.AddIndex("SSSAudit_CI", tbl7, IndexType.ClusteredNonUnique, FillFactor.Full, "AuditDateTime", "PartitionId");
		sSContentDBSqlSchema.AddTVF("TVF_SSSAudit_AuditTime", idx9, new ParameterRestriction("AuditDateTime"));
		Table tbl8 = sSContentDBSqlSchema.AddTable("SSSConfig", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("PurgeAuditDays", SqlDbType.Int, nullable: false), new Column("EnableAudit", SqlDbType.Bit, nullable: false), new Column("Version", SqlDbType.DateTime, nullable: false, "GETUTCDATE()"));
		sSContentDBSqlSchema.AddIndex("SSSConfig_CI", tbl8, IndexType.ClusteredNonUnique, FillFactor.Full, "Version");
		Table tbl9 = sSContentDBSqlSchema.AddTable("SSSSecretMasterKey", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("ENCRYPTEDKEY", SqlDbType.VarBinary, 48, nullable: false), new Column("IV", SqlDbType.VarBinary, 48, nullable: false), new Column("CHECKSUM", SqlDbType.VarBinary, 96, nullable: false), new Column("LASTUPDATETIME", SqlDbType.DateTime, nullable: false, "GETDATE()"), new Column("VERSION", SqlDbType.Int, nullable: false));
		sSContentDBSqlSchema.AddIndex("SSSSecretMasterKey_PK", tbl9, IndexType.ClusteredPrimaryKey, FillFactor.Full, "VERSION");
		Table tbl10 = sSContentDBSqlSchema.AddTable("SSSState", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("STATUS", SqlDbType.Int, nullable: false), new Column("ACTION", SqlDbType.Int, nullable: false), new Column("OWNER", SqlDbType.UniqueIdentifier, nullable: false));
		sSContentDBSqlSchema.AddIndex("SSSState_PK", tbl10, IndexType.ClusteredPrimaryKey, "OWNER");
		Table tbl11 = sSContentDBSqlSchema.AddTable("SSSChangeKeyStatus", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new IdentityColumn("id", SqlDbType.Int, "1,1", nullable: false), new Column("KEYID", SqlDbType.NVarChar, 48, nullable: false), new Column("STATE", SqlDbType.NVarChar, 48, nullable: false), new Column("MESSAGE", SqlDbType.NVarChar, 512, nullable: false), new Column("DETAILS", SqlDbType.NVarChar, 2084, nullable: true), new Column("LASTUPDATETIME", SqlDbType.DateTime, nullable: false, "GETDATE()"));
		sSContentDBSqlSchema.AddIndex("SSSChangeKeyStatus_PK", tbl11, IndexType.ClusteredPrimaryKey, FillFactor.Full, "id");
		Table tbl12 = sSContentDBSqlSchema.AddTable("SSSChangeKeyToken", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new IdentityColumn("id", SqlDbType.Int, "1,1", nullable: false), new Column("TOKEN", SqlDbType.NVarChar, 48, nullable: false), new Column("EXPIRYTIME", SqlDbType.DateTime, nullable: false));
		sSContentDBSqlSchema.AddIndex("SSSChangeKeyToken_CI", tbl12, IndexType.ClusteredNonUnique, "TOKEN");
		Table tbl13 = sSContentDBSqlSchema.AddTable("SSSMasterKeyExchange", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("SERVERID", SqlDbType.UniqueIdentifier, nullable: false), new Column("PUBLICKEY", SqlDbType.VarBinary, 2048, nullable: false), new Column("KEYVERSION", SqlDbType.Int, nullable: true, "0"), new Column("ENCRYPTEDKEY", SqlDbType.VarBinary, 256, nullable: true), new Column("LASTUPDATETIME", SqlDbType.DateTime, nullable: false, "GETDATE()"));
		sSContentDBSqlSchema.AddIndex("SSSMasterKeyExchange_PK", tbl13, IndexType.ClusteredPrimaryKey, "SERVERID");
		Table tbl14 = sSContentDBSqlSchema.AddTable("SSSSecretMasterKey_Secondary", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("ENCRYPTEDKEY", SqlDbType.VarBinary, 48, nullable: false), new Column("IV", SqlDbType.VarBinary, 48, nullable: false), new Column("CHECKSUM", SqlDbType.VarBinary, 96, nullable: false), new Column("LASTUPDATETIME", SqlDbType.DateTime, nullable: false, "GETDATE()"), new Column("VERSION", SqlDbType.Int, nullable: false));
		sSContentDBSqlSchema.AddIndex("SSSSecretMasterKey_Secondary_PK", tbl14, IndexType.ClusteredPrimaryKey, FillFactor.Full, "VERSION");
		Table tbl15 = sSContentDBSqlSchema.AddTable("SSSConnectionSettings", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "PartitionId", new Column("ConnectionSettingsId", SqlDbType.UniqueIdentifier, nullable: false), new Column("PartitionId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ConnectionSettingsName", SqlDbType.NVarChar, 256, nullable: false), new Column("Description", SqlDbType.NVarChar, 1024, nullable: true), new Column("Type", SqlDbType.NVarChar, 256, nullable: false), new Column("Target", SqlDbType.NVarChar, 2084, nullable: true), new Column("AuthenticationMode", SqlDbType.NVarChar, 256, nullable: true), new Column("SSOApplicationId", SqlDbType.NVarChar, 1024, nullable: true), new Column("SSOProviderImplId", SqlDbType.NVarChar, 1024, nullable: true), new Column("ProxyTarget", SqlDbType.NVarChar, 2084, nullable: true), new Column("ProxySSOApplicationId", SqlDbType.NVarChar, 1024, nullable: true), new Column("ParentName", SqlDbType.NVarChar, 256, nullable: true), new Column("Properties", SqlDbType.NVarChar, 4000, nullable: true));
		Index idx10 = sSContentDBSqlSchema.AddIndex("PK_SSSConnectionSettings", tbl15, IndexType.ClusteredPrimaryKey, "PartitionId", "ConnectionSettingsId");
		Index idx11 = sSContentDBSqlSchema.AddIndex("SSSConnectionSettings_NCI_ConnSetName", tbl15, IndexType.NonClusteredUnique, "PartitionId", "ConnectionSettingsName");
		sSContentDBSqlSchema.AddTVF("TVF_SSSConnectionSettings_PartId", idx10, new ParameterRestriction("PartitionId"));
		sSContentDBSqlSchema.AddTVF("TVF_SSSConnectionSettings_PartIdConnSetId", idx10, new ParameterRestriction("PartitionId"), new ParameterRestriction("ConnectionSettingsId"));
		sSContentDBSqlSchema.AddTVF("TVF_SSSConnectionSettings_PartIdName", idx11, new ParameterRestriction("PartitionId"), new ParameterRestriction("ConnectionSettingsName"));
		Table tbl16 = sSContentDBSqlSchema.AddTable("SSSConfig_Temporary", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("PurgeAuditDays", SqlDbType.Int, nullable: false), new Column("EnableAudit", SqlDbType.Bit, nullable: false), new Column("Version", SqlDbType.DateTime, nullable: false, "GETUTCDATE()"));
		sSContentDBSqlSchema.AddIndex("SSSConfig_Temporary_CI", tbl16, IndexType.ClusteredNonUnique, FillFactor.Full, "Version");
		Table tbl17 = sSContentDBSqlSchema.AddTable("SSSSecretMasterKey_Temporary", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("ENCRYPTEDKEY", SqlDbType.VarBinary, 48, nullable: false), new Column("IV", SqlDbType.VarBinary, 48, nullable: false), new Column("CHECKSUM", SqlDbType.VarBinary, 96, nullable: false), new Column("LASTUPDATETIME", SqlDbType.DateTime, nullable: false, "GETDATE()"), new Column("VERSION", SqlDbType.Int, nullable: false));
		sSContentDBSqlSchema.AddIndex("SSSSecretMasterKey_Temporary_PK", tbl17, IndexType.ClusteredPrimaryKey, FillFactor.Full, "VERSION");
		Table tbl18 = sSContentDBSqlSchema.AddTable("SSSMasterKeyExchange_Temporary", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("SERVERID", SqlDbType.UniqueIdentifier, nullable: false), new Column("PUBLICKEY", SqlDbType.VarBinary, 2048, nullable: false), new Column("KEYVERSION", SqlDbType.Int, nullable: true, "0"), new Column("ENCRYPTEDKEY", SqlDbType.VarBinary, 256, nullable: true), new Column("LASTUPDATETIME", SqlDbType.DateTime, nullable: false, "GETDATE()"));
		sSContentDBSqlSchema.AddIndex("SSSMasterKeyExchange_Temporary_PK", tbl18, IndexType.ClusteredPrimaryKey, "SERVERID");
		string[] array = new string[17]
		{
			"SSSApplication", "SSSApplicationAdministratorClaim", "SSSApplicationFields", "SSSApplicationGroupClaim", "SSSApplicationTicketRedeemerClaim", "SSSAudit", "SSSChangeKeyToken", "SSSClaims", "SSSConfig", "SSSCredentials",
			"SSSConnectionSettings", "SSSMasterKeyExchange", "SSSSecretMasterKey", "SSSState", "SSSTicket", "SSSConfig_Temporary", "SSSMasterKeyExchange_Temporary"
		};
		string[] array2 = array;
		foreach (string text in array2)
		{
			string newPermission = string.Format(CultureInfo.InvariantCulture, "\n GRANT UPDATE ON [{0}].[{1}] TO [SPDataAccess]", new object[2] { sSContentDBSqlSchema.SchemaName, text });
			sSContentDBSqlSchema.Roles["SPDataAccess"].AddPermission(newPermission);
		}
		string[] array3 = new string[17]
		{
			"SSSApplication", "SSSApplicationAdministratorClaim", "SSSApplicationFields", "SSSApplicationGroupClaim", "SSSApplicationGroupClaim_Secondary", "SSSApplicationTicketRedeemerClaim", "SSSApplicationTicketRedeemerClaim_Secondary", "SSSAudit", "SSSChangeKeyToken", "SSSClaims",
			"SSSCredentials", "SSSCredentials_Secondary", "SSSConnectionSettings", "SSSSecretMasterKey", "SSSTicket", "SSSSecretMasterKey_Secondary", "SSSSecretMasterKey_Temporary"
		};
		array2 = array3;
		foreach (string text2 in array2)
		{
			string newPermission2 = string.Format(CultureInfo.InvariantCulture, "\n GRANT DELETE ON [{0}].[{1}] TO [SPDataAccess]", new object[2] { sSContentDBSqlSchema.SchemaName, text2 });
			sSContentDBSqlSchema.Roles["SPDataAccess"].AddPermission(newPermission2);
		}
		string[] array4 = new string[8] { "SSSApplicationGroupClaim_Secondary", "SSSApplicationTicketRedeemerClaim_Secondary", "SSSCredentials_Secondary", "SSSChangeKeyStatus", "SSSSecretMasterKey_Secondary", "SSSConfig_Temporary", "SSSSecretMasterKey_Temporary", "SSSMasterKeyExchange_Temporary" };
		array2 = array4;
		foreach (string text3 in array2)
		{
			string newPermission3 = string.Format(CultureInfo.InvariantCulture, "\n GRANT INSERT ON [{0}].[{1}] TO [SPDataAccess]", new object[2] { sSContentDBSqlSchema.SchemaName, text3 });
			sSContentDBSqlSchema.Roles["SPDataAccess"].AddPermission(newPermission3);
		}
		string[] array5 = new string[7] { "SSSApplicationGroupClaim_Secondary", "SSSApplicationTicketRedeemerClaim_Secondary", "SSSCredentials_Secondary", "SSSSecretMasterKey_Secondary", "SSSConfig_Temporary", "SSSSecretMasterKey_Temporary", "SSSMasterKeyExchange_Temporary" };
		array2 = array5;
		foreach (string text4 in array2)
		{
			string newPermission4 = string.Format(CultureInfo.InvariantCulture, "\n GRANT ALTER ON [{0}].[{1}] TO [SPDataAccess]", new object[2] { sSContentDBSqlSchema.SchemaName, text4 });
			sSContentDBSqlSchema.Roles["SPDataAccess"].AddPermission(newPermission4);
		}
		return sSContentDBSqlSchema;
	}

	public SSContentDBSqlSchema()
		: base("sss", foreignKeysEnforced: false)
	{
	}

	public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
	{
		return false;
	}

	internal override void GenerateSchemaForUpgrade(TextWriter sw)
	{
		throw new NotImplementedException();
	}

	internal override void GenerateSchemaForClean(TextWriter sw)
	{
		base.GenerateSchemaForClean(sw);
		GenerateCustomTypes(sw, dropExisting: true);
		GenerateTables(sw, dropExisting: false, createIfNotExists: true);
		GenerateTableOptions(sw);
		GenerateIndicies(sw, dropExisting: false, createIfNotExists: true);
		GenerateIndexOptions(sw);
		GenerateTVFs(sw, dropExisting: true);
		GenerateConstraints(sw, dropExisting: true, createIfNotExists: false);
	}

	internal override void GenerateRoles(TextWriter tw)
	{
		if (tw == null)
		{
			throw new ArgumentNullException("tw");
		}
		tw.WriteLine("\r\n//----------------------------------------------------------------------------\r\n/// <summary>\r\n///     Secure Store SQL Roles\r\n/// </summary>\r\n/// <owner alias='shizou' />\r\n///----------------------------------------------------------------------------\r\n");
		base.GenerateRoles(tw);
	}
}
