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

internal sealed class AssignmentBudgetBaselinesTimephasedDataSync : ContourBasedTimephasedDataSync<ReportingProjectDalBase.ReportingAssignmentBudgetBaselineTimephasedData2UdtRecord, BaselineEntity>
{
	protected override string SyncPhaseName => "AssignmentTimephasedBudgetBaselineData";

	protected override string StatsText => "TimephasedAssignmentBudgetBaselineDataRows";

	protected override DataTable EntitiesWithTimephasedDataTable => _nonTimephasedProjectData.m_changedAssignmentBudgetBaselineData.AssignmentCoreBudgetBaselineData;

	protected override bool HasNewTimephasedDataForSync => _nonTimephasedProjectData.m_changedAssignmentBudgetBaselineData != null;

	public AssignmentBudgetBaselinesTimephasedDataSync(Guid projectUid, ReportingProjectData nonTimephasedData, ReportingData timephasedDataSerializer, ReportingProjectDal dal, IPlatformContext context, Action<string, int> logStatsDelegate)
		: base(projectUid, nonTimephasedData, timephasedDataSerializer, dal, context, logStatsDelegate)
	{
	}

	protected override BaselineEntity GetEntityIdInfo(DataRow entityRow)
	{
		ReportingAssignmentCoreBudgetBaselineDataSet.AssignmentCoreBudgetBaselineDataRow assignmentCoreBudgetBaselineDataRow = (ReportingAssignmentCoreBudgetBaselineDataSet.AssignmentCoreBudgetBaselineDataRow)entityRow;
		return new BaselineEntity(assignmentCoreBudgetBaselineDataRow.AssignmentUID, assignmentCoreBudgetBaselineDataRow.BaselineNumber);
	}

	protected override DataTable GetTimephasedDataForEntities(IEnumerable<BaselineEntity> entities, int interval, out int index)
	{
		_error.SendTraceTag(2488068u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Processing AssignmentBudgetTimephasedBaselineData"));
		return _timephasedDataSerializer.GetAssignmentBudgetBaselineTimephasedDataSetPaged(entities.ToArray(), interval, out index).AssignmentTimephasedBaselineData;
	}

	protected override void WriteTimephasedDataRecords(IEnumerable<ReportingProjectDalBase.ReportingAssignmentBudgetBaselineTimephasedData2UdtRecord> recordsToWrite)
	{
		if (!_timephasedDataSerializer.ReportingTPRollupFeatureEnabled)
		{
			_dal.InsertAssignmentBudgetBaselinesTimephasedData2_Obsolete(ConvertRecords(recordsToWrite));
		}
		else
		{
			_dal.InsertAssignmentBudgetBaselinesTimephasedData(recordsToWrite);
		}
	}

	private IEnumerable<ReportingProjectDalBase.ReportingAssignmentBudgetBaselineTimephasedDataUdtRecord> ConvertRecords(IEnumerable<ReportingProjectDalBase.ReportingAssignmentBudgetBaselineTimephasedData2UdtRecord> latestVersionRecords)
	{
		return latestVersionRecords.Select((ReportingProjectDalBase.ReportingAssignmentBudgetBaselineTimephasedData2UdtRecord record) => new ReportingProjectDalBase.ReportingAssignmentBudgetBaselineTimephasedDataUdtRecord
		{
			ProjectUID = record.ProjectUID,
			TaskUID = record.TaskUID,
			TimeByDay = record.TimeByDay,
			AssignmentUID = record.AssignmentUID,
			BaselineNumber = record.BaselineNumber,
			AssignmentBaselineBudgetCost = record.AssignmentBaselineBudgetCost,
			AssignmentBaselineBudgetMaterialWork = record.AssignmentBaselineBudgetMaterialWork,
			AssignmentBaselineBudgetWork = record.AssignmentBaselineBudgetWork
		});
	}

	protected override void FillUdtRecordFromRow(DataRow timephasedDataRow, ref ReportingProjectDalBase.ReportingAssignmentBudgetBaselineTimephasedData2UdtRecord record)
	{
		ReportingAssignmentBudgetBaselineTimephasedDataSet.AssignmentTimephasedBaselineDataRow assignmentTimephasedBaselineDataRow = (ReportingAssignmentBudgetBaselineTimephasedDataSet.AssignmentTimephasedBaselineDataRow)timephasedDataRow;
		record.AssignmentUID = assignmentTimephasedBaselineDataRow.AssignmentUID;
		record.TimeByDay = assignmentTimephasedBaselineDataRow.TimeByDay;
		record.ProjectUID = assignmentTimephasedBaselineDataRow.ProjectUID;
		record.TaskUID = assignmentTimephasedBaselineDataRow.TaskUID;
		record.BaselineNumber = assignmentTimephasedBaselineDataRow.BaselineNumber;
		record.AssignmentBaselineBudgetCost = assignmentTimephasedBaselineDataRow.AssignmentBaselineBudgetCost;
		record.AssignmentBaselineBudgetWork = assignmentTimephasedBaselineDataRow.AssignmentBaselineBudgetWork;
		record.AssignmentBaselineBudgetMaterialWork = assignmentTimephasedBaselineDataRow.AssignmentBaselineBudgetMaterialWork;
		record.AssignmentBaselineBudgetModifiedDate = DateTime.UtcNow;
		record.FiscalPeriodUID = assignmentTimephasedBaselineDataRow.FiscalPeriodUID;
	}
}
