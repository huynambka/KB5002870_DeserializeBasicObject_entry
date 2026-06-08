namespace Microsoft.SharePoint.Administration;

internal class SetSPORoamingAppsHandler : SPUnattendFarmCreationHandler
{
	public override string ExpectKey => "SPORoamingAppsEnabled";

	public override string ExpectValue => "true";

	protected override void SPFarm_Creating(object sender, SPFarmCreationEventArgs e)
	{
		if (e != null && e.Farm != null)
		{
			e.Farm.Properties["SPO-RoamingAppsEnabled"] = true;
		}
	}
}
