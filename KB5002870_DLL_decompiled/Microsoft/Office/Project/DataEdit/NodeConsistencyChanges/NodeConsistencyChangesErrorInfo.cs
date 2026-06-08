namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

internal abstract class NodeConsistencyChangesErrorInfo
{
	public NodeConsistencyChangesErrorCode ErrorCode { get; private set; }

	public NodeConsistencyChangesErrorInfo(NodeConsistencyChangesErrorCode errorCode)
	{
		ErrorCode = errorCode;
	}
}
