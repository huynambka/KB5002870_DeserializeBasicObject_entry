using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.13.0")]
internal class UpdateOneNoteKnownAppPrincipals : SPWebServiceAction
{
	public override string Description => "Update OneNote Well Known App Principals in the farm.";

	public override void Upgrade()
	{
		SPWebService webService = base.WebService;
		if (webService.Id == SPWebService.ContentService.Id && SPFarm.Local.InitializationSettings.GetValueOrDefault("AllowCreateWellKnownPrincipals", defaultValue: false))
		{
			SPWellKnownAppPrincipal wellKnownAppPrincipal = null;
			if (SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal("2d4d3d8e-2be3-4bef-9f87-7875a61c29de", out wellKnownAppPrincipal))
			{
				wellKnownAppPrincipal.PermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/search\" Right=\"QueryAsUserIgnoreAppPrincipal\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>";
				wellKnownAppPrincipal.Update();
			}
		}
	}
}
