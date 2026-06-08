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

internal sealed class AssignmentsTimephasedDataSync : ContourBasedTimephasedDataSync<ReportingProjectDalBase.ReportingAssignmentTimephasedData2UdtRecord, Guid>
{
	private TaskByDayCache TaskByDayLeafs;

	protected override string SyncPhaseName => "TimephasedAssignmentData";

	protected override string StatsText => "TimephasedAssignmentDataRows";

	protected override bool HasNewTimephasedDataForSync => _nonTimephasedProjectData.m_assignmentGuidListForTimephasedDataChanges != null;

	protected override DataTable EntitiesWithTimephasedDataTable => _nonTimephasedProjectData.m_assignmentGuidListForTimephasedDataChanges.AssignmentUidList;

	public AssignmentsTimephasedDataSync(Guid projectUid, ReportingProjectData nonTimephasedData, ReportingData timephasedDataSerializer, ReportingProjectDal dal, IPlatformContext context, Action<string, int> logStatsDelegate, ref TaskByDayCache taskByDayLeafs)
		: base(projectUid, nonTimephasedData, timephasedDataSerializer, dal, context, logStatsDelegate)
	{
		TaskByDayLeafs = taskByDayLeafs;
	}

	protected override Guid GetEntityIdInfo(DataRow row)
	{
		return ((ReportingAssignmentListDataSet.AssignmentUidListRow)row).AssignmentUID;
	}

