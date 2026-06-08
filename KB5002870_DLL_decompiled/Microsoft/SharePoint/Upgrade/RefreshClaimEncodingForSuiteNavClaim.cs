namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.4.0")]
internal sealed class RefreshClaimEncodingForSuiteNavClaim : RefreshClaimEncoding
{
	public override string Name => "RefreshClaimEncodingForSuiteNavClaim";

	public override string Description => "Upgrade action to get the claim encodings properly refreshed for the SuiteNav claim type";

	protected override bool ForceUpdate => true;
}
