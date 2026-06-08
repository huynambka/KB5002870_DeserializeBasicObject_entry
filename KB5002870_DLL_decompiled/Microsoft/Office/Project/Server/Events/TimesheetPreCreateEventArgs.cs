using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class TimesheetPreCreateEventArgs : PreEventArgs
{
	private TimesheetDataSet _dsDelta;

	private TimesheetEnum.PreloadType _preloadType;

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

	public TimesheetEnum.PreloadType PreloadType
	{
		get
		{
			return _preloadType;
		}
		set
		{
			_preloadType = value;
		}
	}

	protected TimesheetPreCreateEventArgs()
	{
	}

	public TimesheetPreCreateEventArgs(TimesheetDataSet dsDelta, TimesheetEnum.PreloadType preloadType)
	{
		_dsDelta = dsDelta;
		_preloadType = preloadType;
	}
}
