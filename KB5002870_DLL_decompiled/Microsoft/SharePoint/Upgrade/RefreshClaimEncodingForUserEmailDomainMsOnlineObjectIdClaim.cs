namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.11.0")]
internal sealed class RefreshClaimEncodingForUserEmailDomainMsOnlineObjectIdClaim : RefreshClaimEncoding
{
	public override string Name => "RefreshClaimEncodingForUserEmailDomainMsOnlineObjectIdClaim";

	public override string Description => "Upgrade action to get the claim encodings properly refreshed for the UserEmailDomain and MsOnlineObjectId claim type.";

	protected override bool ForceUpdate => true;
}
