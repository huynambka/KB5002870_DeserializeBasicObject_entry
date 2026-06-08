namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

internal abstract class QueryableUpdateInfo
{
	internal int SequenceNumber { get; set; }

	internal INodeConsistencyQueryInterface QueryInterface { get; set; }
}
