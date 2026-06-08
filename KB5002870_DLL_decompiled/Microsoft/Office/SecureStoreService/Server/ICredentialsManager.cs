using System;
using System.Collections.Generic;

namespace Microsoft.Office.SecureStoreService.Server;

internal interface ICredentialsManager
{
	ISecureStoreCryptoProvider SecureStoreCryptoProvider { get; }

	void DeleteAllUserCredentials(Guid partitionId, SecureStoreServiceClaim claim);

	void DeleteCredentials(Guid partitionId, string applicationId);

	void DeleteUserCredentials(Guid partitionId, string applicationId, SecureStoreServiceClaim claim, bool verifyAdminClaims);

	SerializableSecureStoreCredentialCollection GetCredentials(Guid partitionId, string applicationId);

	byte[] GetMasterSecret();

	byte[] GetMasterSecretChecksum();

	bool GetReencryptedGroupCredentials(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> groupClaims, bool restricted, out byte[] reencryptedData, out byte[] keyChecksum);

	SerializableSecureStoreCredentialCollection GetRestrictedCredentials(Guid partitionId, string applicationId);

	string IssueTicket(Guid partitionId);

	SerializableSecureStoreCredentialCollection RedeemTicket(Guid partitionId, string applicationId, string base64EncodedTicket);

	void RefreshMasterKey();

	void SetCredentials(Guid partitionId, string applicationId, SerializableSecureStoreCredentialCollection credentials);

	void SetGroupCredentials(Guid partitionId, string applicationId, SerializableSecureStoreCredentialCollection credentials, bool verifyAdminClaims);

	void SetUserCredentials(Guid partitionId, string applicationId, SecureStoreServiceClaim claim, SerializableSecureStoreCredentialCollection credentials, bool verifyAdminClaims);

	void ValidateMasterkey();
}
