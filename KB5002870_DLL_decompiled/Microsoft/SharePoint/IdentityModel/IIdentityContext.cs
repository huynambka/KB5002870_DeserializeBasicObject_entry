using System.IdentityModel.Tokens;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal interface IIdentityContext
{
	SecurityToken SecurityToken { get; }

	ClaimsIdentityCollection Identity { get; }

	SPIncomingOAuthIdentityType IdentityType { get; }

	bool IsTrustedForDelegation { get; }

	SPIncomingTokenType TokenType { get; }

	bool? DoesTokenMandatePersistentSession { get; }

	SPAuthenticationSessionAttributes SessionAttributes { get; }
}
