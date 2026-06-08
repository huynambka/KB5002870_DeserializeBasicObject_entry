namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.6.0")]
internal class UpdateVisioMetroFileParserRegistration : SPWebServiceAction
{
	public override string Description => "Add SPDocumentParser.OfficeParser for Visio Metro files.";

	public override void Upgrade()
	{
	}
}
