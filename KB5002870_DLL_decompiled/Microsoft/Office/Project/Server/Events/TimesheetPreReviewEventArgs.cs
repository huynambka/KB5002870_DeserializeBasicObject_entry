using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class TimesheetPreReviewEventArgs : PreEventArgs
{
	private Guid _tsUID;

	private Guid _approverUID;

	private Guid _nextApproverUID;

	private string _comment;

	private TimesheetEnum.Action _action;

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

	public Guid NextApproverUID
	{
		get
		{
			return _nextApproverUID;
		}
		set
		{
			_nextApproverUID = value;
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

	public Enum Action
	{
		get
		{
			return _action;
		}
		set
		{
			_action = (TimesheetEnum.Action)(object)value;
		}
	}

	protected TimesheetPreReviewEventArgs()
	{
	}

	public TimesheetPreReviewEventArgs(Guid tsUID, Guid approverUID, Guid nextApproverUID, string comment, TimesheetEnum.Action action)
	{
		TsUID = tsUID;
		ApproverUID = approverUID;
		NextApproverUID = nextApproverUID;
		Comment = comment;
		Action = action;
	}
}
