using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.ProjectEngagementComment", ServerTypeId = "{fd2a8cfe-6dff-4e20-bf37-680657c98446}")]
public class ProjectEngagementComment : EngagementComment
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ProjectEngagementComment(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
