using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = "71e9bce111e9429c")]
internal class UserData : BusinessObject
{
	public UserData(IPlatformContext context)
		: base(context)
	{
	}

	private static bool IsCurrentUserFarmAdmin()
	{
		bool result = false;
		try
		{
			result = SPFarm.Local.CurrentUserIsAdministrator();
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(36315158u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Current user is not farm admin : {0}", ex);
		}
		return result;
	}

	private static bool IsCurrentUserSiteAdmin(SPSite site)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		bool result = false;
		try
		{
			SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
			try
			{
				result = site.UserIsSiteAdminInSystem;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(36315159u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Current user is not site admin : {0}", ex);
		}
		return result;
	}

	private bool CheckPermissions()
	{
		if (!IsCurrentUserSiteAdmin(_context.Site) && !IsCurrentUserFarmAdmin() && (!CanCurrentUserManageUsersAndGroups() || !CanCurrentUserAccessProjectDataService()))
		{
			_context.AddGeneralErrorTag(35681936u, ULSCat.msoulscat_PS_Administration, "You need to be a PWA administrator or Site Collection administrator to execute this command.", PSErrorID.GeneralSecurityAccessDenied, null);
			return false;
		}
		return true;
	}

	private bool CanCurrentUserManageUsersAndGroups()
	{
		bool flag = _context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageUsersAndGroups);
		if (!flag)
		{
			ULS.SendTraceTag(36769826u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Current user does not have ManageUsersAndGroups permission");
		}
		return flag;
	}

	private bool CanCurrentUserAccessProjectDataService()
	{
		bool flag = _context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.AccessProjectDataService);
		if (!flag)
		{
			ULS.SendTraceTag(36769827u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Current user does not have AccessProjectDataService permission");
		}
		return flag;
	}

	public Guid GetResourceIdFromClaimsAccount(string claimsAccount)
	{
		if (!CheckPermissions())
		{
			return Guid.Empty;
		}
		return GetResourceIdFromClaimsAccountInternal(claimsAccount);
	}

	private Guid GetResourceIdFromClaimsAccountInternal(string claimsAccount)
	{
		ResourceDataSet resUidsByWresClaimsAccounts = _context.Dal.Resource.GetResUidsByWresClaimsAccounts(new HashSet<string> { claimsAccount });
		if (resUidsByWresClaimsAccounts != null && resUidsByWresClaimsAccounts.Resources != null && resUidsByWresClaimsAccounts.Resources.Rows.Count > 0)
		{
			return (Guid)resUidsByWresClaimsAccounts.Resources.Rows[0]["RES_UID"];
		}
		return Guid.Empty;
	}

	private Guid[] ReadUserDataList(Guid userUid, Func<Guid, DataSet> dalMethod)
	{
		ULS.SendTraceTag(38135969u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ReadUserDataList. Dal method {0}. ", dalMethod.Method.Name);
		Guid[] result = new Guid[0];
		DataSet dataSet = dalMethod(userUid);
		if (dataSet.Tables.Count == 0 || dataSet.Tables[0] == null)
		{
			return result;
		}
		DataTable dataTable = dataSet.Tables[0];
		result = (from row in dataTable.Rows.OfType<DataRow>()
			select row.GetValue<Guid>("Item")).ToArray();
		ULS.SendTraceTag(38135970u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ReadUserDataList. Dal method {0}. Returning {1} rows ", dalMethod.Method.Name, result.Length);
		return result;
	}

	public string RedactUserByResourceId(Guid resourceId, string updateName, bool redactTimesheet)
	{
		ULS.SendTraceTag(38135971u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering RedactUserByResourceId with redact timesheet = " + redactTimesheet);
		if (!CheckPermissions())
		{
			return null;
		}
		return _context.Security.RunWithElevatedProjectServerPermissions(delegate
		{
			Resource resource = new Resource(_context);
			string result = resource.RedactUser(resourceId, null, updateName, redactTimesheet);
			ULS.SendTraceTag(38136000u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving RedactUserByResourceId with redact timesheet = " + redactTimesheet);
			return result;
		});
	}

	public string RedactUserByClaimsAccount(string resourceClaimsAccount, string updateName, bool redactTimesheet)
	{
		ULS.SendTraceTag(38136001u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering RedactUserByClaimsAccount with redact timesheet = " + redactTimesheet);
		if (!CheckPermissions())
		{
			return null;
		}
		return _context.Security.RunWithElevatedProjectServerPermissions(delegate
		{
			Resource resource = new Resource(_context);
			string result = resource.RedactUser(GetResourceIdFromClaimsAccountInternal(resourceClaimsAccount), resourceClaimsAccount, updateName, redactTimesheet);
			ULS.SendTraceTag(38136002u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving RedactUserByClaimsAccount with redact timesheet = " + redactTimesheet);
			return result;
		});
	}

	public Guid[] ExportUserTimesheetList(Guid userUid)
	{
		ULS.SendTraceTag(38136003u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportUserTimesheetList");
		Guid[] result = new Guid[0];
		if (!CheckPermissions())
		{
			return result;
		}
		result = ReadUserDataList(userUid, _context.Dal.Operational.Timesheet.ExportUserTimesheetList);
		ULS.SendTraceTag(38136004u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportUserTimesheetList");
		return result;
	}

	public string ExportUserTimesheetDetails(Guid resUid, Guid[] timesheetUids)
	{
		string empty = string.Empty;
		if (timesheetUids == null)
		{
			return empty;
		}
		ULS.SendTraceTag(38136005u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportUserTimesheets for {0} timesheets", timesheetUids.Length);
		if (!CheckPermissions())
		{
			return empty;
		}
		Guid[] array = ReadUserDataList(resUid, _context.Dal.Operational.Timesheet.ExportUserTimesheetList);
		if (!PSUtility.IsSubArrayOf(timesheetUids, array))
		{
			_context.AddGeneralErrorTag(36762784u, ULSCat.msoulscat_PS_Administration, "Input timesheets are not all user's timesheets.", PSErrorID.GeneralInvalidValue, null);
			return empty;
		}
		DataSet dataSet = _context.Dal.Operational.Timesheet.ExportUserTimesheetDataDetails(timesheetUids.ToSet());
		dataSet.DataSetName = "PublishTimesheets";
		empty = SerializeTimesheetsDatasetAsJson(dataSet);
		ULS.SendTraceTag(38136006u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportUserTimesheets for {0} timesheets", timesheetUids.Length);
		return empty;
	}

	public Guid[] ExportEngagementList(Guid resUid)
	{
		ULS.SendTraceTag(38136007u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportEngagementList");
		Guid[] result = new Guid[0];
		if (!CheckPermissions())
		{
			return result;
		}
		result = ReadUserDataList(resUid, _context.Dal.Operational.Engagement.ExportUserEngagementList);
		ULS.SendTraceTag(38136008u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportEngagementList");
		return result;
	}

	public string ExportEngagements(Guid userUid, Guid[] engagementUids)
	{
		string empty = string.Empty;
		if (engagementUids == null)
		{
			return empty;
		}
		ULS.SendTraceTag(38136009u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportEngagements for {0} engagements", engagementUids.Length);
		if (!CheckPermissions())
		{
			return empty;
		}
		Guid[] array = ReadUserDataList(userUid, _context.Dal.Operational.Engagement.ExportUserEngagementList);
		if (!PSUtility.IsSubArrayOf(engagementUids, array))
		{
			_context.AddGeneralErrorTag(36762785u, ULSCat.msoulscat_PS_Administration, "Input engagements are not all user's engagements.", PSErrorID.GeneralInvalidValue, null);
			return empty;
		}
		DataSet dataSet = _context.Dal.Operational.Engagement.ExportUserEngagementsDetails(engagementUids.ToSet());
		dataSet.DataSetName = "EngagementData";
		for (int i = 0; i < dataSet.Tables["EngagementSegments"].Rows.Count; i++)
		{
			decimal num = decimal.Parse(dataSet.Tables["EngagementSegments"].Rows[i]["SegmentWork"].ToString()) / decimal.Parse("60000.0");
			dataSet.Tables["EngagementSegments"].Rows[i]["SegmentWork"] = num;
		}
		empty = SerializeEngagementsDatasetAsJson(dataSet);
		ULS.SendTraceTag(38136010u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportEngagements for {0} engagements", engagementUids.Length);
		return empty;
	}

	public string ExportReportingResourcePlanData(Guid resourceUid)
	{
		ULS.SendTraceTag(38136011u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportReportingResourcePlanData");
		string result = string.Empty;
		if (ExportResourcePlanDataDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Reporting.ReportingProject.ExportUserReportingResourcePlans(resourceUid);
			dataSet.DataSetName = "ReportingResourcePlanData";
			result = SerializeReportingResurcePlanDatasetAsJson(dataSet);
		}
		ULS.SendTraceTag(38136012u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportReportingResourcePlanData");
		return result;
	}

	public Guid[] ExportPublishedResourcePlanDataList(Guid userUid)
	{
		ULS.SendTraceTag(38136013u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportPublishedResourcePlanDataList");
		Guid[] result = new Guid[0];
		if (!CheckPermissions())
		{
			return result;
		}
		result = ReadUserDataList(userUid, _context.Dal.Operational.Project.ExportUserResourcePlanList);
		ULS.SendTraceTag(38136014u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportPublishedResourcePlanDataList");
		return result;
	}

	public string ExportPublishedResourcePlanData(Guid userUid, Guid[] projectUids)
	{
		string empty = string.Empty;
		if (projectUids == null)
		{
			return empty;
		}
		ULS.SendTraceTag(38136015u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportPublishedResourcePlanData for {0} projects", projectUids.Length);
		if (!CheckPermissions())
		{
			return empty;
		}
		Guid[] array = ReadUserDataList(userUid, _context.Dal.Operational.Project.ExportUserResourcePlanList);
		if (!PSUtility.IsSubArrayOf(projectUids, array))
		{
			_context.AddGeneralErrorTag(36762786u, ULSCat.msoulscat_PS_Administration, "Input projects are not all user's projects.", PSErrorID.GeneralInvalidValue, null);
			return empty;
		}
		DataSet dataSet = _context.Dal.Operational.Project.ExportUserResourcePlansDetails(projectUids.ToSet());
		dataSet.Tables.Add(AddAssignmentsTable());
		dataSet.Tables.Add(AddUtilizationTable());
		ResourcePlan resourcePlan = new ResourcePlan(_context);
		for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[i];
			ResourcePlanDataSet resourcePlanDataSet = resourcePlan.ReadResourcePlan("", (Guid)dataRow["ProjectId"], (dataRow["ResourcePlanStartDate"] != DBNull.Value) ? ((DateTime)dataRow["ResourcePlanStartDate"]) : DateTime.UtcNow, (dataRow["ResourcePlanFinishDate"] != DBNull.Value) ? ((DateTime)dataRow["ResourcePlanFinishDate"]) : DateTime.UtcNow, 7, timephasedFTE: false, autoCheckOut: false);
			AddUtilizationData((ResourcePlanDataSet.UtilizationRow)resourcePlanDataSet.Utilization.Rows[0], (ResourcePlanDataSet.UtilizationDataTable)dataSet.Tables["Utilization"]);
			AddAssignmentsData(resourcePlanDataSet, dataSet.Tables["AssignmentWorkByPeriod"]);
		}
		dataSet.DataSetName = "PublishedResourcePlanData";
		empty = SerializeResurcePlanDatasetAsJson(dataSet);
		ULS.SendTraceTag(38136016u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportPublishedResourcePlanData for {0} projects", projectUids.Length);
		return empty;
	}

	public Guid[] ExportDraftResourcePlanDataList(Guid userUid)
	{
		ULS.SendTraceTag(38136017u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportDraftResourcePlanDataList");
		Guid[] result = new Guid[0];
		if (!CheckPermissions())
		{
			return result;
		}
		result = ReadUserDataList(userUid, _context.Dal.Working.Project.ExportUserResourcePlanList);
		ULS.SendTraceTag(38136018u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportDraftResourcePlanDataList");
		return result;
	}

	public string ExportDraftResourcePlanData(Guid userUid, Guid[] projectUids)
	{
		string empty = string.Empty;
		if (projectUids == null)
		{
			return empty;
		}
		ULS.SendTraceTag(38136019u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportDraftResourcePlanData for {0} projects", projectUids.Length);
		if (!CheckPermissions())
		{
			return empty;
		}
		Guid[] array = ReadUserDataList(userUid, _context.Dal.Working.Project.ExportUserResourcePlanList);
		if (!PSUtility.IsSubArrayOf(projectUids, array))
		{
			_context.AddGeneralErrorTag(36762787u, ULSCat.msoulscat_PS_Administration, "Input projects are not all user's projects.", PSErrorID.GeneralInvalidValue, null);
			return empty;
		}
		DataSet dataSet = _context.Dal.Working.Project.ExportUserResourcePlansDetails(projectUids.ToSet());
		dataSet.Tables.Add(AddAssignmentsTable());
		dataSet.Tables.Add(AddUtilizationTable());
		ResourcePlan resourcePlan = new ResourcePlan(_context);
		for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[i];
			ResourcePlanDataSet resourcePlanDataSet = resourcePlan.ReadResourcePlan("", (Guid)dataRow["ProjectId"], (dataRow["ResourcePlanStartDate"] != DBNull.Value) ? ((DateTime)dataRow["ResourcePlanStartDate"]) : DateTime.UtcNow, (dataRow["ResourcePlanFinishDate"] != DBNull.Value) ? ((DateTime)dataRow["ResourcePlanFinishDate"]) : DateTime.UtcNow, 7, timephasedFTE: false, autoCheckOut: false);
			AddUtilizationData((ResourcePlanDataSet.UtilizationRow)resourcePlanDataSet.Utilization.Rows[0], (ResourcePlanDataSet.UtilizationDataTable)dataSet.Tables["Utilization"]);
			AddAssignmentsData(resourcePlanDataSet, dataSet.Tables["AssignmentWorkByPeriod"]);
		}
		dataSet.DataSetName = "DraftResourcePlanData";
		empty = SerializeResurcePlanDatasetAsJson(dataSet);
		ULS.SendTraceTag(38136020u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportDraftResourcePlanData for {0} projects", projectUids.Length);
		return empty;
	}

	private static void AddAssignmentsData(ResourcePlanDataSet readResourcePlanDS, DataTable assignments)
	{
		for (int i = 0; i < readResourcePlanDS.PlanResources.Rows.Count; i++)
		{
			ResourcePlanDataSet.PlanResourcesRow planResourcesRow = (ResourcePlanDataSet.PlanResourcesRow)readResourcePlanDS.PlanResources.Rows[i];
			for (int j = 0; j < readResourcePlanDS.Dates.Rows.Count; j++)
			{
				ResourcePlanDataSet.DatesRow datesRow = (ResourcePlanDataSet.DatesRow)readResourcePlanDS.Dates.Rows[j];
				DataRow dataRow = assignments.NewRow();
				dataRow["ResourceId"] = planResourcesRow.RES_UID;
				dataRow["ProjectId"] = planResourcesRow.PROJ_UID;
				dataRow["AssignmentId"] = planResourcesRow.ASSN_UID;
				dataRow["ResourceName"] = planResourcesRow.RES_NAME;
				dataRow["Work"] = (decimal)int.Parse(planResourcesRow[datesRow.IntervalName].ToString()) / Microsoft.Office.Project.Server.Library.Reporting.Duration;
				dataRow["Start"] = datesRow.StartDate;
				dataRow["End"] = datesRow.EndDate;
				assignments.Rows.Add(dataRow);
			}
		}
	}

	private static void AddUtilizationData(ResourcePlanDataSet.UtilizationRow utilizationToAdd, ResourcePlanDataSet.UtilizationDataTable cumulativeUtilization)
	{
		ResourcePlanDataSet.UtilizationRow utilizationRow = (ResourcePlanDataSet.UtilizationRow)cumulativeUtilization.NewRow();
		utilizationRow.PROJ_UID = utilizationToAdd.PROJ_UID;
		utilizationRow.RESPLAN_UTILIZATION_TYPE = utilizationToAdd.RESPLAN_UTILIZATION_TYPE;
		if (!utilizationToAdd.IsRESPLAN_UTILIZATION_DATENull())
		{
			utilizationRow.RESPLAN_UTILIZATION_DATE = utilizationToAdd.RESPLAN_UTILIZATION_DATE;
		}
		if (!utilizationToAdd.IsRESPLAN_START_DATENull())
		{
			utilizationRow.RESPLAN_START_DATE = utilizationToAdd.RESPLAN_START_DATE;
		}
		if (!utilizationToAdd.IsRESPLAN_FINISH_DATENull())
		{
			utilizationRow.RESPLAN_FINISH_DATE = utilizationToAdd.RESPLAN_FINISH_DATE;
		}
		cumulativeUtilization.Rows.Add(utilizationRow);
	}

	private static DataTable AddAssignmentsTable()
	{
		DataTable dataTable = new DataTable("AssignmentWorkByPeriod");
		dataTable.Columns.Add(new DataColumn("ResourceId", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("ProjectId", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("AssignmentId", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("ResourceName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Start", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("End", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("Work", typeof(int)));
		return dataTable;
	}

	private static ResourcePlanDataSet.UtilizationDataTable AddUtilizationTable()
	{
		return new ResourcePlanDataSet.UtilizationDataTable();
	}

	private static string SerializeResurcePlanDatasetAsJson(DataSet resourcePlanData)
	{
		ULS.SendTraceTag(38136021u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering SerializeResurcePlanDatasetAsJson");
		string result = string.Empty;
		if (resourcePlanData != null)
		{
			resourcePlanData.Relations.Add(resourcePlanData.Tables["ResourcePlans"].Columns["ProjectId"], resourcePlanData.Tables["ResourcePlanAssignments"].Columns["ProjectId"]);
			resourcePlanData.Relations.Add(resourcePlanData.Tables["ResourcePlans"].Columns["ProjectId"], resourcePlanData.Tables["ResourcePlanAssignmentCustomFields"].Columns["ProjectId"]);
			resourcePlanData.Relations.Add(resourcePlanData.Tables["ResourcePlans"].Columns["ProjectId"], resourcePlanData.Tables["AssignmentWorkByPeriod"].Columns["ProjectId"]);
			result = resourcePlanData.ToJson();
		}
		ULS.SendTraceTag(38136022u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving SerializeResurcePlanDatasetAsJson");
		return result;
	}

	private static string SerializeReportingResurcePlanDatasetAsJson(DataSet resourcePlanData)
	{
		ULS.SendTraceTag(38136023u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering SerializeReportingResurcePlanDatasetAsJson");
		string result = string.Empty;
		if (resourcePlanData != null)
		{
			result = resourcePlanData.ToJson();
		}
		ULS.SendTraceTag(38136024u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving SerializeReportingResurcePlanDatasetAsJson");
		return result;
	}

	private static string SerializeEngagementsDatasetAsJson(DataSet resourceDS)
	{
		ULS.SendTraceTag(38136025u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering SerializeEngagementsDatasetAsJson");
		string result = string.Empty;
		if (resourceDS != null)
		{
			resourceDS.Relations.Add(resourceDS.Tables["Engagements"].Columns["EngagementUID"], resourceDS.Tables["EngagementSegments"].Columns["EngagementUID"]);
			resourceDS.Relations.Add(resourceDS.Tables["Engagements"].Columns["EngagementUID"], resourceDS.Tables["EngagementComments"].Columns["EngagementUID"]);
			result = resourceDS.ToJson();
		}
		ULS.SendTraceTag(38136026u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving SerializeEngagementsDatasetAsJson");
		return result;
	}

	public string ExportUserReportingTimesheets(Guid userUid)
	{
		ULS.SendTraceTag(38136027u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportUserReportingTimesheets");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (TimesheetExportDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Reporting.ReportingTimesheet.ExportUserReportingTimesheets(userUid);
			dataSet.DataSetName = "ReportingTimesheets";
			result = SerializeTimesheetsDatasetAsJson(dataSet);
		}
		ULS.SendTraceTag(38136028u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportUserReportingTimesheets");
		return result;
	}

	public Guid[] ExportUserReportingTimesheetList(Guid userUid)
	{
		ULS.SendTraceTag(38136029u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportUserReportingTimesheetList");
		Guid[] result = new Guid[0];
		if (!CheckPermissions())
		{
			return result;
		}
		if (SplitUserReportingTimesheetForExportDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			result = ReadUserDataList(userUid, _context.Dal.Reporting.ReportingTimesheet.ExportUserReportingTimesheetList);
		}
		ULS.SendTraceTag(38136030u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportUserReportingTimesheetList");
		return result;
	}

	public string ExportUserReportingTimesheetDetails(Guid userUid, Guid[] timesheetUids)
	{
		string empty = string.Empty;
		if (!CheckPermissions())
		{
			return empty;
		}
		ULS.SendTraceTag(38136031u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportUserReportingTimesheetDetails for {0} timesheets", timesheetUids.Length);
		Guid[] array = ReadUserDataList(userUid, _context.Dal.Reporting.ReportingTimesheet.ExportUserReportingTimesheetList);
		if (!PSUtility.IsSubArrayOf(timesheetUids, array))
		{
			_context.AddGeneralErrorTag(38136032u, ULSCat.msoulscat_PS_Administration, "Input timesheets are not all user's timesheets.", PSErrorID.GeneralInvalidValue, null);
			return empty;
		}
		DataSet dataSet = _context.Dal.Reporting.ReportingTimesheet.ExportUserReportingTimesheetDetails(timesheetUids.ToSet());
		dataSet.DataSetName = "ReportingTimesheets";
		empty = SerializeTimesheetsDatasetAsJson(dataSet);
		ULS.SendTraceTag(38136033u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportUserReportingTimesheetDetails for {0} timesheets", timesheetUids.Length);
		return empty;
	}

	private static string SerializeTimesheetsDatasetAsJson(DataSet timesheetDS)
	{
		ULS.SendTraceTag(38136034u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering SerializeTimesheetsDatasetAsJson");
		string result = string.Empty;
		if (timesheetDS != null)
		{
			timesheetDS.Relations.Add(timesheetDS.Tables["Timesheets"].Columns["TimesheetUID"], timesheetDS.Tables["Lines"].Columns["TimesheetUID"]);
			timesheetDS.Relations.Add(timesheetDS.Tables["Lines"].Columns["TimesheetLineId"], timesheetDS.Tables["Actuals"].Columns["TimesheetLineId"]);
			if (timesheetDS.Tables.Contains("CustomFields"))
			{
				timesheetDS.Relations.Add(timesheetDS.Tables["Lines"].Columns["TimesheetLineId"], timesheetDS.Tables["CustomFields"].Columns["TimesheetLineId"]);
			}
			result = timesheetDS.ToJson();
		}
		ULS.SendTraceTag(38136035u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving SerializeTimesheetsDatasetAsJson");
		return result;
	}

	public string ExportUserStatusReports(Guid resourceUid)
	{
		ULS.SendTraceTag(38137856u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportUserStatusReports");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ExportUserStatusReportsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Operational.StatusReports.ExportUserStatusReports(resourceUid);
			if (dataSet != null)
			{
				dataSet.DataSetName = "StatusReportUserData";
				try
				{
					ParseStatusReportsReponsesTable(dataSet);
					ParseStatusReportsFrequenciesTable(dataSet);
					AddStatusReportsRelations(dataSet);
					result = dataSet.ToJson();
				}
				catch (Exception ex)
				{
					_context.Error.AddGeneralErrorTag(36307226u, ULSCat.msoulscat_PS_Administration, string.Format(CultureInfo.InvariantCulture, "Failed to parse status reports with error:{0}", new object[1] { ex.Message }), PSErrorID.GeneralUnhandledException);
				}
			}
			else
			{
				_context.Error.SendTraceTag(36307227u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "No status reports related to the requested user exists.");
			}
		}
		ULS.SendTraceTag(38137857u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportUserStatusReports");
		return result;
	}

	private void ParseStatusReportsReponsesTable(DataSet statusReportsDataset)
	{
		ULS.SendTraceTag(38137858u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ParseStatusReportsResponsesTable");
		DataTable dataTable = statusReportsDataset.Tables["StatusReportResponses"];
		if (dataTable.Rows.Count > 0)
		{
			ChangeDataColumnTypeToString(dataTable, "ResponseSubmittedStatus");
			foreach (DataRow row in dataTable.Rows)
			{
				row["ResponseSubmittedStatus"] = Enum.GetName(typeof(SRConstants.SubmitStatus), PSDataTable.GetColumnAsInt32(row, "ResponseSubmittedStatus"));
			}
		}
		ULS.SendTraceTag(38137859u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ParseStatusReportsResponsesTable");
	}

	private void ChangeDataColumnTypeToString(DataTable dataTable, string columnName)
	{
		if (!dataTable.HasColumn(columnName))
		{
			_context.Error.AddGeneralErrorTag(36307228u, ULSCat.msoulscat_PS_Administration, string.Format(CultureInfo.InvariantCulture, "Cannot find column {0} in dataset", new object[1] { columnName }), PSErrorID.GeneralUnhandledException);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Cannot find column {0} in dataset", new object[1] { columnName }));
		}
		using DataColumn dataColumn = new DataColumn(columnName + "temp", typeof(string));
		int ordinal = dataTable.Columns[columnName].Ordinal;
		dataTable.Columns.Add(dataColumn);
		dataColumn.SetOrdinal(ordinal);
		foreach (DataRow row in dataTable.Rows)
		{
			row[dataColumn.ColumnName] = row[columnName];
		}
		dataTable.Columns.Remove(columnName);
		dataColumn.ColumnName = columnName;
	}

	private string GetUserFriendlyWeek(int weekNumber)
	{
		string format = "Every {0} week";
		return string.Format(CultureInfo.InvariantCulture, format, new object[1] { GetFriendlyNumber(weekNumber) });
	}

	private string GetUserFriendlyMonth(int month)
	{
		string format = "Every {0} month";
		return string.Format(CultureInfo.InvariantCulture, format, new object[1] { GetFriendlyNumber(month) });
	}

	private string GetFriendlyNumber(int number)
	{
		string format = "{0}{1}";
		if (number.ToString().EndsWith("11") || number.ToString().EndsWith("12") || number.ToString().EndsWith("13"))
		{
			return string.Format(CultureInfo.InvariantCulture, format, new object[2] { number, "th" });
		}
		if (number.ToString().EndsWith("1"))
		{
			return string.Format(CultureInfo.InvariantCulture, format, new object[2] { number, "st" });
		}
		if (number.ToString().EndsWith("2"))
		{
			return string.Format(CultureInfo.InvariantCulture, format, new object[2] { number, "nd" });
		}
		if (number.ToString().EndsWith("3"))
		{
			return string.Format(CultureInfo.InvariantCulture, format, new object[2] { number, "rd" });
		}
		return string.Format(CultureInfo.InvariantCulture, format, new object[2] { number, "th" });
	}

	private string GetUserFriendlyDays(int dayNumber)
	{
		List<string> list = new List<string>();
		if ((dayNumber & 1) != 0)
		{
			list.Add(DayOfWeek.Sunday.ToInvariantString());
		}
		if ((dayNumber & 2) != 0)
		{
			list.Add(DayOfWeek.Monday.ToInvariantString());
		}
		if ((dayNumber & 4) != 0)
		{
			list.Add(DayOfWeek.Tuesday.ToInvariantString());
		}
		if ((dayNumber & 8) != 0)
		{
			list.Add(DayOfWeek.Wednesday.ToInvariantString());
		}
		if ((dayNumber & 0x10) != 0)
		{
			list.Add(DayOfWeek.Thursday.ToInvariantString());
		}
		if ((dayNumber & 0x20) != 0)
		{
			list.Add(DayOfWeek.Friday.ToInvariantString());
		}
		if ((dayNumber & 0x40) != 0)
		{
			list.Add(DayOfWeek.Saturday.ToInvariantString());
		}
		return string.Join(",", list);
	}

	private void AddStatusReportsRelations(DataSet statusReportsDataset)
	{
		statusReportsDataset.Relations.Add(statusReportsDataset.Tables["StatusReports"].Columns["StatusReportId"], statusReportsDataset.Tables["StatusReportRequests"].Columns["StatusReportId"]);
		statusReportsDataset.Relations.Add(statusReportsDataset.Tables["StatusReports"].Columns["StatusReportId"], statusReportsDataset.Tables["StatusReportResponses"].Columns["StatusReportId"]);
		statusReportsDataset.Relations.Add(statusReportsDataset.Tables["StatusReportResponses"].Columns["ResponseId"], statusReportsDataset.Tables["StatusReportSections"].Columns["ResponseId"]);
		statusReportsDataset.Relations.Add(statusReportsDataset.Tables["StatusReportResponses"].Columns["ResponseId"], statusReportsDataset.Tables["StatusReportDistribution"].Columns["ResponseId"]);
		if (statusReportsDataset.Tables.Contains("WeekDetails"))
		{
			statusReportsDataset.Relations.Add(statusReportsDataset.Tables["StatusReports"].Columns["StatusReportId"], statusReportsDataset.Tables["WeekDetails"].Columns["StatusReportId"]);
		}
		if (statusReportsDataset.Tables.Contains("MonthDetails"))
		{
			statusReportsDataset.Relations.Add(statusReportsDataset.Tables["StatusReports"].Columns["StatusReportId"], statusReportsDataset.Tables["MonthDetails"].Columns["StatusReportId"]);
		}
		if (statusReportsDataset.Tables.Contains("YearDetails"))
		{
			statusReportsDataset.Relations.Add(statusReportsDataset.Tables["StatusReports"].Columns["StatusReportId"], statusReportsDataset.Tables["YearDetails"].Columns["StatusReportId"]);
		}
	}

	private DataTable CreateFrequencyTypeTable(string tableName)
	{
		DataTable dataTable = new DataTable(tableName);
		dataTable.Columns.Add("StatusReportId", typeof(Guid));
		dataTable.Columns.Add("StatusReportName", typeof(string));
		dataTable.Columns.Add("StartDate", typeof(DateTime));
		dataTable.Columns.Add("CreatedDate", typeof(DateTime));
		dataTable.Columns.Add("ModifiedDate", typeof(DateTime));
		return dataTable;
	}

	private void ParseStatusReportsFrequenciesTable(DataSet statusReportsDataset)
	{
		DataTable dataTable = statusReportsDataset.Tables["StatusReportFrequency"];
		if (dataTable.Rows.Count <= 0)
		{
			return;
		}
		DataTable dataTable2 = CreateFrequencyTypeTable("WeekDetails");
		DataTable dataTable3 = CreateFrequencyTypeTable("MonthDetails");
		DataTable dataTable4 = CreateFrequencyTypeTable("YearDetails");
		dataTable2.Columns.Add("DueWeek", typeof(string));
		dataTable2.Columns.Add("DueDays", typeof(string));
		dataTable3.Columns.Add("DayOfTheMonth", typeof(string));
		dataTable3.Columns.Add("WeekOfTheMonth", typeof(string));
		dataTable3.Columns.Add("DayOfTheWeek", typeof(string));
		dataTable3.Columns.Add("DueMonth", typeof(string));
		dataTable4.Columns.Add("WeekOfTheMonth", typeof(string));
		dataTable4.Columns.Add("DayOfTheWeek", typeof(string));
		dataTable4.Columns.Add("DueMonth", typeof(string));
		dataTable4.Columns.Add("DueDate", typeof(DateTime));
		foreach (DataRow row in dataTable.Rows)
		{
			switch ((SrRecurrense)(int)row["FrequencyType"])
			{
			case SrRecurrense.Weekly:
				AddWeeklyRow(dataTable2, row);
				break;
			case SrRecurrense.Monthly:
				AddMonthlyRow(dataTable3, row);
				break;
			case SrRecurrense.Yearly:
				AddYearlyRow(dataTable4, row);
				break;
			}
		}
		statusReportsDataset.Tables.Remove(dataTable);
		statusReportsDataset.Tables.Add(dataTable2);
		statusReportsDataset.Tables.Add(dataTable3);
		statusReportsDataset.Tables.Add(dataTable4);
	}

	private void AddDefaultFrequencyValues(DataRow sourceRow, DataRow targetRow)
	{
		sourceRow["StatusReportId"] = targetRow["StatusReportId"];
		sourceRow["StatusReportName"] = targetRow["StatusReportName"];
		sourceRow["StartDate"] = targetRow["StartDate"];
		sourceRow["CreatedDate"] = targetRow["CreatedDate"];
		sourceRow["ModifiedDate"] = targetRow["ModifiedDate"];
	}

	private void AddWeeklyRow(DataTable weeklyTable, DataRow frequencyRow)
	{
		DataRow dataRow = weeklyTable.NewRow();
		AddDefaultFrequencyValues(dataRow, frequencyRow);
		dataRow["DueWeek"] = GetUserFriendlyWeek(PSDataTable.GetColumnAsInt32(frequencyRow, "FrequencyPart1"));
		dataRow["DueDays"] = GetUserFriendlyDays(PSDataTable.GetColumnAsInt32(frequencyRow, "FrequencyPart2"));
		weeklyTable.Rows.Add(dataRow);
	}

	private void AddMonthlyRow(DataTable monthlyTable, DataRow frequencyRow)
	{
		DataRow dataRow = monthlyTable.NewRow();
		AddDefaultFrequencyValues(dataRow, frequencyRow);
		if (PSDataTable.GetColumnAsInt32(frequencyRow, "FrequencyPart1") == 0)
		{
			dataRow["DayOfTheMonth"] = GetFriendlyNumber(PSDataTable.GetColumnAsInt32(frequencyRow, "FrequencyPart2"));
			dataRow["DueMonth"] = GetUserFriendlyMonth(PSDataTable.GetColumnAsInt32(frequencyRow, "FrequencyPart3"));
			dataRow["WeekOfTheMonth"] = null;
			dataRow["DayOfTheWeek"] = null;
		}
		else
		{
			dataRow["DayOfTheMonth"] = null;
			dataRow["WeekOfTheMonth"] = Enum.GetName(typeof(CalendarConstants.CalendarExceptionNumericalPosition), PSDataTable.GetColumnAsInt32(frequencyRow, "FrequencyPart4") - 1);
			dataRow["DayOfTheWeek"] = Enum.GetName(typeof(DayOfWeek), PSDataTable.GetColumnAsInt32(frequencyRow, "FrequencyPart5"));
			dataRow["DueMonth"] = GetUserFriendlyMonth(PSDataTable.GetColumnAsInt32(frequencyRow, "FrequencyPart6"));
		}
		monthlyTable.Rows.Add(dataRow);
	}

	private void AddYearlyRow(DataTable yearlyTable, DataRow frequencyRow)
	{
		DataRow dataRow = yearlyTable.NewRow();
		AddDefaultFrequencyValues(dataRow, frequencyRow);
		if (PSDataTable.GetColumnAsInt32(frequencyRow, "FrequencyPart1") == 0)
		{
			dataRow["WeekOfTheMonth"] = null;
			dataRow["DayOfTheWeek"] = null;
			dataRow["DueMonth"] = null;
			dataRow["DueDate"] = PSDataTable.GetColumnAsDateTime(frequencyRow, "FrequencyYearlyDate");
		}
		else
		{
			dataRow["WeekOfTheMonth"] = Enum.GetName(typeof(CalendarConstants.CalendarExceptionNumericalPosition), PSDataTable.GetColumnAsInt32(frequencyRow, "FrequencyPart2") - 1);
			dataRow["DayOfTheWeek"] = Enum.GetName(typeof(DayOfWeek), PSDataTable.GetColumnAsInt32(frequencyRow, "FrequencyPart3"));
			dataRow["DueMonth"] = GetUserFriendlyMonth(PSDataTable.GetColumnAsInt32(frequencyRow, "FrequencyPart4"));
			dataRow["DueDate"] = DBNull.Value;
		}
		yearlyTable.Rows.Add(dataRow);
	}

	public string ExportDrivers(Guid resourceUid)
	{
		ULS.SendTraceTag(36292178u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportDrivers");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ExportPortfoliosFriendlyNamesDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Operational.Driver.ExportDrivers(resourceUid);
			dataSet.DataSetName = "DriversData";
			int count = dataSet.Tables["Drivers"].Rows.Count;
			if (dataSet != null && count > 0)
			{
				if (dataSet.Tables["Departments"].Rows.Count > 0)
				{
					dataSet.Relations.Add(dataSet.Tables["Drivers"].Columns["DriverId"], dataSet.Tables["Departments"].Columns["DriverId"]);
				}
				_context.Error.SendTraceTag(36292179u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "Exporting {0} drivers. ", count);
			}
			result = dataSet.ToJson();
		}
		_context.Error.SendTraceTag(36292180u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportDrivers");
		return result;
	}

	public string ExportPrioritizations(Guid resourceUid)
	{
		_context.Error.SendTraceTag(36292181u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "ExportPrioritizations");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ExportPortfoliosFriendlyNamesDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Operational.Driver.ExportPrioritizations(resourceUid);
			dataSet.DataSetName = "PrioritizationData";
			int count = dataSet.Tables["Prioritizations"].Rows.Count;
			if (dataSet != null && count > 0)
			{
				if (dataSet.Tables["BusinessDrivers"].Rows.Count > 0)
				{
					dataSet.Relations.Add(dataSet.Tables["Prioritizations"].Columns["PrioritizationId"], dataSet.Tables["BusinessDrivers"].Columns["PrioritizationId"]);
				}
				if (dataSet.Tables["DriverRankings"].Rows.Count > 0)
				{
					dataSet.Relations.Add(dataSet.Tables["Prioritizations"].Columns["PrioritizationId"], dataSet.Tables["DriverRankings"].Columns["PrioritizationId"]);
				}
				_context.Error.SendTraceTag(36292182u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Exporting {0} prioritizations. ", count);
			}
			result = dataSet.ToJson();
		}
		_context.Error.SendTraceTag(36292183u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportPrioritizations");
		return result;
	}

	public string ExportAnalyses(Guid resourceUid)
	{
		_context.Error.SendTraceTag(36292184u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportAnalyses");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ExportPortfoliosFriendlyNamesDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Operational.Optimizer.ExportAnalyses(resourceUid);
			dataSet.DataSetName = "AnalysesData";
			int count = dataSet.Tables["Analyses"].Rows.Count;
			if (dataSet != null && count > 0)
			{
				if (dataSet.Tables["ProjectData"].Rows.Count > 0)
				{
					dataSet.Relations.Add(dataSet.Tables["Analyses"].Columns["AnalysisId"], dataSet.Tables["ProjectData"].Columns["AnalysisId"]);
				}
				if (dataSet.Tables["CostConstraintProject"].Rows.Count > 0)
				{
					dataSet.Relations.Add(dataSet.Tables["Analyses"].Columns["AnalysisId"], dataSet.Tables["CostConstraintProject"].Columns["AnalysisId"]);
				}
				if (dataSet.Tables["CostConstraintScenario"].Rows.Count > 0)
				{
					dataSet.Relations.Add(dataSet.Tables["Analyses"].Columns["AnalysisId"], dataSet.Tables["CostConstraintScenario"].Columns["AnalysisId"]);
				}
				if (dataSet.Tables["ResourceConstraintProject"].Rows.Count > 0)
				{
					dataSet.Relations.Add(dataSet.Tables["Analyses"].Columns["AnalysisId"], dataSet.Tables["ResourceConstraintProject"].Columns["AnalysisId"]);
				}
				if (dataSet.Tables["ResourceConstraintScenario"].Rows.Count > 0)
				{
					dataSet.Relations.Add(dataSet.Tables["Analyses"].Columns["AnalysisId"], dataSet.Tables["ResourceConstraintScenario"].Columns["AnalysisId"]);
				}
				_context.Error.SendTraceTag(36292185u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Exporting {0} analyses. ", count);
			}
			result = dataSet.ToJson();
		}
		_context.Error.SendTraceTag(36292186u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "Leaving ExportAnalyses");
		return result;
	}

	public string ExportResourceData(Guid resUid)
	{
		ULS.SendTraceTag(38137860u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportResourceData");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ExportResourceDataDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Operational.Resource.ExportResourceData(resUid);
			dataSet.DataSetName = "ResourceData";
			result = SerializeResourcesDatasetAsJson(dataSet);
		}
		ULS.SendTraceTag(38137861u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportResourceData");
		return result;
	}

	public string ExportReportingResourceData(Guid resUid)
	{
		ULS.SendTraceTag(38137862u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportReportingResourceData");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ExportResourceDataDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Reporting.ReportingResource.ExportReportingResourceData(resUid);
			dataSet.DataSetName = "ReportingResourceData";
			result = SerializeReportingResourcesDatasetAsJson(dataSet);
		}
		ULS.SendTraceTag(38137863u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportReportingResourceData");
		return result;
	}

	private static string SerializeResourcesDatasetAsJson(DataSet resourceDS)
	{
		ULS.SendTraceTag(38137864u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering SerializeResourcesDatasetAsJson");
		string result = string.Empty;
		if (resourceDS != null)
		{
			resourceDS.Relations.Add(resourceDS.Tables["ResourceData"].Columns["ResourceUID"], resourceDS.Tables["DefaultAssignmentOwnerResources"].Columns["DefaultAssignmentOwner"]);
			resourceDS.Relations.Add(resourceDS.Tables["ResourceData"].Columns["ResourceUID"], resourceDS.Tables["CustomFields"].Columns["ResourceUID"]);
			result = resourceDS.ToJson();
		}
		ULS.SendTraceTag(38137865u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving SerializeResourcesDatasetAsJson");
		return result;
	}

	private static string SerializeReportingResourcesDatasetAsJson(DataSet resourceDS)
	{
		ULS.SendTraceTag(38137866u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering SerializeReportingResourcesDatasetAsJson");
		string result = string.Empty;
		if (resourceDS != null)
		{
			if (resourceDS.Tables.Contains("CustomFields"))
			{
				resourceDS.Tables["CustomFields"].Columns["EntityUID"].ColumnName = "ResourceUID";
				resourceDS.Relations.Add(resourceDS.Tables["ResourceData"].Columns["ResourceUID"], resourceDS.Tables["CustomFields"].Columns["ResourceUID"]);
			}
			resourceDS.Relations.Add(resourceDS.Tables["ResourceData"].Columns["ResourceUID"], resourceDS.Tables["ResourceCapacityData"].Columns["ResourceUID"]);
			result = resourceDS.ToJson();
		}
		ULS.SendTraceTag(38137867u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving SerializeReportingResourcesDatasetAsJson");
		return result;
	}

	public string ExportWorkflowData(Guid resUid)
	{
		ULS.SendTraceTag(38137868u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportWorkflowData");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ExportResourceDataDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Operational.Workflow.ExportWorkflowData(resUid);
			dataSet.DataSetName = "WorkflowData";
			if (dataSet != null)
			{
				dataSet.Relations.Add(dataSet.Tables["WorkflowInstances"].Columns["WorkflowInstanceId"], dataSet.Tables["WorkflowStatus"].Columns["WorkflowInstanceId"]);
				result = dataSet.ToJson();
			}
		}
		ULS.SendTraceTag(38137869u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportWorkflowData");
		return result;
	}

	public string ExportSecurityData(Guid resUid)
	{
		ULS.SendTraceTag(38137870u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportSecurityData");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ExportSecurityChangesDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Operational.Security.ExportSecurityData(resUid);
			if (dataSet != null)
			{
				dataSet.DataSetName = "SecurityData";
				try
				{
					ParseGroupTable(dataSet.Tables["GroupData"]);
					ParseCategoryTable(dataSet.Tables["CategoryData"]);
					ParsePermissionTable(dataSet.Tables["ParentPermissionData"]);
					ParsePermissionTable(dataSet.Tables["PermissionData"]);
				}
				catch (Exception ex)
				{
					_context.Error.AddGeneralErrorTag(36832596u, ULSCat.msoulscat_PS_Administration, string.Format(CultureInfo.InvariantCulture, "Failed to parse security data with error:{0}", new object[1] { ex.Message }), PSErrorID.GeneralUnhandledException);
				}
				dataSet.Relations.Add(dataSet.Tables["ResourceData"].Columns["ResourceUID"], dataSet.Tables["GroupData"].Columns["ResourceUID"]);
				dataSet.Relations.Add(dataSet.Tables["ResourceData"].Columns["ResourceUID"], dataSet.Tables["CategoryData"].Columns["ResourceUID"]);
				dataSet.Relations.Add(dataSet.Tables["ResourceData"].Columns["ResourceUID"], dataSet.Tables["ParentPermissionData"].Columns["ResourceUID"]);
				dataSet.Relations.Add(dataSet.Tables["ParentPermissionData"].Columns["PermissionUID"], dataSet.Tables["PermissionData"].Columns["ParentPermissionUID"]);
				result = dataSet.ToJson();
			}
		}
		else if (ExportSecurityDataDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet2 = _context.Dal.Operational.Security.ExportSecurityData_Obsolete(resUid);
			if (dataSet2 != null)
			{
				dataSet2.DataSetName = "SecurityData";
				try
				{
					ParseGroupTable(dataSet2.Tables["GroupData"]);
					ParseCategoryTable(dataSet2.Tables["CategoryData"]);
					ParsePermissionTable(dataSet2.Tables["PermissionData"]);
				}
				catch (Exception ex2)
				{
					_context.Error.AddGeneralErrorTag(36513824u, ULSCat.msoulscat_PS_Administration, string.Format(CultureInfo.InvariantCulture, "Failed to parse security data with error:{0}", new object[1] { ex2.Message }), PSErrorID.GeneralUnhandledException);
				}
				dataSet2.Relations.Add(dataSet2.Tables["SecurityData"].Columns["SecurityUID"], dataSet2.Tables["GroupData"].Columns["SecurityUID"]);
				dataSet2.Relations.Add(dataSet2.Tables["SecurityData"].Columns["SecurityUID"], dataSet2.Tables["CategoryData"].Columns["SecurityUID"]);
				dataSet2.Relations.Add(dataSet2.Tables["SecurityData"].Columns["SecurityUID"], dataSet2.Tables["PermissionData"].Columns["SecurityUID"]);
				result = dataSet2.ToJson();
			}
		}
		ULS.SendTraceTag(38137871u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportSecurityData");
		return result;
	}

	private void ParsePermissionTable(DataTable dataTable)
	{
		dataTable.Columns.Add("PermissionName");
		foreach (DataRow row in dataTable.Rows)
		{
			row["PermissionName"] = PrjAdminResourceManager.GetString(SecurityMetadata.TokenNamesByFeatureActionGuid[new Guid(row["PermissionUID"].ToString())], _context);
		}
	}

	private void ParseCategoryTable(DataTable dataTable)
	{
		PrjAdminResourceManager.LocalizeColumns(dataTable, _context, "CategoryName");
		PrjAdminResourceManager.LocalizeColumns(dataTable, _context, "CategoryDescription");
	}

	private void ParseGroupTable(DataTable dataTable)
	{
		PrjAdminResourceManager.LocalizeColumns(dataTable, _context, "GroupName");
		PrjAdminResourceManager.LocalizeColumns(dataTable, _context, "GroupDescription");
	}

	public string ExportAdminAuditData(Guid resUid)
	{
		ULS.SendTraceTag(38137872u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportAdminAuditData");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ExportAdminAuditDataDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Operational.Admin.ExportAdminAuditData(resUid);
			if (dataSet != null)
			{
				dataSet.DataSetName = "AdminAuditData";
				result = dataSet.ToJson();
			}
		}
		ULS.SendTraceTag(38137873u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportAdminAuditData");
		return result;
	}

	public string ExportRulesData(Guid resUid)
	{
		ULS.SendTraceTag(38137874u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportRulesData");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ExportAdminAuditDataDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Operational.Admin.ExportRulesData(resUid);
			if (dataSet != null)
			{
				dataSet.DataSetName = "RulesData";
				dataSet.Relations.Add(dataSet.Tables["RulesData"].Columns["RuleUid"], dataSet.Tables["RuleDetailsData"].Columns["RuleUid"]);
				result = dataSet.ToJson();
			}
		}
		ULS.SendTraceTag(38137875u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportRulesData");
		return result;
	}

	public string ExportCustomFields(Guid userUid)
	{
		ULS.SendTraceTag(38137876u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportCustomFields");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ServerSettingExportReadableColumnsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet customFieldMetaDataCheckedOutByUser = _context.Dal.Metadata.GetCustomFieldMetaDataCheckedOutByUser(userUid);
			customFieldMetaDataCheckedOutByUser.DataSetName = "CustomFieldData";
			result = SerializeDatasetAsJson(customFieldMetaDataCheckedOutByUser);
		}
		ULS.SendTraceTag(38137877u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportCustomFields");
		return result;
	}

	public string ExportLookupTables(Guid userUid)
	{
		ULS.SendTraceTag(38137878u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportLookupTables");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ServerSettingExportReadableColumnsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet lTMetaDataCheckedOutByUser = _context.Dal.LookupTable.GetLTMetaDataCheckedOutByUser(userUid);
			lTMetaDataCheckedOutByUser.DataSetName = "LookupTableData";
			result = SerializeDatasetAsJson(lTMetaDataCheckedOutByUser);
		}
		ULS.SendTraceTag(38137879u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportLookupTables");
		return result;
	}

	public string ExportCalendars(Guid userUid)
	{
		ULS.SendTraceTag(38137880u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportCalendars");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ServerSettingExportReadableColumnsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet calendarsDataCheckedOutByUser = _context.Dal.Operational.Calendar.GetCalendarsDataCheckedOutByUser(userUid);
			calendarsDataCheckedOutByUser.DataSetName = "CalendarData";
			result = SerializeDatasetAsJson(calendarsDataCheckedOutByUser);
		}
		ULS.SendTraceTag(38137881u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportCalendars");
		return result;
	}

	public string ExportDelegations(Guid userUid)
	{
		ULS.SendTraceTag(38137882u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportDelegations");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ServerSettingExportReadableColumnsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet userDelegationData = _context.Dal.Operational.UserDelegation.GetUserDelegationData(userUid);
			userDelegationData.DataSetName = "DelegationData";
			result = SerializeDatasetAsJson(userDelegationData);
		}
		ULS.SendTraceTag(38137883u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportDelegations");
		return result;
	}

	public string ExportQueueJobs(Guid userUid)
	{
		ULS.SendTraceTag(38137884u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportQueueJobs");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ServerSettingExportReadableColumnsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet queueJobsCreatedByUser = _context.Dal.Queue.GetQueueJobsCreatedByUser(userUid);
			DataTable dataTable = queueJobsCreatedByUser.Tables["QueueData"];
			dataTable.Columns.Add("MessageTypeLabel", typeof(string));
			dataTable.Columns.Add("QueueStateLabel", typeof(string));
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				dataTable.Rows[i]["MessageTypeLabel"] = ((QueueConstants.QueueMsgType)dataTable.Rows[i]["MessageType"]).ToString();
				dataTable.Rows[i]["QueueStateLabel"] = ((QueueConstants.JobState)dataTable.Rows[i]["QueueState"]).ToString();
			}
			dataTable.AcceptChanges();
			queueJobsCreatedByUser.DataSetName = "QueueData";
			result = SerializeDatasetAsJson(queueJobsCreatedByUser);
		}
		ULS.SendTraceTag(38137885u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportQueueJobs");
		return result;
	}

	public string ExportUnsubscribedAlerts(Guid userUid)
	{
		ULS.SendTraceTag(38137886u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportUnsubscribedAlerts");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ServerSettingExportReadableColumnsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet userAlertUnsubscriptionData = _context.Dal.Operational.Notifications.GetUserAlertUnsubscriptionData(userUid);
			userAlertUnsubscriptionData.DataSetName = "UnsubscribedAlertData";
			result = SerializeDatasetAsJson(userAlertUnsubscriptionData);
		}
		ULS.SendTraceTag(38137887u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportUnsubscribedAlerts");
		return result;
	}

	public string ExportSubscribedReminders(Guid userUid)
	{
		ULS.SendTraceTag(38137888u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportSubscribeReminders");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ServerSettingExportReadableColumnsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet userReminderSubscriptionData = _context.Dal.Operational.Notifications.GetUserReminderSubscriptionData(userUid);
			userReminderSubscriptionData.DataSetName = "SubscribedReminderData";
			result = SerializeDatasetAsJson(userReminderSubscriptionData);
		}
		ULS.SendTraceTag(38137889u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportSubscrubeReminders");
		return result;
	}

	public string ExportReminderEmails(Guid userUid)
	{
		ULS.SendTraceTag(38137890u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportReminderEmails");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (ServerSettingExportReadableColumnsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet userReminderTempStorageData = _context.Dal.Operational.Notifications.GetUserReminderTempStorageData(userUid);
			userReminderTempStorageData.DataSetName = "ReminderEmailData";
			result = SerializeDatasetAsJson(userReminderTempStorageData);
		}
		ULS.SendTraceTag(38137891u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportReminderEmails");
		return result;
	}

	private string SerializeDatasetAsJson(DataSet ds)
	{
		string result = string.Empty;
		if (ds != null)
		{
			result = ds.ToJson();
		}
		return result;
	}

	public string UserDataExportDraftProject(Guid userUid, Guid projectUid)
	{
		ULS.SendTraceTag(38137920u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering UserDataExportDraftProject");
		string result = "";
		if (!CheckPermissions())
		{
			return result;
		}
		if (!IsProjectInUserList(userUid, projectUid, _context.Dal.Working.Project.ExportUserProjectList, "PROJ_UID"))
		{
			return result;
		}
		if (AddReportingUserDataSprocsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Working.Project.ExportUserDraftProject(projectUid);
			result = dataSet.ToJson();
		}
		ULS.SendTraceTag(38137921u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving UserDataExportDraftProject");
		return result;
	}

	public string UserDataExportPubProject(Guid userUid, Guid projectUid)
	{
		ULS.SendTraceTag(38137922u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering UserDataExportPubProject");
		string result = "";
		if (!CheckPermissions())
		{
			return result;
		}
		if (!IsProjectInUserList(userUid, projectUid, _context.Dal.Operational.Project.ExportUserProjectList, "PROJ_UID"))
		{
			return result;
		}
		if (AddReportingUserDataSprocsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Operational.Project.ExportUserPublishedProject(projectUid);
			result = dataSet.ToJson();
		}
		ULS.SendTraceTag(38137923u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving UserDataExportPubProject");
		return result;
	}

	public string UserDataExportReportingProject(Guid userUid, Guid projectUid)
	{
		ULS.SendTraceTag(38137924u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering UserDataExportReportingProject");
		string result = "";
		if (!CheckPermissions())
		{
			return result;
		}
		if (!IsProjectInUserList(userUid, projectUid, _context.Dal.Reporting.ReportingProject.ExportUserReportingProjectList, "ProjectUID"))
		{
			return result;
		}
		if (AddReportingUserDataSprocsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Reporting.ReportingProject.ExportUserProject(projectUid);
			try
			{
				dataSet.DataSetName = "ReportingProjectData";
				DataTable dataTable = dataSet.Tables["Project"];
				DataTable dataTable2 = dataSet.Tables["CustomFields"];
				DataRelation relation = new DataRelation("ProjectIdEntityId", dataTable.Columns["ProjectUID"], dataTable2.Columns["EntityUID"]);
				dataSet.Relations.Add(relation);
			}
			catch (Exception ex)
			{
				_context.SendTraceTag(36500625u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Failed to fix up reporting user data for projects. Exception: {0}", ex);
			}
			result = dataSet.ToJson();
		}
		ULS.SendTraceTag(38137925u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving UserDataExportReportingProject");
		return result;
	}

	public string ExportReportingProjectTasks(Guid userUid, Guid projectUid)
	{
		ULS.SendTraceTag(38137926u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportReportingProjectTasks");
		string result = "";
		if (!CheckPermissions())
		{
			return result;
		}
		if (!IsProjectInUserList(userUid, projectUid, _context.Dal.Reporting.ReportingProject.ExportUserReportingProjectList, "ProjectUID"))
		{
			return result;
		}
		if (AddReportingUserDataSprocsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Reporting.ReportingProject.ExportUserProjectTasks(projectUid);
			try
			{
				dataSet.DataSetName = "ReportingProjectTasksData";
				DataTable dataTable = dataSet.Tables["Tasks"];
				DataTable dataTable2 = dataSet.Tables["CustomFields"];
				DataRelation relation = new DataRelation("TaskIdEntityId", dataTable.Columns["TaskUID"], dataTable2.Columns["TaskId"]);
				dataSet.Relations.Add(relation);
			}
			catch (Exception ex)
			{
				_context.SendTraceTag(36779904u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Failed to fix up reporting user data for project tasks. Exception: {0}", ex);
			}
			result = dataSet.ToJson();
		}
		ULS.SendTraceTag(38137927u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportReportingProjectTasks");
		return result;
	}

	public string ExportReportingProjectAssignments(Guid userUid, Guid projectUid)
	{
		ULS.SendTraceTag(38137928u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportReportingProjectAssignments");
		string result = "";
		if (!CheckPermissions())
		{
			return result;
		}
		if (!IsProjectInUserList(userUid, projectUid, _context.Dal.Reporting.ReportingProject.ExportUserReportingProjectList, "ProjectUID"))
		{
			return result;
		}
		if (AddReportingUserDataSprocsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Reporting.ReportingProject.ExportUserProjectAssignments(projectUid);
			try
			{
				dataSet.DataSetName = "ReportingProjectAssignmentsData";
				DataTable dataTable = dataSet.Tables["Assignments"];
				DataTable dataTable2 = dataSet.Tables["CustomFields"];
				DataRelation relation = new DataRelation("AssignmentIdEntityId", dataTable.Columns["AssignmentUID"], dataTable2.Columns["AssignmentId"]);
				dataSet.Relations.Add(relation);
			}
			catch (Exception ex)
			{
				_context.SendTraceTag(36779905u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Failed to fix up reporting user data for project assignments. Exception: {0}", ex);
			}
			result = dataSet.ToJson();
		}
		ULS.SendTraceTag(38137929u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportReportingProjectAssignments");
		return result;
	}

	public string ExportReportingProjectResources(Guid userUid, Guid projectUid)
	{
		ULS.SendTraceTag(38137930u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportReportingProjectResources");
		string result = "";
		if (!CheckPermissions())
		{
			return result;
		}
		if (!IsProjectInUserList(userUid, projectUid, _context.Dal.Reporting.ReportingProject.ExportUserReportingProjectList, "ProjectUID"))
		{
			return result;
		}
		if (AddReportingUserDataSprocsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Reporting.ReportingProject.ExportUserReportingProjectResourcesData(projectUid);
			try
			{
				dataSet.DataSetName = "ReportingProjectResourcesData";
				DataTable dataTable = dataSet.Tables["Resources"];
				DataTable dataTable2 = dataSet.Tables["CustomFields"];
				DataRelation relation = new DataRelation("ResourceIdEntityId", dataTable.Columns["ResourceUID"], dataTable2.Columns["ResourceId"]);
				dataSet.Relations.Add(relation);
			}
			catch (Exception ex)
			{
				_context.SendTraceTag(36779906u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Failed to fix up reporting user data for project assignments. Exception: {0}", ex);
			}
			result = dataSet.ToJson();
		}
		ULS.SendTraceTag(38137931u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportReportingProjectResources");
		return result;
	}

	public string UserDataExportReportingProjectBaseline(Guid userUid, Guid projectUid)
	{
		ULS.SendTraceTag(38137932u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering UserDataExportReportingProjectBaseline");
		string result = "";
		if (!CheckPermissions())
		{
			return result;
		}
		if (!IsProjectInUserList(userUid, projectUid, _context.Dal.Reporting.ReportingProject.ExportUserReportingProjectList, "ProjectUID"))
		{
			return result;
		}
		if (AddReportingUserDataSprocsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Reporting.ReportingProject.ExportUserReportingProjectTaskAndAssignmentBaselineData(projectUid);
			dataSet.DataSetName = "ReportingProjectBaselinesData";
			result = dataSet.ToJson();
		}
		ULS.SendTraceTag(38137933u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving UserDataExportReportingProjectBaseline");
		return result;
	}

	public DataSet UserDataExportDraftProjectList(Guid resourceUid)
	{
		ULS.SendTraceTag(38137934u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering UserDataExportDraftProjectList");
		DataSet dataSet = new DataSet();
		if (!CheckPermissions())
		{
			return dataSet;
		}
		if (AddProjectListUserDataSprocsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			dataSet = _context.Dal.Working.Project.ExportUserProjectList(resourceUid);
			dataSet.DataSetName = "DraftProjectList";
		}
		ULS.SendTraceTag(38137935u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving UserDataExportDraftProjectList");
		return dataSet;
	}

	public DataSet UserDataExportPublishedProjectList(Guid resourceUid)
	{
		ULS.SendTraceTag(38137936u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering UserDataExportPublishedProjectList");
		DataSet dataSet = new DataSet();
		if (!CheckPermissions())
		{
			return dataSet;
		}
		if (AddProjectListUserDataSprocsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			dataSet = _context.Dal.Operational.Project.ExportUserProjectList(resourceUid);
			dataSet.DataSetName = "PublishedProjectList";
		}
		ULS.SendTraceTag(38137937u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving UserDataExportPublishedProjectList");
		return dataSet;
	}

	public DataSet UserDataExportReportingProjectList(Guid resourceUid)
	{
		ULS.SendTraceTag(38137938u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering UserDataExportReportingProjectList");
		DataSet dataSet = new DataSet();
		if (!CheckPermissions())
		{
			return dataSet;
		}
		if (AddProjectListUserDataSprocsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			dataSet = _context.Dal.Reporting.ReportingProject.ExportUserReportingProjectList(resourceUid);
			dataSet.DataSetName = "ReportingProjectList";
		}
		ULS.SendTraceTag(38137939u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving UserDataExportReportingProjectList");
		return dataSet;
	}

	public string ExportIssuesRisksDeliverablesDocumentsByGuid(Guid resourceUid)
	{
		ULS.SendTraceTag(38137940u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportIssuesRisksDeliverablesDocumentsByGuid");
		if (!CheckPermissions())
		{
			return string.Empty;
		}
		ResourceDataSet resClaimAccountByUid = _context.Dal.Resource.GetResClaimAccountByUid(resourceUid);
		if (resClaimAccountByUid != null && resClaimAccountByUid.Resources != null && resClaimAccountByUid.Resources.Rows.Count > 0)
		{
			string resClaims = (string)resClaimAccountByUid.Resources.Rows[0]["WRES_CLAIMS_ACCOUNT"];
			return ExportIssuesRisksDeliverablesDocumentsByResClaims(resClaims);
		}
		ULS.SendTraceTag(38137941u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportIssuesRisksDeliverablesDocumentsByGuid");
		return string.Empty;
	}

	public string ExportIssuesRisksDeliverablesDocumentsByResClaims(string resClaims)
	{
		ULS.SendTraceTag(38137942u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportIssuesRisksDeliverablesDocumentsByResClaims");
		string result = string.Empty;
		if (CheckPermissions() && IssuesRisksDeliverablesDocumentsExportDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Reporting.ReportingProject.ExportIssuesRisksDeliverablesDocuments(resClaims);
			dataSet.DataSetName = "IssuesRisksDeliverablesDocumentsData";
			if (dataSet != null)
			{
				result = dataSet.ToJson();
			}
		}
		ULS.SendTraceTag(38137943u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportIssuesRisksDeliverablesDocumentsByResClaims");
		return result;
	}

	public Guid[] ExportAssignmentsHistoryList(Guid userUid)
	{
		ULS.SendTraceTag(38137944u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportAssignmentsHistoryList");
		Guid[] result = new Guid[0];
		if (!CheckPermissions())
		{
			return result;
		}
		result = ReadUserDataList(userUid, _context.Dal.Operational.Statusing.ExportAssignmentsHistoryUserDataList);
		ULS.SendTraceTag(38137945u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportAssignmentsHistoryList");
		return result;
	}

	public string ExportAssignmentsHistory(Guid userUid, Guid[] transactionUids)
	{
		string result = string.Empty;
		if (transactionUids == null)
		{
			return result;
		}
		ULS.SendTraceTag(38137946u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportAssignmentsHistory for {0} transactions", transactionUids.Length);
		if (CheckPermissions())
		{
			Guid[] array = ReadUserDataList(userUid, _context.Dal.Operational.Statusing.ExportAssignmentsHistoryUserDataList);
			if (!PSUtility.IsSubArrayOf(transactionUids, array))
			{
				_context.AddGeneralErrorTag(36762816u, ULSCat.msoulscat_PS_Administration, "Input transacations are not all user's transacations.", PSErrorID.GeneralInvalidValue, null);
				return result;
			}
			DataSet dataSet = _context.Dal.Operational.Statusing.ExportAssignmentsHistoryUserDataDetails(transactionUids.ToSet());
			dataSet.DataSetName = "AssignmentHistoryData";
			result = SerializeApprovalDatasetAsJson(dataSet);
		}
		ULS.SendTraceTag(38137947u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportAssignmentsHistory for {0} transactions", transactionUids.Length);
		return result;
	}

	public string ExportAssignmentsSaved(Guid resUid)
	{
		ULS.SendTraceTag(38137948u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportAssignmentsSaved");
		string result = string.Empty;
		if (CheckPermissions() && StatusingSavedSubmittedExportDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Operational.Statusing.ExportAssignmentsSavedUserData(resUid);
			dataSet.DataSetName = "AssignmentsSavedData";
			result = SerializeAssignmentsDatasetAsJson(dataSet, useSavedData: true);
		}
		ULS.SendTraceTag(38137949u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportAssignmentsSaved");
		return result;
	}

	public string ExportAssignmentsSubmitted(Guid resUid)
	{
		ULS.SendTraceTag(38137950u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportAssignmentsSubmitted");
		string result = string.Empty;
		if (CheckPermissions() && StatusingSavedSubmittedExportDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Operational.Statusing.ExportAssignmentsSubmittedUserData(resUid);
			dataSet.DataSetName = "AssignmentsSubmittedData";
			result = SerializeAssignmentsDatasetAsJson(dataSet, useSavedData: false);
		}
		ULS.SendTraceTag(38137951u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportAssignmentsSubmitted");
		return result;
	}

	private string SerializeAssignmentsDatasetAsJson(DataSet assignmentsDS, bool useSavedData)
	{
		ULS.SendTraceTag(38137952u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering SerializeAssignmentsDatasetAsJson");
		Statusing statusing = new Statusing(_context);
		DataTable timephasedData = statusing.GetTimephasedData(assignmentsDS.Tables["Assignments"], useSavedData);
		assignmentsDS.Tables.Add(timephasedData);
		assignmentsDS.Relations.Add(assignmentsDS.Tables["Assignments"].Columns["AssignmentUid"], timephasedData.Columns["AssignmentUID"]);
		assignmentsDS.Relations.Add(assignmentsDS.Tables["Tasks"].Columns["TaskUid"], assignmentsDS.Tables["Assignments"].Columns["TaskUid"]);
		assignmentsDS.Relations.Add(assignmentsDS.Tables["Assignments"].Columns["AssignmentUid"], assignmentsDS.Tables["CustomFields"].Columns["AssignmentUid"]);
		string result = assignmentsDS.ToJson();
		ULS.SendTraceTag(38137953u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving SerializeAssignmentsDatasetAsJson");
		return result;
	}

	private string SerializeApprovalDatasetAsJson(DataSet approvalDS)
	{
		ULS.SendTraceTag(38137954u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering SerializeApprovalDatasetAsJson");
		string result = string.Empty;
		if (approvalDS != null && approvalDS.Tables.Count > 0 && approvalDS.Tables["Transactions"].Rows.Count > 0)
		{
			approvalDS.DataSetName = "AssignmentsTransactionHistory";
			if (approvalDS.Tables.Contains("TransactionComments"))
			{
				approvalDS.Relations.Add(approvalDS.Tables["Transactions"].Columns["TransactionUid"], approvalDS.Tables["TransactionComments"].Columns["TransactionUid"]);
			}
			Statusing statusing = new Statusing(_context);
			DataTable changesDataTable = null;
			statusing.GetAssignmentHistoryData(out changesDataTable, approvalDS.Tables["Transactions"]);
			approvalDS.Tables["Transactions"].Columns.Remove("ASSN_CHANGE_DATA");
			approvalDS.Tables["Transactions"].Columns.Remove("TASK_CHANGE_DATA");
			approvalDS.Tables["Transactions"].Columns.Remove("ASSN_TRANS_TYPE_ENUM");
			if (changesDataTable != null && changesDataTable.Rows.Count > 0)
			{
				approvalDS.Tables.Add(changesDataTable);
				approvalDS.Relations.Add(approvalDS.Tables["Transactions"].Columns["TransactionUid"], changesDataTable.Columns["TransactionUid"]);
			}
			result = approvalDS.ToJson();
		}
		ULS.SendTraceTag(38137955u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving SerializeApprovalDatasetAsJson");
		return result;
	}

	public string ExportUserProperties(Guid userId)
	{
		ULS.SendTraceTag(38137984u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering ExportUserProperties");
		string result = string.Empty;
		if (!CheckPermissions())
		{
			return result;
		}
		if (UserPropertiesExportDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = _context.Dal.Operational.Admin.ExportUserProperties(userId);
			dataSet.DataSetName = "WebUserSettings";
			if (dataSet != null)
			{
				ExtractBinaryData(dataSet, "LastPDPViewed", "PropertyString", "PropertyData");
				ExtractBinaryData(dataSet, "UserSettings", "PropertyString", "PropertyData");
				DataTable table = dataSet.Tables["OptimizerPlannerPlannerReqPages"];
				PrjAdminResourceManager.LocalizeColumns(table, _context, "ViewName");
				table = dataSet.Tables["ViewSettings"];
				PrjAdminResourceManager.LocalizeColumns(table, _context, "ViewName");
				result = dataSet.ToJson();
			}
		}
		ULS.SendTraceTag(38137985u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving ExportUserProperties");
		return result;
	}

	public void ExtractBinaryData(DataSet ds, string tableName, string stringColumn, string byteColumm)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		DataTable dataTable = ds.Tables[tableName];
		dataTable.Columns.Add("PropertyValue", typeof(string));
		byte[] array = null;
		for (int i = 0; i < dataTable.Rows.Count; i++)
		{
			object obj = dataTable.Rows[i][byteColumm];
			string value;
			if (obj != DBNull.Value)
			{
				array = (byte[])obj;
				using MemoryStream serializationStream = new MemoryStream(array);
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				Type[] array2 = new Type[1] { typeof(string) };
				string text = "Class: UserData Method: ExtractBinaryData";
				SPValidatingBinder binder = new SPValidatingBinder((IEnumerable<Type>)array2, true, true, text);
				binaryFormatter.Binder = (SerializationBinder)(object)binder;
				value = binaryFormatter.Deserialize(serializationStream).ToString();
			}
			else
			{
				value = (string)dataTable.Rows[i][stringColumn];
			}
			dataTable.Rows[i]["PropertyValue"] = value;
		}
		dataTable.Columns.Remove(stringColumn);
		dataTable.Columns.Remove(byteColumm);
		dataTable.AcceptChanges();
	}

	private bool IsProjectInUserList(Guid userUid, Guid projectUid, Func<Guid, DataSet> dalMethod, string projectIdColumnName)
	{
		bool result = false;
		if (AddProjectListUserDataSprocsDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DataSet dataSet = dalMethod(userUid);
			Guid[] source = (from row in dataSet.Tables[0].Rows.OfType<DataRow>()
				select row.GetValue<Guid>(projectIdColumnName)).ToArray();
			return source.Contains(projectUid);
		}
		return result;
	}
}
