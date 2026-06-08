using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class ReportingProjectDalBase : DAL.SubDal
{
	protected class ReportingTaskInfoUdtRecord
	{
		internal Guid TaskUID;

		internal string TaskName;

		internal Guid? TaskParentUID;

		internal Guid ProjectUID;

		internal short? TaskOutlineLevel;

		internal bool? TaskIsProjectSummary;

		internal bool? TaskIsOverallocated;

		internal bool? TaskIsMilestone;

		internal bool? TaskIsCritical;

		internal bool? TaskIsSummary;

		internal decimal? TaskFixedCost;

		internal decimal? TaskActualFixedCost;

		internal decimal? TaskCost;

		internal decimal? TaskOvertimeCost;

		internal decimal? TaskActualCost;

		internal decimal? TaskActualOvertimeCost;

		internal decimal? TaskWork;

		internal decimal? TaskOvertimeWork;

		internal decimal? TaskActualWork;

		internal decimal? TaskActualOvertimeWork;

		internal decimal? TaskDurationVariance;

		internal decimal? TaskStartVariance;

		internal decimal? TaskFinishVariance;

		internal decimal? TaskTotalSlack;

		internal decimal? TaskFreeSlack;

		internal decimal? TaskDuration;

		internal string TaskDurationString;

		internal decimal? TaskActualDuration;

		internal DateTime? TaskStartDate;

		internal string TaskStartDateString;

		internal DateTime? TaskFinishDate;

		internal string TaskFinishDateString;

		internal DateTime? TaskDeliverableStartDate;

		internal DateTime? TaskDeliverableFinishDate;

		internal DateTime? TaskActualStartDate;

		internal DateTime? TaskActualFinishDate;

		internal short? TaskPercentCompleted;

		internal short? TaskPercentWorkCompleted;

		internal short? TaskPhysicalPercentCompleted;

		internal decimal? TaskACWP;

		internal decimal? TaskBCWP;

		internal decimal? TaskBCWS;

		internal decimal? TaskLevelingDelay;

		internal short? TaskPriority;

		internal decimal? TaskSPI;

		internal decimal? TaskTCPI;

		internal decimal? TaskVAC;

		internal DateTime? TaskDeadline;

		internal bool TaskDurationIsEstimated;

		internal decimal? TaskEAC;

		internal bool TaskIsEffortDriven;

		internal bool TaskIsExternal;

		internal bool TaskIsRecurring;

		internal decimal? TaskCostVariance;

		internal decimal? TaskCV;

		internal decimal? TaskCPI;

		internal DateTime? TaskEarlyFinish;

		internal DateTime? TaskEarlyStart;

		internal DateTime? TaskLateFinish;

		internal DateTime? TaskLateStart;

		internal decimal? TaskSV;

		internal decimal? TaskWorkVariance;

		internal bool TaskIgnoresResourceCalendar;

		internal int TaskClientUniqueId;

		internal bool TaskIsMarked;

		internal bool TaskIsActive;

		internal bool TaskIsManuallyScheduled;

		internal int TaskCreatedRevisionCounter;

		internal int TaskModifiedRevisionCounter;

		internal DateTime TaskCreatedDate;

		internal DateTime TaskModifiedDate;

		internal string TaskHyperLinkFriendlyName;

		internal string TaskHyperLinkAddress;

		internal string TaskHyperLinkSubAddress;

		internal Guid TaskStatusManagerUID;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ReportingTaskInfoUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("TaskUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TaskName", SqlDbType.NVarChar, 255L), new SqlMetaData("TaskParentUID", SqlDbType.UniqueIdentifier), new SqlMetaData("ProjectUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TaskOutlineLevel", SqlDbType.SmallInt), new SqlMetaData("TaskIsProjectSummary", SqlDbType.Bit), new SqlMetaData("TaskIsOverallocated", SqlDbType.Bit), new SqlMetaData("TaskIsMilestone", SqlDbType.Bit), new SqlMetaData("TaskIsCritical", SqlDbType.Bit), new SqlMetaData("TaskIsSummary", SqlDbType.Bit), new SqlMetaData("TaskFixedCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskActualFixedCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskOvertimeCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskActualCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskActualOvertimeCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskOvertimeWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskActualWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskActualOvertimeWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskDurationVariance", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskStartVariance", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskFinishVariance", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskTotalSlack", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskFreeSlack", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskDuration", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskDurationString", SqlDbType.NVarChar, 255L), new SqlMetaData("TaskActualDuration", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskStartDate", SqlDbType.DateTime), new SqlMetaData("TaskStartDateString", SqlDbType.NVarChar, 255L), new SqlMetaData("TaskFinishDate", SqlDbType.DateTime), new SqlMetaData("TaskFinishDateString", SqlDbType.NVarChar, 255L), new SqlMetaData("TaskDeliverableStartDate", SqlDbType.DateTime), new SqlMetaData("TaskDeliverableFinishDate", SqlDbType.DateTime), new SqlMetaData("TaskActualStartDate", SqlDbType.DateTime), new SqlMetaData("TaskActualFinishDate", SqlDbType.DateTime), new SqlMetaData("TaskPercentCompleted", SqlDbType.SmallInt), new SqlMetaData("TaskPercentWorkCompleted", SqlDbType.SmallInt), new SqlMetaData("TaskPhysicalPercentCompleted", SqlDbType.SmallInt), new SqlMetaData("TaskACWP", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskBCWP", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskBCWS", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskLevelingDelay", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskPriority", SqlDbType.SmallInt), new SqlMetaData("TaskSPI", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskTCPI", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskVAC", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskDeadline", SqlDbType.DateTime), new SqlMetaData("TaskDurationIsEstimated", SqlDbType.Bit), new SqlMetaData("TaskEAC", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskIsEffortDriven", SqlDbType.Bit), new SqlMetaData("TaskIsExternal", SqlDbType.Bit), new SqlMetaData("TaskIsRecurring", SqlDbType.Bit), new SqlMetaData("TaskCostVariance", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskCV", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskCPI", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskEarlyFinish", SqlDbType.DateTime), new SqlMetaData("TaskEarlyStart", SqlDbType.DateTime), new SqlMetaData("TaskLateFinish", SqlDbType.DateTime), new SqlMetaData("TaskLateStart", SqlDbType.DateTime), new SqlMetaData("TaskSV", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskWorkVariance", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskIgnoresResourceCalendar", SqlDbType.Bit), new SqlMetaData("TaskClientUniqueId", SqlDbType.Int), new SqlMetaData("TaskIsMarked", SqlDbType.Bit), new SqlMetaData("TaskIsActive", SqlDbType.Bit), new SqlMetaData("TaskIsManuallyScheduled", SqlDbType.Bit), new SqlMetaData("TaskCreatedRevisionCounter", SqlDbType.Int), new SqlMetaData("TaskModifiedRevisionCounter", SqlDbType.Int), new SqlMetaData("TaskCreatedDate", SqlDbType.DateTime), new SqlMetaData("TaskModifiedDate", SqlDbType.DateTime), new SqlMetaData("TaskHyperLinkFriendlyName", SqlDbType.NVarChar, 255L), new SqlMetaData("TaskHyperLinkAddress", SqlDbType.NVarChar, 255L), new SqlMetaData("TaskHyperLinkSubAddress", SqlDbType.NVarChar, 255L), new SqlMetaData("TaskStatusManagerUID", SqlDbType.UniqueIdentifier));
			foreach (ReportingTaskInfoUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.TaskUID, udtRecord.TaskName, udtRecord.TaskParentUID, udtRecord.ProjectUID, udtRecord.TaskOutlineLevel, udtRecord.TaskIsProjectSummary, udtRecord.TaskIsOverallocated, udtRecord.TaskIsMilestone, udtRecord.TaskIsCritical, udtRecord.TaskIsSummary, udtRecord.TaskFixedCost, udtRecord.TaskActualFixedCost, udtRecord.TaskCost, udtRecord.TaskOvertimeCost, udtRecord.TaskActualCost, udtRecord.TaskActualOvertimeCost, udtRecord.TaskWork, udtRecord.TaskOvertimeWork, udtRecord.TaskActualWork, udtRecord.TaskActualOvertimeWork, udtRecord.TaskDurationVariance, udtRecord.TaskStartVariance, udtRecord.TaskFinishVariance, udtRecord.TaskTotalSlack, udtRecord.TaskFreeSlack, udtRecord.TaskDuration, udtRecord.TaskDurationString, udtRecord.TaskActualDuration, udtRecord.TaskStartDate, udtRecord.TaskStartDateString, udtRecord.TaskFinishDate, udtRecord.TaskFinishDateString, udtRecord.TaskDeliverableStartDate, udtRecord.TaskDeliverableFinishDate, udtRecord.TaskActualStartDate, udtRecord.TaskActualFinishDate, udtRecord.TaskPercentCompleted, udtRecord.TaskPercentWorkCompleted, udtRecord.TaskPhysicalPercentCompleted, udtRecord.TaskACWP, udtRecord.TaskBCWP, udtRecord.TaskBCWS, udtRecord.TaskLevelingDelay, udtRecord.TaskPriority, udtRecord.TaskSPI, udtRecord.TaskTCPI, udtRecord.TaskVAC, udtRecord.TaskDeadline, udtRecord.TaskDurationIsEstimated, udtRecord.TaskEAC, udtRecord.TaskIsEffortDriven, udtRecord.TaskIsExternal, udtRecord.TaskIsRecurring, udtRecord.TaskCostVariance, udtRecord.TaskCV, udtRecord.TaskCPI, udtRecord.TaskEarlyFinish, udtRecord.TaskEarlyStart, udtRecord.TaskLateFinish, udtRecord.TaskLateStart, udtRecord.TaskSV, udtRecord.TaskWorkVariance, udtRecord.TaskIgnoresResourceCalendar, udtRecord.TaskClientUniqueId, udtRecord.TaskIsMarked, udtRecord.TaskIsActive, udtRecord.TaskIsManuallyScheduled, udtRecord.TaskCreatedRevisionCounter, udtRecord.TaskModifiedRevisionCounter, udtRecord.TaskCreatedDate, udtRecord.TaskModifiedDate, udtRecord.TaskHyperLinkFriendlyName, udtRecord.TaskHyperLinkAddress, udtRecord.TaskHyperLinkSubAddress, udtRecord.TaskStatusManagerUID);
				yield return sqlRecord;
			}
		}
	}

	public class ReportingTaskTimephasedData2UdtRecord
	{
		internal Guid TaskUID;

		internal DateTime TimeByDay;

		internal bool TaskHasFixedCostChanges;

		internal Guid ProjectUID;

		internal decimal? TaskFixedCost;

		internal decimal? TaskActualFixedCost;

		internal decimal? TaskActualCost;

		internal decimal? TaskActualWork;

		internal decimal? TaskBudgetCost;

		internal decimal? TaskBudgetWork;

		internal decimal? TaskResourcePlanWork;

		internal decimal? TaskCost;

		internal decimal? TaskWork;

		internal decimal? TaskOvertimeWork;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ReportingTaskTimephasedData2UdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("TaskUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TimeByDay", SqlDbType.DateTime), new SqlMetaData("TaskHasFixedCostChanges", SqlDbType.Bit), new SqlMetaData("ProjectUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TaskFixedCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskActualFixedCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskActualCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskActualWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskBudgetCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskBudgetWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskResourcePlanWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskOvertimeWork", SqlDbType.Decimal, 25, 6));
			foreach (ReportingTaskTimephasedData2UdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.TaskUID, udtRecord.TimeByDay, udtRecord.TaskHasFixedCostChanges, udtRecord.ProjectUID, udtRecord.TaskFixedCost, udtRecord.TaskActualFixedCost, udtRecord.TaskActualCost, udtRecord.TaskActualWork, udtRecord.TaskBudgetCost, udtRecord.TaskBudgetWork, udtRecord.TaskResourcePlanWork, udtRecord.TaskCost, udtRecord.TaskWork, udtRecord.TaskOvertimeWork);
				yield return sqlRecord;
			}
		}
	}

	public class ReportingTaskBaselineTimephasedDataUdtRecord
	{
		internal Guid ProjectUID;

		internal Guid TaskUID;

		internal DateTime TimeByDay;

		internal bool TaskHasFixedCostChanges;

		internal int BaselineNumber;

		internal decimal TaskBaselineCost;

		internal decimal TaskBaselineFixedCost;

		internal decimal TaskBaselineWork;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ReportingTaskBaselineTimephasedDataUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("ProjectUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TaskUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TimeByDay", SqlDbType.DateTime), new SqlMetaData("TaskHasFixedCostChanges", SqlDbType.Bit), new SqlMetaData("BaselineNumber", SqlDbType.Int), new SqlMetaData("TaskBaselineCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskBaselineFixedCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskBaselineWork", SqlDbType.Decimal, 25, 6));
			foreach (ReportingTaskBaselineTimephasedDataUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.ProjectUID, udtRecord.TaskUID, udtRecord.TimeByDay, udtRecord.TaskHasFixedCostChanges, udtRecord.BaselineNumber, udtRecord.TaskBaselineCost, udtRecord.TaskBaselineFixedCost, udtRecord.TaskBaselineWork);
				yield return sqlRecord;
			}
		}
	}

	public class ReportingTaskBudgetBaselineTimephasedDataUdtRecord
	{
		internal Guid ProjectUID;

		internal Guid TaskUID;

		internal DateTime TimeByDay;

		internal int BaselineNumber;

		internal decimal TaskBaselineBudgetCost;

		internal decimal TaskBaselineBudgetWork;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ReportingTaskBudgetBaselineTimephasedDataUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("ProjectUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TaskUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TimeByDay", SqlDbType.DateTime), new SqlMetaData("BaselineNumber", SqlDbType.Int), new SqlMetaData("TaskBaselineBudgetCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskBaselineBudgetWork", SqlDbType.Decimal, 25, 6));
			foreach (ReportingTaskBudgetBaselineTimephasedDataUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.ProjectUID, udtRecord.TaskUID, udtRecord.TimeByDay, udtRecord.BaselineNumber, udtRecord.TaskBaselineBudgetCost, udtRecord.TaskBaselineBudgetWork);
				yield return sqlRecord;
			}
		}
	}

	public class ReportingAssignmentTimephasedDataUdtRecord
	{
		internal Guid AssignmentUID;

		internal DateTime TimeByDay;

		internal Guid ProjectUID;

		internal Guid TaskUID;

		internal decimal? AssignmentCost;

		internal decimal? AssignmentOvertimeCost;

		internal decimal? AssignmentActualCost;

		internal decimal? AssignmentActualOvertimeCost;

		internal decimal? AssignmentWork;

		internal decimal? AssignmentOvertimeWork;

		internal decimal? AssignmentActualWork;

		internal decimal? AssignmentActualOvertimeWork;

		internal decimal? AssignmentMaterialWork;

		internal decimal? AssignmentMaterialActualWork;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ReportingAssignmentTimephasedDataUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("AssignmentUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TimeByDay", SqlDbType.DateTime), new SqlMetaData("ProjectUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TaskUID", SqlDbType.UniqueIdentifier), new SqlMetaData("AssignmentCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentOvertimeCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentActualCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentActualOvertimeCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentOvertimeWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentActualWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentActualOvertimeWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentMaterialWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentMaterialActualWork", SqlDbType.Decimal, 25, 6));
			foreach (ReportingAssignmentTimephasedDataUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.AssignmentUID, udtRecord.TimeByDay, udtRecord.ProjectUID, udtRecord.TaskUID, udtRecord.AssignmentCost, udtRecord.AssignmentOvertimeCost, udtRecord.AssignmentActualCost, udtRecord.AssignmentActualOvertimeCost, udtRecord.AssignmentWork, udtRecord.AssignmentOvertimeWork, udtRecord.AssignmentActualWork, udtRecord.AssignmentActualOvertimeWork, udtRecord.AssignmentMaterialWork, udtRecord.AssignmentMaterialActualWork);
				yield return sqlRecord;
			}
		}
	}

	public class ReportingAssignmentBaselineTimephasedDataUdtRecord
	{
		internal int BaselineNumber;

		internal Guid AssignmentUID;

		internal DateTime TimeByDay;

		internal Guid ProjectUID;

		internal Guid TaskUID;

		internal decimal AssignmentBaselineCost;

		internal decimal AssignmentBaselineWork;

		internal decimal AssignmentBaselineMaterialWork;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ReportingAssignmentBaselineTimephasedDataUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("BaselineNumber", SqlDbType.Int), new SqlMetaData("AssignmentUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TimeByDay", SqlDbType.DateTime), new SqlMetaData("ProjectUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TaskUID", SqlDbType.UniqueIdentifier), new SqlMetaData("AssignmentBaselineCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBaselineWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBaselineMaterialWork", SqlDbType.Decimal, 25, 6));
			foreach (ReportingAssignmentBaselineTimephasedDataUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.BaselineNumber, udtRecord.AssignmentUID, udtRecord.TimeByDay, udtRecord.ProjectUID, udtRecord.TaskUID, udtRecord.AssignmentBaselineCost, udtRecord.AssignmentBaselineWork, udtRecord.AssignmentBaselineMaterialWork);
				yield return sqlRecord;
			}
		}
	}

	public class ReportingAssignmentBudgetTimephasedDataUdtRecord
	{
		internal Guid AssignmentUID;

		internal DateTime TimeByDay;

		internal Guid ProjectUID;

		internal Guid TaskUID;

		internal decimal? AssignmentCost;

		internal decimal? AssignmentOvertimeCost;

		internal decimal? AssignmentActualCost;

		internal decimal? AssignmentActualOvertimeCost;

		internal decimal? AssignmentWork;

		internal decimal? AssignmentOvertimeWork;

		internal decimal? AssignmentActualWork;

		internal decimal? AssignmentActualOvertimeWork;

		internal decimal? AssignmentMaterialWork;

		internal decimal? AssignmentMaterialActualWork;

		internal decimal AssignmentBudgetCost;

		internal decimal AssignmentBudgetWork;

		internal decimal AssignmentBudgetMaterialWork;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ReportingAssignmentBudgetTimephasedDataUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("AssignmentUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TimeByDay", SqlDbType.DateTime), new SqlMetaData("ProjectUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TaskUID", SqlDbType.UniqueIdentifier), new SqlMetaData("AssignmentCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentOvertimeCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentActualCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentActualOvertimeCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentOvertimeWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentActualWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentActualOvertimeWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentMaterialWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentMaterialActualWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBudgetCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBudgetWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBudgetMaterialWork", SqlDbType.Decimal, 25, 6));
			foreach (ReportingAssignmentBudgetTimephasedDataUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.AssignmentUID, udtRecord.TimeByDay, udtRecord.ProjectUID, udtRecord.TaskUID, udtRecord.AssignmentCost, udtRecord.AssignmentOvertimeCost, udtRecord.AssignmentActualCost, udtRecord.AssignmentActualOvertimeCost, udtRecord.AssignmentWork, udtRecord.AssignmentOvertimeWork, udtRecord.AssignmentActualWork, udtRecord.AssignmentActualOvertimeWork, udtRecord.AssignmentMaterialWork, udtRecord.AssignmentMaterialActualWork, udtRecord.AssignmentBudgetCost, udtRecord.AssignmentBudgetWork, udtRecord.AssignmentBudgetMaterialWork);
				yield return sqlRecord;
			}
		}
	}

	public class ReportingAssignmentBudgetBaselineTimephasedDataUdtRecord
	{
		internal int BaselineNumber;

		internal Guid AssignmentUID;

		internal DateTime TimeByDay;

		internal Guid ProjectUID;

		internal Guid TaskUID;

		internal decimal AssignmentBaselineBudgetCost;

		internal decimal AssignmentBaselineBudgetWork;

		internal decimal AssignmentBaselineBudgetMaterialWork;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ReportingAssignmentBudgetBaselineTimephasedDataUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("BaselineNumber", SqlDbType.Int), new SqlMetaData("AssignmentUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TimeByDay", SqlDbType.DateTime), new SqlMetaData("ProjectUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TaskUID", SqlDbType.UniqueIdentifier), new SqlMetaData("AssignmentBaselineBudgetCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBaselineBudgetWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBaselineBudgetMaterialWork", SqlDbType.Decimal, 25, 6));
			foreach (ReportingAssignmentBudgetBaselineTimephasedDataUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.BaselineNumber, udtRecord.AssignmentUID, udtRecord.TimeByDay, udtRecord.ProjectUID, udtRecord.TaskUID, udtRecord.AssignmentBaselineBudgetCost, udtRecord.AssignmentBaselineBudgetWork, udtRecord.AssignmentBaselineBudgetMaterialWork);
				yield return sqlRecord;
			}
		}
	}

	protected class ReportingProjectInfo3UdtRecord
	{
		internal Guid ProjectUID;

		internal string ProjectName;

		internal string ProjectAuthorName;

		internal string ProjectIdentifier;

		internal Guid ProjectOwnerResourceUID;

		internal string ProjectManagerName;

		internal int ProjectType;

		internal DateTime? ProjectStartDate;

		internal DateTime? ProjectFinishDate;

		internal DateTime? ProjectStatusDate;

		internal DateTime? ProjectLastPublishedDate;

		internal string ProjectWorkspaceInternalHRef;

		internal bool ProjectWbsIsStale;

		internal bool ProjectEarnedValueIsStale;

		internal bool ProjectRollupsAreStale;

		internal bool ProjectHierarchyNotSynchronized;

		internal bool ProjectCalculationsAreStale;

		internal bool ProjectGhostTaskAreStale;

		internal string ProjectCurrency;

		internal string ProjectCategoryName;

		internal string ProjectCompanyName;

		internal string ProjectKeywords;

		internal string ProjectSubject;

		internal string ProjectTitle;

		internal string ProjectDescription;

		internal int ProjectCreatedRevisionCounter;

		internal int ProjectModifiedRevisionCounter;

		internal DateTime ProjectCreatedDate;

		internal DateTime ProjectModifiedDate;

		internal bool ProjectVisibilityMode;

		internal short? ProjectUtilizationType;

		internal DateTime? ProjectUtilizationDate;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ReportingProjectInfo3UdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("ProjectUID", SqlDbType.UniqueIdentifier), new SqlMetaData("ProjectName", SqlDbType.NVarChar, 255L), new SqlMetaData("ProjectAuthorName", SqlDbType.NVarChar, 255L), new SqlMetaData("ProjectIdentifier", SqlDbType.NVarChar, 255L), new SqlMetaData("ProjectOwnerResourceUID", SqlDbType.UniqueIdentifier), new SqlMetaData("ProjectManagerName", SqlDbType.NVarChar, 255L), new SqlMetaData("ProjectType", SqlDbType.Int), new SqlMetaData("ProjectStartDate", SqlDbType.DateTime), new SqlMetaData("ProjectFinishDate", SqlDbType.DateTime), new SqlMetaData("ProjectStatusDate", SqlDbType.DateTime), new SqlMetaData("ProjectLastPublishedDate", SqlDbType.DateTime), new SqlMetaData("ProjectWorkspaceInternalHRef", SqlDbType.NVarChar, 1024L), new SqlMetaData("ProjectWbsIsStale", SqlDbType.Bit), new SqlMetaData("ProjectEarnedValueIsStale", SqlDbType.Bit), new SqlMetaData("ProjectRollupsAreStale", SqlDbType.Bit), new SqlMetaData("ProjectHierarchyNotSynchronized", SqlDbType.Bit), new SqlMetaData("ProjectCalculationsAreStale", SqlDbType.Bit), new SqlMetaData("ProjectGhostTaskAreStale", SqlDbType.Bit), new SqlMetaData("ProjectCurrency", SqlDbType.NVarChar, 4L), new SqlMetaData("ProjectCategoryName", SqlDbType.NVarChar, 255L), new SqlMetaData("ProjectCompanyName", SqlDbType.NVarChar, 255L), new SqlMetaData("ProjectKeywords", SqlDbType.NVarChar, 255L), new SqlMetaData("ProjectSubject", SqlDbType.NVarChar, 255L), new SqlMetaData("ProjectTitle", SqlDbType.NVarChar, 255L), new SqlMetaData("ProjectDescription", SqlDbType.NVarChar, -1L), new SqlMetaData("ProjectCreatedRevisionCounter", SqlDbType.Int), new SqlMetaData("ProjectModifiedRevisionCounter", SqlDbType.Int), new SqlMetaData("ProjectCreatedDate", SqlDbType.DateTime), new SqlMetaData("ProjectModifiedDate", SqlDbType.DateTime), new SqlMetaData("ProjectVisibilityMode", SqlDbType.Bit), new SqlMetaData("ProjectUtilizationType", SqlDbType.SmallInt), new SqlMetaData("ProjectUtilizationDate", SqlDbType.DateTime));
			foreach (ReportingProjectInfo3UdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.ProjectUID, udtRecord.ProjectName, udtRecord.ProjectAuthorName, udtRecord.ProjectIdentifier, udtRecord.ProjectOwnerResourceUID, udtRecord.ProjectManagerName, udtRecord.ProjectType, udtRecord.ProjectStartDate, udtRecord.ProjectFinishDate, udtRecord.ProjectStatusDate, udtRecord.ProjectLastPublishedDate, udtRecord.ProjectWorkspaceInternalHRef, udtRecord.ProjectWbsIsStale, udtRecord.ProjectEarnedValueIsStale, udtRecord.ProjectRollupsAreStale, udtRecord.ProjectHierarchyNotSynchronized, udtRecord.ProjectCalculationsAreStale, udtRecord.ProjectGhostTaskAreStale, udtRecord.ProjectCurrency, udtRecord.ProjectCategoryName, udtRecord.ProjectCompanyName, udtRecord.ProjectKeywords, udtRecord.ProjectSubject, udtRecord.ProjectTitle, udtRecord.ProjectDescription, udtRecord.ProjectCreatedRevisionCounter, udtRecord.ProjectModifiedRevisionCounter, udtRecord.ProjectCreatedDate, udtRecord.ProjectModifiedDate, udtRecord.ProjectVisibilityMode, udtRecord.ProjectUtilizationType, udtRecord.ProjectUtilizationDate);
				yield return sqlRecord;
			}
		}
	}

	public class ReportingTaskTimephasedData3UdtRecord
	{
		internal Guid TaskUID;

		internal DateTime TimeByDay;

		internal bool TaskHasFixedCostChanges;

		internal Guid ProjectUID;

		internal decimal? TaskFixedCost;

		internal decimal? TaskActualFixedCost;

		internal decimal? TaskActualCost;

		internal decimal? TaskActualWork;

		internal decimal? TaskBudgetCost;

		internal decimal? TaskBudgetWork;

		internal decimal? TaskResourcePlanWork;

		internal decimal? TaskCost;

		internal decimal? TaskWork;

		internal decimal? TaskOvertimeWork;

		internal DateTime TaskModifiedDate;

		internal Guid? FiscalPeriodUID;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ReportingTaskTimephasedData3UdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("TaskUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TimeByDay", SqlDbType.DateTime), new SqlMetaData("TaskHasFixedCostChanges", SqlDbType.Bit), new SqlMetaData("ProjectUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TaskFixedCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskActualFixedCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskActualCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskActualWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskBudgetCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskBudgetWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskResourcePlanWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskOvertimeWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskModifiedDate", SqlDbType.DateTime), new SqlMetaData("FiscalPeriodUID", SqlDbType.UniqueIdentifier));
			foreach (ReportingTaskTimephasedData3UdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.TaskUID, udtRecord.TimeByDay, udtRecord.TaskHasFixedCostChanges, udtRecord.ProjectUID, udtRecord.TaskFixedCost, udtRecord.TaskActualFixedCost, udtRecord.TaskActualCost, udtRecord.TaskActualWork, udtRecord.TaskBudgetCost, udtRecord.TaskBudgetWork, udtRecord.TaskResourcePlanWork, udtRecord.TaskCost, udtRecord.TaskWork, udtRecord.TaskOvertimeWork, udtRecord.TaskModifiedDate, udtRecord.FiscalPeriodUID);
				yield return sqlRecord;
			}
		}
	}

	public class ReportingTaskBaselineTimephasedData2UdtRecord
	{
		internal Guid ProjectUID;

		internal Guid TaskUID;

		internal DateTime TimeByDay;

		internal bool TaskHasFixedCostChanges;

		internal int BaselineNumber;

		internal decimal TaskBaselineCost;

		internal decimal TaskBaselineFixedCost;

		internal decimal TaskBaselineWork;

		internal DateTime TaskBaselineModifiedDate;

		internal Guid? FiscalPeriodUID;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ReportingTaskBaselineTimephasedData2UdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("ProjectUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TaskUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TimeByDay", SqlDbType.DateTime), new SqlMetaData("TaskHasFixedCostChanges", SqlDbType.Bit), new SqlMetaData("BaselineNumber", SqlDbType.Int), new SqlMetaData("TaskBaselineCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskBaselineFixedCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskBaselineWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskBaselineModifiedDate", SqlDbType.DateTime), new SqlMetaData("FiscalPeriodUID", SqlDbType.UniqueIdentifier));
			foreach (ReportingTaskBaselineTimephasedData2UdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.ProjectUID, udtRecord.TaskUID, udtRecord.TimeByDay, udtRecord.TaskHasFixedCostChanges, udtRecord.BaselineNumber, udtRecord.TaskBaselineCost, udtRecord.TaskBaselineFixedCost, udtRecord.TaskBaselineWork, udtRecord.TaskBaselineModifiedDate, udtRecord.FiscalPeriodUID);
				yield return sqlRecord;
			}
		}
	}

	public class ReportingTaskBudgetBaselineTimephasedData2UdtRecord
	{
		internal Guid ProjectUID;

		internal Guid TaskUID;

		internal DateTime TimeByDay;

		internal int BaselineNumber;

		internal decimal TaskBaselineBudgetCost;

		internal decimal TaskBaselineBudgetWork;

		internal DateTime TaskBaselineBudgetModifiedDate;

		internal Guid? FiscalPeriodUID;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ReportingTaskBudgetBaselineTimephasedData2UdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("ProjectUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TaskUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TimeByDay", SqlDbType.DateTime), new SqlMetaData("BaselineNumber", SqlDbType.Int), new SqlMetaData("TaskBaselineBudgetCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskBaselineBudgetWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("TaskBaselineBudgetModifiedDate", SqlDbType.DateTime), new SqlMetaData("FiscalPeriodUID", SqlDbType.UniqueIdentifier));
			foreach (ReportingTaskBudgetBaselineTimephasedData2UdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.ProjectUID, udtRecord.TaskUID, udtRecord.TimeByDay, udtRecord.BaselineNumber, udtRecord.TaskBaselineBudgetCost, udtRecord.TaskBaselineBudgetWork, udtRecord.TaskBaselineBudgetModifiedDate, udtRecord.FiscalPeriodUID);
				yield return sqlRecord;
			}
		}
	}

	public class ReportingAssignmentTimephasedData2UdtRecord
	{
		internal Guid AssignmentUID;

		internal DateTime TimeByDay;

		internal Guid ProjectUID;

		internal Guid TaskUID;

		internal decimal? AssignmentCost;

		internal decimal? AssignmentOvertimeCost;

		internal decimal? AssignmentActualCost;

		internal decimal? AssignmentActualOvertimeCost;

		internal decimal? AssignmentWork;

		internal decimal? AssignmentOvertimeWork;

		internal decimal? AssignmentActualWork;

		internal decimal? AssignmentActualOvertimeWork;

		internal decimal? AssignmentMaterialWork;

		internal decimal? AssignmentMaterialActualWork;

		internal DateTime AssignmentModifiedDate;

		internal Guid? FiscalPeriodUID;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ReportingAssignmentTimephasedData2UdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("AssignmentUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TimeByDay", SqlDbType.DateTime), new SqlMetaData("ProjectUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TaskUID", SqlDbType.UniqueIdentifier), new SqlMetaData("AssignmentCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentOvertimeCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentActualCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentActualOvertimeCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentOvertimeWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentActualWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentActualOvertimeWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentMaterialWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentMaterialActualWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentModifiedDate", SqlDbType.DateTime), new SqlMetaData("FiscalPeriodUID", SqlDbType.UniqueIdentifier));
			foreach (ReportingAssignmentTimephasedData2UdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.AssignmentUID, udtRecord.TimeByDay, udtRecord.ProjectUID, udtRecord.TaskUID, udtRecord.AssignmentCost, udtRecord.AssignmentOvertimeCost, udtRecord.AssignmentActualCost, udtRecord.AssignmentActualOvertimeCost, udtRecord.AssignmentWork, udtRecord.AssignmentOvertimeWork, udtRecord.AssignmentActualWork, udtRecord.AssignmentActualOvertimeWork, udtRecord.AssignmentMaterialWork, udtRecord.AssignmentMaterialActualWork, udtRecord.AssignmentModifiedDate, udtRecord.FiscalPeriodUID);
				yield return sqlRecord;
			}
		}
	}

	public class ReportingAssignmentBaselineTimephasedData2UdtRecord
	{
		internal int BaselineNumber;

		internal Guid AssignmentUID;

		internal DateTime TimeByDay;

		internal Guid ProjectUID;

		internal Guid TaskUID;

		internal decimal AssignmentBaselineCost;

		internal decimal AssignmentBaselineWork;

		internal decimal AssignmentBaselineMaterialWork;

		internal DateTime AssignmentBaselineModifiedDate;

		internal Guid? FiscalPeriodUID;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ReportingAssignmentBaselineTimephasedData2UdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("BaselineNumber", SqlDbType.Int), new SqlMetaData("AssignmentUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TimeByDay", SqlDbType.DateTime), new SqlMetaData("ProjectUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TaskUID", SqlDbType.UniqueIdentifier), new SqlMetaData("AssignmentBaselineCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBaselineWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBaselineMaterialWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBaselineModifiedDate", SqlDbType.DateTime), new SqlMetaData("FiscalPeriodUID", SqlDbType.UniqueIdentifier));
			foreach (ReportingAssignmentBaselineTimephasedData2UdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.BaselineNumber, udtRecord.AssignmentUID, udtRecord.TimeByDay, udtRecord.ProjectUID, udtRecord.TaskUID, udtRecord.AssignmentBaselineCost, udtRecord.AssignmentBaselineWork, udtRecord.AssignmentBaselineMaterialWork, udtRecord.AssignmentBaselineModifiedDate, udtRecord.FiscalPeriodUID);
				yield return sqlRecord;
			}
		}
	}

	public class ReportingAssignmentBudgetTimephasedData2UdtRecord
	{
		internal Guid AssignmentUID;

		internal DateTime TimeByDay;

		internal Guid ProjectUID;

		internal Guid TaskUID;

		internal decimal? AssignmentCost;

		internal decimal? AssignmentOvertimeCost;

		internal decimal? AssignmentActualCost;

		internal decimal? AssignmentActualOvertimeCost;

		internal decimal? AssignmentWork;

		internal decimal? AssignmentOvertimeWork;

		internal decimal? AssignmentActualWork;

		internal decimal? AssignmentActualOvertimeWork;

		internal decimal? AssignmentMaterialWork;

		internal decimal? AssignmentMaterialActualWork;

		internal decimal AssignmentBudgetCost;

		internal decimal AssignmentBudgetWork;

		internal decimal AssignmentBudgetMaterialWork;

		internal DateTime AssignmentBudgetModifiedDate;

		internal Guid? FiscalPeriodUID;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ReportingAssignmentBudgetTimephasedData2UdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("AssignmentUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TimeByDay", SqlDbType.DateTime), new SqlMetaData("ProjectUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TaskUID", SqlDbType.UniqueIdentifier), new SqlMetaData("AssignmentCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentOvertimeCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentActualCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentActualOvertimeCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentOvertimeWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentActualWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentActualOvertimeWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentMaterialWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentMaterialActualWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBudgetCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBudgetWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBudgetMaterialWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBudgetModifiedDate", SqlDbType.DateTime), new SqlMetaData("FiscalPeriodUID", SqlDbType.UniqueIdentifier));
			foreach (ReportingAssignmentBudgetTimephasedData2UdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.AssignmentUID, udtRecord.TimeByDay, udtRecord.ProjectUID, udtRecord.TaskUID, udtRecord.AssignmentCost, udtRecord.AssignmentOvertimeCost, udtRecord.AssignmentActualCost, udtRecord.AssignmentActualOvertimeCost, udtRecord.AssignmentWork, udtRecord.AssignmentOvertimeWork, udtRecord.AssignmentActualWork, udtRecord.AssignmentActualOvertimeWork, udtRecord.AssignmentMaterialWork, udtRecord.AssignmentMaterialActualWork, udtRecord.AssignmentBudgetCost, udtRecord.AssignmentBudgetWork, udtRecord.AssignmentBudgetMaterialWork, udtRecord.AssignmentBudgetModifiedDate, udtRecord.FiscalPeriodUID);
				yield return sqlRecord;
			}
		}
	}

	public class ReportingAssignmentBudgetBaselineTimephasedData2UdtRecord
	{
		internal int BaselineNumber;

		internal Guid AssignmentUID;

		internal DateTime TimeByDay;

		internal Guid ProjectUID;

		internal Guid TaskUID;

		internal decimal AssignmentBaselineBudgetCost;

		internal decimal AssignmentBaselineBudgetWork;

		internal decimal AssignmentBaselineBudgetMaterialWork;

		internal DateTime AssignmentBaselineBudgetModifiedDate;

		internal Guid? FiscalPeriodUID;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ReportingAssignmentBudgetBaselineTimephasedData2UdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("BaselineNumber", SqlDbType.Int), new SqlMetaData("AssignmentUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TimeByDay", SqlDbType.DateTime), new SqlMetaData("ProjectUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TaskUID", SqlDbType.UniqueIdentifier), new SqlMetaData("AssignmentBaselineBudgetCost", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBaselineBudgetWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBaselineBudgetMaterialWork", SqlDbType.Decimal, 25, 6), new SqlMetaData("AssignmentBaselineBudgetModifiedDate", SqlDbType.DateTime), new SqlMetaData("FiscalPeriodUID", SqlDbType.UniqueIdentifier));
			foreach (ReportingAssignmentBudgetBaselineTimephasedData2UdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.BaselineNumber, udtRecord.AssignmentUID, udtRecord.TimeByDay, udtRecord.ProjectUID, udtRecord.TaskUID, udtRecord.AssignmentBaselineBudgetCost, udtRecord.AssignmentBaselineBudgetWork, udtRecord.AssignmentBaselineBudgetMaterialWork, udtRecord.AssignmentBaselineBudgetModifiedDate, udtRecord.FiscalPeriodUID);
				yield return sqlRecord;
			}
		}
	}

	[Serializable]
	private class GetReportingProjectDataReportingProjectDataSet : ReportingProjectDataSet, ISerializable
	{
		public GetReportingProjectDataReportingProjectDataSet()
		{
			DataColumnCollection columns = base.ProjectData.Columns;
			columns.Remove("ProjectVisibilityMode");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ReportingProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal ReportingProjectDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public void BulkDeleteAssignmentByDay(Guid projectUid, ISet<Guid> assignmentUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@AssignmentUID", DAL.SubDal.IEnumerableToSqlDataRecords(assignmentUid, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		ExecuteStoredProcedureNoResult("MSP_Epm_BulkDeleteAssignmentByDay", sqlParameter, sqlParameter2);
	}

	public void BulkDeleteAssignmentData(Guid projectUid, ISet<Guid> assignmentUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@AssignmentUID", DAL.SubDal.IEnumerableToSqlDataRecords(assignmentUid, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		ExecuteStoredProcedureNoResult("MSP_Epm_BulkDeleteAssignmentData", sqlParameter, sqlParameter2);
	}

	public void BulkDeleteFixedCostAssignmentBaselineByDay(Guid projectUid, ISet<Guid> taskUid, int baselineNumber)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@TaskUID", DAL.SubDal.IEnumerableToSqlDataRecords(taskUid, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@BaselineNumber", baselineNumber, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_BulkDeleteFixedCostAssignmentBaselineByDay", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void BulkDeleteTaskBaselineByDay(Guid projectUid, ISet<Guid> taskUid, int baselineNumber)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@TaskUID", DAL.SubDal.IEnumerableToSqlDataRecords(taskUid, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@BaselineNumber", baselineNumber, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_BulkDeleteTaskBaselineByDay", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void BulkDeleteTaskByDay(Guid projectUid, ISet<Guid> taskUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@TaskUID", DAL.SubDal.IEnumerableToSqlDataRecords(taskUid, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		ExecuteStoredProcedureNoResult("MSP_Epm_BulkDeleteTaskByDay", sqlParameter, sqlParameter2);
	}

	public void DeleteProjectCustomFieldValues(Guid projectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_DeleteProjectCustomFieldValues", sqlParameter);
	}

	public ProjectHierarchyDataSet GetProjectChildren(Guid projectUid)
	{
		ProjectHierarchyDataSet projectHierarchyDataSet = new ProjectHierarchyDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		projectHierarchyDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectHierarchyDataSet, new string[1] { "ProjectHierarchy" }, "MSP_Epm_GetProjectChildren", sqlParameter);
		return projectHierarchyDataSet;
	}

	public ReportingProjectsListDataSet GetListOfAllProjectsHavingWorkspace()
	{
		ReportingProjectsListDataSet reportingProjectsListDataSet = new ReportingProjectsListDataSet();
		reportingProjectsListDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingProjectsListDataSet, new string[1] { "ListOfProjects" }, "MSP_Epm_GetProjectHavingWorkspaceList");
		return reportingProjectsListDataSet;
	}

	public ReportingProjectsListDataSet GetListOfAllProjects()
	{
		ReportingProjectsListDataSet reportingProjectsListDataSet = new ReportingProjectsListDataSet();
		reportingProjectsListDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingProjectsListDataSet, new string[1] { "ListOfProjects" }, "MSP_Epm_GetProjectList");
		return reportingProjectsListDataSet;
	}

	public ProjectHierarchyDataSet GetProjectParents(Guid projectUid)
	{
		ProjectHierarchyDataSet projectHierarchyDataSet = new ProjectHierarchyDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		projectHierarchyDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectHierarchyDataSet, new string[1] { "ProjectHierarchy" }, "MSP_Epm_GetProjectParents", sqlParameter);
		return projectHierarchyDataSet;
	}

	public ReportingAssignmentBaselineDataSet GetReportingAssignmentBaselineData2(Guid projectUid)
	{
		ReportingAssignmentBaselineDataSet reportingAssignmentBaselineDataSet = new ReportingAssignmentBaselineDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingAssignmentBaselineDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentBaselineDataSet, new string[1] { "AssignmentBaselineData" }, "MSP_Epm_GetReportingAssignmentBaselineData2", sqlParameter);
		return reportingAssignmentBaselineDataSet;
	}

	public ReportingAssignmentBaselineTimephasedDataSet GetReportingAssignmentBaselineTimephasedData2(Guid projectUid)
	{
		ReportingAssignmentBaselineTimephasedDataSet reportingAssignmentBaselineTimephasedDataSet = new ReportingAssignmentBaselineTimephasedDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingAssignmentBaselineTimephasedDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentBaselineTimephasedDataSet, new string[1] { "AssignmentTimephasedBaselineData" }, "MSP_Epm_GetReportingAssignmentBaselineTimephasedData2", sqlParameter);
		return reportingAssignmentBaselineTimephasedDataSet;
	}

	public ReportingCustomFieldVariantDataSet GetAssignmentCustomFieldValuesForProject(Guid projectUid)
	{
		ReportingCustomFieldVariantDataSet reportingCustomFieldVariantDataSet = new ReportingCustomFieldVariantDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingCustomFieldVariantDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldVariantDataSet, new string[1] { "CustomFieldValueData" }, "MSP_Epm_GetReportingAssignmentCustomFieldValuesForProject", sqlParameter);
		return reportingCustomFieldVariantDataSet;
	}

	public ReportingAssignmentDataSet GetReportingAssignmentData(Guid projectUid)
	{
		ReportingAssignmentDataSet reportingAssignmentDataSet = new ReportingAssignmentDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingAssignmentDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentDataSet, new string[1] { "AssignmentData" }, "MSP_Epm_GetReportingAssignmentData", sqlParameter);
		return reportingAssignmentDataSet;
	}

	public ReportingAssignmentTimephasedDataSet GetReportingAssignmentTimephasedData2(Guid projectUid)
	{
		ReportingAssignmentTimephasedDataSet reportingAssignmentTimephasedDataSet = new ReportingAssignmentTimephasedDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingAssignmentTimephasedDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentTimephasedDataSet, new string[1] { "AssignmentTimephasedData" }, "MSP_Epm_GetReportingAssignmentTimephasedData2", sqlParameter);
		return reportingAssignmentTimephasedDataSet;
	}

	public ReportingCustomFieldVariantDataSet GetProjectCustomFieldValues(Guid projectUid)
	{
		ReportingCustomFieldVariantDataSet reportingCustomFieldVariantDataSet = new ReportingCustomFieldVariantDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingCustomFieldVariantDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldVariantDataSet, new string[1] { "CustomFieldValueData" }, "MSP_Epm_GetReportingProjectCustomFieldValues", sqlParameter);
		return reportingCustomFieldVariantDataSet;
	}

	public ReportingProjectDataSet GetReportingProjectData(Guid projectUid)
	{
		ReportingProjectDataSet reportingProjectDataSet = new GetReportingProjectDataReportingProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingProjectDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingProjectDataSet, new string[1] { "ProjectData" }, "MSP_Epm_GetReportingProjectData", sqlParameter);
		return reportingProjectDataSet;
	}

	public ReportingTaskBaselineDataSet GetReportingTaskBaselineData2(Guid projectUid)
	{
		ReportingTaskBaselineDataSet reportingTaskBaselineDataSet = new ReportingTaskBaselineDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTaskBaselineDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTaskBaselineDataSet, new string[1] { "TaskBaselineData" }, "MSP_Epm_GetReportingTaskBaselineData2", sqlParameter);
		return reportingTaskBaselineDataSet;
	}

	public ReportingTaskBaselineTimephasedDataSet GetReportingTaskBaselineTimephasedData2(Guid projectUid)
	{
		ReportingTaskBaselineTimephasedDataSet reportingTaskBaselineTimephasedDataSet = new ReportingTaskBaselineTimephasedDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTaskBaselineTimephasedDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTaskBaselineTimephasedDataSet, new string[1] { "TaskTimephasedBaselineData" }, "MSP_Epm_GetReportingTaskBaselineTimephasedData2", sqlParameter);
		return reportingTaskBaselineTimephasedDataSet;
	}

	public ReportingCustomFieldVariantDataSet GetTaskCustomFieldValuesForProject(Guid projectUid)
	{
		ReportingCustomFieldVariantDataSet reportingCustomFieldVariantDataSet = new ReportingCustomFieldVariantDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingCustomFieldVariantDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldVariantDataSet, new string[1] { "CustomFieldValueData" }, "MSP_Epm_GetReportingTaskCustomFieldValuesForProject", sqlParameter);
		return reportingCustomFieldVariantDataSet;
	}

	public ReportingTaskDataSet GetReportingTaskData(Guid projectUid)
	{
		ReportingTaskDataSet reportingTaskDataSet = new ReportingTaskDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTaskDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTaskDataSet, new string[1] { "TaskData" }, "MSP_Epm_GetReportingTaskData", sqlParameter);
		return reportingTaskDataSet;
	}

	public ReportingTaskTimephasedDataSet GetReportingTaskTimephasedData2(Guid projectUid)
	{
		ReportingTaskTimephasedDataSet reportingTaskTimephasedDataSet = new ReportingTaskTimephasedDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTaskTimephasedDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTaskTimephasedDataSet, new string[1] { "TaskTimephasedData" }, "MSP_Epm_GetReportingTaskTimephasedData2", sqlParameter);
		return reportingTaskTimephasedDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(TimephasedReportingSyncModeDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public void InsertAssignmentBaselinesTimephasedData2_Obsolete(IEnumerable<ReportingAssignmentBaselineTimephasedDataUdtRecord> assignmentBaselinesTimephasedData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@assignmentBaselinesTimephasedData", ReportingAssignmentBaselineTimephasedDataUdtRecord.ToSqlDataRecords(assignmentBaselinesTimephasedData), "ReportingAssignmentBaselineTimephasedData");
		ExecuteStoredProcedureNoResult("MSP_Epm_InsertAssignmentBaselineByDay2", sqlParameter);
	}

	public void InsertAssignmentBaselinesTimephasedData(IEnumerable<ReportingAssignmentBaselineTimephasedData2UdtRecord> assignmentBaselinesTimephasedData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@assignmentBaselinesTimephasedData", ReportingAssignmentBaselineTimephasedData2UdtRecord.ToSqlDataRecords(assignmentBaselinesTimephasedData), "ReportingAssignmentBaselineTimephasedData2");
		ExecuteStoredProcedureNoResult("MSP_Epm_InsertAssignmentBaselineByDay3", sqlParameter);
	}

	[DAL.BuildVersionClassReference(typeof(TimephasedReportingSyncModeDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public void InsertAssignmentsBudgetTimephasedData2_Obsolete(IEnumerable<ReportingAssignmentBudgetTimephasedDataUdtRecord> assignmentsBudgetTimephasedData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@assignmentsBudgetTimephasedData", ReportingAssignmentBudgetTimephasedDataUdtRecord.ToSqlDataRecords(assignmentsBudgetTimephasedData), "ReportingAssignmentBudgetTimephasedData");
		ExecuteStoredProcedureNoResult("MSP_Epm_InsertAssignmentBudgetByDay2", sqlParameter);
	}

	public void InsertAssignmentsBudgetTimephasedData(IEnumerable<ReportingAssignmentBudgetTimephasedData2UdtRecord> assignmentsBudgetTimephasedData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@assignmentsBudgetTimephasedData", ReportingAssignmentBudgetTimephasedData2UdtRecord.ToSqlDataRecords(assignmentsBudgetTimephasedData), "ReportingAssignmentBudgetTimephasedData2");
		ExecuteStoredProcedureNoResult("MSP_Epm_InsertAssignmentBudgetByDay3", sqlParameter);
	}

	[DAL.BuildVersionClassReference(typeof(TimephasedReportingSyncModeDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public void InsertAssignmentsTimephasedData2_Obsolete(IEnumerable<ReportingAssignmentTimephasedDataUdtRecord> assignmentsTimephasedData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@assignmentsTimephasedData", ReportingAssignmentTimephasedDataUdtRecord.ToSqlDataRecords(assignmentsTimephasedData), "ReportingAssignmentTimephasedData");
		ExecuteStoredProcedureNoResult("MSP_Epm_InsertAssignmentByDay2", sqlParameter);
	}

	public void InsertAssignmentsTimephasedData(IEnumerable<ReportingAssignmentTimephasedData2UdtRecord> assignmentsTimephasedData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@assignmentsTimephasedData", ReportingAssignmentTimephasedData2UdtRecord.ToSqlDataRecords(assignmentsTimephasedData), "ReportingAssignmentTimephasedData2");
		ExecuteStoredProcedureNoResult("MSP_Epm_InsertAssignmentByDay3", sqlParameter);
	}

	protected void InsertProject4(IEnumerable<ReportingProjectInfo3UdtRecord> projectsInfo)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projectsInfo", ReportingProjectInfo3UdtRecord.ToSqlDataRecords(projectsInfo), "ReportingProjectInfo3");
		ExecuteStoredProcedureNoResult("MSP_Epm_InsertProject4", sqlParameter);
	}

	protected void InsertNewProjectTasks(IEnumerable<ReportingTaskInfoUdtRecord> tasksInfo)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@tasksInfo", ReportingTaskInfoUdtRecord.ToSqlDataRecords(tasksInfo), "ReportingTaskInfo");
		ExecuteStoredProcedureNoResult("MSP_Epm_InsertTask", sqlParameter);
	}

	[DAL.BuildVersionClassReference(typeof(TimephasedReportingSyncModeDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public void InsertTaskBaselinesTimephasedData2_Obsolete(IEnumerable<ReportingTaskBaselineTimephasedDataUdtRecord> taskBaselinesTimephasedData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@taskBaselinesTimephasedData", ReportingTaskBaselineTimephasedDataUdtRecord.ToSqlDataRecords(taskBaselinesTimephasedData), "ReportingTaskBaselineTimephasedData");
		ExecuteStoredProcedureNoResult("MSP_Epm_InsertTaskBaselineByDay2", sqlParameter);
	}

	public void InsertTaskBaselinesTimephasedData(IEnumerable<ReportingTaskBaselineTimephasedData2UdtRecord> taskBaselinesTimephasedData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@taskBaselinesTimephasedData", ReportingTaskBaselineTimephasedData2UdtRecord.ToSqlDataRecords(taskBaselinesTimephasedData), "ReportingTaskBaselineTimephasedData2");
		ExecuteStoredProcedureNoResult("MSP_Epm_InsertTaskBaselineByDay3", sqlParameter);
	}

	[DAL.BuildVersionClassReference(typeof(TimephasedReportingSyncModeDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public void InsertTasksTimephasedData3_Obsolete(IEnumerable<ReportingTaskTimephasedData2UdtRecord> tasksTimephasedData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@tasksTimephasedData", ReportingTaskTimephasedData2UdtRecord.ToSqlDataRecords(tasksTimephasedData), "ReportingTaskTimephasedData2");
		ExecuteStoredProcedureNoResult("MSP_Epm_InsertTaskByDay3", sqlParameter);
	}

	public void InsertTasksTimephasedData(IEnumerable<ReportingTaskTimephasedData3UdtRecord> tasksTimephasedData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@tasksTimephasedData", ReportingTaskTimephasedData3UdtRecord.ToSqlDataRecords(tasksTimephasedData), "ReportingTaskTimephasedData3");
		ExecuteStoredProcedureNoResult("MSP_Epm_InsertTaskByDay4", sqlParameter);
	}

	public ReportingProjectCommitDataSet GetReportingSolutionCommitData(Guid solutionUid)
	{
		ReportingProjectCommitDataSet reportingProjectCommitDataSet = new ReportingProjectCommitDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SolutionUID", solutionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingProjectCommitDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingProjectCommitDataSet, new string[1] { "CommittedDecisionsData" }, "MSP_Epm_ReadSolutionCommitData", sqlParameter);
		return reportingProjectCommitDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(TimephasedReportingSyncModeDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public void InsertAssignmentBudgetBaselinesTimephasedData2_Obsolete(IEnumerable<ReportingAssignmentBudgetBaselineTimephasedDataUdtRecord> assignmentBudgetBaselinesTimephasedData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@assignmentBudgetBaselinesTimephasedData", ReportingAssignmentBudgetBaselineTimephasedDataUdtRecord.ToSqlDataRecords(assignmentBudgetBaselinesTimephasedData), "ReportingAssignmentBudgetBaselineTimephasedData");
		ExecuteStoredProcedureNoResult("MSP_Epm_SetAssignmentBudgetBaselineByDay2", sqlParameter);
	}

	public void InsertAssignmentBudgetBaselinesTimephasedData(IEnumerable<ReportingAssignmentBudgetBaselineTimephasedData2UdtRecord> assignmentBudgetBaselinesTimephasedData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@assignmentBudgetBaselinesTimephasedData", ReportingAssignmentBudgetBaselineTimephasedData2UdtRecord.ToSqlDataRecords(assignmentBudgetBaselinesTimephasedData), "ReportingAssignmentBudgetBaselineTimephasedData2");
		ExecuteStoredProcedureNoResult("MSP_Epm_SetAssignmentBudgetBaselineByDay3", sqlParameter);
	}

	[DAL.BuildVersionClassReference(typeof(TimephasedReportingSyncModeDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public void InsertTaskBudgetBaselinesTimephasedData2_Obsolete(IEnumerable<ReportingTaskBudgetBaselineTimephasedDataUdtRecord> taskBudgetBaselinesTimephasedData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@taskBudgetBaselinesTimephasedData", ReportingTaskBudgetBaselineTimephasedDataUdtRecord.ToSqlDataRecords(taskBudgetBaselinesTimephasedData), "ReportingTaskBudgetBaselineTimephasedData");
		ExecuteStoredProcedureNoResult("MSP_Epm_SetTaskBudgetBaselineByDay2", sqlParameter);
	}

	public void InsertTaskBudgetBaselinesTimephasedData(IEnumerable<ReportingTaskBudgetBaselineTimephasedData2UdtRecord> taskBudgetBaselinesTimephasedData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@taskBudgetBaselinesTimephasedData", ReportingTaskBudgetBaselineTimephasedData2UdtRecord.ToSqlDataRecords(taskBudgetBaselinesTimephasedData), "ReportingTaskBudgetBaselineTimephasedData2");
		ExecuteStoredProcedureNoResult("MSP_Epm_SetTaskBudgetBaselineByDay3", sqlParameter);
	}

	public void SetTasksWorkCostTimephasedData(Guid projectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_SetTaskWorkCostByDay", sqlParameter);
	}

	public void SetTaskWorkCostByDaySummaries(Guid projectUid, ISet<Guid> tasksNeedUpdate)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@tasksNeedUpdate", DAL.SubDal.IEnumerableToSqlDataRecords(tasksNeedUpdate, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		ExecuteStoredProcedureNoResult("MSP_Epm_SetTaskWorkCostByDaySummaries", sqlParameter, sqlParameter2);
	}

	protected void UpdateProject4(IEnumerable<ReportingProjectInfo3UdtRecord> projectsInfo)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projectsInfo", ReportingProjectInfo3UdtRecord.ToSqlDataRecords(projectsInfo), "ReportingProjectInfo3");
		ExecuteStoredProcedureNoResult("MSP_Epm_UpdateProject4", sqlParameter);
	}

	public void UpdateProjectWorkspaceInternalHRef(Guid projectUid, string projectWorkspaceInternalHRef)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ProjectWorkspaceInternalHRef", projectWorkspaceInternalHRef, SqlDbType.NVarChar, 1024, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_UpdateProjectWorkspaceInternalHRef", sqlParameter, sqlParameter2);
	}

	protected void UpdateExistingProjectTasks(IEnumerable<ReportingTaskInfoUdtRecord> updatedTasksInfo)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@updatedTasksInfo", ReportingTaskInfoUdtRecord.ToSqlDataRecords(updatedTasksInfo), "ReportingTaskInfo");
		ExecuteStoredProcedureNoResult("MSP_Epm_UpdateTask", sqlParameter);
	}

	public DataSet ExportIssuesRisksDeliverablesDocuments(string resClaims)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resClaims", resClaims, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportIssuesRisksDeliverablesDocuments", sqlParameter);
		dataSet.Tables[0].TableName = "Issues";
		dataSet.Tables[1].TableName = "Risks";
		dataSet.Tables[2].TableName = "Deliverables";
		dataSet.Tables[3].TableName = "Documents";
		dataSet.Tables[4].TableName = "ListItemAssociations";
		return dataSet;
	}

	public DataSet ExportUserProject(Guid projectUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserReportingProject", sqlParameter);
		dataSet.Tables[0].TableName = "Project";
		dataSet.Tables[1].TableName = "CustomFields";
		return dataSet;
	}

	public DataSet ExportUserReportingProjectAssignmentBaselineTimephasedData(Guid projectUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserReportingProjectAssignmentBaselineTimephasedData", sqlParameter);
		dataSet.Tables[0].TableName = "AssignmentBaselineTimephasedData";
		return dataSet;
	}

	public DataSet ExportUserProjectAssignments(Guid projectUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserReportingProjectAssignments", sqlParameter);
		dataSet.Tables[0].TableName = "Assignments";
		dataSet.Tables[1].TableName = "CustomFields";
		return dataSet;
	}

	public DataSet ExportUserReportingProjectAssignmentTimephasedData(Guid projectUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserReportingProjectAssignmentTimephasedData", sqlParameter);
		dataSet.Tables[0].TableName = "AssignmentTimephasedData";
		return dataSet;
	}

	public DataSet ExportUserReportingProjectList(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserReportingProjectList", sqlParameter);
		return dataSet;
	}

	public DataSet ExportUserReportingProjectResourcesData(Guid projectUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserReportingProjectResources", sqlParameter);
		dataSet.Tables[0].TableName = "Resources";
		dataSet.Tables[1].TableName = "CustomFields";
		return dataSet;
	}

	public DataSet ExportUserReportingProjectTaskAndAssignmentBaselineData(Guid projectUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserReportingProjectTaskAndAssignmentBaselineData", sqlParameter);
		dataSet.Tables[0].TableName = "TaskBaseline";
		dataSet.Tables[1].TableName = "AssignmentBaseline";
		return dataSet;
	}

	public DataSet ExportUserReportingProjectTaskBaselineTimephasedData(Guid projectUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserReportingProjectTaskBaselineTimephasedData", sqlParameter);
		dataSet.Tables[0].TableName = "TaskBaselineTimephasedData";
		return dataSet;
	}

	public DataSet ExportUserProjectTasks(Guid projectUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserReportingProjectTasks", sqlParameter);
		dataSet.Tables[0].TableName = "Tasks";
		dataSet.Tables[1].TableName = "CustomFields";
		return dataSet;
	}

	public DataSet ExportUserReportingProjectTaskTimephasedData(Guid projectUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserReportingProjectTaskTimephasedData", sqlParameter);
		dataSet.Tables[0].TableName = "TaskTimephasedData";
		return dataSet;
	}

	public DataSet ExportUserReportingResourcePlans(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserReportingResourcePlans", sqlParameter);
		dataSet.Tables[0].TableName = "Assignments";
		return dataSet;
	}

	public bool CheckProjectHasNullOwnerWssItems(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@hasNullOwners", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WSS_CheckProjectHasNullOwnerWssItems", sqlParameter, sqlParameter2);
		return (bool)sqlParameter2.Value;
	}

	public bool DeliverablesForProjectExists(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@Exists", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WSS_DeliverablesForProjectExists", sqlParameter, sqlParameter2);
		return (bool)sqlParameter2.Value;
	}

	public ReportingProjectsListDataSet GetWSSListOfAllProjects()
	{
		ReportingProjectsListDataSet reportingProjectsListDataSet = new ReportingProjectsListDataSet();
		reportingProjectsListDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingProjectsListDataSet, new string[1] { "ListOfProjects" }, "MSP_WSS_GetProjectList");
		return reportingProjectsListDataSet;
	}

	public DataSet GetProjectsWithNullOwnerWssItems()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_WSS_GetProjectsWithNullOwnerWssItems");
		return dataSet;
	}

	public DataSet ReadProjectIssuesAndRisks(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WSS_ReadProjectIssuesAndRisks", sqlParameter);
		return dataSet;
	}

	public DataSet ReadResourceIssues(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WSS_ReadResourceIssues", sqlParameter);
		return dataSet;
	}

	public DataSet ReadResourceRisks(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WSS_ReadResourceRisks", sqlParameter);
		return dataSet;
	}

	public DataSet ReadTaskIssuesAndRisks(Guid projUid, Guid taskUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@TASK_UID", taskUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WSS_ReadTaskIssuesAndRisks", sqlParameter, sqlParameter2);
		return dataSet;
	}
}
