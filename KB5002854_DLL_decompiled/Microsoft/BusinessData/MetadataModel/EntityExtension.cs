using System;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.MetadataModel;

public sealed class EntityExtension
{
	private IEntity m_entity;

	public EntityExtension(IEntity entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		m_entity = entity;
	}

	public Subscription Subscribe(EntityEventType eventType, NotificationCallback notificationCallback, ILobSystemInstance lobSystemInstance)
	{
		IEntityEvents entityEvents = GetEntityEvents(throwOnError: true);
		return entityEvents.Subscribe(eventType, notificationCallback, lobSystemInstance);
	}

	public Subscription Subscribe(EntityEventType eventType, NotificationCallback notificationCallback, string subscriberName, ILobSystemInstance lobSystemInstance)
	{
		IEntityEvents entityEvents = GetEntityEvents(throwOnError: true);
		return entityEvents.Subscribe(eventType, notificationCallback, subscriberName, lobSystemInstance);
	}

	public Subscription Subscribe(EntityEventType eventType, NotificationCallback notificationCallback, string onBehalfOfUser, string subscriberName, ILobSystemInstance lobSystemInstance)
	{
		IEntityEvents entityEvents = GetEntityEvents(throwOnError: true);
		return entityEvents.Subscribe(eventType, notificationCallback, onBehalfOfUser, subscriberName, lobSystemInstance);
	}

	public void Unsubscribe(Subscription subscription, ILobSystemInstance lobSystemInstance)
	{
		IEntityEvents entityEvents = GetEntityEvents(throwOnError: true);
		entityEvents.Unsubscribe(subscription, lobSystemInstance);
	}

	public void Unsubscribe(Subscription subscription, string unsubscriberName, ILobSystemInstance lobSystemInstance)
	{
		IEntityEvents entityEvents = GetEntityEvents(throwOnError: true);
		entityEvents.Unsubscribe(subscription, unsubscriberName, lobSystemInstance);
	}

	public void Unsubscribe(Subscription subscription, string onBehalfOfUser, string unsubscriberName, ILobSystemInstance lobSystemInstance)
	{
		IEntityEvents entityEvents = GetEntityEvents(throwOnError: true);
		entityEvents.Unsubscribe(subscription, onBehalfOfUser, unsubscriberName, lobSystemInstance);
	}

	private IEntityEvents GetEntityEvents(bool throwOnError)
	{
		IEntityEvents entityEvents = m_entity as IEntityEvents;
		if (entityEvents == null && throwOnError)
		{
			throw new InvalidOperationException();
		}
		return entityEvents;
	}
}
