using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class RdsUpdateTimesheetSpawnerMessage
{
	private Guid _tsUID;

	public Guid TsUID
	{
		get
		{
			return _tsUID;
		}
		set
		{
			_tsUID = value;
		}
	}

	public RdsUpdateTimesheetSpawnerMessage(Guid tsUID)
	{
		TsUID = tsUID;
	}
}
