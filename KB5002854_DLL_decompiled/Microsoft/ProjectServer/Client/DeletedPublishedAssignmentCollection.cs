using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.DeletedPublishedAssignmentCollection", ServerTypeId = "{45c9d9bb-b585-4222-807c-35365fab0f70}")]
public class DeletedPublishedAssignmentCollection : ClientObjectCollection<DeletedPublishedAssignment>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public DeletedPublishedAssignmentCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
