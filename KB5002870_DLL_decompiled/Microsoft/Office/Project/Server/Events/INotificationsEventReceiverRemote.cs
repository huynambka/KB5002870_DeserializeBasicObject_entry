using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface INotificationsEventReceiverRemote
{
	[OperationContract]
	NotificationsPreSendEventArgs OnSendingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, NotificationsPreSendEventArgs e);

	[OperationContract]
	void OnSentRemote(PSContextInfo contextInfo, Guid eventHandlerUid, NotificationsPostSendEventArgs e);
}
