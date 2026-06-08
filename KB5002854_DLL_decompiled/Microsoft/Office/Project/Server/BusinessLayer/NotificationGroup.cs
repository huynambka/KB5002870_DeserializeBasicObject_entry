using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class NotificationGroup
{
	private string m_headerNodeName;

	private string m_itemNodeName;

	private List<NotificationComponent> m_notificationComponentList;

	internal int Count => m_notificationComponentList.Count;

	internal string HeaderNodeName => m_headerNodeName;

	internal XmlNode HeaderNode
	{
		get
		{
			if (m_notificationComponentList.Count > 0)
			{
				return m_notificationComponentList[0].Header.GetRootNode();
			}
			return null;
		}
	}

	internal string EmailHeaderName
	{
		get
		{
			if (m_notificationComponentList.Count > 0)
			{
				return m_notificationComponentList[0].EmailHeaderName;
			}
			return null;
		}
	}

	internal XmlNode EmailHeaderNode
	{
		get
		{
			if (m_notificationComponentList.Count > 0)
			{
				return m_notificationComponentList[0].EmailHeader.GetRootNode();
			}
			return null;
		}
	}

	internal string ItemNodeName => m_itemNodeName;

	internal NotificationGroup(string headerNodeName, string itemNodeName)
	{
		m_headerNodeName = headerNodeName;
		m_itemNodeName = itemNodeName;
		m_notificationComponentList = new List<NotificationComponent>();
	}

	internal void AddNotificationComponent(NotificationComponent notificationComponent)
	{
		if (m_notificationComponentList.Count > 0)
		{
			XmlNode headerNode = HeaderNode;
			if (headerNode.InnerXml != notificationComponent.Header.GetRootNode().InnerXml)
			{
				throw new NotificationException($"Invalid call to AddNotificationComponent. Different header was specified for the same recipient and group.Header name: {HeaderNodeName}. Existing header: '{headerNode.InnerXml}'. New header: '{notificationComponent.Header.GetRootNode().InnerXml}'. Notification type UID: {notificationComponent.NotificationTypeUid}");
			}
		}
		m_notificationComponentList.Add(notificationComponent);
	}

	internal List<NotificationComponent> GetNotificationComponentList()
	{
		return m_notificationComponentList;
	}
}
