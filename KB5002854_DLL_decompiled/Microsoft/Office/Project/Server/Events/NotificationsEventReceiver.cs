using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class NotificationsEventReceiver : INotificationsEventReceiverRemote
{
	public virtual void OnSending(PSContextInfo contextInfo, NotificationsPreSendEventArgs e)
	{
	}

	public virtual NotificationsPreSendEventArgs OnSendingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, NotificationsPreSendEventArgs e)
	{
		return e;
	}

	public virtual void OnSent(PSContextInfo contextInfo, NotificationsPostSendEventArgs e)
	{
	}

	public virtual void OnSentRemote(PSContextInfo contextInfo, Guid eventHandlerUid, NotificationsPostSendEventArgs e)
	{
	}
}
