namespace Microsoft.Office.Access.Services.DataServer.RequestHandler;

internal enum UpdateResultType
{
	Unknown,
	Successful,
	FailedWithException,
	FailedDueToMissingObject,
	FailedDueToVersionMismatch,
	UpdateNotAttempted
}
