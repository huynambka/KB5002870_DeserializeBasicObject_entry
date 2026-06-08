namespace Microsoft.SharePoint.IdentityModel;

internal class EvoStsApp
{
	public string[] Scopes { get; set; }

	public string[] Roles { get; set; }

	public string AppId { get; set; }

	public bool ClientAppAssertionAllowed { get; set; }

	public SPAuthenticationPolicyImplemented PoliciesImplemented { get; set; }

	public string[] ClientAppsPolicy { get; set; }

	public EvoStsApp()
	{
		ClientAppAssertionAllowed = false;
		PoliciesImplemented = SPAuthenticationPolicyImplemented.NoPolicyImplemented;
	}
}
