using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Script.Serialization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility.HighCharts;

namespace Microsoft.Office.Project.Server.BusinessLayer;

public class CapacityPlanningUtil
{
	private const int HIGHCHART_SERIESNAME_LENGTH = 19;

	internal const int MINUTESPERHOUR = 60;

	internal static int GetMinutesPerDay(IPlatformContext context)
	{
		Lazy<CalNode> calendarNode = new Lazy<CalNode>(delegate
		{
			DalDataAccess dalDataAccess = new DalDataAccess(context.Dal, DataStoreEnum.PublishedStore);
			SvrDoc svrDoc = new SvrDoc(dalDataAccess.GetGlobalDocGuid(), dalDataAccess, null, bUseProjectResources: false);
			return svrDoc.GetCalCntr().GlobalStandardCalendar;
		});
		return GetMinutesPerDay(context, calendarNode);
	}

	internal static int GetMinutesPerDay(IPlatformContext context, Lazy<CalNode> calendarNode)
	{
		DataSet enterpriseProjetCalendarOptions = context.Dal.Operational.Project.GetEnterpriseProjetCalendarOptions();
		if (enterpriseProjetCalendarOptions != null && enterpriseProjetCalendarOptions.Tables.Count > 0 && enterpriseProjetCalendarOptions.Tables[0].Rows.Count > 0)
		{
			return enterpriseProjetCalendarOptions.Tables[0].Rows[0].Field<int>("PROJ_OPT_MINUTES_PER_DAY");
		}
		return ((CalendarFunctionality)calendarNode.Value.calInfo).GetDefaultDay().TotalWork;
	}

	private static double[] PopulateHighChartsCapacitySumSeries(DataTable dateTable, ReportingResourceCapacityPlanningDataSet.CapacitySumDataDataTable capacitySumData, int workUnitDivisor)
	{
		double[] array = new double[dateTable.Rows.Count];
		for (int i = 0; i < capacitySumData.Rows.Count; i++)
		{
			array[i] = (double)capacitySumData[i].Capacity / (double)workUnitDivisor;
		}
		return array;
	}

	private static string[] PopulateHighChartsDatesSeries(DataTable dateTable, TextConverter textConv)
	{
		string[] array = new string[dateTable.Rows.Count];
		for (int i = 0; i < dateTable.Rows.Count; i++)
		{
			DateTime dateTime = (DateTime)dateTable.Rows[i]["StartDate"];
			array[i] = textConv.Date.ToString(dateTime, DateFormatType.ShortDate);
		}
		return array;
	}

	private static SeriesSummaryInfo PopulateHighChartsSeries(CapacityPlanningConsts.SelectedRowType selectedViewType, DataTable dateTable, ReportingResourceCapacityPlanningDataSet.AssignmentByResourceDataRow[] assignmentByResourceData, ReportingResourceCapacityPlanningDataSet.CapacitySumDataDataTable capacitySumData, ReportingResourceCapacityPlanningDataSet.CapacityDataDataTable capacityData, int resTotal, CapacityPlanningConsts.TimeScale timeScale, int workUnitDivisor, TextConverter textConv, bool rightToLeftLanguage, bool isFTE, decimal fteSetting)
	{
		ArrayList arrayList = new ArrayList();
		Dictionary<Guid, string> dictionary = (from r in capacityData.OfType<ReportingResourceCapacityPlanningDataSet.CapacityDataRow>()
			group r by r.ResourceUID).ToDictionary((IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.CapacityDataRow> grp) => grp.Key, (IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.CapacityDataRow> grp) => grp.Select((ReportingResourceCapacityPlanningDataSet.CapacityDataRow r) => r.ResourceName).FirstOrDefault((string s) => !string.IsNullOrWhiteSpace(s)));
		InitializeCapacitySumSeriesAndUpdateSeriesList(selectedViewType, capacitySumData, arrayList, dateTable, workUnitDivisor);
		string[] obj = PopulateHighChartsDatesSeries(dateTable, textConv);
		int num = 0;
		DateTime value = (DateTime)dateTable.Rows[dateTable.Rows.Count - 1][1];
		if (assignmentByResourceData != null && assignmentByResourceData.Length != 0)
		{
			for (int num2 = 0; num2 < resTotal; num2++)
			{
				if (num >= assignmentByResourceData.Length)
				{
					break;
				}
				Guid resourceUID = assignmentByResourceData[num].ResourceUID;
				dictionary.Remove(resourceUID);
				double[] array = InitializeSeriesData(selectedViewType, capacityData, dateTable, resourceUID, workUnitDivisor);
				string resourceName = assignmentByResourceData[num].ResourceName;
				for (int num3 = 0; num3 < dateTable.Rows.Count; num3++)
				{
					DateTime dateTime = (DateTime)dateTable.Rows[num3]["StartDate"];
					DateTime dateTime2 = (DateTime)dateTable.Rows[num3]["EndDate"];
					if (num >= assignmentByResourceData.Length)
					{
						break;
					}
					DateTime timeByDay = assignmentByResourceData[num].TimeByDay;
					if (assignmentByResourceData[num].ResourceUID == resourceUID && (dateTime.CompareTo(timeByDay) == 0 || (timeScale != CapacityPlanningConsts.TimeScale.Days && dateTime.CompareTo(timeByDay) <= 0 && dateTime2.CompareTo(timeByDay) > 0) || (timeScale != CapacityPlanningConsts.TimeScale.Days && timeByDay.CompareTo(value) == 0)))
					{
						double num4 = ((!isFTE || !(fteSetting > 0m)) ? ((double)assignmentByResourceData[num].AssignmentWork / (double)workUnitDivisor) : ((double)assignmentByResourceData[num].AssignmentWork * 10.0 * 60.0 / (double)fteSetting));
						if (IsAvailabilityReport(selectedViewType))
						{
							array[num3] -= num4;
						}
						else
						{
							array[num3] += num4;
						}
						num++;
					}
				}
				if (rightToLeftLanguage)
				{
					Array.Reverse(array);
				}
				string seriesName = ((resourceName.Length <= 19) ? resourceName : resourceName.Substring(0, 19));
				InitializeSeriesAndUpdateSeriesList(selectedViewType, arrayList, seriesName, array, resourceUID);
			}
		}
		foreach (KeyValuePair<Guid, string> item in dictionary)
		{
			double[] seriesData = InitializeSeriesData(selectedViewType, capacityData, dateTable, item.Key, workUnitDivisor);
			string seriesName2 = ((item.Value.Length <= 19) ? item.Value : item.Value.Substring(0, 19));
			InitializeSeriesAndUpdateSeriesList(selectedViewType, arrayList, seriesName2, seriesData, item.Key);
		}
		SeriesSummaryInfo seriesSummaryInfo = new SeriesSummaryInfo();
		seriesSummaryInfo.XAxisCategories = new JavaScriptSerializer().Serialize(obj);
		seriesSummaryInfo.SeriesSerializedString = new JavaScriptSerializer().Serialize(arrayList);
		return seriesSummaryInfo;
	}

