namespace Microsoft.SharePoint.Administration;

internal class SetResourceSecurityHandler : SPUnattendFarmJoinHandler
{
	public override string ExpectKey => "SetResourcesSecurity";

	public override string ExpectValue => "true";

	protected override void SPFarm_Joined(object sender, SPFarmJoinEventArgs e)
	{
		SPResourceAccess.SecureResources(isSingleBox: false, null);
	}
}
