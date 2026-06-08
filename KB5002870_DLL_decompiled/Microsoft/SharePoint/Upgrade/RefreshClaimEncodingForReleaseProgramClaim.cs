namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.3.0")]
internal sealed class RefreshClaimEncodingForReleaseProgramClaim : RefreshClaimEncoding
{
	public override string Name => "RefreshClaimEncodingForReleaseProgramClaimType";

	public override string Description => "Upgrade action to get the claim encodings properly refreshed for the ReleaseProgram claim type";

	protected override bool ForceUpdate => true;
}