	private static void InitializeCapacitySumSeriesAndUpdateSeriesList(CapacityPlanningConsts.SelectedRowType selectedViewType, ReportingResourceCapacityPlanningDataSet.CapacitySumDataDataTable capacitySumData, ArrayList seriesList, DataTable dateTable, int workUnitDivisor)
	{
		if (IsAssignmentsByResourceReport(selectedViewType))
		{
			double[] data = PopulateHighChartsCapacitySumSeries(dateTable, capacitySumData, workUnitDivisor);
			string name = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_CAPACITY");
			Series value = new Series(name, data, "line", "center", "", new DataLabels(enabled: true));
			seriesList.Add(value);
		}
	}

	private static bool IsAssignmentsByResourceReport(CapacityPlanningConsts.SelectedRowType selectedViewType)
	{
		return selectedViewType == CapacityPlanningConsts.SelectedRowType.AssignmentsByResource;
	}

	private static bool IsAvailabilityReport(CapacityPlanningConsts.SelectedRowType selectedViewType)
	{
		return selectedViewType == CapacityPlanningConsts.SelectedRowType.Availability;
	}

	private static void InitializeSeriesAndUpdateSeriesList(CapacityPlanningConsts.SelectedRowType selectedViewType, ArrayList seriesList, string seriesName, double[] seriesData, Guid resUid)
	{
		bool enabled = false;
		Series value = ((!IsAssignmentsByResourceReport(selectedViewType)) ? new Series(seriesName, seriesData, "column", "", resUid.ToString(), new DataLabels(enabled)) : new Series(seriesName, seriesData, "column", "", "stack1", new DataLabels(enabled)));
		seriesList.Add(value);
	}

	private static double[] InitializeSeriesData(CapacityPlanningConsts.SelectedRowType selectedViewType, ReportingResourceCapacityPlanningDataSet.CapacityDataDataTable capacityData, DataTable dateTable, Guid resUid, int workUnitDivisor)
	{
		if (IsAvailabilityReport(selectedViewType))
		{
			return (from r in capacityData.Rows.OfType<ReportingResourceCapacityPlanningDataSet.CapacityDataRow>()
				where r[capacityData.ResourceUIDColumn].Equals(resUid)
				select (double)r.Capacity / (double)workUnitDivisor).ToArray();
		}
		return new double[dateTable.Rows.Count];
	}

	public static SeriesSummaryInfo PopulateHighChartsSeriesForAssignmentByResource(DataTable dateTable, ReportingResourceCapacityPlanningDataSet.AssignmentByResourceDataRow[] assignmentByResourceData, ReportingResourceCapacityPlanningDataSet.CapacitySumDataDataTable capacitySumData, ReportingResourceCapacityPlanningDataSet.CapacityDataDataTable capacityData, Guid[] resUids, CapacityPlanningConsts.TimeScale timeScale, int workUnitDivisor, TextConverter textConv, bool rightToLeftLanguage, bool isFTE, decimal fteSetting)
	{
		return PopulateHighChartsSeries(CapacityPlanningConsts.SelectedRowType.AssignmentsByResource, dateTable, assignmentByResourceData, capacitySumData, capacityData, resUids.Length, timeScale, workUnitDivisor, textConv, rightToLeftLanguage, isFTE, fteSetting);
	}

