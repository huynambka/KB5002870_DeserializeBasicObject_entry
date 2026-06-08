using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.ResourceEngagementTimephasedPeriod", ServerTypeId = "{6eabf361-b1c3-4302-b9c8-82d3df5c7e8f}")]
public class ResourceEngagementTimephasedPeriod : EngagementTimephasedPeriod
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ResourceEngagementTimephasedPeriod(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
