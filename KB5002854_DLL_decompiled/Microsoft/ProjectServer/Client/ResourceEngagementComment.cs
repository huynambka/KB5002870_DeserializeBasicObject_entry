using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.ResourceEngagementComment", ServerTypeId = "{7f70c43f-a1ec-4e6e-aa7b-b64f1de941a2}")]
public class ResourceEngagementComment : EngagementComment
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ResourceEngagementComment(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