	public static SeriesSummaryInfo PopulateHighChartsSeriesForAvailability(DataTable dateTable, ReportingResourceCapacityPlanningDataSet.AssignmentByResourceDataRow[] assignmentByResourceData, ReportingResourceCapacityPlanningDataSet.CapacityDataDataTable capacityData, Guid[] resUids, CapacityPlanningConsts.TimeScale timeScale, int workUnitDivisor, TextConverter textConv, bool rightToLeftLanguage, bool isFTE, decimal fteSetting)
	{
		return PopulateHighChartsSeries(CapacityPlanningConsts.SelectedRowType.Availability, dateTable, assignmentByResourceData, null, capacityData, resUids.Length, timeScale, workUnitDivisor, textConv, rightToLeftLanguage, isFTE, fteSetting);
	}

	public static SeriesSummaryInfo PopulateHighChartsSeriesForWork(DataTable dateTable, ReportingResourceCapacityPlanningDataSet.AssignmentByResourceDataRow[] assignmentByResourceData, ReportingResourceCapacityPlanningDataSet.CapacityDataDataTable capacityData, Guid[] resUids, CapacityPlanningConsts.TimeScale timeScale, int workUnitDivisor, TextConverter textConv, bool rightToLeftLanguage, bool isFTE, decimal fteSetting)
	{
		return PopulateHighChartsSeries(CapacityPlanningConsts.SelectedRowType.Work, dateTable, assignmentByResourceData, null, capacityData, resUids.Length, timeScale, workUnitDivisor, textConv, rightToLeftLanguage, isFTE, fteSetting);
	}

	public static SeriesSummaryInfo PopulateHighChartsSeriesForAssignmentByProject(DataTable dateTable, ReportingResourceCapacityPlanningDataSet.AssignmentByProjectDataDataTable assignmentByProjectData, ReportingResourceCapacityPlanningDataSet.CapacitySumDataDataTable capacitySumData, CapacityPlanningConsts.TimeScale timeScale, int workUnitDivisor, TextConverter textConv, bool rightToLeftLanguage, bool isFTE, decimal fteSetting)
	{
		ArrayList arrayList = new ArrayList();
		double[] data = PopulateHighChartsCapacitySumSeries(dateTable, capacitySumData, workUnitDivisor);
		string[] obj = PopulateHighChartsDatesSeries(dateTable, textConv);
		string name = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_CAPACITY");
		Series value = new Series(name, data, "line", "center", "", new DataLabels(enabled: false));
		arrayList.Add(value);
		int num = 0;
		DateTime value2 = (DateTime)dateTable.Rows[dateTable.Rows.Count - 1][1];
		int num2 = (from r in assignmentByProjectData.Rows.OfType<ReportingResourceCapacityPlanningDataSet.AssignmentByProjectDataRow>()
			select r.ProjectName).Distinct().Count();
		if (assignmentByProjectData != null && assignmentByProjectData.Rows.Count != 0)
		{
			for (int num3 = 0; num3 < num2; num3++)
			{
				if (num >= assignmentByProjectData.Rows.Count)
				{
					break;
				}
				Guid projectUID = assignmentByProjectData[num].ProjectUID;
				string projectName = assignmentByProjectData[num].ProjectName;
				double[] array = new double[dateTable.Rows.Count];
				for (int num4 = 0; num4 < dateTable.Rows.Count; num4++)
				{
					DateTime dateTime = (DateTime)dateTable.Rows[num4][0];
					DateTime dateTime2 = (DateTime)dateTable.Rows[num4][1];
					DateTime value3 = ((num < assignmentByProjectData.Count) ? assignmentByProjectData[num].TimeByDay : default(DateTime));
					if (num < assignmentByProjectData.Count && assignmentByProjectData[num].ProjectUID == projectUID && (dateTime.CompareTo(value3) == 0 || (timeScale != CapacityPlanningConsts.TimeScale.Days && dateTime.CompareTo(value3) <= 0 && dateTime2.CompareTo(value3) > 0) || (timeScale != CapacityPlanningConsts.TimeScale.Days && value3.CompareTo(value2) == 0)))
					{
						double num5 = ((!isFTE || !(fteSetting > 0m)) ? ((double)assignmentByProjectData[num].AssignmentWork / (double)workUnitDivisor) : ((double)assignmentByProjectData[num].AssignmentWork * 10.0 * 60.0 / (double)fteSetting));
						array[num4] += num5;
						num++;
					}
				}
				if (rightToLeftLanguage)
				{
					Array.Reverse(array);
				}
				string name2 = ((projectName.Length <= 19) ? projectName : projectName.Substring(0, 19));
				Series value4 = new Series(name2, array, "column", "", "stack1", new DataLabels(enabled: false));
				arrayList.Add(value4);
			}
		}
		SeriesSummaryInfo seriesSummaryInfo = new SeriesSummaryInfo();
		seriesSummaryInfo.XAxisCategories = new JavaScriptSerializer().Serialize(obj);
		seriesSummaryInfo.SeriesSerializedString = new JavaScriptSerializer().Serialize(arrayList);
		return seriesSummaryInfo;
	}

