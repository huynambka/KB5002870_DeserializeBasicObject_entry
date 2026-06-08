using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.5.0")]
internal class UpdateWellKnownAppPrincipals : SPWebServiceAction
{
	public override string Description => "Update Well Known App Principals in the farm.";

	public override void Upgrade()
	{
		SPWebService webService = base.WebService;
		if (webService.Id == SPWebService.ContentService.Id && SPFarm.Local.InitializationSettings.GetValueOrDefault("AllowCreateWellKnownPrincipals", defaultValue: false))
		{
			SPWellKnownAppPrincipal wellKnownAppPrincipal = null;
			if (SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal("00000007-0000-0000-c000-000000000000", out wellKnownAppPrincipal))
			{
				wellKnownAppPrincipal.PermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>";
				wellKnownAppPrincipal.Update();
			}
			SPWellKnownAppPrincipal wellKnownAppPrincipal2 = null;
			if (!SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal("00000002-0000-0ff1-ce00-000000000000", out wellKnownAppPrincipal2))
			{
				SPWellKnownAppPrincipal.Create("00000002-0000-0ff1-ce00-000000000000", "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>", webService);
			}
		}
	}
}
