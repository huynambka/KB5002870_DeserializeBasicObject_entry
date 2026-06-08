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

internal sealed class AssignmentBaselinesTimephasedDataSync : ContourBasedTimephasedDataSync<ReportingProjectDalBase.ReportingAssignmentBaselineTimephasedData2UdtRecord, BaselineEntity>
{
	protected override string SyncPhaseName => "AssignmentTimephasedBaselineData";

	protected override string StatsText => "TimephasedAssignmentBaselineDataRows";

	protected override bool HasNewTimephasedDataForSync => _nonTimephasedProjectData.m_assignmentGuidListForTimephasedBaselineDataChanges != null;

	protected override DataTable EntitiesWithTimephasedDataTable => _nonTimephasedProjectData.m_assignmentGuidListForTimephasedBaselineDataChanges.AssignmentBaselineDataset;

	public AssignmentBaselinesTimephasedDataSync(Guid projectUid, ReportingProjectData nonTimephasedData, ReportingData timephasedDataSerializer, ReportingProjectDal dal, IPlatformContext context, Action<string, int> logStatsDelegate)
		: base(projectUid, nonTimephasedData, timephasedDataSerializer, dal, context, logStatsDelegate)
	{
	}

	protected override BaselineEntity GetEntityIdInfo(DataRow entityRow)
	{
		ReportingBaselineAssignmentUidListDataSet.AssignmentBaselineDatasetRow assignmentBaselineDatasetRow = (ReportingBaselineAssignmentUidListDataSet.AssignmentBaselineDatasetRow)entityRow;
		return new BaselineEntity(assignmentBaselineDatasetRow.AssignmentUID, assignmentBaselineDatasetRow.BaselineNumber);
	}

	protected override DataTable GetTimephasedDataForEntities(IEnumerable<BaselineEntity> entities, int interval, out int index)
	{
		_error.SendTraceTag(2488067u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Processing AssignmentTimephasedBaselineData"));
		return _timephasedDataSerializer.GetAssignmentCoreBaselineTimephasedDataSetPaged(entities.ToArray(), interval, out index).AssignmentTimephasedBaselineData;
	}

	protected override void WriteTimephasedDataRecords(IEnumerable<ReportingProjectDalBase.ReportingAssignmentBaselineTimephasedData2UdtRecord> recordsToWrite)
	{
		if (!_timephasedDataSerializer.ReportingTPRollupFeatureEnabled)
		{
			_dal.InsertAssignmentBaselinesTimephasedData2_Obsolete(ConvertRecords(recordsToWrite));
		}
		else
		{
			_dal.InsertAssignmentBaselinesTimephasedData(recordsToWrite);
		}
	}

	private IEnumerable<ReportingProjectDalBase.ReportingAssignmentBaselineTimephasedDataUdtRecord> ConvertRecords(IEnumerable<ReportingProjectDalBase.ReportingAssignmentBaselineTimephasedData2UdtRecord> latestVersionRecords)
	{
		return latestVersionRecords.Select((ReportingProjectDalBase.ReportingAssignmentBaselineTimephasedData2UdtRecord record) => new ReportingProjectDalBase.ReportingAssignmentBaselineTimephasedDataUdtRecord
		{
			ProjectUID = record.ProjectUID,
			TaskUID = record.TaskUID,
			TimeByDay = record.TimeByDay,
			AssignmentUID = record.AssignmentUID,
			AssignmentBaselineCost = record.AssignmentBaselineCost,
			AssignmentBaselineMaterialWork = record.AssignmentBaselineMaterialWork,
			AssignmentBaselineWork = record.AssignmentBaselineWork,
			BaselineNumber = record.BaselineNumber
		});
	}

	protected override void FillUdtRecordFromRow(DataRow timephasedDataRow, ref ReportingProjectDalBase.ReportingAssignmentBaselineTimephasedData2UdtRecord record)
	{
		ReportingAssignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineDataRow assignmentTimephasedBaselineDataRow = (ReportingAssignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineDataRow)timephasedDataRow;
		record.AssignmentUID = assignmentTimephasedBaselineDataRow.AssignmentUID;
		record.TimeByDay = assignmentTimephasedBaselineDataRow.TimeByDay;
		record.ProjectUID = assignmentTimephasedBaselineDataRow.ProjectUID;
		record.TaskUID = assignmentTimephasedBaselineDataRow.TaskUID;
		record.BaselineNumber = assignmentTimephasedBaselineDataRow.BaselineNumber;
		record.AssignmentBaselineCost = assignmentTimephasedBaselineDataRow.AssignmentBaselineCost;
		record.AssignmentBaselineWork = assignmentTimephasedBaselineDataRow.AssignmentBaselineWork;
		record.AssignmentBaselineMaterialWork = assignmentTimephasedBaselineDataRow.AssignmentBaselineMaterialWork;
		record.AssignmentBaselineModifiedDate = DateTime.UtcNow;
		record.FiscalPeriodUID = assignmentTimephasedBaselineDataRow.FiscalPeriodUID;
	}
}