	public static Dictionary<Guid, Dictionary<DateTime, double>> CapacityDataTableToResourceDictionary(ReportingResourceCapacityPlanningDataSet.CapacityDataDataTable capacityData)
	{
		return (from r in capacityData.OfType<ReportingResourceCapacityPlanningDataSet.CapacityDataRow>()
			group r by r.ResourceUID).ToDictionary((IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.CapacityDataRow> group) => group.Key, (IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.CapacityDataRow> group) => group.ToDictionary((ReportingResourceCapacityPlanningDataSet.CapacityDataRow dataRow) => dataRow.TimeByDay, (ReportingResourceCapacityPlanningDataSet.CapacityDataRow dataRow) => (double)dataRow.Capacity));
	}

	public static DataSet CreateDefaultDataSet(string tableName, out DataTable dates)
	{
		DataSet dataSet = new DataSet("CapacityPlanning");
		dates = dataSet.Tables.Add("Dates");
		dates.Columns.Add("StartDate", typeof(DateTime));
		dates.Columns.Add("EndDate", typeof(DateTime));
		dates.Columns.Add("IntervalName", typeof(string));
		CreateTimephasedDataTable(dataSet, tableName);
		DataRow dataRow = dates.NewRow();
		dataRow[0] = DateTime.Today;
		dataRow[1] = DateTime.Today;
		dataRow[2] = "interval";
		dates.Rows.Add(dataRow);
		return dataSet;
	}

	public static DataTable CreateTimephasedDataTable(DataSet ds, string tableName)
	{
		DataTable dataTable = ds.Tables.Add(tableName);
		dataTable.Columns.Add("AssignmentUID", typeof(Guid));
		dataTable.Columns.Add("ProjectName", typeof(string));
		dataTable.Columns.Add("ResourceName", typeof(string));
		dataTable.Columns.Add("RowType", typeof(string));
		dataTable.Columns.Add("ProjectUID", typeof(Guid));
		dataTable.Columns.Add("ResourceUID", typeof(Guid));
		dataTable.Columns.Add("Utilization", typeof(string));
		return dataTable;
	}

	public static DataSet CreateCapacityPlanningDataSetStructure(ReportingResourceCapacityPlanningDataSet.CapacitySumDataDataTable capacitySumData, DateTime endDate, bool includeHiddenTimephasedColumns, out DataTable dates)
	{
		DataSet dataSet = new DataSet("CapacityPlanning");
		dates = dataSet.Tables.Add("Dates");
		dates.Columns.Add("StartDate", typeof(DateTime));
		dates.Columns.Add("EndDate", typeof(DateTime));
		dates.Columns.Add("IntervalName", typeof(string));
		DataTable dataTable = CreateTimephasedDataTable(dataSet, "TimephasedData");
		PopulateDatesTableFromCapacitySum(capacitySumData, dates, dataTable, endDate, "interval");
		if (includeHiddenTimephasedColumns)
		{
			foreach (DataRow row in dates.Rows)
			{
				dataTable.Columns.Add(((string)row[2]).Replace("interval", "Hidden"), typeof(double));
			}
		}
		return dataSet;
	}

	public static void PopulateDatesTableFromCapacitySum(ReportingResourceCapacityPlanningDataSet.CapacitySumDataDataTable capacitySumData, DataTable datesTable, DataTable timephasedDataTable, DateTime endDate, string intervalName)
	{
		if (capacitySumData != null && capacitySumData.Rows.Count != 0)
		{
			int num = 0;
			List<DateTime> list = (from r in capacitySumData.OfType<ReportingResourceCapacityPlanningDataSet.CapacitySumDataRow>()
				select r.TimeByDay).ToList();
			list.Add(endDate);
			DateTime dateTime = list[0];
			DateTime dateTime2 = list[1];
			for (int num2 = 1; num2 < list.Count; num2++)
			{
				dateTime = list[num2 - 1];
				dateTime2 = list[num2];
				string text = intervalName + num++;
				timephasedDataTable.Columns.Add(text, typeof(double));
				DataRow dataRow = datesTable.NewRow();
				dataRow[0] = dateTime;
				dataRow[1] = dateTime2;
				dataRow[2] = text;
				datesTable.Rows.Add(dataRow);
			}
		}
	}

	public static DataRow CreateAndAddTimephasedRow(DataTable timephasedTable, Guid itemGuid, string projName, string resName, string rowType, Guid projUID, Guid resUID, string utilization)
	{
		DataRow dataRow = CreateTimephasedRow(timephasedTable, itemGuid, projName, resName, rowType, projUID, resUID, utilization);
		timephasedTable.Rows.Add(dataRow);
		return dataRow;
	}

	public static DataRow CreateTimephasedRow(DataTable timephasedTable, Guid itemGuid, string projName, string resName, string rowType, Guid projUID, Guid resUID, string utilization)
	{
		DataRow dataRow = timephasedTable.NewRow();
		dataRow[0] = itemGuid;
		dataRow[1] = projName;
		dataRow[2] = resName;
		dataRow[3] = rowType;
		dataRow[4] = projUID;
		dataRow[5] = resUID;
		dataRow[6] = utilization;
		return dataRow;
	}

