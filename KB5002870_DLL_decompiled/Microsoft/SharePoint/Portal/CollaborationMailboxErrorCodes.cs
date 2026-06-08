namespace Microsoft.SharePoint.Portal;

internal enum CollaborationMailboxErrorCodes
{
	OauthNotSupportedOverHttp = 101,
	AssociatedOwnersGroupNull,
	ExchangeTeamMailboxDomainNotSet,
	ExchangeAppPrincipalNotFound,
	ExchangeAppPrincipalMissingPermissions
}
