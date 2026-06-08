using System.ComponentModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.MetadataModel;

[EditorBrowsable(EditorBrowsableState.Never)]
public interface IEntityEvents
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	Subscription Subscribe(EntityEventType eventType, NotificationCallback notificationCallback, ILobSystemInstance lobSystemInstance);

	[EditorBrowsable(EditorBrowsableState.Never)]
	Subscription Subscribe(EntityEventType eventType, NotificationCallback notificationCallback, string subscriberName, ILobSystemInstance lobSystemInstance);

	[EditorBrowsable(EditorBrowsableState.Never)]
	Subscription Subscribe(EntityEventType eventType, NotificationCallback notificationCallback, string onBehalfOfUser, string subscriberName, ILobSystemInstance lobSystemInstance);

	[EditorBrowsable(EditorBrowsableState.Never)]
	void Unsubscribe(Subscription subscription, ILobSystemInstance lobSystemInstance);

	[EditorBrowsable(EditorBrowsableState.Never)]
	void Unsubscribe(Subscription subscription, string unsubscriberName, ILobSystemInstance lobSystemInstance);

	[EditorBrowsable(EditorBrowsableState.Never)]
	void Unsubscribe(Subscription subscription, string onBehalfOfUser, string unsubscriberName, ILobSystemInstance lobSystemInstance);
}
