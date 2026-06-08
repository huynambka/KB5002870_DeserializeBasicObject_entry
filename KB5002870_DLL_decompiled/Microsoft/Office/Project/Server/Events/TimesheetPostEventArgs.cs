using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class TimesheetPostEventArgs : PostEventArgs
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

	protected TimesheetPostEventArgs()
	{
	}

	public TimesheetPostEventArgs(Guid tsUID)
	{
		TsUID = tsUID;
	}
}
