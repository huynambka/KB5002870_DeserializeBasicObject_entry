namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.7.0")]
internal sealed class RefreshClaimEncodingForGroupObjectId : RefreshClaimEncoding
{
	public override string Name => "RefreshClaimEncodingForGroupObjectId";

	public override string Description => "Adds claim encoding for SPClaimTypes.GroupObjectId";

	protected override bool ForceUpdate => true;
}
