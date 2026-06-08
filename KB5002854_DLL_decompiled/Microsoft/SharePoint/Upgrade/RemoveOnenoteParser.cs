using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.3.0")]
internal class RemoveOnenoteParser : SPWebServiceAction
{
	public override string Description => "Remove the Onenote Parser.";

	public override void Upgrade()
	{
		SPWebService webService = base.WebService;
		webService.PluggableParsers.Remove("OneNote.SPDocumentParser.OneParser");
		webService.Update();
	}
}
