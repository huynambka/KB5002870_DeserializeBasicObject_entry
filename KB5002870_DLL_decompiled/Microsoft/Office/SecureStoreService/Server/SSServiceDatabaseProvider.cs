using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.SecureStoreService.Server;

internal class SSServiceDatabaseProvider : ISecureStoreDatabaseProvider
{
	private SqlSession session;

	private SecureStoreServiceDatabase database;

	public string SchemaName => "dbo";

	public SSServiceDatabaseProvider(SecureStoreServiceDatabase database)
	{
		if ((SPPersistedObject)(object)database == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("database");
		}
		this.database = database;
		session = database.SqlSession;
	}

	public void GrantAccess(string name)
	{
		database.GrantAccess(name);
	}

	public SqlSession GetSession(Guid? partitionId, bool forceGetContentDbSession)
	{
		ULS.SendTraceTag(6603299u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SSServiceDatabaseProvider.GetSession invoked.");
		if (forceGetContentDbSession)
		{
			ULS.SendTraceTag(7903392u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SSServiceDatabaseProvider.GetSession invoked for partition {0} with option forceGetContentDbSession, which is an invalid request.", partitionId.Value);
		}
		return session;
	}

	public IEnumerable<SqlSession> GetAllSessions()
	{
		yield return session;
	}

	public SPSqlCommand GetCreateApplicationCommad(Guid partitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims, ISecureStoreCryptoProvider cryptoProvider, byte[] checksum, byte[] secureKey, int maxTargetApplicationsPerTenant)
	{
		return CommandBuilder.GetCreateApplicationCommad(partitionId, application, applicationFields, applicationClaims, cryptoProvider, checksum, secureKey, maxTargetApplicationsPerTenant);
	}

	public SPSqlCommand GetUpdateApplicationCommad(Guid partitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims, byte[] credentials, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims, byte[] checksum, ISecureStoreCryptoProvider cryptoProvider, byte[] secureKey)
	{
		return CommandBuilder.GetUpdateApplicationCommad(partitionId, application, applicationFields, applicationClaims, credentials, currentUserClaims, verifyAdminClaims, checksum, cryptoProvider, secureKey);
	}

	public SPSqlCommand GetDeleteApplicationCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		return CommandBuilder.GetDeleteApplicationCommad(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
	}

	public SPSqlCommand GetApplicationClaimsCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		return CommandBuilder.GetApplicationClaimsCommad(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
	}

	public SPSqlCommand GetApplicationGroupClaimsCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		return CommandBuilder.GetApplicationGroupClaimsCommad(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
	}

	public SPSqlCommand GetApplicationAdminClaimsCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		return CommandBuilder.GetApplicationAdminClaimsCommad(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
	}

	public SPSqlCommand GetApplicationTicketClaimsCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		return CommandBuilder.GetApplicationTicketClaimsCommad(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
	}

	public SPSqlCommand GetApplicationCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool userApplication, bool verifyAdminClaims)
	{
		return CommandBuilder.GetApplicationCommad(partitionId, applicationId, currentUserClaims, userApplication, verifyAdminClaims);
	}

	public SPSqlCommand GetApplicationsForPartitionCommad(Guid partitionId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims, bool member)
	{
		return CommandBuilder.GetApplicationsForPartitionCommad(partitionId, currentUserClaims, verifyAdminClaims, member);
	}

	public SPSqlCommand GetApplicationFields(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool userApplication, bool verifyAdminClaims)
	{
		return CommandBuilder.GetApplicationFields(partitionId, applicationId, currentUserClaims, userApplication, verifyAdminClaims);
	}

	public SPSqlCommand GetCredentialsSetCommand(Guid partitionId, string applicationId, SecureStoreServiceClaim claim, byte[] claimValue, byte[] credentials, bool isGroupCredentials, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims, byte[] checksum)
	{
		return CommandBuilder.GetCredentialsSetCommand(partitionId, applicationId, claim, claimValue, credentials, isGroupCredentials, currentUserClaims, verifyAdminClaims, checksum);
	}

	public SPSqlCommand GetCredentialsGetCommand(Guid partitionId, string applicationId, SecureStoreServiceClaim identifierClaim, byte[] claimValue, bool restricted, out SqlParameter paramCredentialManagementUrl)
	{
		return CommandBuilder.GetCredentialsGetCommand(partitionId, applicationId, identifierClaim, claimValue, restricted, out paramCredentialManagementUrl);
	}

	public SPSqlCommand GetDeleteUserCredentialsCommand(Guid partitionId, string applicationId, SecureStoreServiceClaim claim, byte[] claimValue, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		return CommandBuilder.GetDeleteUserCredentialsCommand(partitionId, applicationId, claim, claimValue, currentUserClaims, verifyAdminClaims);
	}

	public SPSqlCommand GetDeleteAllUserCredentialsCommand(Guid partitionId, SecureStoreServiceClaim claim, byte[] claimValue)
	{
		return CommandBuilder.GetDeleteAllUserCredentialsCommand(partitionId, claim, claimValue);
	}

	public SPSqlCommand GetUserTicketCommand(Guid partitionId, byte[] ticket, SecureStoreServiceClaim identifierClaim, byte[] checksum)
	{
		return CommandBuilder.GetUserTicketCommand(partitionId, ticket, identifierClaim, checksum);
	}

	public SPSqlCommand GetCredentialsUsingTicketCommand(Guid partitionId, string applicationId, SecureStoreServiceClaim identifierClaim, byte[] claimValue, byte[] ticket)
	{
		return CommandBuilder.GetCredentialsUsingTicketCommand(partitionId, applicationId, identifierClaim, claimValue, ticket);
	}

	public SPSqlCommand GetInsertAuditItemCommad(SecureStoreServiceClaim claim, AuditAction.AuditActionType actionType, AuditAction.AuditResult actionResult, string applicationId, Guid? partitionId, Guid? subscriptionId, string info1, string info2, string info3, string info4, string info5)
	{
		return CommandBuilder.GetInsertAuditItemCommad(claim, actionType, actionResult, applicationId, partitionId, subscriptionId, info1, info2, info3, info4, info5);
	}

	public SPSqlCommand GetPurgeAuditCommand(int purgeAuditDays)
	{
		return CommandBuilder.GetPurgeAuditCommand(purgeAuditDays);
	}

	public SPSqlCommand GetPurgeTicketCommand()
	{
		return CommandBuilder.GetPurgeTicketCommand();
	}

	public SPSqlCommand GetSetConfigCommand(SecureStoreConfig config)
	{
		return CommandBuilder.GetSetConfigCommand(config);
	}

	public SPSqlCommand GetReadConfigCommand()
	{
		return CommandBuilder.GetReadConfigCommand();
	}

	public SPSqlCommand GetCreateConnectionSettingsCommand(Guid partitionId, ConnectionSettings connectionSettings)
	{
		return CommandBuilder.GetCreateConnectionSettingsCommand(partitionId, connectionSettings);
	}

	public SPSqlCommand GetConnectionSettingsCommand(Guid partitionId, string name, bool includeCredentials, SecureStoreServiceClaim identifierClaim, byte[] claimValue, out SqlParameter paramCredentialManagementUrl, out SqlParameter paramTargetCredentialsFound, out SqlParameter paramProxyCredentialsFound)
	{
		return CommandBuilder.GetConnectionSettingsCommand(partitionId, name, includeCredentials, identifierClaim, claimValue, out paramCredentialManagementUrl, out paramTargetCredentialsFound, out paramProxyCredentialsFound);
	}

	public SPSqlCommand GetChildConnectionSettingsCommand(Guid partitionId, string parentName)
	{
		return CommandBuilder.GetChildConnectionSettingsCommand(partitionId, parentName);
	}

	public SPSqlCommand GetAllConnectionSettingsCommand(Guid partitionId, ConnectionSettingsType type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return CommandBuilder.GetAllConnectionSettingsCommand(partitionId, type);
	}

	public SPSqlCommand GetUpdateConnectionSettingsCommand(Guid partitionId, ConnectionSettings connectionSettings)
	{
		return CommandBuilder.GetUpdateConnectionSettingsCommand(partitionId, connectionSettings);
	}

	public SPSqlCommand GetDeleteConnectionSettingsCommand(Guid partitionId, string name)
	{
		return CommandBuilder.GetDeleteConnectionSettingsCommand(partitionId, name);
	}

	public SqlCommand GetSetChangeKeyStatusCommand(string keyId, string state, string message, string details)
	{
		return CommandBuilder.GetSetChangeKeyStatusCommand(keyId, state, message, details);
	}

	public SqlCommand GetReserveKeyChangeTokenCommand(string token)
	{
		return CommandBuilder.GetReserveKeyChangeTokenCommand(token);
	}

	public SqlCommand GetValidateKeyChangeTokenCommand(string token)
	{
		return CommandBuilder.GetValidateKeyChangeTokenCommand(token);
	}

	public SqlCommand GetPurgeKeyChangeTokenCommand(string token)
	{
		return CommandBuilder.GetPurgeKeyChangeTokenCommand(token);
	}

	public SqlCommand GetPublishPublicKeyCommand(Guid serverId, byte[] publicKey)
	{
		return CommandBuilder.GetPublishPublicKeyCommand(serverId, publicKey);
	}

	public SqlCommand GetGetApplicationServersKeyStatusCommand()
	{
		return CommandBuilder.GetGetApplicationServersKeyStatusCommand();
	}

	public SqlCommand GetUpdateApplicationServersKeyStatusCommand(string updatedStatusXml)
	{
		return CommandBuilder.GetUpdateApplicationServersKeyStatusCommand(updatedStatusXml);
	}

	public SqlCommand GetPrepareSecondaryTables()
	{
		return CommandBuilder.GetPrepareSecondaryTables();
	}

	public SqlCommand GetPublishSecondaryTables()
	{
		return CommandBuilder.GetPublishSecondaryTables();
	}

	public bool MasterSecretKeyExists()
	{
		return database.MasterSecretKeyExists;
	}

	public byte[] GetChecksum()
	{
		return database.Checksum;
	}

	public void GetEncryptedMasterKey(out byte[] encryptedMasterKey, out byte[] initializationVector, out byte[] checksum, out int version)
	{
		database.GetEncryptedMasterKey(out encryptedMasterKey, out initializationVector, out checksum, out version);
	}

	public void SetEncryptedMasterKey(byte[] encryptedMasterKey, byte[] initializationVector, byte[] checksum, out int version)
	{
		database.SetMasterSecretKey(encryptedMasterKey, initializationVector, checksum, out version);
	}

	public void SetEncryptedMasterKey(SqlSession session, byte[] encryptedMasterKey, byte[] initializationVector, byte[] checksum, out int version)
	{
		database.SetMasterSecretKey(encryptedMasterKey, initializationVector, checksum, session, out version);
	}
}
