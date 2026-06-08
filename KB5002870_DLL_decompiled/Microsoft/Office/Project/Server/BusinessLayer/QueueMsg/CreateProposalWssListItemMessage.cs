using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class CreateProposalWssListItemMessage
{
	private Guid _projectUid;

	public Guid projectUid => _projectUid;

	public CreateProposalWssListItemMessage(Guid projectUid)
	{
		_projectUid = projectUid;
	}
}
