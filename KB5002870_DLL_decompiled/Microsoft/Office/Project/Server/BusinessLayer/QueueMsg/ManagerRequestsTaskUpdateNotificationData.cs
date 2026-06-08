using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ManagerRequestsTaskUpdateNotificationData : NotificationData
{
	private XmlNode m_taskListNode;

	internal ManagerRequestsTaskUpdateNotificationData(IPlatformContext platformContext, NotificationTestData notificationTestData, Guid projectManagerUid, string projectManagerName, Guid resourceUid, string resourceName, string comment)
		: base(notificationTestData, resourceUid, platformContext, Notification.AlertUidManagerRequestsTaskUpdate, Notification.AlertEmailUidManagerRequestsTaskUpdate)
	{
		base.XmlBuilder.AddStringItemValue("projectManagerUid", projectManagerUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringItemValue("projectManagerName", projectManagerName);
		base.XmlBuilder.AddStringItemValue("resourceUid", resourceUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringItemValue("resourceName", resourceName);
		base.XmlBuilder.AddStringItemValue("comment", comment);
		m_taskListNode = base.XmlBuilder.AddNode("TaskList");
	}

	protected ManagerRequestsTaskUpdateNotificationData(SerializationInfo info, StreamingContext streamingContext)
		: base(info, streamingContext)
	{
	}

	internal void AddTask(Guid projectUid, string projectName, Guid taskUid, string taskName, DateTime taskStart, DateTime taskFinish, double taskWork, double taskRemainingWork)
	{
		int attributeValue = ((taskWork != 0.0) ? ((int)Math.Round((taskWork - taskRemainingWork) * 100.0 / taskWork)) : 0);
		XmlNode node = base.XmlBuilder.AddNode(m_taskListNode, "Task");
		base.XmlBuilder.AddStringAttribute(node, "projectUid", projectUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringAttribute(node, "projectName", projectName);
		base.XmlBuilder.AddStringAttribute(node, "taskUid", taskUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringAttribute(node, "taskName", taskName);
		base.XmlBuilder.AddDateAttribute(node, "taskStart", taskStart, DateFormatType.LongDate);
		base.XmlBuilder.AddDateAttribute(node, "taskFinish", taskFinish, DateFormatType.LongDate);
		base.XmlBuilder.AddDoubleAttribute(node, "taskWork", taskWork, DecimalDigits.OneDecimalDigit);
		base.XmlBuilder.AddDoubleAttribute(node, "taskRemainingWork", taskRemainingWork, DecimalDigits.OneDecimalDigit);
		base.XmlBuilder.AddIntAttribute(node, "pctComplete", attributeValue);
	}

	internal override void PrepareSubject(string sSubject)
	{
		string attribute = base.XmlBuilder.GetAttribute("projectManagerName", "value");
		sSubject = string.Format(sSubject, attribute);
		base.SubjectLine = sSubject;
	}
}