	protected override DataTable GetTimephasedDataForEntities(IEnumerable<Guid> entities, int interval, out int index)
	{
		_error.SendTraceTag(2488070u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Processing AssignmentTimephasedData"));
		return _timephasedDataSerializer.GetAssignmentCoreTimephasedDataSetPaged(entities.ToArray(), interval, out index).AssignmentTimephasedData;
	}

	protected override void WriteTimephasedDataRecords(IEnumerable<ReportingProjectDalBase.ReportingAssignmentTimephasedData2UdtRecord> recordsToWrite)
	{
		if (!_timephasedDataSerializer.ReportingTPRollupFeatureEnabled)
		{
			_dal.InsertAssignmentsTimephasedData2_Obsolete(ConvertRecords(recordsToWrite));
		}
		else
		{
			_dal.InsertAssignmentsTimephasedData(recordsToWrite);
		}
		foreach (ReportingProjectDalBase.ReportingAssignmentTimephasedData2UdtRecord item in recordsToWrite)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.VerboseEx))
			{
				_error.SendTraceTag(20252677u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.VerboseEx, "Adding values of assignment {0} to task {1}", item.AssignmentUID, item.TaskUID);
			}
			TaskByDayLeafs.AddAssignment(item.TaskUID, item.TimeByDay, item.AssignmentUID, taskActualCost: item.AssignmentActualCost.HasValue ? item.AssignmentActualCost.Value : 0m, taskActualWork: item.AssignmentActualWork.HasValue ? item.AssignmentActualWork.Value : 0m, taskCost: item.AssignmentCost.HasValue ? item.AssignmentCost.Value : 0m, taskWork: item.AssignmentWork.HasValue ? item.AssignmentWork.Value : 0m, taskOvertimeWork: item.AssignmentOvertimeWork.HasValue ? item.AssignmentOvertimeWork.Value : 0m);
		}
	}

	private IEnumerable<ReportingProjectDalBase.ReportingAssignmentTimephasedDataUdtRecord> ConvertRecords(IEnumerable<ReportingProjectDalBase.ReportingAssignmentTimephasedData2UdtRecord> latestVersionRecords)
	{
		return latestVersionRecords.Select((ReportingProjectDalBase.ReportingAssignmentTimephasedData2UdtRecord record) => new ReportingProjectDalBase.ReportingAssignmentTimephasedDataUdtRecord
		{
			ProjectUID = record.ProjectUID,
			TaskUID = record.TaskUID,
			TimeByDay = record.TimeByDay,
			AssignmentUID = record.AssignmentUID,
			AssignmentActualCost = record.AssignmentActualCost,
			AssignmentActualWork = record.AssignmentActualWork,
			AssignmentActualOvertimeCost = record.AssignmentActualOvertimeCost,
			AssignmentActualOvertimeWork = record.AssignmentActualOvertimeWork,
			AssignmentCost = record.AssignmentCost,
			AssignmentWork = record.AssignmentWork,
			AssignmentMaterialActualWork = record.AssignmentMaterialActualWork,
			AssignmentMaterialWork = record.AssignmentMaterialWork,
			AssignmentOvertimeCost = record.AssignmentOvertimeCost,
			AssignmentOvertimeWork = record.AssignmentOvertimeWork
		});
	}

	protected override void FillUdtRecordFromRow(DataRow timephasedDataRow, ref ReportingProjectDalBase.ReportingAssignmentTimephasedData2UdtRecord record)
	{
		ReportingAssignmentCoreTimephasedDataSet.AssignmentTimephasedDataRow assignmentTimephasedDataRow = (ReportingAssignmentCoreTimephasedDataSet.AssignmentTimephasedDataRow)timephasedDataRow;
		record.AssignmentUID = assignmentTimephasedDataRow.AssignmentUID;
		record.TimeByDay = assignmentTimephasedDataRow.TimeByDay;
		record.ProjectUID = assignmentTimephasedDataRow.ProjectUID;
		record.TaskUID = assignmentTimephasedDataRow.TaskUID;
		record.AssignmentCost = (assignmentTimephasedDataRow.IsAssignmentCostNull() ? ((decimal?)null) : new decimal?(assignmentTimephasedDataRow.AssignmentCost));
		record.AssignmentOvertimeCost = (assignmentTimephasedDataRow.IsAssignmentOvertimeCostNull() ? ((decimal?)null) : new decimal?(assignmentTimephasedDataRow.AssignmentOvertimeCost));
		record.AssignmentActualCost = (assignmentTimephasedDataRow.IsAssignmentActualCostNull() ? ((decimal?)null) : new decimal?(assignmentTimephasedDataRow.AssignmentActualCost));
		record.AssignmentActualOvertimeCost = (assignmentTimephasedDataRow.IsAssignmentActualOvertimeCostNull() ? ((decimal?)null) : new decimal?(assignmentTimephasedDataRow.AssignmentActualOvertimeCost));
		record.AssignmentWork = (assignmentTimephasedDataRow.IsAssignmentWorkNull() ? ((decimal?)null) : new decimal?(assignmentTimephasedDataRow.AssignmentWork));
		record.AssignmentOvertimeWork = (assignmentTimephasedDataRow.IsAssignmentOvertimeWorkNull() ? ((decimal?)null) : new decimal?(assignmentTimephasedDataRow.AssignmentOvertimeWork));
		record.AssignmentActualWork = (assignmentTimephasedDataRow.IsAssignmentActualWorkNull() ? ((decimal?)null) : new decimal?(assignmentTimephasedDataRow.AssignmentActualWork));
		record.AssignmentActualOvertimeWork = (assignmentTimephasedDataRow.IsAssignmentActualOvertimeWorkNull() ? ((decimal?)null) : new decimal?(assignmentTimephasedDataRow.AssignmentActualOvertimeWork));
		record.AssignmentMaterialWork = (assignmentTimephasedDataRow.IsAssignmentMaterialWorkNull() ? ((decimal?)null) : new decimal?(assignmentTimephasedDataRow.AssignmentMaterialWork));
		record.AssignmentMaterialActualWork = (assignmentTimephasedDataRow.IsAssignmentMaterialActualWorkNull() ? ((decimal?)null) : new decimal?(assignmentTimephasedDataRow.AssignmentMaterialActualWork));
		record.AssignmentModifiedDate = DateTime.UtcNow;
		record.FiscalPeriodUID = assignmentTimephasedDataRow.FiscalPeriodUID;
	}
}
