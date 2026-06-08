using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ManagerRejectsNewAssignmentNotificationData : NotificationData
{
	private XmlNode m_assignmentListNode;

	internal ManagerRejectsNewAssignmentNotificationData(IPlatformContext platformContext, NotificationTestData notificationTestData, Guid projectUid, string projectName, Guid assignedResourceUid, string assignedResourceName, Guid projectManagerUid, string projectManagerName, string managerComments)
		: base(notificationTestData, assignedResourceUid, platformContext, Notification.AlertUidManagerRejectsNewAssignment, Notification.AlertEmailUidManagerRejectsNewAssignment)
	{
		base.XmlBuilder.AddStringItemValue("projectUid", projectUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringItemValue("projectName", projectName);
		base.XmlBuilder.AddStringItemValue("assignedResourceUid", assignedResourceUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringItemValue("assignedResourceName", assignedResourceName);
		base.XmlBuilder.AddStringItemValue("projectManagerUid", projectManagerUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringItemValue("projectManagerName", projectManagerName);
		base.XmlBuilder.AddStringItemValue("managerComments", managerComments);
		m_assignmentListNode = base.XmlBuilder.AddNode("AssignmentList");
	}

	protected ManagerRejectsNewAssignmentNotificationData(SerializationInfo info, StreamingContext streamingContext)
		: base(info, streamingContext)
	{
	}

	internal void AddAssignment(Guid assignmentUid, Guid taskUid, string taskName, DateTime assignmentStart, DateTime assignmentFinish, double assignmentWork, double assignmentRemainingWork)
	{
		int attributeValue = ((assignmentWork != 0.0) ? ((int)Math.Round((assignmentWork - assignmentRemainingWork) * 100.0 / assignmentWork)) : 0);
		XmlNode node = base.XmlBuilder.AddNode(m_assignmentListNode, "AssignmentData");
		base.XmlBuilder.AddStringAttribute(node, "taskUid", taskUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringAttribute(node, "taskName", taskName);
		base.XmlBuilder.AddStringAttribute(node, "assignmentUid", assignmentUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddDateAttribute(node, "assignmentStart", assignmentStart, DateFormatType.LongDate);
		base.XmlBuilder.AddDateAttribute(node, "assignmentFinish", assignmentFinish, DateFormatType.LongDate);
		base.XmlBuilder.AddDoubleAttribute(node, "assignmentWork", assignmentWork, DecimalDigits.OneDecimalDigit);
		base.XmlBuilder.AddDoubleAttribute(node, "assignmentRemainingWork", assignmentRemainingWork, DecimalDigits.OneDecimalDigit);
		base.XmlBuilder.AddIntAttribute(node, "pctComplete", attributeValue);
	}

	internal override void PrepareSubject(string sSubject)
	{
		string attribute = base.XmlBuilder.GetAttribute("projectName", "value");
		string attribute2 = base.XmlBuilder.GetAttribute("projectManagerName", "value");
		sSubject = string.Format(sSubject, attribute2, attribute);
		base.SubjectLine = sSubject;
	}
}
