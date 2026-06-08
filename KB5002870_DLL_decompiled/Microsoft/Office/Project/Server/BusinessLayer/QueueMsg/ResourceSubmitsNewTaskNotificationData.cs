using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ResourceSubmitsNewTaskNotificationData : NotificationData
{
	internal ResourceSubmitsNewTaskNotificationData(IPlatformContext platformContext, NotificationTestData notificationTestData, Guid assignmentUid, Guid projectUid, string projectName, Guid taskUid, string taskName, Guid assignedResourceUid, string assignedResourceName, Guid projectManagerUid, string projectManagerName, DateTime assignmentStart, DateTime assignmentFinish, double assignmentWork, double assignmentRemainingWork)
		: base(notificationTestData, projectManagerUid, platformContext, Notification.AlertUidResourceSubmitsNewTask, Notification.AlertEmailUidResourceSubmitsNewTask)
	{
		int attributeValue = ((assignmentWork != 0.0) ? ((int)Math.Round((assignmentWork - assignmentRemainingWork) * 100.0 / assignmentWork)) : 0);
		base.XmlBuilder.AddStringItemValue("assignmentUid", assignmentUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringItemValue("projectUid", projectUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringItemValue("projectName", projectName);
		base.XmlBuilder.AddStringItemValue("taskUid", taskUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringItemValue("taskName", taskName);
		base.XmlBuilder.AddStringItemValue("assignedResourceUid", assignedResourceUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringItemValue("assignedResourceName", assignedResourceName);
		base.XmlBuilder.AddStringItemValue("projectManagerUid", projectManagerUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringItemValue("projectManagerName", projectManagerName);
		base.XmlBuilder.AddDateItemValue("assignmentStart", assignmentStart, DateFormatType.LongDate);
		base.XmlBuilder.AddDateItemValue("assignmentFinish", assignmentFinish, DateFormatType.LongDate);
		base.XmlBuilder.AddDoubleItemValue("assignmentWork", assignmentWork, DecimalDigits.OneDecimalDigit);
		base.XmlBuilder.AddDoubleItemValue("assignmentRemainingWork", assignmentRemainingWork, DecimalDigits.OneDecimalDigit);
		base.XmlBuilder.AddIntItemValue("pctComplete", attributeValue);
	}

	protected ResourceSubmitsNewTaskNotificationData(SerializationInfo info, StreamingContext streamingContext)
		: base(info, streamingContext)
	{
	}

	internal override void PrepareSubject(string sSubject)
	{
		string attribute = base.XmlBuilder.GetAttribute("assignedResourceName", "value");
		sSubject = string.Format(sSubject, attribute);
		base.SubjectLine = sSubject;
	}
}
