using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Data;

namespace Microsoft.Office.SecureStoreService.Server;

internal interface ISecureStoreDatabaseProvider
{
	string SchemaName { get; }

	void GrantAccess(string name);

	SqlSession GetSession(Guid? partitionId, bool forceGetContentDbSession);

	IEnumerable<SqlSession> GetAllSessions();

	SPSqlCommand GetCreateApplicationCommad(Guid partitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims, ISecureStoreCryptoProvider cryptoProvider, byte[] checksum, byte[] secureKey, int maxTargetApplicationsPerTenant);

	SPSqlCommand GetUpdateApplicationCommad(Guid partitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims, byte[] credentials, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims, byte[] checksum, ISecureStoreCryptoProvider cryptoProvider, byte[] secureKey);

	SPSqlCommand GetDeleteApplicationCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims);

	SPSqlCommand GetApplicationClaimsCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims);

	SPSqlCommand GetApplicationGroupClaimsCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims);

	SPSqlCommand GetApplicationAdminClaimsCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims);

	SPSqlCommand GetApplicationTicketClaimsCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims);

	SPSqlCommand GetApplicationCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool userApplication, bool verifyAdminClaims);

	SPSqlCommand GetApplicationsForPartitionCommad(Guid partitionId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims, bool member);

	SPSqlCommand GetApplicationFields(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool userApplication, bool verifyAdminClaims);

	SPSqlCommand GetCredentialsSetCommand(Guid partitionId, string applicationId, SecureStoreServiceClaim claim, byte[] claimValue, byte[] credentials, bool isGroupCredentials, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims, byte[] checksum);

	SPSqlCommand GetCredentialsGetCommand(Guid partitionId, string applicationId, SecureStoreServiceClaim identifierClaim, byte[] claimValue, bool restricted, out SqlParameter paramCredentialManagementUrl);

	SPSqlCommand GetDeleteUserCredentialsCommand(Guid partitionId, string applicationId, SecureStoreServiceClaim claim, byte[] claimValue, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims);

	SPSqlCommand GetDeleteAllUserCredentialsCommand(Guid partitionId, SecureStoreServiceClaim claim, byte[] claimValue);

	SPSqlCommand GetUserTicketCommand(Guid partitionId, byte[] ticket, SecureStoreServiceClaim identifierClaim, byte[] checksum);

	SPSqlCommand GetCredentialsUsingTicketCommand(Guid partitionId, string applicationId, SecureStoreServiceClaim identifierClaim, byte[] claimValue, byte[] ticket);

	SPSqlCommand GetInsertAuditItemCommad(SecureStoreServiceClaim claim, AuditAction.AuditActionType actionType, AuditAction.AuditResult actionResult, string applicationId, Guid? partitionId, Guid? subscriptionId, string info1, string info2, string info3, string info4, string info5);

	SPSqlCommand GetPurgeAuditCommand(int purgeAuditDays);

	SPSqlCommand GetPurgeTicketCommand();

	SPSqlCommand GetSetConfigCommand(SecureStoreConfig config);

	SPSqlCommand GetReadConfigCommand();

	SPSqlCommand GetCreateConnectionSettingsCommand(Guid partitionId, ConnectionSettings connectionSettings);

	SPSqlCommand GetConnectionSettingsCommand(Guid partitionId, string name, bool includeCredentials, SecureStoreServiceClaim identifierClaim, byte[] claimValue, out SqlParameter paramCredentialManagementUrl, out SqlParameter paramTargetCredentialsFound, out SqlParameter paramProxyCredentialsFound);

	SPSqlCommand GetChildConnectionSettingsCommand(Guid partitionId, string parentName);

	SPSqlCommand GetAllConnectionSettingsCommand(Guid partitionId, ConnectionSettingsType type);

	SPSqlCommand GetUpdateConnectionSettingsCommand(Guid partitionId, ConnectionSettings connectionSettings);

	SPSqlCommand GetDeleteConnectionSettingsCommand(Guid partitionId, string name);

	SqlCommand GetSetChangeKeyStatusCommand(string keyId, string state, string message, string details);

	SqlCommand GetReserveKeyChangeTokenCommand(string token);

	SqlCommand GetValidateKeyChangeTokenCommand(string token);

	SqlCommand GetPurgeKeyChangeTokenCommand(string token);

	SqlCommand GetPublishPublicKeyCommand(Guid serverId, byte[] publicKey);

	SqlCommand GetGetApplicationServersKeyStatusCommand();

	SqlCommand GetUpdateApplicationServersKeyStatusCommand(string updatedStatusXml);

	SqlCommand GetPrepareSecondaryTables();

	SqlCommand GetPublishSecondaryTables();

	bool MasterSecretKeyExists();

	byte[] GetChecksum();

	void GetEncryptedMasterKey(out byte[] encryptedMasterKey, out byte[] initializationVector, out byte[] checksum, out int version);

	void SetEncryptedMasterKey(byte[] encryptedMasterKey, byte[] initializationVector, byte[] checksum, out int version);

	void SetEncryptedMasterKey(SqlSession session, byte[] encryptedMasterKey, byte[] initializationVector, byte[] checksum, out int version);
}
