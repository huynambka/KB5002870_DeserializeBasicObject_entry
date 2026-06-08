using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Script.Serialization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility.HighCharts;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class CapacityPlanningData : BusinessObject
{
	internal const string TimephasedIntervalPrefix = "interval";

	internal const string HiddenTimephasedIntervalPrefix = "Hidden";

	private const int defaultTimeRange = 15;

	private const int DATE_FIRST_SUNDAY = 7;

	private const int WADMIN_WEEK_START_ON_ENUM_SUNDAY = 0;

	private static readonly Guid CapacityPlanningRefactorForFTEKillSwitch = new Guid("51A28F98-D57D-42A7-829E-AD12E08876C6");

	public static readonly Guid CapacityPlanningTeamResourceKillSwitch = new Guid("c4daf853-28a7-400f-9aed-552503caae72");

	private TextConverter textConv;

	private Admin adminBO;

	private Lazy<TimeRange> resourceCapacityTimeRange;

	private Lazy<decimal> fteSetting;

	private Lazy<int> workUnitPerDay;

	internal DataTable Dates { get; private set; }

	internal bool AddHiddenColumns { get; private set; }

	private decimal FteSetting => fteSetting.Value;

	private int WorkUnitPerDay => workUnitPerDay.Value;

	internal CapacityPlanningData(IPlatformContext context)
		: base(context)
	{
		CapacityPlanningData capacityPlanningData = this;
		textConv = new TextConverter(context);
		adminBO = new Admin(context);
		Func<int> valueFactory = () => CapacityPlanningUtil.GetMinutesPerDay(context) / 60;
		workUnitPerDay = new Lazy<int>(valueFactory);
		fteSetting = new Lazy<decimal>(() => GetFteSetting());
		resourceCapacityTimeRange = new Lazy<TimeRange>(() => _context.Dal.Reporting.ReportingResource.GetResourceCapacityTimeRange());
	}

	public virtual string GetCapacityPlanningForGridJson(Guid[] resUIDs, int selectedViewType, string startDate, string endDate, int timeScale, int workUnit, bool includeProposedBookings)
	{
		if (resUIDs == null || resUIDs.Length == 0)
		{
			ProjectUsageLogging.ProjectUsageLogTag(8438529u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PWA", Guid.Empty, "ResourceUid", _context.ResId);
			resUIDs = new Guid[1] { _context.ResId };
		}
		ProjectUsageLogging.ProjectUsageLogTag(8246220u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PWA", Guid.Empty, "ResourceCount", resUIDs.Length, "ViewType", selectedViewType);
		if (!_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ViewResourceAvailability))
		{
			_context.Error.AddGeneralErrorTag(6395548u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied);
			return string.Empty;
		}
		DeserializeJsonDatesWithFallback(startDate, endDate, out var startDate2, out var endDate2);
		TextConverter textConverter = new TextConverter(_context);
		textConverter.MinutesPerDay = CapacityPlanningUtil.GetMinutesPerDay(_context);
		textConverter.DiscardZeroWorkValue = true;
		CapacityPlanningInfo capacityPlanningInfo = new CapacityPlanningInfo(resUIDs, (CapacityPlanningConsts.SelectedRowType)selectedViewType, startDate2, endDate2, (CapacityPlanningConsts.TimeScale)timeScale, (CapacityPlanningConsts.WorkUnits)workUnit, includeProposedBookings, _context, DataStoreEnum.PublishedStore, textConverter);
		List<KeyValuePair<string, object>> list = null;
		IDictionary<string, HashSet<object>> dictionary = null;
		string[] groupColumnNames;
		if (selectedViewType != 1)
		{
			groupColumnNames = new string[2] { "ResourceName", "RowType" };
			list = new List<KeyValuePair<string, object>>();
			dictionary = new Dictionary<string, HashSet<object>>();
			HashSet<object> hashSet = new HashSet<object>();
			if (selectedViewType != 4)
			{
				string value = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_HEATMAP_RESOURCE_ENGAGEMENTS");
				list.Add(new KeyValuePair<string, object>("RowType", value));
				string item = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_CAPACITY");
				string item2 = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_AVAILABILITY");
				hashSet.Add(item);
				hashSet.Add(item2);
			}
			else
			{
				textConverter.DiscardZeroWorkValue = false;
				hashSet.Add("ResourceGroup");
				hashSet.Add("ProjectGroup");
			}
			dictionary["RowType"] = hashSet;
		}
		else
		{
			groupColumnNames = new string[1] { "ProjectName" };
		}
		JsGridSerializerArguments jsGridSerializerArguments = new JsGridSerializerArguments();
		jsGridSerializerArguments.GroupColumnNames = groupColumnNames;
		jsGridSerializerArguments.PagingInfo = null;
		jsGridSerializerArguments.GroupSchemeUid = Microsoft.Office.Project.Server.Library.Admin.GenericGroupSchemeUid;
		jsGridSerializerArguments.validHierarchyNode = list;
		jsGridSerializerArguments.excludeGroupingNodeFieldKey = true;
		ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(capacityPlanningInfo, null, jsGridSerializerArguments);
		projectGridSerializerPopulator.PopulateSerializer();
		GridSerializer serializer = projectGridSerializerPopulator.Serializer;
		serializer.GridColumns = capacityPlanningInfo.GridColumns;
		serializer.groupValuesToBeFiltered = dictionary;
		serializer.EnablePivotedGridPane((IEnumerable<PivotedGridColumn>)capacityPlanningInfo.TimephasedColumns);
		TextConverter textConverter2 = new TextConverter(_context);
		serializer.AdditionalParams["FromDate"] = textConverter2.Date.ToString(capacityPlanningInfo.StartTime, DateFormatType.ShortDate);
		serializer.AdditionalParams["ToDate"] = textConverter2.Date.ToString(capacityPlanningInfo.EndTime, DateFormatType.ShortDate);
		serializer.AdditionalParams["ResourceCapacityTimeRangeStart"] = JsonUtility.SerializeDateTime(resourceCapacityTimeRange.Value.Start);
		serializer.AdditionalParams["ResourceCapacityTimeRangeEnd"] = JsonUtility.SerializeDateTime(resourceCapacityTimeRange.Value.End);
		return Serializer.Shared.SerializeToJson((object)serializer);
	}

	private void DeserializeJsonDatesWithFallback(string startDateStr, string endDateStr, out DateTime startDate, out DateTime endDate)
	{
		startDate = DateTime.Today;
		endDate = DateTime.Today.AddDays(15.0);
		if (!startDateStr.Equals("null") && !endDateStr.Equals("null"))
		{
			DateTime? dateTime = JsonUtility.DeserializeDateTime(startDateStr);
			DateTime? dateTime2 = JsonUtility.DeserializeDateTime(endDateStr);
			if (dateTime.HasValue && dateTime2.HasValue && !(dateTime.Value > dateTime2.Value) && !(dateTime.Value < resourceCapacityTimeRange.Value.Start) && !(dateTime2.Value > resourceCapacityTimeRange.Value.End))
			{
				startDate = dateTime.Value;
				endDate = dateTime2.Value;
			}
		}
	}

	public DataSet GetCapacityPlanningDataTableForGrid(Guid[] resUids, DateTime startDate, DateTime endDate, CapacityPlanningConsts.TimeScale timeScale, CapacityPlanningConsts.WorkUnits workUnit, bool includeProposedBooking, CapacityPlanningConsts.SelectedRowType type)
	{
		ProjectUsageLogging.ProjectUsageLogTag(8246221u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PWA", Guid.Empty, "ResourceCount", resUids.Length, "ViewType", type);
		DataSet dbDataAndPopulateTimePhasedTable = GetDbDataAndPopulateTimePhasedTable(resUids, startDate, endDate, timeScale, workUnit, includeProposedBooking, type);
		return GetCapacityPlanningGridStruct(dbDataAndPopulateTimePhasedTable);
	}

	private DataSet GetCapacityPlanningGridStruct(DataSet ds)
	{
		if (ds.Tables.Count != 2)
		{
			_context.Error.SendTraceTag(8765781u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "Capacity Planning dataset should have dates table and timephased table.");
			return ds;
		}
		DataSet dataSet = ds.Copy();
		dataSet.Tables.RemoveAt(0);
		dataSet.Tables[0].TableName = "CapacityPlanning";
		return dataSet;
	}

	private DataSet GetDbDataAndPopulateTimePhasedTable(Guid[] resUids, DateTime startDate, DateTime endDate, CapacityPlanningConsts.TimeScale timeScale, CapacityPlanningConsts.WorkUnits workUnit, bool includeProposedBooking, CapacityPlanningConsts.SelectedRowType type)
	{
		ProjectUsageLogging.ProjectUsageLogTag(8246222u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PWA", Guid.Empty, "ResourceCountBefore", resUids.Length, "ViewType", type);
		FilterResourceGuidSets(resUids, out var resUidToName, out var expectedMissingCapacityResourcesIds);
		if (resUidToName.Count == 0)
		{
			_context.Error.SendTraceTag(9053726u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.High, "No valid work resources selected.  Resource Uids is empty.");
			DataTable dates;
			DataSet result = CapacityPlanningUtil.CreateDefaultDataSet("CapacityPlanning", out dates);
			Dates = dates;
			return result;
		}
		ProjectUsageLogging.ProjectUsageLogTag(8765782u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PWA", Guid.Empty, "ResourceCountAfter", resUidToName.Count, "ViewType", type);
		if (SPKillSwitch.IsActivated(CapacityPlanningRefactorForFTEKillSwitch, "10/28/2016", "ProjectServer_CapacityPlanningRefactorForFTE"))
		{
			return GetDbDataAndPopulateTimePhasedTable_Killswitched(resUidToName.Keys.ToArray(), startDate, endDate, timeScale, workUnit, includeProposedBooking, type);
		}
		CapacityPlanningDataProvider.CapacityPlanningDataParameters dataParameters = new CapacityPlanningDataProvider.CapacityPlanningDataParameters(resUidToName, expectedMissingCapacityResourcesIds, startDate, endDate, timeScale, (workUnit != CapacityPlanningConsts.WorkUnits.Days) ? workUnit : CapacityPlanningConsts.WorkUnits.Hours, includeProposedBooking);
		GridDataSetProvider gridDataSetProvider;
		if (type != CapacityPlanningConsts.SelectedRowType.CapacityEngagement)
		{
			gridDataSetProvider = new NonHeatmapGridDataSetProvider(new GridDataProvider(_context, dataParameters), _context);
		}
		else
		{
			AddHiddenColumns = true;
			gridDataSetProvider = new HeatMapDataSetProvider(new GridHeatMapDataProvider(_context, dataParameters));
		}
		DataSet data = gridDataSetProvider.Data;
		Dates = data.Tables["Dates"];
		return data;
	}

	private DataSet GetDbDataAndPopulateTimePhasedTable_Killswitched(Guid[] resUids, DateTime startDate, DateTime endDate, CapacityPlanningConsts.TimeScale timeScale, CapacityPlanningConsts.WorkUnits workUnit, bool includeProposedBooking, CapacityPlanningConsts.SelectedRowType type)
	{
		int firstDayOfWeek = GetFirstDayOfWeek();
		ReportingResourceDal reportingResource = _context.Dal.Reporting.ReportingResource;
		ISet<Guid> resUids2 = new HashSet<Guid>(resUids);
		ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("CapacityPlanning");
		BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> batchResultForQuery = null;
		BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> batchResultForQuery2 = null;
		BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> batchResultForQuery3 = null;
		BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> batchResultForQuery4 = null;
		BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> batchResultForQuery5 = null;
		batchResultForQuery = reportingResource.GetCapacityForResources2(sqlBatchRequest, resUids2, (int)timeScale, startDate, endDate, firstDayOfWeek);
		batchResultForQuery2 = reportingResource.GetCapacitySum2(sqlBatchRequest, resUids2, (int)timeScale, startDate, endDate, firstDayOfWeek);
		if (type != CapacityPlanningConsts.SelectedRowType.CapacityEngagement)
		{
			batchResultForQuery3 = ((!FilterInactiveTasksInCapacityPlanningDatabaseUpgrade.IsInstalled(_context.Dal) || KillSwitch.GetCapacityPlanningHideInactiveTasksKillSwitch_IsActivated) ? reportingResource.GetAssignmentsForResources3_Obsolete(sqlBatchRequest, resUids2, (int)timeScale, startDate, endDate, includeProposedBooking, firstDayOfWeek) : reportingResource.GetAssignmentsForResources4(sqlBatchRequest, resUids2, (int)timeScale, startDate, endDate, includeProposedBooking, firstDayOfWeek));
			batchResultForQuery4 = ((KillSwitch.CapacityPlanningShowCompleteTSDataKillSwitch_IsActivated || !ShowCompleteTSDataInCapacityPlanningDatabaseUpgrade.IsInstalled(_context.Dal)) ? reportingResource.GetTimesheetsForResources2_Obsolete(sqlBatchRequest, resUids2, (int)timeScale, startDate, endDate, firstDayOfWeek) : reportingResource.GetTimesheetsForResources3(sqlBatchRequest, resUids2, (int)timeScale, startDate, endDate, firstDayOfWeek));
		}
		else
		{
			AddHiddenColumns = true;
			batchResultForQuery5 = reportingResource.GetResourceWorkForProjects3(sqlBatchRequest, resUids2, (int)timeScale, startDate, endDate, includeProposedBooking, firstDayOfWeek);
		}
		sqlBatchRequest.ProcessRequests();
		ReportingResourceCapacityPlanningDataSet.CapacityDataDataTable capacityData = batchResultForQuery.DataSet.CapacityData;
		ReportingResourceCapacityPlanningDataSet.CapacitySumDataDataTable capacitySumData = batchResultForQuery2.DataSet.CapacitySumData;
		ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataDataTable assignmentData = batchResultForQuery3?.DataSet.ResourceAssignmentData;
		ReportingResourceCapacityPlanningDataSet.TimesheetDataDataTable timesheetData = batchResultForQuery4?.DataSet.TimesheetData;
		ReportingResourceCapacityPlanningDataSet.ResourceProjectDataDataTable resourceProjectDataDataTable = batchResultForQuery5?.DataSet.ResourceProjectData;
		DataTable dates;
		if (capacityData == null || capacityData.Rows.Count == 0)
		{
			_context.Error.SendTraceTag(8246223u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "CapacityData is null or empty.");
			DataSet result = CapacityPlanningUtil.CreateDefaultDataSet("CapacityPlanning", out dates);
			Dates = dates;
			return result;
		}
		bool flag = workUnit == CapacityPlanningConsts.WorkUnits.FTEs;
		decimal num = 0m;
		if (flag)
		{
			num = FteSetting;
		}
		DataSet ds = CapacityPlanningUtil.CreateCapacityPlanningDataSetStructure(capacitySumData, endDate, AddHiddenColumns, out dates);
		Dates = dates;
		if (type != CapacityPlanningConsts.SelectedRowType.CapacityEngagement || resourceProjectDataDataTable == null)
		{
			return CapacityPlanningUtil.PopulateTimePhasedTable(resUids, startDate, endDate, timeScale, capacityData, assignmentData, timesheetData, ds, textConv, flag, num, WorkUnitPerDay);
		}
		return CapacityPlanningUtil.PopulateTimePhasedHeatMapTable(resUids, startDate, endDate, timeScale, capacityData, resourceProjectDataDataTable, ds, flag, num, WorkUnitPerDay);
	}

	public string GetCapacityPlanningJsGridGroupNodeValueList(Guid[] resUIDs, int selectedViewType, string startDateJson, string endDateJson, int timeScale, int workUnit, bool includeProposedBookings)
	{
		if (resUIDs == null || resUIDs.Length == 0)
		{
			ProjectUsageLogging.ProjectUsageLogTag(19956240u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PWA", Guid.Empty, "ResourceUid", _context.ResId);
			resUIDs = new Guid[1] { _context.ResId };
		}
		ProjectUsageLogging.ProjectUsageLogTag(19956241u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PWA", Guid.Empty, "ResourceCount", resUIDs.Length, "ViewType", selectedViewType);
		if (!_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ViewResourceAvailability))
		{
			_context.Error.SendTraceTag(19956242u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "User doesn't have permission or database upgrade isn't installed.");
			return string.Empty;
		}
		DeserializeJsonDatesWithFallback(startDateJson, endDateJson, out var startDate, out var endDate);
		CapacityPlanningData capacityPlanningData = new CapacityPlanningData(_context);
		DataSet capacityPlanningDataTableForGrid = capacityPlanningData.GetCapacityPlanningDataTableForGrid(resUIDs, startDate, endDate, (CapacityPlanningConsts.TimeScale)timeScale, (CapacityPlanningConsts.WorkUnits)workUnit, includeProposedBookings, (CapacityPlanningConsts.SelectedRowType)selectedViewType);
		string projectAssignmentStr = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_PROJECT_ASSIGNMENTS");
		string timesheetsStr = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_TIMESHEETS");
		PSResourceManager.PSI.GetString("CAPACITY_PLANNING_CAPACITY");
		PSResourceManager.PSI.GetString("CAPACITY_PLANNING_AVAILABILITY");
		List<string> list = new List<string>();
		switch (selectedViewType)
		{
		case 1:
		{
			Dictionary<string, int> dictionary5 = (from row in capacityPlanningDataTableForGrid.Tables["CapacityPlanning"].AsEnumerable()
				group row by row.Field<string>("ProjectName") into temp
				orderby temp.Key
				select new
				{
					Uid = temp.Key,
					Counts = temp.Select((DataRow p) => p.Field<Guid>("ResourceUID")).Distinct().Count()
				}).ToDictionary(v => v.Uid, v => v.Counts);
			foreach (KeyValuePair<string, int> item in dictionary5)
			{
				for (int num3 = 0; num3 < item.Value + 1; num3++)
				{
					list.Add(item.Key);
				}
			}
			break;
		}
		case 4:
		{
			Dictionary<Guid, int> dictionary6 = (from row in capacityPlanningDataTableForGrid.Tables["CapacityPlanning"].AsEnumerable()
				where row.Field<string>("RowType") == "ProjectGroup"
				group row by row.Field<Guid>("ResourceUID") into temp
				orderby temp.Key
				select new
				{
					Uid = temp.Key,
					Counts = temp.Select((DataRow p) => p.Field<Guid>("ProjectUID")).Distinct().Count()
				}).ToDictionary(v => v.Uid, v => v.Counts);
			Dictionary<Guid, string> dictionary7 = (from row in capacityPlanningDataTableForGrid.Tables["CapacityPlanning"].AsEnumerable()
				group row by row.Field<Guid>("ResourceUID") into temp
				orderby temp.Key
				select new
				{
					Uid = temp.Key,
					ResName = temp.Select((DataRow p) => p.Field<string>("ResourceName")).First()
				}).ToDictionary(v => v.Uid, v => v.ResName);
			Dictionary<Guid, int> dictionary8 = new Dictionary<Guid, int>();
			Guid[] array2 = resUIDs;
			foreach (Guid key2 in array2)
			{
				dictionary8[key2] = 1;
				if (dictionary6.ContainsKey(key2))
				{
					dictionary8[key2] += dictionary6[key2];
				}
			}
			foreach (KeyValuePair<Guid, int> item2 in dictionary8)
			{
				for (int num5 = 0; num5 < item2.Value; num5++)
				{
					list.Add(dictionary7[item2.Key]);
				}
			}
			break;
		}
		default:
		{
			Dictionary<Guid, string> dictionary = (from row in capacityPlanningDataTableForGrid.Tables["CapacityPlanning"].AsEnumerable()
				group row by row.Field<Guid>("ResourceUID") into temp
				orderby temp.Key
				select new
				{
					Uid = temp.Key,
					ResName = temp.Select((DataRow p) => p.Field<string>("ResourceName")).First()
				}).ToDictionary(v => v.Uid, v => v.ResName);
			Dictionary<Guid, int> dictionary2 = (from row in capacityPlanningDataTableForGrid.Tables["CapacityPlanning"].AsEnumerable()
				where row.Field<string>("RowType") == projectAssignmentStr
				group row by row.Field<Guid>("ResourceUID") into temp
				orderby temp.Key
				select new
				{
					Uid = temp.Key,
					Counts = temp.Select((DataRow p) => p.Field<Guid>("ProjectUID")).Distinct().Count()
				}).ToDictionary(v => v.Uid, v => v.Counts);
			Dictionary<Guid, int> dictionary3 = (from row in capacityPlanningDataTableForGrid.Tables["CapacityPlanning"].AsEnumerable()
				where row.Field<string>("RowType") == timesheetsStr
				group row by row.Field<Guid>("ResourceUID") into temp
				orderby temp.Key
				select new
				{
					Uid = temp.Key,
					Counts = temp.Select((DataRow p) => p.Field<Guid>("ProjectUID")).Distinct().Count()
				}).ToDictionary(v => v.Uid, v => v.Counts);
			Dictionary<Guid, int> dictionary4 = new Dictionary<Guid, int>();
			Guid[] array = resUIDs;
			foreach (Guid key in array)
			{
				dictionary4[key] = 3;
				if (dictionary2.ContainsKey(key))
				{
					dictionary4[key] = dictionary4[key] + 1 + dictionary2[key];
				}
				if (dictionary3.ContainsKey(key))
				{
					dictionary4[key] = dictionary4[key] + 1 + dictionary3[key];
				}
			}
			foreach (KeyValuePair<Guid, int> item3 in dictionary4)
			{
				for (int num2 = 0; num2 < item3.Value; num2++)
				{
					list.Add(dictionary[item3.Key]);
				}
			}
			break;
		}
		}
		CapacityPlanningGroupNodes capacityPlanningGroupNodes = new CapacityPlanningGroupNodes();
		capacityPlanningGroupNodes.NodeArray = list.ToArray();
		return new JavaScriptSerializer().Serialize(capacityPlanningGroupNodes);
	}

	public string GetCapacityPlanningHighChartsSeriesJson(Guid[] resUIDs, int selectedViewType, string startDateJson, string endDateJson, int timeScale, int workUnit, bool includeProposedBookings, bool rightToLeftLanguage)
	{
		if (resUIDs == null || resUIDs.Length == 0)
		{
			ProjectUsageLogging.ProjectUsageLogTag(8438530u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PWA", Guid.Empty, "ResourceUid", _context.ResId);
			resUIDs = new Guid[1] { _context.ResId };
		}
		ProjectUsageLogging.ProjectUsageLogTag(8246224u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PWA", Guid.Empty, "ResourceCount", resUIDs.Length, "ViewType", selectedViewType);
		if (!_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ViewResourceAvailability))
		{
			_context.Error.SendTraceTag(8246225u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "User doesn't have permission or database upgrade isn't installed.");
			return string.Empty;
		}
		DeserializeJsonDatesWithFallback(startDateJson, endDateJson, out var startDate, out var endDate);
		SeriesSummaryInfo dbDataAndPopulateHighChartsSeries = GetDbDataAndPopulateHighChartsSeries((CapacityPlanningConsts.SelectedRowType)selectedViewType, resUIDs, startDate, endDate, (CapacityPlanningConsts.TimeScale)timeScale, (CapacityPlanningConsts.WorkUnits)workUnit, includeProposedBookings, rightToLeftLanguage);
		return new JavaScriptSerializer().Serialize(dbDataAndPopulateHighChartsSeries);
	}

	private int GetFirstDayOfWeek()
	{
		int firstDayOfWeek = adminBO.GetFirstDayOfWeek();
		if (firstDayOfWeek == 0)
		{
			return 7;
		}
		return firstDayOfWeek;
	}

	private decimal GetFteSetting()
	{
		return _context.Dal.Working.ResourcePlan.GetServerResPlanFTESetting();
	}

	private SeriesSummaryInfo GetDbDataAndPopulateHighChartsSeries(CapacityPlanningConsts.SelectedRowType selectedViewType, Guid[] resUids, DateTime startDate, DateTime endDate, CapacityPlanningConsts.TimeScale timeScale, CapacityPlanningConsts.WorkUnits workUnit, bool includeProposedBooking, bool rightToLeftLanguage)
	{
		FilterResourceGuidSets(resUids, out var resUidToName, out var expectedMissingCapacityResourcesIds);
		if (SPKillSwitch.IsActivated(CapacityPlanningRefactorForFTEKillSwitch, "10/28/2016", "ProjectServer_CapacityPlanningRefactorForFTE"))
		{
			return GetDbDataAndPopulateHighChartsSeries_Killswitched(selectedViewType, resUidToName.Keys.ToArray(), startDate, endDate, timeScale, workUnit, includeProposedBooking, rightToLeftLanguage);
		}
		CapacityPlanningDataProvider.CapacityPlanningDataParameters dataParameters = new CapacityPlanningDataProvider.CapacityPlanningDataParameters(resUidToName, expectedMissingCapacityResourcesIds, startDate, endDate, timeScale, workUnit, includeProposedBooking);
		if (selectedViewType == CapacityPlanningConsts.SelectedRowType.AssignmentsByProject)
		{
			return new ProjectCentricHighChartSeriesProvider(new HighChartAssignmentByProjectDataProvider(_context, dataParameters), textConv, rightToLeftLanguage).SeriesSummaryInfo;
		}
		HighChartAssignmentByResourceDataProvider dataProvider = new HighChartAssignmentByResourceDataProvider(_context, dataParameters);
		switch (selectedViewType)
		{
		case CapacityPlanningConsts.SelectedRowType.AssignmentsByResource:
			return new AssignmentByResourceHighChartsSeriesProvider(dataProvider, textConv, rightToLeftLanguage).SeriesSummaryInfo;
		case CapacityPlanningConsts.SelectedRowType.Availability:
			return new ResourceAvailabilityHighChartsSeriesProvider(dataProvider, textConv, rightToLeftLanguage).SeriesSummaryInfo;
		case CapacityPlanningConsts.SelectedRowType.Work:
			return new ResourceCentricHighChartsSeriesProvider(dataProvider, textConv, rightToLeftLanguage).SeriesSummaryInfo;
		default:
			_context.Error.SendTraceTag(8246226u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "Unknown view type {0}", selectedViewType);
			return null;
		}
	}

	private SeriesSummaryInfo GetDbDataAndPopulateHighChartsSeries_Killswitched(CapacityPlanningConsts.SelectedRowType selectedViewType, Guid[] resUids, DateTime startDate, DateTime endDate, CapacityPlanningConsts.TimeScale timeScale, CapacityPlanningConsts.WorkUnits workUnit, bool includeProposedBooking, bool rightToLeftLanguage)
	{
		ISet<Guid> set = new HashSet<Guid>(resUids);
		SeriesSummaryInfo result = null;
		if (resUids == null || !resUids.Any())
		{
			_context.Error.SendTraceTag(20244059u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "No resources of type WorkResource found.");
			return null;
		}
		int workUnitDivisor = ((workUnit == CapacityPlanningConsts.WorkUnits.Hours) ? 1 : WorkUnitPerDay);
		int firstDayOfWeek = GetFirstDayOfWeek();
		bool flag = workUnit == CapacityPlanningConsts.WorkUnits.FTEs;
		decimal num = 0m;
		if (flag)
		{
			num = FteSetting;
		}
		ReportingResourceDal reportingResource = _context.Dal.Reporting.ReportingResource;
		ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("CapacityPlanning");
		BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> batchResultForQuery = null;
		BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> batchResultForQuery2 = null;
		BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> batchResultForQuery3 = null;
		BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> batchResultForQuery4 = null;
		batchResultForQuery = reportingResource.GetCapacitySum2(sqlBatchRequest, set, (int)timeScale, startDate, endDate, firstDayOfWeek);
		if (selectedViewType == CapacityPlanningConsts.SelectedRowType.AssignmentsByProject)
		{
			batchResultForQuery4 = ((!FilterInactiveTasksInCapacityPlanningDatabaseUpgrade.IsInstalled(_context.Dal) || KillSwitch.GetCapacityPlanningHideInactiveTasksKillSwitch_IsActivated) ? reportingResource.GetAssignmentByProject3_Obsolete(sqlBatchRequest, set, (int)timeScale, startDate, endDate, includeProposedBooking, firstDayOfWeek) : reportingResource.GetAssignmentByProject4(sqlBatchRequest, set, (int)timeScale, startDate, endDate, includeProposedBooking, firstDayOfWeek));
		}
		else
		{
			batchResultForQuery2 = reportingResource.GetCapacityForResources2(sqlBatchRequest, set, (int)timeScale, startDate, endDate, firstDayOfWeek);
			batchResultForQuery3 = ((!FilterInactiveTasksInCapacityPlanningDatabaseUpgrade.IsInstalled(_context.Dal) || KillSwitch.GetCapacityPlanningHideInactiveTasksKillSwitch_IsActivated) ? reportingResource.GetAssignmentByResource3_Obsolete(sqlBatchRequest, set, (int)timeScale, startDate, endDate, includeProposedBooking, firstDayOfWeek) : reportingResource.GetAssignmentByResource4(sqlBatchRequest, set, (int)timeScale, startDate, endDate, includeProposedBooking, firstDayOfWeek));
		}
		sqlBatchRequest.ProcessRequests();
		ReportingResourceCapacityPlanningDataSet.CapacitySumDataDataTable capacitySumData = batchResultForQuery.DataSet.CapacitySumData;
		if (capacitySumData == null || capacitySumData.Rows.Count == 0)
		{
			_context.Error.SendTraceTag(20244058u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "CapacitySumData is null or empty for the resources: {0}", PSDBUtility.GuidArrayToCommaDelimitedString(set.ToArray()));
			return null;
		}
		CapacityPlanningUtil.CreateCapacityPlanningDataSetStructure(capacitySumData, endDate, AddHiddenColumns, out var dates);
		Dates = dates;
		ReportingResourceCapacityPlanningDataSet.AssignmentByResourceDataRow[] assignmentByResourceData = null;
		if (batchResultForQuery3 != null)
		{
			Dictionary<Guid, string> resourceNamesByUid = batchResultForQuery2.DataSet.CapacityData.Rows.OfType<ReportingResourceCapacityPlanningDataSet.CapacityDataRow>().Distinct((ReportingResourceCapacityPlanningDataSet.CapacityDataRow row) => row.ResourceUID).ToDictionary((ReportingResourceCapacityPlanningDataSet.CapacityDataRow row) => row.ResourceUID, (ReportingResourceCapacityPlanningDataSet.CapacityDataRow row) => row.ResourceName);
			assignmentByResourceData = (from row in batchResultForQuery3.DataSet.AssignmentByResourceData.Rows.OfType<ReportingResourceCapacityPlanningDataSet.AssignmentByResourceDataRow>()
				where resourceNamesByUid.ContainsKey(row.ResourceUID)
				select row).ToArray();
		}
		switch (selectedViewType)
		{
		case CapacityPlanningConsts.SelectedRowType.AssignmentsByResource:
			result = CapacityPlanningUtil.PopulateHighChartsSeriesForAssignmentByResource(dates, assignmentByResourceData, capacitySumData, batchResultForQuery2.DataSet.CapacityData, resUids, timeScale, workUnitDivisor, textConv, rightToLeftLanguage, flag, num);
			break;
		case CapacityPlanningConsts.SelectedRowType.AssignmentsByProject:
			result = CapacityPlanningUtil.PopulateHighChartsSeriesForAssignmentByProject(dates, batchResultForQuery4.DataSet.AssignmentByProjectData, capacitySumData, timeScale, workUnitDivisor, textConv, rightToLeftLanguage, flag, num);
			break;
		case CapacityPlanningConsts.SelectedRowType.Availability:
			result = CapacityPlanningUtil.PopulateHighChartsSeriesForAvailability(dates, assignmentByResourceData, batchResultForQuery2.DataSet.CapacityData, resUids, timeScale, workUnitDivisor, textConv, rightToLeftLanguage, flag, num);
			break;
		case CapacityPlanningConsts.SelectedRowType.Work:
			result = CapacityPlanningUtil.PopulateHighChartsSeriesForWork(dates, assignmentByResourceData, batchResultForQuery2.DataSet.CapacityData, resUids, timeScale, workUnitDivisor, textConv, rightToLeftLanguage, flag, num);
			break;
		default:
			_context.Error.SendTraceTag(20730009u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "Unknown view type {0}", selectedViewType);
			break;
		}
		return result;
	}

	private void FilterResourceGuidSets(Guid[] resUids, out Dictionary<Guid, string> resUidToName, out HashSet<Guid> expectedMissingCapacityResourcesIds)
	{
		string resUids2 = PSDBUtility.GuidArrayToCommaDelimitedString(resUids);
		ResourceDataSet resourceDataSet = _context.Dal.Operational.Resource.ReadMinimalDataByUIDList(resUids2);
		IEnumerable<ResourceDataSet.ResourcesRow> source = from resourceRow in resourceDataSet.Resources.Rows.OfType<ResourceDataSet.ResourcesRow>()
			where Resource.IsWorkResource(resourceRow.RES_TYPE) && !Resource.IsBudgetResource(resourceRow.RES_TYPE)
			select resourceRow;
		resUidToName = source.ToDictionary((ResourceDataSet.ResourcesRow row) => row.RES_UID, (ResourceDataSet.ResourcesRow row) => row.RES_NAME);
		expectedMissingCapacityResourcesIds = source.Where((ResourceDataSet.ResourcesRow resourceRow) => !resourceRow.IsRES_IS_TEAMNull() && resourceRow.RES_IS_TEAM).ToSet((ResourceDataSet.ResourcesRow resourceRow) => resourceRow.RES_UID);
	}
}
