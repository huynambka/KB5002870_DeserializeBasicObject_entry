using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class LookupTableCheckOutPreEventArgs : LookupTableCheckOutPostEventArgs, IPreEventArgs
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

	protected LookupTableCheckOutPreEventArgs()
	{
	}

	public LookupTableCheckOutPreEventArgs(Guid[] lookupTables)
		: base(lookupTables)
	{
	}

	public void CancelEvent(string reason)
	{
		_cancel = true;
		_cancelReason = reason;
	}
}
