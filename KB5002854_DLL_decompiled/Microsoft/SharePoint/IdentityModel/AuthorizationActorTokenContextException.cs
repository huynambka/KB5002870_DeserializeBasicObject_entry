using Microsoft.SharePoint.ApplicationServices;

namespace Microsoft.SharePoint.IdentityModel;

internal class AuthorizationActorTokenContextException : SPOAuthException
{
	public AuthorizationActorTokenContextException(string errorMessage)
		: base(errorMessage)
	{
	}
}
