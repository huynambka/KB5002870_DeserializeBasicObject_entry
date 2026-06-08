namespace Microsoft.SharePoint.IdentityModel;

internal class SPAcsApp
{
	public string AppId { get; set; }

	public SPAuthenticationPolicyImplemented PoliciesImplemented { get; set; }

	public SPAcsApp()
	{
		PoliciesImplemented = SPAuthenticationPolicyImplemented.NoPolicyImplemented;
	}
}
