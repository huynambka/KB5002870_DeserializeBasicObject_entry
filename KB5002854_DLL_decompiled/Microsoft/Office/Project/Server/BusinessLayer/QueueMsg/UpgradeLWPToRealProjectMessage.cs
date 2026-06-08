using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class UpgradeLWPToRealProjectMessage
{
	private Guid _projectUID;

	public Guid ProjectUID => _projectUID;

	public UpgradeLWPToRealProjectMessage(Guid projectUID)
	{
		_projectUID = projectUID;
	}
}
