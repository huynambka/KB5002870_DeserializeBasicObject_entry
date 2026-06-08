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

internal sealed class TaskBudgetBaselinesTimephasedDataSync : ContourBasedTimephasedDataSync<ReportingProjectDalBase.ReportingTaskBudgetBaselineTimephasedData2UdtRecord, BaselineEntity>
{
	protected override string SyncPhaseName => "TaskTimephasedBudgetBaselineData";

	protected override string StatsText => "TimephasedTaskBudgetBaselineDataRows";

	protected override bool HasNewTimephasedDataForSync => _nonTimephasedProjectData.m_changedTaskBudgetBaselineData != null;

	protected override DataTable EntitiesWithTimephasedDataTable => _nonTimephasedProjectData.m_changedTaskBudgetBaselineData.TaskBaselineData;

	public TaskBudgetBaselinesTimephasedDataSync(Guid projectUid, ReportingProjectData nonTimephasedData, ReportingData timephasedDataSerializer, ReportingProjectDal dal, IPlatformContext context, Action<string, int> logStatsDelegate)
		: base(projectUid, nonTimephasedData, timephasedDataSerializer, dal, context, logStatsDelegate)
	{
	}

	protected override BaselineEntity GetEntityIdInfo(DataRow entityRow)
	{
		ReportingTaskBudgetBaselineDataSet.TaskBaselineDataRow taskBaselineDataRow = (ReportingTaskBudgetBaselineDataSet.TaskBaselineDataRow)entityRow;
		return new BaselineEntity(taskBaselineDataRow.TaskUID, taskBaselineDataRow.BaselineNumber);
	}

	protected override DataTable GetTimephasedDataForEntities(IEnumerable<BaselineEntity> entities, int interval, out int index)
	{
		_error.SendTraceTag(2488075u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Processing TaskBudgetTimephasedBaselineData"));
		return _timephasedDataSerializer.GetTaskBudgetBaselineTimephasedDataSetPaged(entities.ToArray(), interval, out index).TaskTimephasedBaselineData;
	}

	protected override void WriteTimephasedDataRecords(IEnumerable<ReportingProjectDalBase.ReportingTaskBudgetBaselineTimephasedData2UdtRecord> recordsToWrite)
	{
		if (!_timephasedDataSerializer.ReportingTPRollupFeatureEnabled)
		{
			_dal.InsertTaskBudgetBaselinesTimephasedData2_Obsolete(ConvertRecords(recordsToWrite));
		}
		else
		{
			_dal.InsertTaskBudgetBaselinesTimephasedData(recordsToWrite);
		}
	}

	private IEnumerable<ReportingProjectDalBase.ReportingTaskBudgetBaselineTimephasedDataUdtRecord> ConvertRecords(IEnumerable<ReportingProjectDalBase.ReportingTaskBudgetBaselineTimephasedData2UdtRecord> latestVersionRecords)
	{
		return latestVersionRecords.Select((ReportingProjectDalBase.ReportingTaskBudgetBaselineTimephasedData2UdtRecord record) => new ReportingProjectDalBase.ReportingTaskBudgetBaselineTimephasedDataUdtRecord
		{
			ProjectUID = record.ProjectUID,
			TaskUID = record.TaskUID,
			TimeByDay = record.TimeByDay,
			BaselineNumber = record.BaselineNumber,
			TaskBaselineBudgetCost = record.TaskBaselineBudgetCost,
			TaskBaselineBudgetWork = record.TaskBaselineBudgetWork
		});
	}

	protected override void FillUdtRecordFromRow(DataRow timephasedDataRow, ref ReportingProjectDalBase.ReportingTaskBudgetBaselineTimephasedData2UdtRecord record)
	{
		ReportingTaskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineDataRow taskTimephasedBaselineDataRow = (ReportingTaskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineDataRow)timephasedDataRow;
		record.ProjectUID = taskTimephasedBaselineDataRow.ProjectUID;
		record.TaskUID = taskTimephasedBaselineDataRow.TaskUID;
		record.TimeByDay = taskTimephasedBaselineDataRow.TimeByDay;
		record.BaselineNumber = taskTimephasedBaselineDataRow.BaselineNumber;
		record.TaskBaselineBudgetCost = taskTimephasedBaselineDataRow.TaskBaselineBudgetCost;
		record.TaskBaselineBudgetWork = taskTimephasedBaselineDataRow.TaskBaselineBudgetWork;
		record.TaskBaselineBudgetModifiedDate = DateTime.UtcNow;
		record.FiscalPeriodUID = taskTimephasedBaselineDataRow.FiscalPeriodUID;
	}
}
