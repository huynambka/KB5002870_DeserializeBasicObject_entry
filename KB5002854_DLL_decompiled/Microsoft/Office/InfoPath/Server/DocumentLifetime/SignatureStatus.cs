namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal enum SignatureStatus
{
	Valid,
	Invalid,
	Revoked,
	NotTrusted,
	Expired,
	RevocationNotVerified,
	Error
}
