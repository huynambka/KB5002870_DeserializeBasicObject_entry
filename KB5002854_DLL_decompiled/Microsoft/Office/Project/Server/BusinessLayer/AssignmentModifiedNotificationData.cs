using System;
using System.Globalization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class AssignmentModifiedNotificationData : NotificationComponent
{
	internal AssignmentModifiedNotificationData(IPlatformContext platformContext, NotificationTestData notificationTestData, Guid projectUid, string projectName, Guid resourceUid, string resourceName, Guid taskUid, string taskName, Guid assignmentUid, double assignmentWork, double assignmentRemainingWork, DateTime assignmentStartDate, DateTime assignmentFinishDate, Guid ownerUid, string ownerName, AssignmentResourceRelationship resourceRelationship)
		: base(notificationTestData, (resourceRelationship == AssignmentResourceRelationship.ResourceIsAssigned) ? resourceUid : ownerUid, platformContext, Notification.AlertUidAssignmentModified, Notification.AlertEmailUidAssignmentsChanged, "Header", "ModifiedAssignments", "AssignmentData")
	{
		int attributeValue = ((assignmentWork != 0.0) ? ((int)Math.Round((assignmentWork - assignmentRemainingWork) * 100.0 / assignmentWork)) : 0);
		base.EmailHeader.AddStringItemValue("ProjectUid", projectUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.EmailHeader.AddStringItemValue("ProjectName", projectName);
		base.Item.AddStringItemValue("taskUid", taskUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.Item.AddStringItemValue("taskName", taskName);
		base.Item.AddStringItemValue("uid", assignmentUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.Item.AddDoubleItemValue("work", assignmentWork, DecimalDigits.OneDecimalDigit);
		base.Item.AddDoubleItemValue("remainingWork", assignmentRemainingWork, DecimalDigits.OneDecimalDigit);
		base.Item.AddIntItemValue("pctComplete", attributeValue);
		base.Item.AddDateItemValue("startDate", assignmentStartDate, DateFormatType.LongDate);
		base.Item.AddDateItemValue("finishDate", assignmentFinishDate, DateFormatType.LongDate);
		base.Item.AddStringItemValue("resourceUid", resourceUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.Item.AddStringItemValue("resourceName", resourceName);
		base.Item.AddStringItemValue("ownerUid", ownerUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		base.Item.AddStringItemValue("ownerName", ownerName.ToString());
		base.Item.AddStringItemValue("resourceRelationship", resourceRelationship.ToString());
	}
}