	internal static DataSet PopulateTimePhasedHeatMapTable(Guid[] resUids, DateTime startDate, DateTime endDate, CapacityPlanningConsts.TimeScale timeScale, ReportingResourceCapacityPlanningDataSet.CapacityDataDataTable capacityData, ReportingResourceCapacityPlanningDataSet.ResourceProjectDataDataTable resourceData, DataSet ds, bool areFTE, decimal fteSetting, int workUnitDivisor)
	{
		DataTable datesTable = ds.Tables["Dates"];
		DataTable timephasedTable = ds.Tables["TimephasedData"];
		int defaultFteNonWorkingTimeCapacity = workUnitDivisor * 1000 * 60;
		IEnumerable<ReportingResourceCapacityPlanningDataSet.ResourceProjectDataRow> enumerable = resourceData.Rows.OfType<ReportingResourceCapacityPlanningDataSet.ResourceProjectDataRow>();
		Dictionary<Guid, string> dictionary = capacityData.Rows.OfType<ReportingResourceCapacityPlanningDataSet.CapacityDataRow>().Distinct((ReportingResourceCapacityPlanningDataSet.CapacityDataRow row) => row.ResourceUID).ToDictionary((ReportingResourceCapacityPlanningDataSet.CapacityDataRow row) => row.ResourceUID, (ReportingResourceCapacityPlanningDataSet.CapacityDataRow row) => row.ResourceName);
		Dictionary<Guid, string> dictionary2 = new Dictionary<Guid, string>();
		Dictionary<Guid, string> dictionary3 = new Dictionary<Guid, string>();
		foreach (ReportingResourceCapacityPlanningDataSet.ResourceProjectDataRow item in enumerable)
		{
			dictionary2[item.ResourceUID] = item.ResourceName;
			dictionary3[item.ProjectUID] = item.ProjectName;
		}
		var source = enumerable.GroupBy((ReportingResourceCapacityPlanningDataSet.ResourceProjectDataRow r) => new { r.ResourceName, r.ResourceUID }, (ReportingResourceCapacityPlanningDataSet.ResourceProjectDataRow p) => new { p.ProjectUID, p.ProjectName, p.Work, p.TimeByDay }, (key, val) => new
		{
			Resources = key,
			Projects = val.GroupBy(p => new { p.ProjectUID, p.ProjectName }, i => new { i.TimeByDay, i.Work }, (subKey, subVal) => new
			{
				Projects = subKey,
				Info = subVal
			})
		});
		Dictionary<Guid, Dictionary<DateTime, double>> dictionary4 = CapacityDataTableToResourceDictionary(capacityData);
		foreach (Guid resourceUid in resUids)
		{
			if (!dictionary4.ContainsKey(resourceUid))
			{
				continue;
			}
			string rowType = "ResourceGroup";
			string rowType2 = "ProjectGroup";
			string value2;
			if (dictionary2.TryGetValue(resourceUid, out var value))
			{
				DataRow capacityRow = CreateTimephasedRow(timephasedTable, PSUtility.NewSequentialUid(), string.Empty, value, rowType, Guid.Empty, resourceUid, string.Empty);
				DataRow availabilityRow = CreateTimephasedRow(timephasedTable, PSUtility.NewSequentialUid(), string.Empty, value, string.Empty, Guid.Empty, resourceUid, string.Empty);
				PopulateCapacityData(ref capacityRow, ref availabilityRow, timeScale, datesTable, capacityData, dictionary4[resourceUid], areFTE, fteSetting, workUnitDivisor, isHeatmap: true);
				if (resourceData.Count <= 0)
				{
					continue;
				}
				var projects = source.FirstOrDefault(row => row.Resources.ResourceUID == resourceUid).Projects;
				foreach (var item2 in projects)
				{
					Guid projectUID = item2.Projects.ProjectUID;
					string projectName = item2.Projects.ProjectName;
					DataRow resourceProjectRow = CreateAndAddTimephasedRow(timephasedTable, PSUtility.NewSequentialUid(), projectName, value, rowType2, item2.Projects.ProjectUID, resourceUid, projectUID.ToString());
					bool flag = false;
					foreach (var item3 in item2.Info)
					{
						if (item3 != null)
						{
							if (item3.Work != 0m)
							{
								flag = true;
							}
							decimal work = item3.Work * (decimal)WorkConverter.WorkUnitsPerMinute * 60m;
							DateTime timeByDay = item3.TimeByDay;
							resourceProjectRow["ProjectName"] = projectName;
							PopulateResourceProjectData(ref capacityRow, ref resourceProjectRow, timeScale, datesTable, timeByDay, work, areFTE, fteSetting, defaultFteNonWorkingTimeCapacity);
						}
					}
					if (!flag)
					{
						resourceProjectRow["ProjectName"] = string.Empty;
					}
				}
			}
			else if (dictionary.TryGetValue(resourceUid, out value2))
			{
				DataRow capacityRow2 = CreateTimephasedRow(timephasedTable, PSUtility.NewSequentialUid(), string.Empty, value2, rowType, Guid.Empty, resourceUid, string.Empty);
				DataRow availabilityRow2 = CreateTimephasedRow(timephasedTable, PSUtility.NewSequentialUid(), string.Empty, value2, string.Empty, Guid.Empty, resourceUid, string.Empty);
				PopulateCapacityData(ref capacityRow2, ref availabilityRow2, timeScale, datesTable, capacityData, dictionary4[resourceUid], areFTE, fteSetting, workUnitDivisor, isHeatmap: true);
				Guid itemGuid = PSUtility.NewSequentialUid();
				string empty = string.Empty;
				string resName = value2;
				Guid empty2 = Guid.Empty;
				Guid resUID = resourceUid;
				Guid guid = resourceUid;
				DataRow resourceProjectRow2 = CreateAndAddTimephasedRow(timephasedTable, itemGuid, empty, resName, rowType, empty2, resUID, guid.ToString());
				PopulateResourceProjectData(ref capacityRow2, ref resourceProjectRow2, timeScale, datesTable, DateTime.MinValue, 0m, areFTE, fteSetting, defaultFteNonWorkingTimeCapacity);
			}
		}
		return ds;
	}

