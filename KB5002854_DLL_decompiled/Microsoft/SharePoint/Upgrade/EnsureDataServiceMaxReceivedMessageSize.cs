using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.6.0")]
internal class EnsureDataServiceMaxReceivedMessageSize : SPWebServiceAction
{
	public override string Description => "Ensure MaxReceivedMessageSize for Astoria service is configured.";

	public override void Upgrade()
	{
		SPWcfServiceSettings sPWcfServiceSettings = new SPWcfServiceSettings();
		sPWcfServiceSettings.MaxReceivedMessageSize = 10485760;
		base.WebService.WcfServiceSettings["listdata.svc"] = sPWcfServiceSettings;
		base.WebService.Update();
	}
}
