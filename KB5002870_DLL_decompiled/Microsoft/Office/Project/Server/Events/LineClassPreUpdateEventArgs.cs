using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class LineClassPreUpdateEventArgs : PreEventArgs
{
	[XmlSerializedField]
	private TimesheetLineClassDataSet _dsDelta;

	public TimesheetLineClassDataSet DsDelta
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

	protected LineClassPreUpdateEventArgs()
	{
	}

	public LineClassPreUpdateEventArgs(TimesheetLineClassDataSet dsDelta)
	{
		DsDelta = dsDelta;
	}
}
