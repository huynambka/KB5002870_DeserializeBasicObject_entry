using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class EnterpriseResourceToLocalResourceNotificationComponentData : NotificationComponent
{
	public EnterpriseResourceToLocalResourceNotificationComponentData(IPlatformContext platformContext, NotificationTestData notificationTestData, Guid projectOwnerGuid, Guid projectUid, Guid resUid, string projectOwnerName, string projectName, string resourceName, string comment)
		: base(notificationTestData, projectOwnerGuid, platformContext, Notification.AlertUidEnterpriseResourceToLocalResource, Notification.AlertEmailUidEnterpriseResourceToLocalResource, "", "EnterpriseResourceToLocalResource", "ResourceDeletedData")
	{
		base.Header.AddStringItemValue("projectOwnerUid", projectOwnerGuid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.Header.AddStringItemValue("projectOwnerName", projectOwnerName);
		base.Item.AddStringItemValue("resUid", resUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.Item.AddStringItemValue("projectUid", projectUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.Item.AddStringItemValue("projectName", projectName);
		base.Item.AddStringItemValue("resourceName", resourceName);
		base.Item.AddStringItemValue("comment", comment);
	}
}
