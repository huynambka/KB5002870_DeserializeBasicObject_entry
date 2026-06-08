using Microsoft.SharePoint.Alerts;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.19.0")]
internal class AddNewMicroserviceDigestAlertTemplate : SPWebServiceAction
{
	public override string Description => "Insert new Digest Alert Template for Microservice.";

	public override void Upgrade()
	{
		SPDigestAlertHandler.InsertMicroserviceDigestAlertTemplate(base.WebService);
	}
}
