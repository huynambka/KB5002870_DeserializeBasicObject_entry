using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class SetPublishStatusMessage
{
	private int _status;

	public int Status => _status;

	public SetPublishStatusMessage(int status)
	{
		_status = status;
	}
}
