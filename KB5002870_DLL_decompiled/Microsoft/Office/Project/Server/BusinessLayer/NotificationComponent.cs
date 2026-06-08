using System;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class NotificationComponent
{
	private XmlBuilder m_emailHeader;

	private XmlBuilder m_header;

	private XmlBuilder m_item;

	private string m_emailHeaderNodeName;

	private string m_headerNodeName;

	private string m_itemNodeName;

	private Guid m_notificationTypeUid;

	private Guid m_emailTypeUid;

	private Guid m_recipientResourcesUid;

	private int m_resourceEmailLanguageId;

	private NotificationTestData m_notificationTestData;

	public bool IsInDumpMode
	{
		get
		{
			if (m_notificationTestData == null)
			{
				return false;
			}
			return m_notificationTestData.IsInDumpMode;
		}
	}

	public bool IsSettingQTMode
	{
		get
		{
			if (m_notificationTestData == null)
			{
				return false;
			}
			return m_notificationTestData.IsSettingQTMode;
		}
	}

	public NotificationTestData NotificationTestData => m_notificationTestData;

	internal Guid NotificationTypeUid => m_notificationTypeUid;

	internal Guid EmailTypeUid => m_emailTypeUid;

	internal Guid RecipientUid => m_recipientResourcesUid;

	internal string HeaderNodeName => m_headerNodeName;

	internal string ItemNodeName => m_itemNodeName;

	internal string EmailHeaderName => m_emailHeaderNodeName;

	internal XmlBuilder EmailHeader => m_emailHeader;

	internal XmlBuilder Header => m_header;

	internal XmlBuilder Item => m_item;

	internal NotificationComponent(NotificationTestData notificationTestData, Guid recipientResourcesUid, IPlatformContext pltformContext, Guid notificationTypeUid, Guid emailTypeUid, string emailHeaderNodeName, string headerNodeName, string itemNodeName)
	{
		m_recipientResourcesUid = recipientResourcesUid;
		if (notificationTestData != null)
		{
			m_resourceEmailLanguageId = notificationTestData.EmailLanguageId;
		}
		else
		{
			m_resourceEmailLanguageId = pltformContext.Dal.Operational.Notifications.GetResourceEmailLanguageId(recipientResourcesUid);
		}
		m_notificationTestData = notificationTestData;
		m_notificationTypeUid = notificationTypeUid;
		m_emailTypeUid = emailTypeUid;
		m_emailHeader = new XmlBuilder(pltformContext, m_resourceEmailLanguageId);
		m_header = new XmlBuilder(pltformContext, m_resourceEmailLanguageId);
		m_item = new XmlBuilder(pltformContext, m_resourceEmailLanguageId);
		m_emailHeaderNodeName = ((emailHeaderNodeName == null) ? "" : emailHeaderNodeName);
		m_headerNodeName = headerNodeName;
		m_itemNodeName = itemNodeName;
	}
}
