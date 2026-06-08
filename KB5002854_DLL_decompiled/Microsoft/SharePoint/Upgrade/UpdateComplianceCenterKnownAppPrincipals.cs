using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.11.0")]
internal class UpdateComplianceCenterKnownAppPrincipals : SPWebServiceAction
{
	public override string Description => "Update ComplianceCenter Well Known App Principals in the farm.";

	public override void Upgrade()
	{
		SPWebService webService = base.WebService;
		if (webService.Id == SPWebService.ContentService.Id && SPFarm.Local.InitializationSettings.GetValueOrDefault("AllowCreateWellKnownPrincipals", defaultValue: false))
		{
			SPWellKnownAppPrincipal wellKnownAppPrincipal = null;
			if (SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal("80ccca67-54bd-44ab-8625-4b79c4dc7775", out wellKnownAppPrincipal))
			{
				wellKnownAppPrincipal.PermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/taxonomy\" Right=\"Read\" /></AppPermissionRequests>";
				wellKnownAppPrincipal.Update();
			}
		}
	}
}
