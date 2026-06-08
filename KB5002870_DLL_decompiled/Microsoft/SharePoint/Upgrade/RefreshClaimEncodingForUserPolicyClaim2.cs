namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.22.0")]
internal sealed class RefreshClaimEncodingForUserPolicyClaim2 : RefreshClaimEncoding
{
	public override string Name => "RefreshClaimEncodingForUserPolicyClaim2";

	public override string Description => "Upgrade action to get the claim encodings properly refreshed for the user policy attributes claim type, now with the claim added to FillClaimTypes";

	protected override bool ForceUpdate => true;
}
