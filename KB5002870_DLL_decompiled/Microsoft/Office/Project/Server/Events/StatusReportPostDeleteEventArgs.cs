using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusReportPostDeleteEventArgs : PostEventArgs
{
	private int _whenSent;

	private DateTime _olderThanDate;

	public int whenSent
	{
		get
		{
			return _whenSent;
		}
		set
		{
			_whenSent = value;
		}
	}

	public DateTime olderThanDate
	{
		get
		{
			return _olderThanDate;
		}
		set
		{
			_olderThanDate = value;
		}
	}
}
