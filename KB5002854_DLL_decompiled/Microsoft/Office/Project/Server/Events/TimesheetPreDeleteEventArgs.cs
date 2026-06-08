using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class TimesheetPreDeleteEventArgs : PreEventArgs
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

	protected TimesheetPreDeleteEventArgs()
	{
	}

	public TimesheetPreDeleteEventArgs(Guid tsUID)
	{
		TsUID = tsUID;
	}
}
