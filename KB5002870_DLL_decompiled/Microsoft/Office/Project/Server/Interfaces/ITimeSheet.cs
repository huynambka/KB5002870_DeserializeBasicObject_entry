using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/", Name = "TimeSheet")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface ITimeSheet
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadTimesheetList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadTimesheetListResponse")]
	TimesheetListDataSet ReadTimesheetList(Guid resUID, DateTime startDate, DateTime finishDate, int select);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadTimesheetByPeriod", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadTimesheetByPeriodResponse")]
	TimesheetDataSet ReadTimesheetByPeriod(Guid resUID, Guid periodUID, TimesheetEnum.Navigation select);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadTimesheet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadTimesheetResponse")]
	TimesheetDataSet ReadTimesheet(Guid tsUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadTimesheetApprovers", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadTimesheetApproversResponse")]
	ResourceDataSet ReadTimesheetApprovers(Guid tsUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadResourceLateTimesheets", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadResourceLateTimesheetsResponse")]
	TimesheetListDataSet ReadResourceLateTimesheets(DateTime date);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadLateTimesheets", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadLateTimesheetsResponse")]
	TimesheetListDataSet ReadLateTimesheets(DateTime date);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/QueueDeleteTimesheet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/QueueDeleteTimesheetResponse")]
	void QueueDeleteTimesheet(Guid jobUID, Guid tsUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/QueueSubmitTimesheet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/QueueSubmitTimesheetResponse")]
	void QueueSubmitTimesheet(Guid jobUID, Guid tsUID, Guid approverUID, string comment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/QueueReviewTimesheet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/QueueReviewTimesheetResponse")]
	void QueueReviewTimesheet(Guid jobUID, Guid tsUID, Guid nextApproverUID, string comment, TimesheetEnum.Action action);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/QueueRecallTimesheet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/QueueRecallTimesheetResponse")]
	void QueueRecallTimesheet(Guid jobUID, Guid tsUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/QueueUpdateTimesheet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/QueueUpdateTimesheetResponse")]
	void QueueUpdateTimesheet(Guid jobUID, Guid tsUID, TimesheetDataSet dsDelta);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ApproveNonProjectTime", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ApproveNonProjectTimeResponse")]
	void ApproveNonProjectTime(Guid[] approvedTimesheetLines, Guid[] rejectedTimesheetLines);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/PrepareTimesheetLine", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/PrepareTimesheetLineResponse")]
	void PrepareTimesheetLine(Guid tsUID, ref TimesheetDataSet dsDelta, Guid[] tlsNeedFill);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/SubmitTimesheetLines", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/SubmitTimesheetLinesResponse")]
	void SubmitTimesheetLines(Guid[] timesheetLines, string comment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/CreateTimesheet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/CreateTimesheetResponse")]
	void CreateTimesheet(TimesheetDataSet dsDelta, TimesheetEnum.PreloadType preloadType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadTimesheetsPendingApproval", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadTimesheetsPendingApprovalResponse")]
	TimesheetListDataSet ReadTimesheetsPendingApproval(DateTime start, DateTime finish, Guid[] resUIDs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadReviewedTimesheets", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadReviewedTimesheetsResponse")]
	TimesheetListDataSet ReadReviewedTimesheets(DateTime start, DateTime finish, Guid[] resUIDs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadTimesheetsToAdjust", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadTimesheetsToAdjustResponse")]
	TimesheetListDataSet ReadTimesheetsToAdjust(DateTime start, DateTime finish, Guid[] resUIDs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/QueueCleanUpTimesheets", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/QueueCleanUpTimesheetsResponse")]
	void QueueCleanUpTimesheets(DateTime start, DateTime finish);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadProjectTimesheetLines", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ReadProjectTimesheetLinesResponse")]
	ProjectTimesheetLinesDataSet ReadProjectTimesheetLines(Guid periodUID, TimesheetEnum.ProjectTimesheetLineQueryType qryType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ApproveProjectTimesheetLines", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/ApproveProjectTimesheetLinesResponse")]
	void ApproveProjectTimesheetLines(Guid[] approvedTimesheetLines, Guid[] rejectedTimesheetLines, string comment);
}
