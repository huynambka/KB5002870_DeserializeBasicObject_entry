namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory;

public enum AuthenticationMethod
{
	Min,
	Password,
	Digest,
	ProxyAuth,
	InfoCard,
	DAToken,
	Sha1RememberMyPassword,
	LMPasswordHash,
	ADFSFederatedToken,
	EID,
	DeviceID,
	MD5,
	EncProxyPasswordHash,
	LWAFederation,
	SHA1HashedPassword,
	SecurePin,
	SecurePinReset,
	SAML20PostSimpleSign,
	SAML20Post,
	OneTimeCode
}
