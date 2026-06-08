namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.10.0")]
internal sealed class RefreshClaimEncodingForSharing : RefreshClaimEncoding
{
	public override string Name => "RefreshClaimEncodingForSharing";

	public override string Description => "Adds claim encoding for SPClaimTypes.Sharing";

	protected override bool ForceUpdate => true;
}
