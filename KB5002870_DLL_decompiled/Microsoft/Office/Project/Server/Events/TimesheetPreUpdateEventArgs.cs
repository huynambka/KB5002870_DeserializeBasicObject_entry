using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class TimesheetPreUpdateEventArgs : PreEventArgs
{
	private Guid _tsUID;

	private Guid _resUID;

	private TimesheetDataSet _dsDelta;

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

	public TimesheetDataSet DsDelta
	{
		get
		{
			return _dsDelta;
		}
		set
		{
			_dsDelta = value;
		}
	}

	protected TimesheetPreUpdateEventArgs()
	{
	}

	public TimesheetPreUpdateEventArgs(Guid tsUID, Guid resUID, TimesheetDataSet dsDelta)
	{
		TsUID = tsUID;
		ResUID = resUID;
		DsDelta = dsDelta;
	}
}