	internal static void PopulateResourceProjectData(ref DataRow capacityRow, ref DataRow resourceProjectRow, CapacityPlanningConsts.TimeScale timeScale, DataTable datesTable, DateTime date, decimal work, bool isFTE, decimal fteSetting, int defaultFteNonWorkingTimeCapacity)
	{
		for (int i = 0; i < datesTable.Rows.Count; i++)
		{
			int num = 7 + i;
			DateTime dateTime = (DateTime)datesTable.Rows[i][0];
			DateTime dateTime2 = (DateTime)datesTable.Rows[i][1];
			if (dateTime.Date.CompareTo(date.Date) == 0 || (timeScale != CapacityPlanningConsts.TimeScale.Days && dateTime.CompareTo(date) <= 0 && dateTime2.CompareTo(date) > 0))
			{
				if (isFTE)
				{
					if (double.TryParse(capacityRow[num].ToString(), out var result) && result != 0.0)
					{
						resourceProjectRow[num + datesTable.Rows.Count] = ((result != 0.0) ? 1 : 0);
						if (fteSetting > 0m)
						{
							resourceProjectRow[num] = work / (fteSetting * 100m);
						}
						else
						{
							resourceProjectRow[num] = work / (decimal)result;
						}
						continue;
					}
					resourceProjectRow[num + datesTable.Rows.Count] = result;
					if (work == 0m)
					{
						resourceProjectRow[num] = 0;
						continue;
					}
					if (fteSetting > 0m)
					{
						resourceProjectRow[num] = work / (fteSetting * 100m);
						continue;
					}
					result = defaultFteNonWorkingTimeCapacity;
					resourceProjectRow[num] = ((result == 0.0) ? 0m : (work / (decimal)result));
				}
				else
				{
					if (double.TryParse(resourceProjectRow[num].ToString(), out var result2))
					{
						resourceProjectRow[num] = (decimal)result2 + work;
					}
					else
					{
						resourceProjectRow[num] = work;
					}
					resourceProjectRow[num + datesTable.Rows.Count] = capacityRow[num];
				}
			}
			else
			{
				if (resourceProjectRow[num] is decimal || !resourceProjectRow.IsNull(num))
				{
					continue;
				}
				resourceProjectRow[num] = 0;
				if (isFTE)
				{
					if (double.TryParse(capacityRow[num].ToString(), out var result3) && result3 != 0.0)
					{
						resourceProjectRow[num + datesTable.Rows.Count] = 1;
					}
					else
					{
						resourceProjectRow[num + datesTable.Rows.Count] = 0;
					}
				}
				else
				{
					resourceProjectRow[num + datesTable.Rows.Count] = capacityRow[num];
				}
			}
		}
	}

