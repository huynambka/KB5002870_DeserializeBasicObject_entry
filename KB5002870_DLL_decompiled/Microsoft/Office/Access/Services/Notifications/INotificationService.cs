using System;

namespace Microsoft.Office.Access.Services.Notifications;

public interface INotificationService
{
	void Publish(Notification notification);

	void Subscribe(Type notificationType, NotificationHandler handler);

	void Unsubscribe(Type notificationType, NotificationHandler handler);
}
