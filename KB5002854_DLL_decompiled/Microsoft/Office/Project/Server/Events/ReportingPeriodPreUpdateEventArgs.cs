using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPeriodPreUpdateEventArgs : PreEventArgs
{
	[XmlSerializedField]
	private TimePeriodDataSet _dsDelta;

	public TimePeriodDataSet DsDelta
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

	protected ReportingPeriodPreUpdateEventArgs()
	{
	}

	public ReportingPeriodPreUpdateEventArgs(TimePeriodDataSet dsDelta)
	{
		DsDelta = dsDelta;
	}
}
