using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class CompositeNotification : NotificationData
{
	private int m_itemCount;

	private string m_itemNodeName;

	private XmlNode m_ItemListNode;

	internal int ItemCount => m_itemCount;

	internal CompositeNotification(IPlatformContext platformContext, NotificationTestData notificationTestData, Guid emailTypeGuid, Guid recipientUid)
		: base(notificationTestData, recipientUid, platformContext, Guid.Empty, emailTypeGuid)
	{
	}

	protected CompositeNotification(SerializationInfo info, StreamingContext streamingContext)
		: base(info, streamingContext)
	{
	}

	internal void SetEmailHeader(string emailHeaderNodeName, XmlNode emailHeaderNode)
	{
		if (!string.IsNullOrEmpty(emailHeaderNodeName))
		{
			XmlNode xmlNode = base.XmlBuilder.AddNode(emailHeaderNodeName);
			xmlNode.InnerXml = emailHeaderNode.InnerXml;
		}
	}

	internal void SetGroupData(string headerNodeName, XmlNode headerNode, string itemNodeName)
	{
		XmlNode xmlNode = base.XmlBuilder.AddNode(headerNodeName);
		xmlNode.InnerXml = headerNode.InnerXml;
		m_itemNodeName = itemNodeName;
		m_ItemListNode = base.XmlBuilder.AddNode(xmlNode, m_itemNodeName + "List");
	}

	internal void AddComponentItem(NotificationComponent notificationComponent)
	{
		XmlNode xmlNode = base.XmlBuilder.AddNode(m_ItemListNode, m_itemNodeName);
		base.XmlBuilder.AddStringAttribute(xmlNode, "notificationTypeUID", notificationComponent.NotificationTypeUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		xmlNode.InnerXml = notificationComponent.Item.GetRootNode().InnerXml;
		m_itemCount++;
	}

	internal override void PrepareSubject(string sSubject)
	{
		if (base.EmailTypeUid == Notification.AlertEmailUidAssignmentsChanged)
		{
			string attribute = base.XmlBuilder.GetAttribute("Header/ProjectName", "value");
			sSubject = string.Format(sSubject, attribute);
		}
		else if (base.EmailTypeUid == Notification.AlertEmailUidResourceUpdatesAssignment)
		{
			string attribute2 = base.XmlBuilder.GetAttribute("ResourceUpdatesAssignment/AssignmentDataList/AssignmentData/assignedResourceName", "value");
			sSubject = string.Format(sSubject, attribute2);
		}
		base.SubjectLine = sSubject;
	}
}
