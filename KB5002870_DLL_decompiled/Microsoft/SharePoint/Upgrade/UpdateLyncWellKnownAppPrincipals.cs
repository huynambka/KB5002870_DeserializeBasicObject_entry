using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.2.0")]
internal class UpdateLyncWellKnownAppPrincipals : SPWebServiceAction
{
	public override string Description => "Update Lync Well Known App Principals in the farm.";

	public override void Upgrade()
	{
		SPWebService webService = base.WebService;
		if (webService.Id == SPWebService.ContentService.Id && SPFarm.Local.InitializationSettings.GetValueOrDefault("AllowCreateWellKnownPrincipals", defaultValue: false))
		{
			SPWellKnownAppPrincipal wellKnownAppPrincipal = null;
			if (!SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal("00000004-0000-0ff1-ce00-000000000000", out wellKnownAppPrincipal))
			{
				SPWellKnownAppPrincipal.Create("00000004-0000-0ff1-ce00-000000000000", "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>", webService);
			}
		}
	}
}
