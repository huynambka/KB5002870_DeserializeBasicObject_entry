using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer.Operations;

internal class CloseWorkbookOperation : UserOperation
{
	internal override bool NeedWorkbookUntrimmed => false;

	internal CloseWorkbookOperation()
	{
	}

	protected override void StartExecution()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_EXCELSERVER_SESSION_CLOSEDSESSIONS);
		Finish();
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
	}
}
