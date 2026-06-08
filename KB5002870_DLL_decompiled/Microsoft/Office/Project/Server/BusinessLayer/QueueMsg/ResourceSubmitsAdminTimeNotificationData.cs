using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ResourceSubmitsAdminTimeNotificationData : NotificationData
{
	internal enum RecipientType
	{
		Manager,
		Resource
	}

	private ResourceSubmitsAdminTimeNotificationData(IPlatformContext platformContext, NotificationTestData notificationTestData, RecipientType recipientType, Guid resourceUid, string strResourceName, Guid managerUid)
		: base(notificationTestData, (recipientType == RecipientType.Manager) ? managerUid : resourceUid, platformContext, Notification.AlertUidResourceSubmitsAdminTime, Notification.AlertEmailUidResourceSubmitsAdminTime)
	{
		base.XmlBuilder.AddStringItemValue("recipientType", recipientType.ToString());
		base.XmlBuilder.AddStringItemValue("resourceName", strResourceName);
	}

	protected ResourceSubmitsAdminTimeNotificationData(SerializationInfo info, StreamingContext streamingContext)
		: base(info, streamingContext)
	{
	}

	internal static List<NotificationData> GetListOfNotifications(IPlatformContext platformContext, NotificationTestData notificationTestData, Guid resourceUid, string strResourceName, Guid managerUid)
	{
		List<NotificationData> list = new List<NotificationData>();
		NotificationData item = new ResourceSubmitsAdminTimeNotificationData(platformContext, notificationTestData, RecipientType.Manager, resourceUid, strResourceName, managerUid);
		list.Add(item);
		return list;
	}

	internal override void PrepareSubject(string sSubject)
	{
		string attribute = base.XmlBuilder.GetAttribute("resourceName", "value");
		sSubject = string.Format(sSubject, attribute);
		base.SubjectLine = sSubject;
	}
}
