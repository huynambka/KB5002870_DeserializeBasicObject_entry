namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.23.0")]
internal class AlertTemplatesUpdateNewTemplateBugFixes : SPWebServiceAction
{
	public override string Description => "Update Alert Templates.";

	public override void Upgrade()
	{
		SPAlertTemplateCollection sPAlertTemplateCollection = new SPAlertTemplateCollection(base.WebService);
		sPAlertTemplateCollection.InitAlertTemplatesFromFile(null);
		base.WebService.Update();
	}
}