	internal static DataSet PopulateTimePhasedTable(Guid[] resUids, DateTime startDate, DateTime endDate, CapacityPlanningConsts.TimeScale timeScale, ReportingResourceCapacityPlanningDataSet.CapacityDataDataTable capacityData, ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataDataTable assignmentData, ReportingResourceCapacityPlanningDataSet.TimesheetDataDataTable timesheetData, DataSet ds, TextConverter textConv, bool isFTE, decimal fteSetting, int workUnitDivisor)
	{
		DataTable datesTable = ds.Tables[0];
		DataTable timephasedTable = ds.Tables[1];
		int timesheetTableIndex = 0;
		int assignmentTableIndex = 0;
		Dictionary<Guid, string> resourceNames = capacityData.Rows.OfType<ReportingResourceCapacityPlanningDataSet.CapacityDataRow>().Distinct((ReportingResourceCapacityPlanningDataSet.CapacityDataRow row) => row.ResourceUID).ToDictionary((ReportingResourceCapacityPlanningDataSet.CapacityDataRow row) => row.ResourceUID, (ReportingResourceCapacityPlanningDataSet.CapacityDataRow row) => row.ResourceName);
		ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow[] assignmentData2 = (from row in assignmentData.Rows.OfType<ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow>()
			where resourceNames.ContainsKey(row.ResourceUID)
			select row).ToArray();
		ReportingResourceCapacityPlanningDataSet.TimesheetDataRow[] timesheetData2 = (from row in timesheetData.Rows.OfType<ReportingResourceCapacityPlanningDataSet.TimesheetDataRow>()
			where resourceNames.ContainsKey(row.ResourceUID)
			select row).ToArray();
		string text = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_CAPACITY");
		string text2 = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_AVAILABILITY");
		Dictionary<Guid, Dictionary<DateTime, double>> dictionary = CapacityDataTableToResourceDictionary(capacityData);
		foreach (KeyValuePair<Guid, string> item in resourceNames)
		{
			Guid key = item.Key;
			string value = item.Value;
			DataRow capacityRow = CreateAndAddTimephasedRow(timephasedTable, PSUtility.NewSequentialUid(), text, value, text, Guid.Empty, key, string.Empty);
			DataRow availabilityRow = CreateAndAddTimephasedRow(timephasedTable, PSUtility.NewSequentialUid(), text2, value, text2, Guid.Empty, key, string.Empty);
			PopulateCapacityData(ref capacityRow, ref availabilityRow, timeScale, datesTable, capacityData, dictionary[key], isFTE, fteSetting, workUnitDivisor);
			if (assignmentData != null && assignmentData.Rows.Count > 0 && assignmentTableIndex < assignmentData.Rows.Count)
			{
				PopulateAssignmentData(key, value, assignmentData2, timeScale, ref assignmentTableIndex, datesTable, ref timephasedTable, ref availabilityRow, isFTE, fteSetting, workUnitDivisor);
			}
			if (timesheetData != null && timesheetData.Rows.Count > 0 && timesheetTableIndex < timesheetData.Rows.Count)
			{
				PopulateTimesheetData(key, value, timesheetData2, timeScale, ref timesheetTableIndex, datesTable, ref timephasedTable, textConv, isFTE, fteSetting, workUnitDivisor);
			}
		}
		return ds;
	}

	internal static void PopulateCapacityData(ref DataRow capacityRow, ref DataRow availabilityRow, CapacityPlanningConsts.TimeScale timeScale, DataTable datesTable, ReportingResourceCapacityPlanningDataSet.CapacityDataDataTable capacityData, Dictionary<DateTime, double> dateCapacities, bool isFTE, decimal fteSetting, int workUnitDivisor, bool isHeatmap = false)
	{
		for (int i = 0; i < datesTable.Rows.Count; i++)
		{
			int columnIndex = 7 + i;
			DateTime key = (DateTime)datesTable.Rows[i][0];
			_ = (DateTime)datesTable.Rows[i][1];
			if (dateCapacities.TryGetValue(key, out var value))
			{
				if (isHeatmap || !isFTE)
				{
					capacityRow[columnIndex] = value * (double)WorkConverter.WorkUnitsPerMinute * 60.0;
				}
				else if (isFTE)
				{
					if (fteSetting > 0m)
					{
						capacityRow[columnIndex] = value * 10.0 * 60.0 / (double)fteSetting;
					}
					else
					{
						capacityRow[columnIndex] = value / (double)workUnitDivisor;
					}
				}
				else
				{
					capacityRow[columnIndex] = value * (double)WorkConverter.WorkUnitsPerMinute * 60.0;
				}
			}
			else
			{
				capacityRow[columnIndex] = 0;
			}
			availabilityRow[columnIndex] = capacityRow[columnIndex];
		}
	}

	internal static void PopulateAssignmentData(Guid resourceUid, string ctResName, ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow[] assignmentData, CapacityPlanningConsts.TimeScale timeScale, ref int assignmentTableIndex, DataTable datesTable, ref DataTable timephasedTable, ref DataRow availabilityRow, bool isFTE, decimal fteSetting, int workUnitDivisor)
	{
		Dictionary<Guid, int> dictionary = (from row in assignmentData.AsEnumerable()
			group row by row.Field<Guid>("ResourceUID") into temp
			orderby temp.Key
			select new
			{
				Name = temp.Key,
				Counts = temp.Select((ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow p) => p.Field<Guid>("ProjectUID")).Distinct().Count()
			}).ToDictionary(v => v.Name, v => v.Counts);
		string text = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_PROJECT_ASSIGNMENTS");
		DateTime value = (DateTime)datesTable.Rows[datesTable.Rows.Count - 1][1];
		if (!dictionary.ContainsKey(resourceUid))
		{
			return;
		}
		int num = dictionary[resourceUid];
		for (int num2 = 0; num2 < num; num2++)
		{
			Guid projectUID = assignmentData[assignmentTableIndex].ProjectUID;
			string projectName = assignmentData[assignmentTableIndex].ProjectName;
			DataRow dataRow = CreateTimephasedRow(timephasedTable, PSUtility.NewSequentialUid(), projectName, ctResName, text, projectUID, resourceUid, text);
			bool flag = true;
			for (int num3 = 0; num3 < datesTable.Rows.Count; num3++)
			{
				int columnIndex = 7 + num3;
				DateTime dateTime = (DateTime)datesTable.Rows[num3][0];
				DateTime dateTime2 = (DateTime)datesTable.Rows[num3][1];
				DateTime value2 = ((assignmentTableIndex < assignmentData.Length) ? assignmentData[assignmentTableIndex].TimeByDay : default(DateTime));
				if (assignmentTableIndex < assignmentData.Length && assignmentData[assignmentTableIndex].ProjectUID == projectUID && assignmentData[assignmentTableIndex].ResourceUID == resourceUid && (dateTime.CompareTo(value2) == 0 || (timeScale != CapacityPlanningConsts.TimeScale.Days && dateTime.CompareTo(value2) <= 0 && dateTime2.CompareTo(value2) > 0) || (timeScale != CapacityPlanningConsts.TimeScale.Days && value2.CompareTo(value) == 0)))
				{
					double num4 = ((!isFTE) ? ((double)assignmentData[assignmentTableIndex].AssignmentWork * (double)WorkConverter.WorkUnitsPerMinute * 60.0) : ((!(fteSetting > 0m)) ? ((double)assignmentData[assignmentTableIndex].AssignmentWork / (double)workUnitDivisor) : ((double)assignmentData[assignmentTableIndex].AssignmentWork * 10.0 * 60.0 / (double)fteSetting)));
					dataRow[columnIndex] = num4;
					assignmentTableIndex++;
					availabilityRow[columnIndex] = (double)availabilityRow[columnIndex] - num4;
					if (flag && num4 != 0.0)
					{
						flag = false;
					}
				}
				else
				{
					dataRow[columnIndex] = 0;
				}
			}
			if (!flag)
			{
				timephasedTable.Rows.Add(dataRow);
			}
		}
	}

