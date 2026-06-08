using Microsoft.SharePoint.ApplicationServices;

namespace Microsoft.SharePoint.IdentityModel;

internal class AuthorizationActorException : SPOAuthException
{
	public AuthorizationActorException(string errorMessage)
		: base(errorMessage)
	{
	}
}
