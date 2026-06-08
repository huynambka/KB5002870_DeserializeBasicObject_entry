using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class UpdateArchiveDescriptionMessage
{
	private string _description;

	public string Description => _description;

	public UpdateArchiveDescriptionMessage(string description)
	{
		_description = description;
	}
}
