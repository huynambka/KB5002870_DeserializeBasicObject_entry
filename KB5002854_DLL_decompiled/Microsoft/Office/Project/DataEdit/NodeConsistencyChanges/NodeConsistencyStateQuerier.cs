using System;

namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

internal class NodeConsistencyStateQuerier
{
	public Action<LinkUpdateInfo> LinkDeletedQuerier { get; set; }

	public Action<FieldUpdateInfo> FieldUpdatedQuerier { get; set; }

	public Action<EntityCreatedInfo> AssignmentCreatedQuerier { get; set; }
}
