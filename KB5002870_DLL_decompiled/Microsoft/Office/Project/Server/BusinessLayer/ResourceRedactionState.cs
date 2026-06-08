namespace Microsoft.Office.Project.Server.BusinessLayer;

internal enum ResourceRedactionState : byte
{
	None,
	InProgress,
	Redacted,
	Failed
}
