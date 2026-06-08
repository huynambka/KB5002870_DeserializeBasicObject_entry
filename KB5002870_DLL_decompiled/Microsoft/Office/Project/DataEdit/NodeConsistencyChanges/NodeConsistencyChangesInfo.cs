using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

internal class NodeConsistencyChangesInfo
{
	public ProjectUpdatesDataSet UpdatesDataSet { get; private set; }

	public NodeConsistencyChangesErrorCollection ErrorCollection { get; private set; }

	public NodeConsistencyChangesInfo(ProjectUpdatesDataSet pDS)
		: this(pDS, new NodeConsistencyChangesErrorCollection())
	{
	}

	public NodeConsistencyChangesInfo(NodeConsistencyChangesErrorCollection errorCollection)
		: this(new ProjectUpdatesDataSet(), errorCollection)
	{
	}

	public NodeConsistencyChangesInfo(ProjectUpdatesDataSet pDS, NodeConsistencyChangesErrorCollection errorCollection)
	{
		ErrorCollection = errorCollection;
		UpdatesDataSet = pDS;
	}
}