	internal static void PopulateTimesheetData(Guid resourceUid, string ctResName, ReportingResourceCapacityPlanningDataSet.TimesheetDataRow[] timesheetData, CapacityPlanningConsts.TimeScale timeScale, ref int timesheetTableIndex, DataTable datesTable, ref DataTable timephasedTable, TextConverter textConv, bool isFTE, decimal fteSetting, int workUnitDivisor)
	{
		Dictionary<Guid, int> dictionary = (from row in timesheetData.AsEnumerable()
			group row by row.Field<Guid>("ResourceUID") into temp
			orderby temp.Key
			select new
			{
				Name = temp.Key,
				Counts = temp.Select((ReportingResourceCapacityPlanningDataSet.TimesheetDataRow p) => p.Field<Guid>("TimesheetUID")).Distinct().Count()
			}).ToDictionary(v => v.Name, v => v.Counts);
		string text = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_TIMESHEETS");
		string format = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_TIMESHEET_NAME");
		DateTime value = (DateTime)datesTable.Rows[datesTable.Rows.Count - 1][1];
		if (!dictionary.ContainsKey(resourceUid))
		{
			return;
		}
		int num = dictionary[resourceUid];
		for (int num2 = 0; num2 < num; num2++)
		{
			Guid timesheetUID = timesheetData[timesheetTableIndex].TimesheetUID;
			DateTime startDate = timesheetData[timesheetTableIndex].StartDate;
			string arg = textConv.Date.ToString(startDate, DateFormatType.ShortDate);
			DateTime endDate = timesheetData[timesheetTableIndex].EndDate;
			string arg2 = textConv.Date.ToString(endDate, DateFormatType.ShortDate);
			string projName = string.Format(format, num2 + 1, arg, arg2);
			DataRow dataRow = CreateTimephasedRow(timephasedTable, PSUtility.NewSequentialUid(), projName, ctResName, text, Guid.Empty, resourceUid, text);
			bool flag = true;
			for (int num3 = 0; num3 < datesTable.Rows.Count; num3++)
			{
				int columnIndex = 7 + num3;
				DateTime dateTime = (DateTime)datesTable.Rows[num3][0];
				DateTime dateTime2 = (DateTime)datesTable.Rows[num3][1];
				DateTime value2 = ((timesheetTableIndex < timesheetData.Length) ? timesheetData[timesheetTableIndex].TimeByDay : default(DateTime));
				if (timesheetTableIndex < timesheetData.Length && timesheetData[timesheetTableIndex].TimesheetUID == timesheetUID && timesheetData[timesheetTableIndex].ResourceUID == resourceUid && (dateTime.CompareTo(value2) == 0 || (timeScale != CapacityPlanningConsts.TimeScale.Days && dateTime.CompareTo(value2) <= 0 && dateTime2.CompareTo(value2) > 0) || (timeScale != CapacityPlanningConsts.TimeScale.Days && value2.CompareTo(value) == 0)))
				{
					double num4 = ((!isFTE) ? ((double)timesheetData[timesheetTableIndex].TimesheetWork * (double)WorkConverter.WorkUnitsPerMinute * 60.0) : ((!(fteSetting > 0m)) ? ((double)timesheetData[timesheetTableIndex].TimesheetWork / (double)workUnitDivisor) : ((double)timesheetData[timesheetTableIndex].TimesheetWork * 10.0 * 60.0 / (double)fteSetting)));
					dataRow[columnIndex] = num4;
					timesheetTableIndex++;
					if (flag && num4 != 0.0)
					{
						flag = false;
					}
				}
				else
				{
					dataRow[columnIndex] = 0;
				}
			}
			if (!flag)
			{
				timephasedTable.Rows.Add(dataRow);
			}
		}
	}
}
