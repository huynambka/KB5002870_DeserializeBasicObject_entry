using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.1.0")]
internal class ResetFileReadChunkSize : SPWebServiceAction
{
	public override string Description => "Reset chunk sizes values to new default.";

	public override void Upgrade()
	{
		SPWebService webService = base.WebService;
		webService.FileReadChunkSize = 64320;
		webService.FileWriteChunkSize = 64320;
		webService.LargeFileChunkSize = 5209920;
		webService.Update();
	}
}
