using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class QueueJobFailedNotificationData2 : NotificationData
{
	internal QueueJobFailedNotificationData2(IPlatformContext platformContext, NotificationTestData notificationTestData, Guid resourceUid, Guid jobUid, QueueConstants.QueueMsgType jobType, QueueConstants.JobState jobState, int percentComplete, DateTime createdDate, PSError error)
		: base(notificationTestData, resourceUid, platformContext, Notification.AlertUidQueueJobFailed, Notification.AlertEmailUidQueueJobFailed)
	{
		base.XmlBuilder.AddStringItemValue("jobUid", jobUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddStringItemValue("jobType", jobType.ToString());
		base.XmlBuilder.AddStringItemValue("jobState", jobState.ToString());
		base.XmlBuilder.AddStringItemValue("createdDate", createdDate.ToString());
		base.XmlBuilder.AddStringItemValue("jobUID", jobUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.XmlBuilder.AddIntItemValue("percentComplete", percentComplete);
		string allErrorsXmlString = error.GetAllErrorsXmlString();
		string input = Regex.Replace(allErrorsXmlString, "<", "&#60");
		string input2 = Regex.Replace(input, ">", "&#62");
		string itemValue = Regex.Replace(input2, "/", "&#47");
		base.XmlBuilder.AddStringItemValue("errorXmlString", itemValue);
		XmlNode xmlNode = base.XmlBuilder.AddNode("errorXml");
		XmlNode newChild = GetXmlDocument().ImportNode(error.GetAllErrorsXml(), deep: true);
		xmlNode.AppendChild(newChild);
	}

	protected QueueJobFailedNotificationData2(SerializationInfo info, StreamingContext streamingContext)
		: base(info, streamingContext)
	{
	}

	internal override void PrepareSubject(string sSubject)
	{
		string attribute = base.XmlBuilder.GetAttribute("jobType", "value");
		sSubject = string.Format(sSubject, attribute);
		base.SubjectLine = sSubject;
	}
}
