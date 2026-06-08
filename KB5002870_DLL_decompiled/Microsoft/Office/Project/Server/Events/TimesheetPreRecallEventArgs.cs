using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class TimesheetPreRecallEventArgs : PreEventArgs
{
	private Guid _tsUID;

	private Guid _resUID;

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

	public Guid ResUID
	{
		get
		{
			return _resUID;
		}
		set
		{
			_resUID = value;
		}
	}

	protected TimesheetPreRecallEventArgs()
	{
	}

	public TimesheetPreRecallEventArgs(Guid tsUID, Guid resUID)
	{
		TsUID = tsUID;
		ResUID = resUID;
	}
}
