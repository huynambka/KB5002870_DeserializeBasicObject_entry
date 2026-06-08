using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectPublishSummaryParamsMessage
{
	private Guid _projectUID;

	public Guid ProjectUID => _projectUID;

	public ProjectPublishSummaryParamsMessage(Guid projectUID)
	{
		_projectUID = projectUID;
	}
}
