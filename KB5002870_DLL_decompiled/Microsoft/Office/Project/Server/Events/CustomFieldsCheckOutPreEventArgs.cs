using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CustomFieldsCheckOutPreEventArgs : CustomFieldsCheckOutPostEventArgs, IPreEventArgs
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

	protected CustomFieldsCheckOutPreEventArgs()
	{
	}

	public CustomFieldsCheckOutPreEventArgs(Guid[] customFields)
		: base(customFields)
	{
	}

	public void CancelEvent(string reason)
	{
		_cancel = true;
		_cancelReason = reason;
	}
}
