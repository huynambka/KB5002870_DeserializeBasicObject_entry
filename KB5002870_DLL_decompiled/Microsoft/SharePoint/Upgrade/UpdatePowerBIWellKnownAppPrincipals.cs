using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.3.0")]
internal class UpdatePowerBIWellKnownAppPrincipals : SPWebServiceAction
{
	public override string Description => "Update PowerBI Well Known App Principals in the farm.";

	public override void Upgrade()
	{
		SPWebService webService = base.WebService;
		if (webService.Id == SPWebService.ContentService.Id && SPFarm.Local.InitializationSettings.GetValueOrDefault("AllowCreateWellKnownPrincipals", defaultValue: false))
		{
			SPWellKnownAppPrincipal wellKnownAppPrincipal = null;
			if (!SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal("00000009-0000-0000-c000-000000000000", out wellKnownAppPrincipal))
			{
				SPWellKnownAppPrincipal.Create("00000009-0000-0000-c000-000000000000", "<AppPermissionRequests AllowAppOnlyPolicy=\"false\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>", webService);
			}
		}
	}
}
