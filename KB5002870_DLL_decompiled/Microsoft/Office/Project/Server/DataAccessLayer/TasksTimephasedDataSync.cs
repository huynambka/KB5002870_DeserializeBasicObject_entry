using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.DataEdit.Reporting;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal sealed class TasksTimephasedDataSync : ContourBasedTimephasedDataSync<ReportingProjectDalBase.ReportingTaskTimephasedData3UdtRecord, Guid>
{
	private readonly HashSet<Guid> _tasksWithFixedCost;

	private TaskByDayCache _cache;

	protected override string SyncPhaseName => "TaskTimephasedData";

	protected override string StatsText => "TimephasedTaskDataRows";

	protected override bool HasNewTimephasedDataForSync => _nonTimephasedProjectData.m_taskGuidListForTimephasedDataChanges != null;

	protected override DataTable EntitiesWithTimephasedDataTable => _nonTimephasedProjectData.m_taskGuidListForTimephasedDataChanges.TaskUidList;

	public TasksTimephasedDataSync(Guid projectUid, ReportingProjectData nonTimephasedData, HashSet<Guid> tasksWithFixedCost, ReportingData timephasedDataSerializer, ReportingProjectDal dal, IPlatformContext context, Action<string, int> logStatsDelegate, ref TaskByDayCache taskByDayLeafs)
		: base(projectUid, nonTimephasedData, timephasedDataSerializer, dal, context, logStatsDelegate)
	{
		_tasksWithFixedCost = tasksWithFixedCost;
		_cache = taskByDayLeafs;
	}

	protected override Guid GetEntityIdInfo(DataRow row)
	{
		return ((ReportingTaskListDataSet.TaskUidListRow)row).TaskUID;
	}

	protected override DataTable GetTimephasedDataForEntities(IEnumerable<Guid> entities, int interval, out int index)
	{
		_error.SendTraceTag(2488076u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Processing TaskTimephasedData"));
		return _timephasedDataSerializer.GetTaskCoreTimephasedDataSetPaged(entities.ToArray(), interval, out index, _cache).TaskTimephasedData;
	}

	protected override void WriteTimephasedDataRecords(IEnumerable<ReportingProjectDalBase.ReportingTaskTimephasedData3UdtRecord> recordsToWrite)
	{
		if (!_timephasedDataSerializer.ReportingTPRollupFeatureEnabled)
		{
			_dal.InsertTasksTimephasedData3_Obsolete(ConvertRecords(recordsToWrite));
		}
		else
		{
			_dal.InsertTasksTimephasedData(recordsToWrite);
		}
	}

	private IEnumerable<ReportingProjectDalBase.ReportingTaskTimephasedData2UdtRecord> ConvertRecords(IEnumerable<ReportingProjectDalBase.ReportingTaskTimephasedData3UdtRecord> latestVersionRecords)
	{
		return latestVersionRecords.Select((ReportingProjectDalBase.ReportingTaskTimephasedData3UdtRecord record) => new ReportingProjectDalBase.ReportingTaskTimephasedData2UdtRecord
		{
			ProjectUID = record.ProjectUID,
			TaskUID = record.TaskUID,
			TimeByDay = record.TimeByDay,
			TaskActualFixedCost = record.TaskActualFixedCost,
			TaskFixedCost = record.TaskFixedCost,
			TaskHasFixedCostChanges = record.TaskHasFixedCostChanges,
			TaskActualCost = record.TaskActualCost,
			TaskActualWork = record.TaskActualWork,
			TaskBudgetCost = record.TaskBudgetCost,
			TaskBudgetWork = record.TaskBudgetWork,
			TaskResourcePlanWork = record.TaskResourcePlanWork,
			TaskCost = record.TaskCost,
			TaskWork = record.TaskWork,
			TaskOvertimeWork = record.TaskOvertimeWork
		});
	}

	protected override void FillUdtRecordFromRow(DataRow timephasedDataRow, ref ReportingProjectDalBase.ReportingTaskTimephasedData3UdtRecord record)
	{
		ReportingTaskCoreTimephasedDataSet.TaskTimephasedDataRow taskTimephasedDataRow = (ReportingTaskCoreTimephasedDataSet.TaskTimephasedDataRow)timephasedDataRow;
		record.TaskUID = taskTimephasedDataRow.TaskUID;
		record.TimeByDay = taskTimephasedDataRow.TimeByDay;
		record.ProjectUID = taskTimephasedDataRow.ProjectUID;
		record.TaskHasFixedCostChanges = _tasksWithFixedCost != null && _tasksWithFixedCost.Contains(record.TaskUID);
		record.TaskFixedCost = taskTimephasedDataRow.TaskFixedCost;
		record.TaskActualFixedCost = taskTimephasedDataRow.TaskActualFixedCost;
		record.TaskModifiedDate = DateTime.UtcNow;
		record.FiscalPeriodUID = taskTimephasedDataRow.FiscalPeriodUID;
		_cache.SetValues(taskTimephasedDataRow.TaskUID, taskTimephasedDataRow.TimeByDay, ref record);
	}
}
