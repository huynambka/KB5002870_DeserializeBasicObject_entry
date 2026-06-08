using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class RejectTimesheetLinesMessage
{
	private Guid _tsUID;

	private string _comment;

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

	public string Comment
	{
		get
		{
			return _comment;
		}
		set
		{
			_comment = value;
		}
	}

	public RejectTimesheetLinesMessage(Guid tsUID, string comment)
	{
		TsUID = tsUID;
		Comment = comment;
	}
}
