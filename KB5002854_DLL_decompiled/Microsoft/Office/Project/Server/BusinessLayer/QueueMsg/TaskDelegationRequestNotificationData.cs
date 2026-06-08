using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class TaskDelegationRequestNotificationData : NotificationData
{
	private XmlNode delegateeListNode;

	internal TaskDelegationRequestNotificationData(IPlatformContext platformContext, NotificationTestData notificationTestData, Guid projectUid, string projectName, Guid delegatorResourceUid, string delegatorResourceName, Guid projectManagerUid, string projectManagerName, string taskName, Guid assignmentUid, DateTime assignmentStart, DateTime assignmentFinish, double assignmentWork, double assignmentRemainingWork)
		: base(notificationTestData, projectManagerUid, platformContext, Notification.AlertUidTaskDelegationRequest, Notification.AlertEmailUidTaskDelegationRequest)
	{
		int attributeValue = ((assignmentWork != 0.0) ? ((int)Math.Round((assignmentWork - assignmentRemainingWork) * 100.0 / assignmentWork)) : 0);
		base.XmlBuilder.AddStringItemValue("projectUid", projectUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringItemValue("projectName", projectName);
		base.XmlBuilder.AddStringItemValue("delegatorResourceUid", delegatorResourceUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringItemValue("delegatorResourceName", delegatorResourceName);
		base.XmlBuilder.AddStringItemValue("projectManagerUid", projectManagerUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringItemValue("projectManagerName", projectManagerName);
		base.XmlBuilder.AddStringItemValue("taskName", taskName);
		base.XmlBuilder.AddStringItemValue("assignmentUid", assignmentUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddDateItemValue("assignmentStart", assignmentStart, DateFormatType.LongDate);
		base.XmlBuilder.AddDateItemValue("assignmentFinish", assignmentFinish, DateFormatType.LongDate);
		base.XmlBuilder.AddDoubleItemValue("assignmentWork", assignmentWork, DecimalDigits.OneDecimalDigit);
		base.XmlBuilder.AddDoubleItemValue("assignmentRemainingWork", assignmentRemainingWork, DecimalDigits.OneDecimalDigit);
		base.XmlBuilder.AddIntItemValue("pctComplete", attributeValue);
		delegateeListNode = base.XmlBuilder.AddNode("DelegateeList");
	}

	internal void AddDelegatee(Guid resUid, string resName)
	{
		XmlNode node = base.XmlBuilder.AddNode(delegateeListNode, "DelegateeData");
		base.XmlBuilder.AddStringAttribute(node, "delegateeResourceUid", resUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringAttribute(node, "delegateeResourceName", resName);
	}

	protected TaskDelegationRequestNotificationData(SerializationInfo info, StreamingContext streamingContext)
		: base(info, streamingContext)
	{
	}

	internal override void PrepareSubject(string sSubject)
	{
		string attribute = base.XmlBuilder.GetAttribute("delegatorResourceName", "value");
		sSubject = string.Format(sSubject, attribute);
		base.SubjectLine = sSubject;
	}
}
