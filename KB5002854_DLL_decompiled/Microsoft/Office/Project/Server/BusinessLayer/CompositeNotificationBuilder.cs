using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class CompositeNotificationBuilder
{
	private Dictionary<EmailTypeResourcePair, NotificationSet> m_notificationSetList;

	internal CompositeNotificationBuilder()
	{
		m_notificationSetList = new Dictionary<EmailTypeResourcePair, NotificationSet>();
	}

	internal void AddNotificationComponent(IPlatformContext platformContext, NotificationComponent notificationComponent)
	{
		if (notificationComponent != null)
		{
			EmailTypeResourcePair key = new EmailTypeResourcePair(notificationComponent.EmailTypeUid, notificationComponent.RecipientUid);
			if (!m_notificationSetList.TryGetValue(key, out var value))
			{
				value = new NotificationSet(notificationComponent.NotificationTestData, notificationComponent.EmailTypeUid, notificationComponent.RecipientUid);
				m_notificationSetList.Add(key, value);
			}
			value.AddNotificationComponent(notificationComponent);
		}
	}

	internal Dictionary<EmailTypeResourcePair, NotificationSet> GetNotificationSetList()
	{
		return m_notificationSetList;
	}
}
