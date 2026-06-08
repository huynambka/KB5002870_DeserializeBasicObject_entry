using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class TimesheetLinePostApproveEventArgs : PostEventArgs
{
	private Guid _tsUID;

	private Guid _lineUID;

	private Guid _approverUID;

	private bool _approved;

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

	public Guid LineUID
	{
		get
		{
			return _lineUID;
		}
		set
		{
			_lineUID = value;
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

	public bool Approved
	{
		get
		{
			return _approved;
		}
		set
		{
			_approved = value;
		}
	}

	protected TimesheetLinePostApproveEventArgs()
	{
	}

	public TimesheetLinePostApproveEventArgs(Guid tsUID, Guid lineUID, Guid approverUID, bool approved)
	{
		TsUID = tsUID;
		LineUID = lineUID;
		ApproverUID = approverUID;
		Approved = approved;
	}
}
