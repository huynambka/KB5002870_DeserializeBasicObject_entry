using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.1.0")]
internal class RemoveGraphWellKnownAppPrincipals : SPWebServiceAction
{
	public override string Description => "Remove graph well known app principal.";

	public override void Upgrade()
	{
		SPWebService webService = base.WebService;
		if (SPFarm.Local.InitializationSettings.GetValueOrDefault("AllowCreateWellKnownPrincipals", defaultValue: false) && webService.Id == SPWebService.ContentService.Id)
		{
			SPWellKnownAppPrincipal wellKnownAppPrincipal = null;
			if (SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal("00000003-0000-0000-c000-000000000000", out wellKnownAppPrincipal))
			{
				wellKnownAppPrincipal.Delete();
			}
		}
	}
}
