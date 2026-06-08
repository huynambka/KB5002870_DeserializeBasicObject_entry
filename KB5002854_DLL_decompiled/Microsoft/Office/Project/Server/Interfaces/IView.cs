using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/View/", Name = "View")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IView
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/CopyViewReports", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/CopyViewReportsResponse")]
	int CopyViewReports(Guid view_uid, string view_new_name);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/DeleteViewReports", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/DeleteViewReportsResponse")]
	int DeleteViewReports(Guid view_uid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadWorkFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadWorkFieldsResponse")]
	ViewFieldsDataSet ReadWorkFields();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadTimeSheetFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadTimeSheetFieldsResponse")]
	ViewFieldsDataSet ReadTimeSheetFields();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadProjectFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadProjectFieldsResponse")]
	ViewFieldsDataSet ReadProjectFields(Guid table_uid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadPortfolioFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadPortfolioFieldsResponse")]
	ViewFieldsDataSet ReadPortfolioFields();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadResourceCenterFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadResourceCenterFieldsResponse")]
	ViewFieldsDataSet ReadResourceCenterFields();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadResourceAssignmentFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadResourceAssignmentFieldsResponse")]
	ViewFieldsDataSet ReadResourceAssignmentFields();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadResourcePlanFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadResourcePlanFieldsResponse")]
	ViewFieldsDataSet ReadResourcePlanFields();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadGanttSchemes", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadGanttSchemesResponse")]
	GanttSchemesDataSet ReadGanttSchemes(int scheme_type);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadViewSummaries", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadViewSummariesResponse")]
	PWAViewReportsDataSet ReadViewSummaries();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadView", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadViewResponse")]
	PWAViewReportsDataSet ReadView(Guid view_uid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadTimesheetView", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadTimesheetViewResponse")]
	PWAViewReportsDataSet ReadTimesheetView(Guid ts_uid, Guid view_uid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/UpdateView", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/UpdateViewResponse")]
	void UpdateView(PWAViewReportsDataSet dsNew);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadEngagementsFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadEngagementsFieldsResponse")]
	ViewFieldsDataSet ReadEngagementsFields();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadProjectEngagementsFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadProjectEngagementsFieldsResponse")]
	ViewFieldsDataSet ReadProjectEngagementsFields();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadEngagementsFields2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadEngagementsFields2Response")]
	ViewFieldList ReadEngagementsFields2();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadProjectEngagementsFields2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadProjectEngagementsFields2Response")]
	ViewFieldList ReadProjectEngagementsFields2();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadWorkFields2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadWorkFields2Response")]
	ViewFieldList ReadWorkFields2();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadTimeSheetFields2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadTimeSheetFields2Response")]
	ViewFieldList ReadTimeSheetFields2();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadProjectFields2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadProjectFields2Response")]
	ViewFieldList ReadProjectFields2(Guid table_uid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadPortfolioFields2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadPortfolioFields2Response")]
	ViewFieldList ReadPortfolioFields2();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadResourceCenterFields2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadResourceCenterFields2Response")]
	ViewFieldList ReadResourceCenterFields2();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadResourceAssignmentFields2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadResourceAssignmentFields2Response")]
	ViewFieldList ReadResourceAssignmentFields2();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadResourcePlanFields2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/ReadResourcePlanFields2Response")]
	ViewFieldList ReadResourcePlanFields2();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/View/GetViewRequiredFieldUidsForView", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/View/GetViewRequiredFieldUidsForViewResponse")]
	Guid[] GetViewRequiredFieldUidsForView(int viewTypeNum, TableConstants.TableType tableType, Guid viewUid);
}
