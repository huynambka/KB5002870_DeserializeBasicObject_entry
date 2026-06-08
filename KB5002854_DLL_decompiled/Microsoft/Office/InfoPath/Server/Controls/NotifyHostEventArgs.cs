using System;

namespace Microsoft.Office.InfoPath.Server.Controls;

public class NotifyHostEventArgs : EventArgs
{
	private string _notification;

	public string Notification => _notification;

	internal NotifyHostEventArgs(string notification)
	{
		_notification = notification;
	}
}
