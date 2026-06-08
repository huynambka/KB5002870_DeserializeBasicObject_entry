namespace Microsoft.SharePoint.IdentityServices;

internal static class ApplicationSecurityTokenRequestType
{
	internal const string ApplicationToken = "application/issue";

	internal const string DelegationToken = "delegation/issue";

	internal const string AuthenticatorToken = "authenticator/issue";

	internal const string LoopbackToken = "loopback/issue";

	internal const string AppPlusUserWopiToken = "appplususerwopi/issue";

	internal const string AppOnlyWopiToken = "apponlywopi/issue";

	internal const string ImpersonationToken = "impersonation/issue";

	internal const string PreAuthWopiToken = "preauthwopi/issue";

	internal const string ProofToken = "proof/issue";

	internal const string EstsToken = "ests/issue";

	internal const string CrossTenantToken = "crosstenant/issue";

	internal const string AssertionToken = "assertion/issue";
}
