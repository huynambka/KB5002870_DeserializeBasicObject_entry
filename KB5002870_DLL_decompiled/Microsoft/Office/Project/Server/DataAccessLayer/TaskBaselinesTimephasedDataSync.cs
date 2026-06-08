using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.DataEdit.Reporting;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal sealed class TaskBaselinesTimephasedDataSync : ContourBasedTimephasedDataSync<ReportingProjectDalBase.ReportingTaskBaselineTimephasedData2UdtRecord, BaselineEntity>
{
	private readonly Dictionary<Guid, HashSet<int>> _taskBaselinesWithFixedCost;

	protected override string SyncPhaseName => "TaskTimephasedBaselineData";

	protected override string StatsText => "TimephasedTaskBaselineDataRows";

	protected override bool HasNewTimephasedDataForSync => _nonTimephasedProjectData.m_taskGuidListForTimephasedBaselineDataChanges != null;

	protected override DataTable EntitiesWithTimephasedDataTable => _nonTimephasedProjectData.m_taskGuidListForTimephasedBaselineDataChanges.TaskBaselineDataset;

	public TaskBaselinesTimephasedDataSync(Guid projectUid, ReportingProjectData nonTimephasedData, Dictionary<Guid, HashSet<int>> tasksWithFixedCost, ReportingData timephasedDataSerializer, ReportingProjectDal dal, IPlatformContext context, Action<string, int> logStatsDelegate)
		: base(projectUid, nonTimephasedData, timephasedDataSerializer, dal, context, logStatsDelegate)
	{
		_taskBaselinesWithFixedCost = tasksWithFixedCost;
	}

	protected override BaselineEntity GetEntityIdInfo(DataRow entityRow)
	{
		ReportingBaselineTaskUidListDataSet.TaskBaselineDatasetRow taskBaselineDatasetRow = (ReportingBaselineTaskUidListDataSet.TaskBaselineDatasetRow)entityRow;
		return new BaselineEntity(taskBaselineDatasetRow.TaskUID, taskBaselineDatasetRow.BaselineNumber);
	}

	protected override DataTable GetTimephasedDataForEntities(IEnumerable<BaselineEntity> entities, int interval, out int index)
	{
		_error.SendTraceTag(2488074u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Processing TaskTimephasedBaselineData"));
		return _timephasedDataSerializer.GetTaskBaselineCoreTimephasedDataSetPaged(entities.ToArray(), interval, out index).TaskTimephasedBaselineData;
	}

	protected override void WriteTimephasedDataRecords(IEnumerable<ReportingProjectDalBase.ReportingTaskBaselineTimephasedData2UdtRecord> recordsToWrite)
	{
		if (!_timephasedDataSerializer.ReportingTPRollupFeatureEnabled)
		{
			_dal.InsertTaskBaselinesTimephasedData2_Obsolete(ConvertRecords(recordsToWrite));
		}
		else
		{
			_dal.InsertTaskBaselinesTimephasedData(recordsToWrite);
		}
	}

	private IEnumerable<ReportingProjectDalBase.ReportingTaskBaselineTimephasedDataUdtRecord> ConvertRecords(IEnumerable<ReportingProjectDalBase.ReportingTaskBaselineTimephasedData2UdtRecord> latestVersionRecords)
	{
		return latestVersionRecords.Select((ReportingProjectDalBase.ReportingTaskBaselineTimephasedData2UdtRecord record) => new ReportingProjectDalBase.ReportingTaskBaselineTimephasedDataUdtRecord
		{
			ProjectUID = record.ProjectUID,
			TaskUID = record.TaskUID,
			TimeByDay = record.TimeByDay,
			BaselineNumber = record.BaselineNumber,
			TaskHasFixedCostChanges = record.TaskHasFixedCostChanges,
			TaskBaselineCost = record.TaskBaselineCost,
			TaskBaselineFixedCost = record.TaskBaselineFixedCost,
			TaskBaselineWork = record.TaskBaselineWork
		});
	}

	protected override void FillUdtRecordFromRow(DataRow timephasedDataRow, ref ReportingProjectDalBase.ReportingTaskBaselineTimephasedData2UdtRecord record)
	{
		ReportingTaskCoreBaselineTimephasedDataSet.TaskTimephasedBaselineDataRow taskTimephasedBaselineDataRow = (ReportingTaskCoreBaselineTimephasedDataSet.TaskTimephasedBaselineDataRow)timephasedDataRow;
		record.ProjectUID = taskTimephasedBaselineDataRow.ProjectUID;
		record.TaskUID = taskTimephasedBaselineDataRow.TaskUID;
		record.TimeByDay = taskTimephasedBaselineDataRow.TimeByDay;
		record.BaselineNumber = taskTimephasedBaselineDataRow.BaselineNumber;
		record.TaskHasFixedCostChanges = _taskBaselinesWithFixedCost != null && _taskBaselinesWithFixedCost.ContainsKey(record.TaskUID) && _taskBaselinesWithFixedCost[record.TaskUID].Contains(record.BaselineNumber);
		record.TaskBaselineCost = taskTimephasedBaselineDataRow.TaskBaselineCost;
		record.TaskBaselineFixedCost = taskTimephasedBaselineDataRow.TaskBaselineFixedCost;
		record.TaskBaselineWork = taskTimephasedBaselineDataRow.TaskBaselineWork;
		record.TaskBaselineModifiedDate = DateTime.UtcNow;
		record.FiscalPeriodUID = taskTimephasedBaselineDataRow.FiscalPeriodUID;
	}
}
