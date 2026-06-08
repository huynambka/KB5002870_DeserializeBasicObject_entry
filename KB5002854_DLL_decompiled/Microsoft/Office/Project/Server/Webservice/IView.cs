using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("View")]
public interface IView
{
	[PSIWebMethod("CopyViewReports", "ManageViews")]
	int CopyViewReports(Guid view_uid, string view_new_name);

	[PSIWebMethod("DeleteViewReports", "ManageViews")]
	int DeleteViewReports(Guid view_uid);

	[PSIWebMethod("ReadWorkFields", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldsDataSet ReadWorkFields();

	[PSIWebMethod("ReadTimeSheetFields", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldsDataSet ReadTimeSheetFields();

	[PSIWebMethod("ReadProjectFields", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldsDataSet ReadProjectFields(Guid table_uid);

	[PSIWebMethod("ReadPortfolioFields", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldsDataSet ReadPortfolioFields();

	[PSIWebMethod("ReadResourceCenterFields", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldsDataSet ReadResourceCenterFields();

	[PSIWebMethod("ReadResourceAssignmentFields", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldsDataSet ReadResourceAssignmentFields();

	[PSIWebMethod("ReadResourcePlanFields", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldsDataSet ReadResourcePlanFields();

	[PSIWebMethod("ReadGanttSchemes description. Returns the Gantt schemes for a given type.", "ManageViews", IsReadOnlySafeMethod = true)]
	GanttSchemesDataSet ReadGanttSchemes(int scheme_type);

	[PSIWebMethod("Returns the WVIEW_UID, WVIEW_NAME, WVIEW_DESCRIPTION, WVIEW_TYPE of all views.", true, new string[] { "ManageSecurity", "ManageViews" }, IsReadOnlySafeMethod = true)]
	PWAViewReportsDataSet ReadViewSummaries();

	[PSIWebMethod("ReadView", "LogOn", IsReadOnlySafeMethod = true)]
	PWAViewReportsDataSet ReadView(Guid view_uid);

	[PSIWebMethod("ReadTimesheetView", "LogOn", IsReadOnlySafeMethod = true)]
	PWAViewReportsDataSet ReadTimesheetView(Guid ts_uid, Guid view_uid);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Update View Reports", "ManageViews")]
	void UpdateView(PWAViewReportsDataSet dsNew);

	[PSIWebMethod("ReadEngagementsFields", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldsDataSet ReadEngagementsFields();

	[PSIWebMethod("ReadProjectEngagementsFields", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldsDataSet ReadProjectEngagementsFields();

	[PSIWebMethod("ReadEngagementsFields2", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldList ReadEngagementsFields2();

	[PSIWebMethod("ReadProjectEngagementsFields2", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldList ReadProjectEngagementsFields2();

	[PSIWebMethod("ReadWorkFields2", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldList ReadWorkFields2();

	[PSIWebMethod("ReadTimeSheetFields2", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldList ReadTimeSheetFields2();

	[PSIWebMethod("ReadProjectFields2", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldList ReadProjectFields2(Guid table_uid);

	[PSIWebMethod("ReadPortfolioFields2", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldList ReadPortfolioFields2();

	[PSIWebMethod("ReadResourceCenterFields2", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldList ReadResourceCenterFields2();

	[PSIWebMethod("ReadResourceAssignmentFields2", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldList ReadResourceAssignmentFields2();

	[PSIWebMethod("ReadResourcePlanFields2", "ManageViews", IsReadOnlySafeMethod = true)]
	ViewFieldList ReadResourcePlanFields2();

	[PSIWebMethod("GetViewRequiredFieldUidsForView", "ManageViews", IsReadOnlySafeMethod = true)]
	Guid[] GetViewRequiredFieldUidsForView(int viewTypeNum, TableConstants.TableType tableType, Guid viewUid);
}
