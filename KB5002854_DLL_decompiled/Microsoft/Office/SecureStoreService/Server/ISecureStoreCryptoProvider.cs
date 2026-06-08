using System;
using System.Collections.Generic;

namespace Microsoft.Office.SecureStoreService.Server;

internal interface ISecureStoreCryptoProvider
{
	bool Decrypt(byte[] crypt, out IList<SecureStoreServiceClaim> claims, out SerializableSecureStoreCredentialCollection credentials, byte[] secureKey);

	bool Decrypt(byte[] secureKey, byte[] crypt, out byte[] plainText);

	bool DecryptTicket(string base64Encodedticket, out Guid? ticketParitionId, out byte[] plainTicket, out SecureStoreServiceClaim identityClaim, out IList<SecureStoreServiceClaim> claims, byte[] secureKey);

	byte[] Encrypt(IList<SecureStoreServiceClaim> claims, SerializableSecureStoreCredentialCollection credentials, byte[] secureKey);

	byte[] Encrypt(byte[] secureKey, byte[] plainText);

	byte[] GetHash256(string plainText);

	void IssueTicket(SecureStoreServiceClaim identityClaim, IList<SecureStoreServiceClaim> claims, Guid partitionId, out string base64Encodedticket, out byte[] plainTicket, byte[] secureKey);

	byte[] Reencrypt(byte[] crypt, byte[] oldSecureKey, byte[] newSecureKey);
}
