using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.16.0")]
internal class UpdatePowerBIFairfaxWellKnownAppPrincipals : SPWebServiceAction
{
	public override string Description => "Update PowerBI Fairfax Well Known App Principals in the farm.";

	public override void Upgrade()
	{
		SPWebService webService = base.WebService;
		if (webService.Id == SPWebService.ContentService.Id && SPFarm.Local.InitializationSettings.GetValueOrDefault("AllowCreateWellKnownPrincipals", defaultValue: false))
		{
			SPWellKnownAppPrincipal wellKnownAppPrincipal = null;
			if (!SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal("fc4979e5-0aa5-429f-b13a-5d1365be5566", out wellKnownAppPrincipal))
			{
				SPWellKnownAppPrincipal.Create("fc4979e5-0aa5-429f-b13a-5d1365be5566", "<AppPermissionRequests AllowAppOnlyPolicy=\"false\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>", webService);
			}
		}
	}
}
