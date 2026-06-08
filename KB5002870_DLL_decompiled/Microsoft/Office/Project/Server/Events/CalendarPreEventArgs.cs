using System;
using System.Data;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CalendarPreEventArgs : CalendarPostEventArgs, IPreEventArgs
{
	private bool _cancel;

	private string _cancelReason;

	public bool Cancel
	{
		get
		{
			return _cancel;
		}
		set
		{
			_cancel = value;
		}
	}

	public string CancelReason
	{
		get
		{
			return _cancelReason;
		}
		set
		{
			_cancelReason = value;
		}
	}

	protected CalendarPreEventArgs()
	{
	}

	public CalendarPreEventArgs(DataSet ds)
		: base(ds)
	{
	}

	public void CancelEvent(string reason)
	{
		_cancel = true;
		_cancelReason = reason;
	}
}
