namespace Microsoft.SharePoint.Utilities;

internal class SPSharedRequestContext
{
	public string TidClaim;

	public string PermClaim;

	public string AppCtxClaim;

	public string ClientAppTokenVersionClaim;

	public string ClientAppDisplayNameClaim;

	public string AppDisplayNameClaim;

	public string AssertingAppId;

	public bool IsPreAuthWopiRequest;

	public bool IsAppPlusUserWopiRequest;

	public bool IsAppOnlyWopiRequest;

	public bool IsProofTokenScenario;
}
