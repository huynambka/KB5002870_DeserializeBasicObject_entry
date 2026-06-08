using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.4.0")]
internal class AddPOTMParser : SPWebServiceAction
{
	private const string ProgID = "SharePoint.SPDocumentParser.OfficeParser";

	private const string Ext = "potm";

	public override string Description => "Add SPDocumentParser.OfficeParser for POTM files.";

	public override void Upgrade()
	{
		SPWebService webService = base.WebService;
		SPDocumentParser value = new SPDocumentParser("SharePoint.SPDocumentParser.OfficeParser", "potm");
		webService.PluggableParsers.Add("potm", value);
		webService.Update();
	}
}
