namespace Microsoft.Office.Access.Services.DataServer.Operations;

internal class EmptyOperation : UserOperation
{
	internal EmptyOperation()
	{
	}

	protected override void StartExecution()
	{
		Finish();
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
	}
}
