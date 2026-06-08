namespace Microsoft.Owin.Security;

public class AuthenticationResponseChallenge
{
	public string[] AuthenticationTypes { get; private set; }

	public AuthenticationProperties Properties { get; private set; }

	public AuthenticationResponseChallenge(string[] authenticationTypes, AuthenticationProperties properties)
	{
		AuthenticationTypes = authenticationTypes;
		Properties = properties ?? new AuthenticationProperties();
	}
}
