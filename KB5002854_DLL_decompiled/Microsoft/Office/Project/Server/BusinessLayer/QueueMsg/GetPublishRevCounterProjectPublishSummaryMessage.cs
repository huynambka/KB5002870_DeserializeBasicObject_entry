using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class GetPublishRevCounterProjectPublishSummaryMessage
{
	private Guid _projectUID;

	public Guid ProjectUID => _projectUID;

	public GetPublishRevCounterProjectPublishSummaryMessage(Guid projectUID)
	{
		_projectUID = projectUID;
	}
}
