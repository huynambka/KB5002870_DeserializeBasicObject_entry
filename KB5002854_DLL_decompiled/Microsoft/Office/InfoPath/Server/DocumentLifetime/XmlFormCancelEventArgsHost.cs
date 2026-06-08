namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class XmlFormCancelEventArgsHost : XmlFormCancelEventArgs
{
	private string _message;

	private string _messageDetails;

	public override string Message
	{
		get
		{
			if (_message == null)
			{
				return string.Empty;
			}
			return _message;
		}
		set
		{
			_message = value;
		}
	}

	public override string MessageDetails
	{
		get
		{
			if (_messageDetails == null)
			{
				return string.Empty;
			}
			return _messageDetails;
		}
		set
		{
			_messageDetails = value;
		}
	}

	internal XmlFormCancelEventArgsHost()
	{
		_message = string.Empty;
		_messageDetails = string.Empty;
	}
}
