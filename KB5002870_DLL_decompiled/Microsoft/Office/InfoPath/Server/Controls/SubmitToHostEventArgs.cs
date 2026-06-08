using System;

namespace Microsoft.Office.InfoPath.Server.Controls;

public class SubmitToHostEventArgs : EventArgs
{
	private string _adapterName;

	private string _errorMessage;

	private bool _returnStatus;

	public string AdapterName => _adapterName;

	public string ErrorMessage
	{
		get
		{
			return _errorMessage;
		}
		set
		{
			_errorMessage = value;
		}
	}

	public bool ReturnStatus
	{
		get
		{
			return _returnStatus;
		}
		set
		{
			_returnStatus = value;
		}
	}

	internal SubmitToHostEventArgs(string adapterName)
	{
		_adapterName = adapterName;
	}
}
