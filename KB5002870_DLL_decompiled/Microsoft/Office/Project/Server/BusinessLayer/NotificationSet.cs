using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class NotificationSet
{
	private Dictionary<string, NotificationGroup> m_notificationGroupList;

	private Guid m_resourceUid;

	private Guid m_emailTypeUid;

	private NotificationTestData m_notificationTestData;

	internal NotificationTestData NotificationTestData => m_notificationTestData;

	internal string EmailHeaderName
	{
		get
		{
			if (m_notificationGroupList.Count > 0)
			{
				Dictionary<string, NotificationGroup>.Enumerator enumerator = m_notificationGroupList.GetEnumerator();
				enumerator.MoveNext();
				return enumerator.Current.Value.EmailHeaderName;
			}
			return null;
		}
	}

	internal XmlNode EmailHeaderNode
	{
		get
		{
			if (m_notificationGroupList.Count > 0)
			{
				Dictionary<string, NotificationGroup>.Enumerator enumerator = m_notificationGroupList.GetEnumerator();
				enumerator.MoveNext();
				return enumerator.Current.Value.EmailHeaderNode;
			}
			return null;
		}
	}

	internal Guid EmailTypeUid => m_emailTypeUid;

	internal Guid ResourceUid => m_resourceUid;

	internal NotificationSet(NotificationTestData notificationTestData, Guid emailTypeUid, Guid resourceUid)
	{
		m_emailTypeUid = emailTypeUid;
		m_resourceUid = resourceUid;
		m_notificationTestData = notificationTestData;
		m_notificationGroupList = new Dictionary<string, NotificationGroup>();
	}

	internal void AddNotificationComponent(NotificationComponent notificationComponent)
	{
		if (m_notificationGroupList.Count > 0)
		{
			string emailHeaderName = EmailHeaderName;
			if (emailHeaderName != notificationComponent.EmailHeaderName)
			{
				throw new NotificationException(string.Format("Invalid call to AddNotificationComponent. Different email header name was specified for the same set.Existing header name: '{1}'. New header name: '{2}'. Notification type UID: {3}", emailHeaderName, notificationComponent.EmailHeaderName, notificationComponent.NotificationTypeUid));
			}
			XmlNode emailHeaderNode = EmailHeaderNode;
			if (emailHeaderNode.InnerXml != notificationComponent.EmailHeader.GetRootNode().InnerXml)
			{
				throw new NotificationException(string.Format("Invalid call to AddNotificationComponent. Different email header was specified for the same set.Existing header: '{1}'. New header: '{2}'. Notification type UID: {3}", emailHeaderNode.InnerXml, notificationComponent.EmailHeader.GetRootNode().InnerXml, notificationComponent.NotificationTypeUid));
			}
		}
		if (!m_notificationGroupList.TryGetValue(notificationComponent.HeaderNodeName, out var value))
		{
			value = new NotificationGroup(notificationComponent.HeaderNodeName, notificationComponent.ItemNodeName);
			m_notificationGroupList.Add(notificationComponent.HeaderNodeName, value);
		}
		value.AddNotificationComponent(notificationComponent);
	}

	internal Dictionary<string, NotificationGroup> GetNotificationGroupList()
	{
		return m_notificationGroupList;
	}
}
