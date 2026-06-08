using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.ProjectEngagementTimephasedPeriod", ServerTypeId = "{8ead628a-fec3-4780-907b-f9d83a0c3080}")]
public class ProjectEngagementTimephasedPeriod : EngagementTimephasedPeriod
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ProjectEngagementTimephasedPeriod(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
