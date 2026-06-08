namespace Microsoft.OData;

public enum ODataBatchReaderState
{
	Initial,
	Operation,
	ChangesetStart,
	ChangesetEnd,
	Completed,
	Exception
}
