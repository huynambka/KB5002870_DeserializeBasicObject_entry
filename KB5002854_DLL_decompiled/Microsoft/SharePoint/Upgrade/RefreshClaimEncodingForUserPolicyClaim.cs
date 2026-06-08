namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.20.0")]
internal sealed class RefreshClaimEncodingForUserPolicyClaim : RefreshClaimEncoding
{
	public override string Name => "RefreshClaimEncodingForUserPolicyClaim";

	public override string Description => "Upgrade action to get the claim encodings properly refreshed for the user policy attributes claim type.";

	protected override bool ForceUpdate => true;
}
