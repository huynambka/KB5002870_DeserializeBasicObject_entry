using Microsoft.Office.ConnectedServices.Identity;

namespace Microsoft.Office.Web.Common;

public class AuthenticatorInfo
{
	public string LoggingName { get; private set; }

	public IContextAuthenticator Authenticator { get; private set; }

	public static AuthenticatorInfo Msa => new AuthenticatorInfo("MSA", new CompactAuth());

	public static AuthenticatorInfo OrgId => new AuthenticatorInfo("OrgID", new DelegateAuth(Scope.All, DelegateAuthProvider.AAD));

	protected AuthenticatorInfo(string loggingName, IContextAuthenticator authenticator)
	{
		LoggingName = loggingName;
		Authenticator = authenticator;
	}
}
