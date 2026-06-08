using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class TimesheetPreSubmitEventArgs : PreEventArgs
{
	private Guid _tsUID;

	private Guid _approverUID;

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

	public Guid ApproverUID
	{
		get
		{
			return _approverUID;
		}
		set
		{
			_approverUID = value;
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

	protected TimesheetPreSubmitEventArgs()
	{
	}

	public TimesheetPreSubmitEventArgs(Guid tsUID, string comment, Guid approverUID)
	{
		TsUID = tsUID;
		Comment = comment;
		ApproverUID = approverUID;
	}
}
