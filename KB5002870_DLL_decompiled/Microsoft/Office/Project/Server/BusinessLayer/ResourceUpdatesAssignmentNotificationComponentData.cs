using System;
using System.Globalization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ResourceUpdatesAssignmentNotificationComponentData : NotificationComponent
{
	public ResourceUpdatesAssignmentNotificationComponentData(IPlatformContext platformContext, NotificationTestData notificationTestData, Guid assignmentUid, Guid projectUid, string projectName, Guid taskUid, string taskName, Guid assignedResourceUid, string assignedResourceName, Guid projectManagerUid, string projectManagerName, DateTime assignmentStart, DateTime assignmentFinish, double assignmentWork, double assignmentRemainingWork, string comment)
		: base(notificationTestData, projectManagerUid, platformContext, Notification.AlertUidResourceUpdatesAssignment, Notification.AlertEmailUidResourceUpdatesAssignment, "", "ResourceUpdatesAssignment", "AssignmentData")
	{
		int attributeValue = ((assignmentWork != 0.0) ? ((int)Math.Round((assignmentWork - assignmentRemainingWork) * 100.0 / assignmentWork)) : 0);
		base.Header.AddStringItemValue("projectManagerUid", projectManagerUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.Header.AddStringItemValue("projectManagerName", projectManagerName);
		base.Item.AddStringItemValue("assignmentUid", assignmentUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.Item.AddStringItemValue("projectUid", projectUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.Item.AddStringItemValue("projectName", projectName);
		base.Item.AddStringItemValue("taskUid", taskUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.Item.AddStringItemValue("taskName", taskName);
		base.Item.AddStringItemValue("assignedResourceUid", assignedResourceUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.Item.AddStringItemValue("assignedResourceName", assignedResourceName);
		base.Item.AddDateItemValue("assignmentStart", assignmentStart, DateFormatType.LongDateTime);
		base.Item.AddDateItemValue("assignmentFinish", assignmentFinish, DateFormatType.LongDateTime);
		base.Item.AddDoubleItemValue("assignmentWork", assignmentWork, DecimalDigits.OneDecimalDigit);
		base.Item.AddDoubleItemValue("assignmentRemainingWork", assignmentRemainingWork, DecimalDigits.OneDecimalDigit);
		base.Item.AddIntItemValue("pctComplete", attributeValue);
		base.Item.AddStringItemValue("comment", comment);
	}
}
