namespace Microsoft.SharePoint.ApplicationServices;

internal enum SPOAuthErrorCode
{
	None = 0,
	SslIsRequired = 3000000,
	InvalidToken = 3000001,
	ExpiredToken = 3000002,
	InvalidAudienceUri = 3000003,
	InvalidSignature = 3000006,
	InternalErrorOccured = 3000007,
	MissingTrustedForDelegationClaim = 3000010,
	IssuerNameAndNameIdMismatch = 3000011,
	GenericException = 3001000,
	NoUserFound = 3001001,
	MultipleUsersFound = 3001002,
	InvalidScope = 3001003,
	InvalidRole = 3001004,
	PolicyEnforced = 3001005,
	MissingAlgorithm = 3005004
}
