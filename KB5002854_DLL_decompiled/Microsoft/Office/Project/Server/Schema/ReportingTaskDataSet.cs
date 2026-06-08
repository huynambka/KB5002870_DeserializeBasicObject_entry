using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Schema;

[DesignerCategory("code")]
[HelpKeyword("vs.data.DataSet")]
[Serializable]
[ToolboxItem(true)]
[XmlRoot("ReportingTaskDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingTaskDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void TaskDataRowChangeEventHandler(object sender, TaskDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class TaskDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnTaskUID;

		private DataColumn columnTaskParentUID;

		private DataColumn columnProjectUID;

		private DataColumn columnFixedCostAssignmentUID;

		private DataColumn columnTaskName;

		private DataColumn columnTaskOutlineLevel;

		private DataColumn columnTaskOutlineNumber;

		private DataColumn columnTaskIndex;

		private DataColumn columnTaskIsProjectSummary;

		private DataColumn columnTaskIsOverallocated;

		private DataColumn columnTaskIsMilestone;

		private DataColumn columnTaskIsCritical;

		private DataColumn columnTaskIsSummary;

		private DataColumn columnTaskFixedCost;

		private DataColumn columnTaskActualFixedCost;

		private DataColumn columnTaskCost;

		private DataColumn columnTaskOvertimeCost;

		private DataColumn columnTaskActualCost;

		private DataColumn columnTaskActualOvertimeCost;

		private DataColumn columnTaskWork;

		private DataColumn columnTaskOvertimeWork;

		private DataColumn columnTaskActualWork;

		private DataColumn columnTaskActualOvertimeWork;

		private DataColumn columnTaskDurationVariance;

		private DataColumn columnTaskStartVariance;

		private DataColumn columnTaskFinishVariance;

		private DataColumn columnTaskTotalSlack;

		private DataColumn columnTaskFreeSlack;

		private DataColumn columnTaskDuration;

		private DataColumn columnTaskDurationString;

		private DataColumn columnTaskActualDuration;

		private DataColumn columnTaskStartDate;

		private DataColumn columnTaskStartDateString;

		private DataColumn columnTaskFinishDate;

		private DataColumn columnTaskFinishDateString;

		private DataColumn columnTaskDeliverableStartDate;

		private DataColumn columnTaskDeliverableFinishDate;

		private DataColumn columnTaskActualStartDate;

		private DataColumn columnTaskActualFinishDate;

		private DataColumn columnTaskPercentCompleted;

		private DataColumn columnTaskPercentWorkCompleted;

		private DataColumn columnTaskPhysicalPercentCompleted;

		private DataColumn columnTaskACWP;

		private DataColumn columnTaskBCWP;

		private DataColumn columnTaskBCWS;

		private DataColumn columnTaskLevelingDelay;

		private DataColumn columnTaskPriority;

		private DataColumn columnTaskSPI;

		private DataColumn columnTaskTCPI;

		private DataColumn columnTaskVAC;

		private DataColumn columnTaskDeadline;

		private DataColumn columnTaskDurationIsEstimated;

		private DataColumn columnTaskEAC;

		private DataColumn columnTaskIsEffortDriven;

		private DataColumn columnTaskIsExternal;

		private DataColumn columnTaskIsRecurring;

		private DataColumn columnTaskCostVariance;

		private DataColumn columnTaskCV;

		private DataColumn columnTaskCPI;

		private DataColumn columnTaskEarlyFinish;

		private DataColumn columnTaskEarlyStart;

		private DataColumn columnTaskLateFinish;

		private DataColumn columnTaskLateStart;

		private DataColumn columnTaskSV;

		private DataColumn columnTaskWorkVariance;

		private DataColumn columnTaskIgnoresResourceCalendar;

		private DataColumn columnTaskClientUniqueId;

		private DataColumn columnTaskIsMarked;

		private DataColumn columnTaskIsActive;

		private DataColumn columnTaskIsManuallyScheduled;

		private DataColumn columnTaskWBS;

		private DataColumn columnTaskCreatedRevisionCounter;

		private DataColumn columnTaskModifiedRevisionCounter;

		private DataColumn columnTaskCreatedDate;

		private DataColumn columnTaskModifiedDate;

		private DataColumn columnTaskBudgetCost;

		private DataColumn columnTaskBudgetWork;

		private DataColumn columnTaskResourcePlanWork;

		private DataColumn columnTaskHyperLinkFriendlyName;

		private DataColumn columnTaskHyperLinkAddress;

		private DataColumn columnTaskHyperLinkSubAddress;

		private DataColumn columnTaskStatusManagerUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskUIDColumn => columnTaskUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskParentUIDColumn => columnTaskParentUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectUIDColumn => columnProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FixedCostAssignmentUIDColumn => columnFixedCostAssignmentUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskNameColumn => columnTaskName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskOutlineLevelColumn => columnTaskOutlineLevel;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskOutlineNumberColumn => columnTaskOutlineNumber;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskIndexColumn => columnTaskIndex;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskIsProjectSummaryColumn => columnTaskIsProjectSummary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskIsOverallocatedColumn => columnTaskIsOverallocated;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskIsMilestoneColumn => columnTaskIsMilestone;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskIsCriticalColumn => columnTaskIsCritical;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskIsSummaryColumn => columnTaskIsSummary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskFixedCostColumn => columnTaskFixedCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskActualFixedCostColumn => columnTaskActualFixedCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskCostColumn => columnTaskCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskOvertimeCostColumn => columnTaskOvertimeCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskActualCostColumn => columnTaskActualCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskActualOvertimeCostColumn => columnTaskActualOvertimeCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskWorkColumn => columnTaskWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskOvertimeWorkColumn => columnTaskOvertimeWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskActualWorkColumn => columnTaskActualWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskActualOvertimeWorkColumn => columnTaskActualOvertimeWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskDurationVarianceColumn => columnTaskDurationVariance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskStartVarianceColumn => columnTaskStartVariance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskFinishVarianceColumn => columnTaskFinishVariance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskTotalSlackColumn => columnTaskTotalSlack;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskFreeSlackColumn => columnTaskFreeSlack;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskDurationColumn => columnTaskDuration;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskDurationStringColumn => columnTaskDurationString;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskActualDurationColumn => columnTaskActualDuration;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskStartDateColumn => columnTaskStartDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskStartDateStringColumn => columnTaskStartDateString;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskFinishDateColumn => columnTaskFinishDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskFinishDateStringColumn => columnTaskFinishDateString;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskDeliverableStartDateColumn => columnTaskDeliverableStartDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskDeliverableFinishDateColumn => columnTaskDeliverableFinishDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskActualStartDateColumn => columnTaskActualStartDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskActualFinishDateColumn => columnTaskActualFinishDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskPercentCompletedColumn => columnTaskPercentCompleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskPercentWorkCompletedColumn => columnTaskPercentWorkCompleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskPhysicalPercentCompletedColumn => columnTaskPhysicalPercentCompleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskACWPColumn => columnTaskACWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBCWPColumn => columnTaskBCWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBCWSColumn => columnTaskBCWS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskLevelingDelayColumn => columnTaskLevelingDelay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskPriorityColumn => columnTaskPriority;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskSPIColumn => columnTaskSPI;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskTCPIColumn => columnTaskTCPI;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskVACColumn => columnTaskVAC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskDeadlineColumn => columnTaskDeadline;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskDurationIsEstimatedColumn => columnTaskDurationIsEstimated;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskEACColumn => columnTaskEAC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskIsEffortDrivenColumn => columnTaskIsEffortDriven;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskIsExternalColumn => columnTaskIsExternal;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskIsRecurringColumn => columnTaskIsRecurring;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskCostVarianceColumn => columnTaskCostVariance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskCVColumn => columnTaskCV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskCPIColumn => columnTaskCPI;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskEarlyFinishColumn => columnTaskEarlyFinish;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskEarlyStartColumn => columnTaskEarlyStart;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskLateFinishColumn => columnTaskLateFinish;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskLateStartColumn => columnTaskLateStart;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskSVColumn => columnTaskSV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskWorkVarianceColumn => columnTaskWorkVariance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskIgnoresResourceCalendarColumn => columnTaskIgnoresResourceCalendar;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskClientUniqueIdColumn => columnTaskClientUniqueId;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskIsMarkedColumn => columnTaskIsMarked;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskIsActiveColumn => columnTaskIsActive;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskIsManuallyScheduledColumn => columnTaskIsManuallyScheduled;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskWBSColumn => columnTaskWBS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskCreatedRevisionCounterColumn => columnTaskCreatedRevisionCounter;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskModifiedRevisionCounterColumn => columnTaskModifiedRevisionCounter;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskCreatedDateColumn => columnTaskCreatedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskModifiedDateColumn => columnTaskModifiedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBudgetCostColumn => columnTaskBudgetCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskBudgetWorkColumn => columnTaskBudgetWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskResourcePlanWorkColumn => columnTaskResourcePlanWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskHyperLinkFriendlyNameColumn => columnTaskHyperLinkFriendlyName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskHyperLinkAddressColumn => columnTaskHyperLinkAddress;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskHyperLinkSubAddressColumn => columnTaskHyperLinkSubAddress;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskStatusManagerUIDColumn => columnTaskStatusManagerUID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskDataRow this[int index] => (TaskDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskDataRowChangeEventHandler TaskDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskDataRowChangeEventHandler TaskDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskDataRowChangeEventHandler TaskDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event TaskDataRowChangeEventHandler TaskDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskDataDataTable()
		{
			base.TableName = "TaskData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TaskDataDataTable(DataTable table)
		{
			base.TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				base.CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				base.Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				base.Namespace = table.Namespace;
			}
			base.Prefix = table.Prefix;
			base.MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected TaskDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddTaskDataRow(TaskDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskDataRow AddTaskDataRow(Guid TaskUID, Guid TaskParentUID, Guid ProjectUID, Guid FixedCostAssignmentUID, string TaskName, short TaskOutlineLevel, string TaskOutlineNumber, int TaskIndex, bool TaskIsProjectSummary, bool TaskIsOverallocated, bool TaskIsMilestone, bool TaskIsCritical, bool TaskIsSummary, decimal TaskFixedCost, decimal TaskActualFixedCost, decimal TaskCost, decimal TaskOvertimeCost, decimal TaskActualCost, decimal TaskActualOvertimeCost, decimal TaskWork, decimal TaskOvertimeWork, decimal TaskActualWork, decimal TaskActualOvertimeWork, decimal TaskDurationVariance, decimal TaskStartVariance, decimal TaskFinishVariance, decimal TaskTotalSlack, decimal TaskFreeSlack, decimal TaskDuration, string TaskDurationString, decimal TaskActualDuration, DateTime TaskStartDate, string TaskStartDateString, DateTime TaskFinishDate, string TaskFinishDateString, DateTime TaskDeliverableStartDate, DateTime TaskDeliverableFinishDate, DateTime TaskActualStartDate, DateTime TaskActualFinishDate, short TaskPercentCompleted, short TaskPercentWorkCompleted, short TaskPhysicalPercentCompleted, decimal TaskACWP, decimal TaskBCWP, decimal TaskBCWS, decimal TaskLevelingDelay, short TaskPriority, decimal TaskSPI, decimal TaskTCPI, decimal TaskVAC, DateTime TaskDeadline, bool TaskDurationIsEstimated, decimal TaskEAC, bool TaskIsEffortDriven, bool TaskIsExternal, bool TaskIsRecurring, decimal TaskCostVariance, decimal TaskCV, decimal TaskCPI, DateTime TaskEarlyFinish, DateTime TaskEarlyStart, DateTime TaskLateFinish, DateTime TaskLateStart, decimal TaskSV, decimal TaskWorkVariance, bool TaskIgnoresResourceCalendar, int TaskClientUniqueId, bool TaskIsMarked, bool TaskIsActive, bool TaskIsManuallyScheduled, string TaskWBS, int TaskCreatedRevisionCounter, int TaskModifiedRevisionCounter, DateTime TaskCreatedDate, DateTime TaskModifiedDate, decimal TaskBudgetCost, decimal TaskBudgetWork, decimal TaskResourcePlanWork, string TaskHyperLinkFriendlyName, string TaskHyperLinkAddress, string TaskHyperLinkSubAddress, Guid TaskStatusManagerUID)
		{
			TaskDataRow taskDataRow = (TaskDataRow)NewRow();
			object[] itemArray = new object[82]
			{
				TaskUID, TaskParentUID, ProjectUID, FixedCostAssignmentUID, TaskName, TaskOutlineLevel, TaskOutlineNumber, TaskIndex, TaskIsProjectSummary, TaskIsOverallocated,
				TaskIsMilestone, TaskIsCritical, TaskIsSummary, TaskFixedCost, TaskActualFixedCost, TaskCost, TaskOvertimeCost, TaskActualCost, TaskActualOvertimeCost, TaskWork,
				TaskOvertimeWork, TaskActualWork, TaskActualOvertimeWork, TaskDurationVariance, TaskStartVariance, TaskFinishVariance, TaskTotalSlack, TaskFreeSlack, TaskDuration, TaskDurationString,
				TaskActualDuration, TaskStartDate, TaskStartDateString, TaskFinishDate, TaskFinishDateString, TaskDeliverableStartDate, TaskDeliverableFinishDate, TaskActualStartDate, TaskActualFinishDate, TaskPercentCompleted,
				TaskPercentWorkCompleted, TaskPhysicalPercentCompleted, TaskACWP, TaskBCWP, TaskBCWS, TaskLevelingDelay, TaskPriority, TaskSPI, TaskTCPI, TaskVAC,
				TaskDeadline, TaskDurationIsEstimated, TaskEAC, TaskIsEffortDriven, TaskIsExternal, TaskIsRecurring, TaskCostVariance, TaskCV, TaskCPI, TaskEarlyFinish,
				TaskEarlyStart, TaskLateFinish, TaskLateStart, TaskSV, TaskWorkVariance, TaskIgnoresResourceCalendar, TaskClientUniqueId, TaskIsMarked, TaskIsActive, TaskIsManuallyScheduled,
				TaskWBS, TaskCreatedRevisionCounter, TaskModifiedRevisionCounter, TaskCreatedDate, TaskModifiedDate, TaskBudgetCost, TaskBudgetWork, TaskResourcePlanWork, TaskHyperLinkFriendlyName, TaskHyperLinkAddress,
				TaskHyperLinkSubAddress, TaskStatusManagerUID
			};
			taskDataRow.ItemArray = itemArray;
			base.Rows.Add(taskDataRow);
			return taskDataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskDataRow FindByTaskUID(Guid TaskUID)
		{
			return (TaskDataRow)base.Rows.Find(new object[1] { TaskUID });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public virtual IEnumerator GetEnumerator()
		{
			return base.Rows.GetEnumerator();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			TaskDataDataTable taskDataDataTable = (TaskDataDataTable)base.Clone();
			taskDataDataTable.InitVars();
			return taskDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new TaskDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnTaskUID = base.Columns["TaskUID"];
			columnTaskParentUID = base.Columns["TaskParentUID"];
			columnProjectUID = base.Columns["ProjectUID"];
			columnFixedCostAssignmentUID = base.Columns["FixedCostAssignmentUID"];
			columnTaskName = base.Columns["TaskName"];
			columnTaskOutlineLevel = base.Columns["TaskOutlineLevel"];
			columnTaskOutlineNumber = base.Columns["TaskOutlineNumber"];
			columnTaskIndex = base.Columns["TaskIndex"];
			columnTaskIsProjectSummary = base.Columns["TaskIsProjectSummary"];
			columnTaskIsOverallocated = base.Columns["TaskIsOverallocated"];
			columnTaskIsMilestone = base.Columns["TaskIsMilestone"];
			columnTaskIsCritical = base.Columns["TaskIsCritical"];
			columnTaskIsSummary = base.Columns["TaskIsSummary"];
			columnTaskFixedCost = base.Columns["TaskFixedCost"];
			columnTaskActualFixedCost = base.Columns["TaskActualFixedCost"];
			columnTaskCost = base.Columns["TaskCost"];
			columnTaskOvertimeCost = base.Columns["TaskOvertimeCost"];
			columnTaskActualCost = base.Columns["TaskActualCost"];
			columnTaskActualOvertimeCost = base.Columns["TaskActualOvertimeCost"];
			columnTaskWork = base.Columns["TaskWork"];
			columnTaskOvertimeWork = base.Columns["TaskOvertimeWork"];
			columnTaskActualWork = base.Columns["TaskActualWork"];
			columnTaskActualOvertimeWork = base.Columns["TaskActualOvertimeWork"];
			columnTaskDurationVariance = base.Columns["TaskDurationVariance"];
			columnTaskStartVariance = base.Columns["TaskStartVariance"];
			columnTaskFinishVariance = base.Columns["TaskFinishVariance"];
			columnTaskTotalSlack = base.Columns["TaskTotalSlack"];
			columnTaskFreeSlack = base.Columns["TaskFreeSlack"];
			columnTaskDuration = base.Columns["TaskDuration"];
			columnTaskDurationString = base.Columns["TaskDurationString"];
			columnTaskActualDuration = base.Columns["TaskActualDuration"];
			columnTaskStartDate = base.Columns["TaskStartDate"];
			columnTaskStartDateString = base.Columns["TaskStartDateString"];
			columnTaskFinishDate = base.Columns["TaskFinishDate"];
			columnTaskFinishDateString = base.Columns["TaskFinishDateString"];
			columnTaskDeliverableStartDate = base.Columns["TaskDeliverableStartDate"];
			columnTaskDeliverableFinishDate = base.Columns["TaskDeliverableFinishDate"];
			columnTaskActualStartDate = base.Columns["TaskActualStartDate"];
			columnTaskActualFinishDate = base.Columns["TaskActualFinishDate"];
			columnTaskPercentCompleted = base.Columns["TaskPercentCompleted"];
			columnTaskPercentWorkCompleted = base.Columns["TaskPercentWorkCompleted"];
			columnTaskPhysicalPercentCompleted = base.Columns["TaskPhysicalPercentCompleted"];
			columnTaskACWP = base.Columns["TaskACWP"];
			columnTaskBCWP = base.Columns["TaskBCWP"];
			columnTaskBCWS = base.Columns["TaskBCWS"];
			columnTaskLevelingDelay = base.Columns["TaskLevelingDelay"];
			columnTaskPriority = base.Columns["TaskPriority"];
			columnTaskSPI = base.Columns["TaskSPI"];
			columnTaskTCPI = base.Columns["TaskTCPI"];
			columnTaskVAC = base.Columns["TaskVAC"];
			columnTaskDeadline = base.Columns["TaskDeadline"];
			columnTaskDurationIsEstimated = base.Columns["TaskDurationIsEstimated"];
			columnTaskEAC = base.Columns["TaskEAC"];
			columnTaskIsEffortDriven = base.Columns["TaskIsEffortDriven"];
			columnTaskIsExternal = base.Columns["TaskIsExternal"];
			columnTaskIsRecurring = base.Columns["TaskIsRecurring"];
			columnTaskCostVariance = base.Columns["TaskCostVariance"];
			columnTaskCV = base.Columns["TaskCV"];
			columnTaskCPI = base.Columns["TaskCPI"];
			columnTaskEarlyFinish = base.Columns["TaskEarlyFinish"];
			columnTaskEarlyStart = base.Columns["TaskEarlyStart"];
			columnTaskLateFinish = base.Columns["TaskLateFinish"];
			columnTaskLateStart = base.Columns["TaskLateStart"];
			columnTaskSV = base.Columns["TaskSV"];
			columnTaskWorkVariance = base.Columns["TaskWorkVariance"];
			columnTaskIgnoresResourceCalendar = base.Columns["TaskIgnoresResourceCalendar"];
			columnTaskClientUniqueId = base.Columns["TaskClientUniqueId"];
			columnTaskIsMarked = base.Columns["TaskIsMarked"];
			columnTaskIsActive = base.Columns["TaskIsActive"];
			columnTaskIsManuallyScheduled = base.Columns["TaskIsManuallyScheduled"];
			columnTaskWBS = base.Columns["TaskWBS"];
			columnTaskCreatedRevisionCounter = base.Columns["TaskCreatedRevisionCounter"];
			columnTaskModifiedRevisionCounter = base.Columns["TaskModifiedRevisionCounter"];
			columnTaskCreatedDate = base.Columns["TaskCreatedDate"];
			columnTaskModifiedDate = base.Columns["TaskModifiedDate"];
			columnTaskBudgetCost = base.Columns["TaskBudgetCost"];
			columnTaskBudgetWork = base.Columns["TaskBudgetWork"];
			columnTaskResourcePlanWork = base.Columns["TaskResourcePlanWork"];
			columnTaskHyperLinkFriendlyName = base.Columns["TaskHyperLinkFriendlyName"];
			columnTaskHyperLinkAddress = base.Columns["TaskHyperLinkAddress"];
			columnTaskHyperLinkSubAddress = base.Columns["TaskHyperLinkSubAddress"];
			columnTaskStatusManagerUID = base.Columns["TaskStatusManagerUID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnTaskUID = new DataColumn("TaskUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTaskUID);
			columnTaskParentUID = new DataColumn("TaskParentUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTaskParentUID);
			columnProjectUID = new DataColumn("ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnProjectUID);
			columnFixedCostAssignmentUID = new DataColumn("FixedCostAssignmentUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnFixedCostAssignmentUID);
			columnTaskName = new DataColumn("TaskName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTaskName);
			columnTaskOutlineLevel = new DataColumn("TaskOutlineLevel", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTaskOutlineLevel);
			columnTaskOutlineNumber = new DataColumn("TaskOutlineNumber", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTaskOutlineNumber);
			columnTaskIndex = new DataColumn("TaskIndex", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTaskIndex);
			columnTaskIsProjectSummary = new DataColumn("TaskIsProjectSummary", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTaskIsProjectSummary);
			columnTaskIsOverallocated = new DataColumn("TaskIsOverallocated", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTaskIsOverallocated);
			columnTaskIsMilestone = new DataColumn("TaskIsMilestone", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTaskIsMilestone);
			columnTaskIsCritical = new DataColumn("TaskIsCritical", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTaskIsCritical);
			columnTaskIsSummary = new DataColumn("TaskIsSummary", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTaskIsSummary);
			columnTaskFixedCost = new DataColumn("TaskFixedCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskFixedCost);
			columnTaskActualFixedCost = new DataColumn("TaskActualFixedCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskActualFixedCost);
			columnTaskCost = new DataColumn("TaskCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskCost);
			columnTaskOvertimeCost = new DataColumn("TaskOvertimeCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskOvertimeCost);
			columnTaskActualCost = new DataColumn("TaskActualCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskActualCost);
			columnTaskActualOvertimeCost = new DataColumn("TaskActualOvertimeCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskActualOvertimeCost);
			columnTaskWork = new DataColumn("TaskWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskWork);
			columnTaskOvertimeWork = new DataColumn("TaskOvertimeWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskOvertimeWork);
			columnTaskActualWork = new DataColumn("TaskActualWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskActualWork);
			columnTaskActualOvertimeWork = new DataColumn("TaskActualOvertimeWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskActualOvertimeWork);
			columnTaskDurationVariance = new DataColumn("TaskDurationVariance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskDurationVariance);
			columnTaskStartVariance = new DataColumn("TaskStartVariance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskStartVariance);
			columnTaskFinishVariance = new DataColumn("TaskFinishVariance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskFinishVariance);
			columnTaskTotalSlack = new DataColumn("TaskTotalSlack", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskTotalSlack);
			columnTaskFreeSlack = new DataColumn("TaskFreeSlack", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskFreeSlack);
			columnTaskDuration = new DataColumn("TaskDuration", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskDuration);
			columnTaskDurationString = new DataColumn("TaskDurationString", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTaskDurationString);
			columnTaskActualDuration = new DataColumn("TaskActualDuration", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskActualDuration);
			columnTaskStartDate = new DataColumn("TaskStartDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskStartDate);
			columnTaskStartDateString = new DataColumn("TaskStartDateString", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTaskStartDateString);
			columnTaskFinishDate = new DataColumn("TaskFinishDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskFinishDate);
			columnTaskFinishDateString = new DataColumn("TaskFinishDateString", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTaskFinishDateString);
			columnTaskDeliverableStartDate = new DataColumn("TaskDeliverableStartDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskDeliverableStartDate);
			columnTaskDeliverableFinishDate = new DataColumn("TaskDeliverableFinishDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskDeliverableFinishDate);
			columnTaskActualStartDate = new DataColumn("TaskActualStartDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskActualStartDate);
			columnTaskActualFinishDate = new DataColumn("TaskActualFinishDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskActualFinishDate);
			columnTaskPercentCompleted = new DataColumn("TaskPercentCompleted", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTaskPercentCompleted);
			columnTaskPercentWorkCompleted = new DataColumn("TaskPercentWorkCompleted", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTaskPercentWorkCompleted);
			columnTaskPhysicalPercentCompleted = new DataColumn("TaskPhysicalPercentCompleted", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTaskPhysicalPercentCompleted);
			columnTaskACWP = new DataColumn("TaskACWP", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskACWP);
			columnTaskBCWP = new DataColumn("TaskBCWP", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskBCWP);
			columnTaskBCWS = new DataColumn("TaskBCWS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskBCWS);
			columnTaskLevelingDelay = new DataColumn("TaskLevelingDelay", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskLevelingDelay);
			columnTaskPriority = new DataColumn("TaskPriority", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnTaskPriority);
			columnTaskSPI = new DataColumn("TaskSPI", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskSPI);
			columnTaskTCPI = new DataColumn("TaskTCPI", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskTCPI);
			columnTaskVAC = new DataColumn("TaskVAC", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskVAC);
			columnTaskDeadline = new DataColumn("TaskDeadline", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskDeadline);
			columnTaskDurationIsEstimated = new DataColumn("TaskDurationIsEstimated", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTaskDurationIsEstimated);
			columnTaskEAC = new DataColumn("TaskEAC", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskEAC);
			columnTaskIsEffortDriven = new DataColumn("TaskIsEffortDriven", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTaskIsEffortDriven);
			columnTaskIsExternal = new DataColumn("TaskIsExternal", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTaskIsExternal);
			columnTaskIsRecurring = new DataColumn("TaskIsRecurring", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTaskIsRecurring);
			columnTaskCostVariance = new DataColumn("TaskCostVariance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskCostVariance);
			columnTaskCV = new DataColumn("TaskCV", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskCV);
			columnTaskCPI = new DataColumn("TaskCPI", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskCPI);
			columnTaskEarlyFinish = new DataColumn("TaskEarlyFinish", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskEarlyFinish);
			columnTaskEarlyStart = new DataColumn("TaskEarlyStart", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskEarlyStart);
			columnTaskLateFinish = new DataColumn("TaskLateFinish", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskLateFinish);
			columnTaskLateStart = new DataColumn("TaskLateStart", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskLateStart);
			columnTaskSV = new DataColumn("TaskSV", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskSV);
			columnTaskWorkVariance = new DataColumn("TaskWorkVariance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskWorkVariance);
			columnTaskIgnoresResourceCalendar = new DataColumn("TaskIgnoresResourceCalendar", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTaskIgnoresResourceCalendar);
			columnTaskClientUniqueId = new DataColumn("TaskClientUniqueId", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTaskClientUniqueId);
			columnTaskIsMarked = new DataColumn("TaskIsMarked", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTaskIsMarked);
			columnTaskIsActive = new DataColumn("TaskIsActive", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTaskIsActive);
			columnTaskIsManuallyScheduled = new DataColumn("TaskIsManuallyScheduled", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnTaskIsManuallyScheduled);
			columnTaskWBS = new DataColumn("TaskWBS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTaskWBS);
			columnTaskCreatedRevisionCounter = new DataColumn("TaskCreatedRevisionCounter", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTaskCreatedRevisionCounter);
			columnTaskModifiedRevisionCounter = new DataColumn("TaskModifiedRevisionCounter", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnTaskModifiedRevisionCounter);
			columnTaskCreatedDate = new DataColumn("TaskCreatedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskCreatedDate);
			columnTaskModifiedDate = new DataColumn("TaskModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnTaskModifiedDate);
			columnTaskBudgetCost = new DataColumn("TaskBudgetCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskBudgetCost);
			columnTaskBudgetWork = new DataColumn("TaskBudgetWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskBudgetWork);
			columnTaskResourcePlanWork = new DataColumn("TaskResourcePlanWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaskResourcePlanWork);
			columnTaskHyperLinkFriendlyName = new DataColumn("TaskHyperLinkFriendlyName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTaskHyperLinkFriendlyName);
			columnTaskHyperLinkAddress = new DataColumn("TaskHyperLinkAddress", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTaskHyperLinkAddress);
			columnTaskHyperLinkSubAddress = new DataColumn("TaskHyperLinkSubAddress", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTaskHyperLinkSubAddress);
			columnTaskStatusManagerUID = new DataColumn("TaskStatusManagerUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTaskStatusManagerUID);
			base.Constraints.Add(new UniqueConstraint("ReportingTaskDataSetKey1", new DataColumn[1] { columnTaskUID }, isPrimaryKey: true));
			columnTaskUID.AllowDBNull = false;
			columnTaskUID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskDataRow NewTaskDataRow()
		{
			return (TaskDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new TaskDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(TaskDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.TaskDataRowChanged != null)
			{
				this.TaskDataRowChanged(this, new TaskDataRowChangeEvent((TaskDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.TaskDataRowChanging != null)
			{
				this.TaskDataRowChanging(this, new TaskDataRowChangeEvent((TaskDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.TaskDataRowDeleted != null)
			{
				this.TaskDataRowDeleted(this, new TaskDataRowChangeEvent((TaskDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.TaskDataRowDeleting != null)
			{
				this.TaskDataRowDeleting(this, new TaskDataRowChangeEvent((TaskDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveTaskDataRow(TaskDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingTaskDataSet reportingTaskDataSet = new ReportingTaskDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = reportingTaskDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "TaskDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingTaskDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	public class TaskDataRow : DataRow
	{
		private TaskDataDataTable tableTaskData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TaskUID
		{
			get
			{
				return (Guid)base[tableTaskData.TaskUIDColumn];
			}
			set
			{
				base[tableTaskData.TaskUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TaskParentUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTaskData.TaskParentUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskParentUID' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskParentUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ProjectUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTaskData.ProjectUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectUID' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.ProjectUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid FixedCostAssignmentUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTaskData.FixedCostAssignmentUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'FixedCostAssignmentUID' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.FixedCostAssignmentUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TaskName
		{
			get
			{
				try
				{
					return (string)base[tableTaskData.TaskNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskName' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TaskOutlineLevel
		{
			get
			{
				try
				{
					return (short)base[tableTaskData.TaskOutlineLevelColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskOutlineLevel' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskOutlineLevelColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TaskOutlineNumber
		{
			get
			{
				try
				{
					return (string)base[tableTaskData.TaskOutlineNumberColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskOutlineNumber' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskOutlineNumberColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TaskIndex
		{
			get
			{
				try
				{
					return (int)base[tableTaskData.TaskIndexColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskIndex' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskIndexColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TaskIsProjectSummary
		{
			get
			{
				try
				{
					return (bool)base[tableTaskData.TaskIsProjectSummaryColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskIsProjectSummary' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskIsProjectSummaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TaskIsOverallocated
		{
			get
			{
				try
				{
					return (bool)base[tableTaskData.TaskIsOverallocatedColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskIsOverallocated' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskIsOverallocatedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TaskIsMilestone
		{
			get
			{
				try
				{
					return (bool)base[tableTaskData.TaskIsMilestoneColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskIsMilestone' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskIsMilestoneColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TaskIsCritical
		{
			get
			{
				try
				{
					return (bool)base[tableTaskData.TaskIsCriticalColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskIsCritical' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskIsCriticalColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TaskIsSummary
		{
			get
			{
				try
				{
					return (bool)base[tableTaskData.TaskIsSummaryColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskIsSummary' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskIsSummaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskFixedCost
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskFixedCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskFixedCost' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskFixedCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskActualFixedCost
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskActualFixedCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskActualFixedCost' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskActualFixedCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskCost
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskCost' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskOvertimeCost
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskOvertimeCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskOvertimeCost' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskOvertimeCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskActualCost
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskActualCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskActualCost' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskActualCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskActualOvertimeCost
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskActualOvertimeCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskActualOvertimeCost' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskActualOvertimeCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskWork
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskWork' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskOvertimeWork
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskOvertimeWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskOvertimeWork' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskOvertimeWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskActualWork
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskActualWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskActualWork' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskActualWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskActualOvertimeWork
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskActualOvertimeWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskActualOvertimeWork' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskActualOvertimeWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskDurationVariance
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskDurationVarianceColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskDurationVariance' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskDurationVarianceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskStartVariance
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskStartVarianceColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskStartVariance' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskStartVarianceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskFinishVariance
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskFinishVarianceColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskFinishVariance' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskFinishVarianceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskTotalSlack
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskTotalSlackColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskTotalSlack' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskTotalSlackColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskFreeSlack
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskFreeSlackColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskFreeSlack' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskFreeSlackColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskDuration
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskDurationColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskDuration' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskDurationColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TaskDurationString
		{
			get
			{
				try
				{
					return (string)base[tableTaskData.TaskDurationStringColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskDurationString' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskDurationStringColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskActualDuration
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskActualDurationColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskActualDuration' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskActualDurationColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskStartDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskData.TaskStartDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskStartDate' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskStartDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TaskStartDateString
		{
			get
			{
				try
				{
					return (string)base[tableTaskData.TaskStartDateStringColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskStartDateString' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskStartDateStringColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskFinishDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskData.TaskFinishDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskFinishDate' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskFinishDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TaskFinishDateString
		{
			get
			{
				try
				{
					return (string)base[tableTaskData.TaskFinishDateStringColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskFinishDateString' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskFinishDateStringColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskDeliverableStartDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskData.TaskDeliverableStartDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskDeliverableStartDate' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskDeliverableStartDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskDeliverableFinishDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskData.TaskDeliverableFinishDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskDeliverableFinishDate' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskDeliverableFinishDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskActualStartDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskData.TaskActualStartDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskActualStartDate' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskActualStartDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskActualFinishDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskData.TaskActualFinishDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskActualFinishDate' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskActualFinishDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TaskPercentCompleted
		{
			get
			{
				try
				{
					return (short)base[tableTaskData.TaskPercentCompletedColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskPercentCompleted' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskPercentCompletedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TaskPercentWorkCompleted
		{
			get
			{
				try
				{
					return (short)base[tableTaskData.TaskPercentWorkCompletedColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskPercentWorkCompleted' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskPercentWorkCompletedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TaskPhysicalPercentCompleted
		{
			get
			{
				try
				{
					return (short)base[tableTaskData.TaskPhysicalPercentCompletedColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskPhysicalPercentCompleted' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskPhysicalPercentCompletedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskACWP
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskACWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskACWP' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskACWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskBCWP
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskBCWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBCWP' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskBCWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskBCWS
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskBCWSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBCWS' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskBCWSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskLevelingDelay
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskLevelingDelayColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskLevelingDelay' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskLevelingDelayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short TaskPriority
		{
			get
			{
				try
				{
					return (short)base[tableTaskData.TaskPriorityColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskPriority' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskPriorityColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskSPI
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskSPIColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskSPI' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskSPIColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskTCPI
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskTCPIColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskTCPI' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskTCPIColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskVAC
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskVACColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskVAC' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskVACColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskDeadline
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskData.TaskDeadlineColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskDeadline' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskDeadlineColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TaskDurationIsEstimated
		{
			get
			{
				try
				{
					return (bool)base[tableTaskData.TaskDurationIsEstimatedColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskDurationIsEstimated' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskDurationIsEstimatedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskEAC
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskEACColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskEAC' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskEACColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TaskIsEffortDriven
		{
			get
			{
				try
				{
					return (bool)base[tableTaskData.TaskIsEffortDrivenColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskIsEffortDriven' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskIsEffortDrivenColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TaskIsExternal
		{
			get
			{
				try
				{
					return (bool)base[tableTaskData.TaskIsExternalColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskIsExternal' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskIsExternalColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TaskIsRecurring
		{
			get
			{
				try
				{
					return (bool)base[tableTaskData.TaskIsRecurringColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskIsRecurring' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskIsRecurringColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskCostVariance
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskCostVarianceColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskCostVariance' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskCostVarianceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskCV
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskCVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskCV' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskCVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskCPI
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskCPIColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskCPI' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskCPIColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskEarlyFinish
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskData.TaskEarlyFinishColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskEarlyFinish' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskEarlyFinishColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskEarlyStart
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskData.TaskEarlyStartColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskEarlyStart' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskEarlyStartColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskLateFinish
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskData.TaskLateFinishColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskLateFinish' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskLateFinishColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskLateStart
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskData.TaskLateStartColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskLateStart' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskLateStartColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskSV
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskSVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskSV' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskSVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskWorkVariance
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskWorkVarianceColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskWorkVariance' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskWorkVarianceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TaskIgnoresResourceCalendar
		{
			get
			{
				try
				{
					return (bool)base[tableTaskData.TaskIgnoresResourceCalendarColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskIgnoresResourceCalendar' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskIgnoresResourceCalendarColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TaskClientUniqueId
		{
			get
			{
				try
				{
					return (int)base[tableTaskData.TaskClientUniqueIdColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskClientUniqueId' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskClientUniqueIdColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TaskIsMarked
		{
			get
			{
				try
				{
					return (bool)base[tableTaskData.TaskIsMarkedColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskIsMarked' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskIsMarkedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TaskIsActive
		{
			get
			{
				try
				{
					return (bool)base[tableTaskData.TaskIsActiveColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskIsActive' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskIsActiveColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool TaskIsManuallyScheduled
		{
			get
			{
				try
				{
					return (bool)base[tableTaskData.TaskIsManuallyScheduledColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskIsManuallyScheduled' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskIsManuallyScheduledColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TaskWBS
		{
			get
			{
				try
				{
					return (string)base[tableTaskData.TaskWBSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskWBS' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskWBSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TaskCreatedRevisionCounter
		{
			get
			{
				try
				{
					return (int)base[tableTaskData.TaskCreatedRevisionCounterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskCreatedRevisionCounter' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskCreatedRevisionCounterColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int TaskModifiedRevisionCounter
		{
			get
			{
				try
				{
					return (int)base[tableTaskData.TaskModifiedRevisionCounterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskModifiedRevisionCounter' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskModifiedRevisionCounterColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskCreatedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskData.TaskCreatedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskCreatedDate' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskCreatedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime TaskModifiedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableTaskData.TaskModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskModifiedDate' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskModifiedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskBudgetCost
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskBudgetCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBudgetCost' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskBudgetCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskBudgetWork
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskBudgetWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskBudgetWork' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskBudgetWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TaskResourcePlanWork
		{
			get
			{
				try
				{
					return (decimal)base[tableTaskData.TaskResourcePlanWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskResourcePlanWork' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskResourcePlanWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TaskHyperLinkFriendlyName
		{
			get
			{
				try
				{
					return (string)base[tableTaskData.TaskHyperLinkFriendlyNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskHyperLinkFriendlyName' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskHyperLinkFriendlyNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TaskHyperLinkAddress
		{
			get
			{
				try
				{
					return (string)base[tableTaskData.TaskHyperLinkAddressColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskHyperLinkAddress' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskHyperLinkAddressColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TaskHyperLinkSubAddress
		{
			get
			{
				try
				{
					return (string)base[tableTaskData.TaskHyperLinkSubAddressColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskHyperLinkSubAddress' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskHyperLinkSubAddressColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TaskStatusManagerUID
		{
			get
			{
				try
				{
					return (Guid)base[tableTaskData.TaskStatusManagerUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskStatusManagerUID' in table 'TaskData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableTaskData.TaskStatusManagerUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal TaskDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableTaskData = (TaskDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskParentUIDNull()
		{
			return IsNull(tableTaskData.TaskParentUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskParentUIDNull()
		{
			base[tableTaskData.TaskParentUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectUIDNull()
		{
			return IsNull(tableTaskData.ProjectUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectUIDNull()
		{
			base[tableTaskData.ProjectUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFixedCostAssignmentUIDNull()
		{
			return IsNull(tableTaskData.FixedCostAssignmentUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFixedCostAssignmentUIDNull()
		{
			base[tableTaskData.FixedCostAssignmentUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskNameNull()
		{
			return IsNull(tableTaskData.TaskNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskNameNull()
		{
			base[tableTaskData.TaskNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskOutlineLevelNull()
		{
			return IsNull(tableTaskData.TaskOutlineLevelColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskOutlineLevelNull()
		{
			base[tableTaskData.TaskOutlineLevelColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskOutlineNumberNull()
		{
			return IsNull(tableTaskData.TaskOutlineNumberColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskOutlineNumberNull()
		{
			base[tableTaskData.TaskOutlineNumberColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskIndexNull()
		{
			return IsNull(tableTaskData.TaskIndexColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskIndexNull()
		{
			base[tableTaskData.TaskIndexColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskIsProjectSummaryNull()
		{
			return IsNull(tableTaskData.TaskIsProjectSummaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskIsProjectSummaryNull()
		{
			base[tableTaskData.TaskIsProjectSummaryColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskIsOverallocatedNull()
		{
			return IsNull(tableTaskData.TaskIsOverallocatedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskIsOverallocatedNull()
		{
			base[tableTaskData.TaskIsOverallocatedColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskIsMilestoneNull()
		{
			return IsNull(tableTaskData.TaskIsMilestoneColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskIsMilestoneNull()
		{
			base[tableTaskData.TaskIsMilestoneColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskIsCriticalNull()
		{
			return IsNull(tableTaskData.TaskIsCriticalColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskIsCriticalNull()
		{
			base[tableTaskData.TaskIsCriticalColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskIsSummaryNull()
		{
			return IsNull(tableTaskData.TaskIsSummaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskIsSummaryNull()
		{
			base[tableTaskData.TaskIsSummaryColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskFixedCostNull()
		{
			return IsNull(tableTaskData.TaskFixedCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskFixedCostNull()
		{
			base[tableTaskData.TaskFixedCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskActualFixedCostNull()
		{
			return IsNull(tableTaskData.TaskActualFixedCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskActualFixedCostNull()
		{
			base[tableTaskData.TaskActualFixedCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskCostNull()
		{
			return IsNull(tableTaskData.TaskCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskCostNull()
		{
			base[tableTaskData.TaskCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskOvertimeCostNull()
		{
			return IsNull(tableTaskData.TaskOvertimeCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskOvertimeCostNull()
		{
			base[tableTaskData.TaskOvertimeCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskActualCostNull()
		{
			return IsNull(tableTaskData.TaskActualCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskActualCostNull()
		{
			base[tableTaskData.TaskActualCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskActualOvertimeCostNull()
		{
			return IsNull(tableTaskData.TaskActualOvertimeCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskActualOvertimeCostNull()
		{
			base[tableTaskData.TaskActualOvertimeCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskWorkNull()
		{
			return IsNull(tableTaskData.TaskWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskWorkNull()
		{
			base[tableTaskData.TaskWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskOvertimeWorkNull()
		{
			return IsNull(tableTaskData.TaskOvertimeWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskOvertimeWorkNull()
		{
			base[tableTaskData.TaskOvertimeWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskActualWorkNull()
		{
			return IsNull(tableTaskData.TaskActualWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskActualWorkNull()
		{
			base[tableTaskData.TaskActualWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskActualOvertimeWorkNull()
		{
			return IsNull(tableTaskData.TaskActualOvertimeWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskActualOvertimeWorkNull()
		{
			base[tableTaskData.TaskActualOvertimeWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskDurationVarianceNull()
		{
			return IsNull(tableTaskData.TaskDurationVarianceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskDurationVarianceNull()
		{
			base[tableTaskData.TaskDurationVarianceColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskStartVarianceNull()
		{
			return IsNull(tableTaskData.TaskStartVarianceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskStartVarianceNull()
		{
			base[tableTaskData.TaskStartVarianceColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskFinishVarianceNull()
		{
			return IsNull(tableTaskData.TaskFinishVarianceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskFinishVarianceNull()
		{
			base[tableTaskData.TaskFinishVarianceColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskTotalSlackNull()
		{
			return IsNull(tableTaskData.TaskTotalSlackColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskTotalSlackNull()
		{
			base[tableTaskData.TaskTotalSlackColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskFreeSlackNull()
		{
			return IsNull(tableTaskData.TaskFreeSlackColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskFreeSlackNull()
		{
			base[tableTaskData.TaskFreeSlackColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskDurationNull()
		{
			return IsNull(tableTaskData.TaskDurationColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskDurationNull()
		{
			base[tableTaskData.TaskDurationColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskDurationStringNull()
		{
			return IsNull(tableTaskData.TaskDurationStringColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskDurationStringNull()
		{
			base[tableTaskData.TaskDurationStringColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskActualDurationNull()
		{
			return IsNull(tableTaskData.TaskActualDurationColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskActualDurationNull()
		{
			base[tableTaskData.TaskActualDurationColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskStartDateNull()
		{
			return IsNull(tableTaskData.TaskStartDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskStartDateNull()
		{
			base[tableTaskData.TaskStartDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskStartDateStringNull()
		{
			return IsNull(tableTaskData.TaskStartDateStringColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskStartDateStringNull()
		{
			base[tableTaskData.TaskStartDateStringColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskFinishDateNull()
		{
			return IsNull(tableTaskData.TaskFinishDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskFinishDateNull()
		{
			base[tableTaskData.TaskFinishDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskFinishDateStringNull()
		{
			return IsNull(tableTaskData.TaskFinishDateStringColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskFinishDateStringNull()
		{
			base[tableTaskData.TaskFinishDateStringColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskDeliverableStartDateNull()
		{
			return IsNull(tableTaskData.TaskDeliverableStartDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskDeliverableStartDateNull()
		{
			base[tableTaskData.TaskDeliverableStartDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskDeliverableFinishDateNull()
		{
			return IsNull(tableTaskData.TaskDeliverableFinishDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskDeliverableFinishDateNull()
		{
			base[tableTaskData.TaskDeliverableFinishDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskActualStartDateNull()
		{
			return IsNull(tableTaskData.TaskActualStartDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskActualStartDateNull()
		{
			base[tableTaskData.TaskActualStartDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskActualFinishDateNull()
		{
			return IsNull(tableTaskData.TaskActualFinishDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskActualFinishDateNull()
		{
			base[tableTaskData.TaskActualFinishDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskPercentCompletedNull()
		{
			return IsNull(tableTaskData.TaskPercentCompletedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskPercentCompletedNull()
		{
			base[tableTaskData.TaskPercentCompletedColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskPercentWorkCompletedNull()
		{
			return IsNull(tableTaskData.TaskPercentWorkCompletedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskPercentWorkCompletedNull()
		{
			base[tableTaskData.TaskPercentWorkCompletedColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskPhysicalPercentCompletedNull()
		{
			return IsNull(tableTaskData.TaskPhysicalPercentCompletedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskPhysicalPercentCompletedNull()
		{
			base[tableTaskData.TaskPhysicalPercentCompletedColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskACWPNull()
		{
			return IsNull(tableTaskData.TaskACWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskACWPNull()
		{
			base[tableTaskData.TaskACWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBCWPNull()
		{
			return IsNull(tableTaskData.TaskBCWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBCWPNull()
		{
			base[tableTaskData.TaskBCWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBCWSNull()
		{
			return IsNull(tableTaskData.TaskBCWSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBCWSNull()
		{
			base[tableTaskData.TaskBCWSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskLevelingDelayNull()
		{
			return IsNull(tableTaskData.TaskLevelingDelayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskLevelingDelayNull()
		{
			base[tableTaskData.TaskLevelingDelayColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskPriorityNull()
		{
			return IsNull(tableTaskData.TaskPriorityColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskPriorityNull()
		{
			base[tableTaskData.TaskPriorityColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskSPINull()
		{
			return IsNull(tableTaskData.TaskSPIColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskSPINull()
		{
			base[tableTaskData.TaskSPIColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskTCPINull()
		{
			return IsNull(tableTaskData.TaskTCPIColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskTCPINull()
		{
			base[tableTaskData.TaskTCPIColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskVACNull()
		{
			return IsNull(tableTaskData.TaskVACColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskVACNull()
		{
			base[tableTaskData.TaskVACColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskDeadlineNull()
		{
			return IsNull(tableTaskData.TaskDeadlineColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskDeadlineNull()
		{
			base[tableTaskData.TaskDeadlineColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskDurationIsEstimatedNull()
		{
			return IsNull(tableTaskData.TaskDurationIsEstimatedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskDurationIsEstimatedNull()
		{
			base[tableTaskData.TaskDurationIsEstimatedColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskEACNull()
		{
			return IsNull(tableTaskData.TaskEACColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskEACNull()
		{
			base[tableTaskData.TaskEACColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskIsEffortDrivenNull()
		{
			return IsNull(tableTaskData.TaskIsEffortDrivenColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskIsEffortDrivenNull()
		{
			base[tableTaskData.TaskIsEffortDrivenColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskIsExternalNull()
		{
			return IsNull(tableTaskData.TaskIsExternalColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskIsExternalNull()
		{
			base[tableTaskData.TaskIsExternalColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskIsRecurringNull()
		{
			return IsNull(tableTaskData.TaskIsRecurringColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskIsRecurringNull()
		{
			base[tableTaskData.TaskIsRecurringColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskCostVarianceNull()
		{
			return IsNull(tableTaskData.TaskCostVarianceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskCostVarianceNull()
		{
			base[tableTaskData.TaskCostVarianceColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskCVNull()
		{
			return IsNull(tableTaskData.TaskCVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskCVNull()
		{
			base[tableTaskData.TaskCVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskCPINull()
		{
			return IsNull(tableTaskData.TaskCPIColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskCPINull()
		{
			base[tableTaskData.TaskCPIColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskEarlyFinishNull()
		{
			return IsNull(tableTaskData.TaskEarlyFinishColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskEarlyFinishNull()
		{
			base[tableTaskData.TaskEarlyFinishColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskEarlyStartNull()
		{
			return IsNull(tableTaskData.TaskEarlyStartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskEarlyStartNull()
		{
			base[tableTaskData.TaskEarlyStartColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskLateFinishNull()
		{
			return IsNull(tableTaskData.TaskLateFinishColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskLateFinishNull()
		{
			base[tableTaskData.TaskLateFinishColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskLateStartNull()
		{
			return IsNull(tableTaskData.TaskLateStartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskLateStartNull()
		{
			base[tableTaskData.TaskLateStartColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskSVNull()
		{
			return IsNull(tableTaskData.TaskSVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskSVNull()
		{
			base[tableTaskData.TaskSVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskWorkVarianceNull()
		{
			return IsNull(tableTaskData.TaskWorkVarianceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskWorkVarianceNull()
		{
			base[tableTaskData.TaskWorkVarianceColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskIgnoresResourceCalendarNull()
		{
			return IsNull(tableTaskData.TaskIgnoresResourceCalendarColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskIgnoresResourceCalendarNull()
		{
			base[tableTaskData.TaskIgnoresResourceCalendarColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskClientUniqueIdNull()
		{
			return IsNull(tableTaskData.TaskClientUniqueIdColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskClientUniqueIdNull()
		{
			base[tableTaskData.TaskClientUniqueIdColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskIsMarkedNull()
		{
			return IsNull(tableTaskData.TaskIsMarkedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskIsMarkedNull()
		{
			base[tableTaskData.TaskIsMarkedColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskIsActiveNull()
		{
			return IsNull(tableTaskData.TaskIsActiveColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskIsActiveNull()
		{
			base[tableTaskData.TaskIsActiveColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskIsManuallyScheduledNull()
		{
			return IsNull(tableTaskData.TaskIsManuallyScheduledColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskIsManuallyScheduledNull()
		{
			base[tableTaskData.TaskIsManuallyScheduledColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskWBSNull()
		{
			return IsNull(tableTaskData.TaskWBSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskWBSNull()
		{
			base[tableTaskData.TaskWBSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskCreatedRevisionCounterNull()
		{
			return IsNull(tableTaskData.TaskCreatedRevisionCounterColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskCreatedRevisionCounterNull()
		{
			base[tableTaskData.TaskCreatedRevisionCounterColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskModifiedRevisionCounterNull()
		{
			return IsNull(tableTaskData.TaskModifiedRevisionCounterColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskModifiedRevisionCounterNull()
		{
			base[tableTaskData.TaskModifiedRevisionCounterColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskCreatedDateNull()
		{
			return IsNull(tableTaskData.TaskCreatedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskCreatedDateNull()
		{
			base[tableTaskData.TaskCreatedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskModifiedDateNull()
		{
			return IsNull(tableTaskData.TaskModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskModifiedDateNull()
		{
			base[tableTaskData.TaskModifiedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBudgetCostNull()
		{
			return IsNull(tableTaskData.TaskBudgetCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBudgetCostNull()
		{
			base[tableTaskData.TaskBudgetCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskBudgetWorkNull()
		{
			return IsNull(tableTaskData.TaskBudgetWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskBudgetWorkNull()
		{
			base[tableTaskData.TaskBudgetWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskResourcePlanWorkNull()
		{
			return IsNull(tableTaskData.TaskResourcePlanWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskResourcePlanWorkNull()
		{
			base[tableTaskData.TaskResourcePlanWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskHyperLinkFriendlyNameNull()
		{
			return IsNull(tableTaskData.TaskHyperLinkFriendlyNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskHyperLinkFriendlyNameNull()
		{
			base[tableTaskData.TaskHyperLinkFriendlyNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskHyperLinkAddressNull()
		{
			return IsNull(tableTaskData.TaskHyperLinkAddressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskHyperLinkAddressNull()
		{
			base[tableTaskData.TaskHyperLinkAddressColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskHyperLinkSubAddressNull()
		{
			return IsNull(tableTaskData.TaskHyperLinkSubAddressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskHyperLinkSubAddressNull()
		{
			base[tableTaskData.TaskHyperLinkSubAddressColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskStatusManagerUIDNull()
		{
			return IsNull(tableTaskData.TaskStatusManagerUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskStatusManagerUIDNull()
		{
			base[tableTaskData.TaskStatusManagerUIDColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class TaskDataRowChangeEvent : EventArgs
	{
		private TaskDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public TaskDataRowChangeEvent(TaskDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private TaskDataDataTable tableTaskData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public TaskDataDataTable TaskData => tableTaskData;

	[Browsable(true)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public override SchemaSerializationMode SchemaSerializationMode
	{
		get
		{
			return _schemaSerializationMode;
		}
		set
		{
			_schemaSerializationMode = value;
		}
	}

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public new DataTableCollection Tables => base.Tables;

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public new DataRelationCollection Relations => base.Relations;

	public new void EndInit()
	{
		base.EndInit();
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(TaskData, "TaskActualWork", "TaskEarlyFinish", "TaskDeadline", "TaskACWP", "TaskCreatedRevisionCounter", "TaskFinishDate", "TaskHyperLinkAddress", "TaskIsManuallyScheduled", "TaskHyperLinkSubAddress", "TaskEAC", "TaskIsMilestone", "TaskOutlineLevel", "TaskOutlineNumber", "TaskOvertimeWork", "TaskWork", "TaskWBS", "TaskEarlyStart", "TaskIsSummary", "TaskActualStartDate", "FixedCostAssignmentUID", "TaskHyperLinkFriendlyName", "TaskBudgetCost", "TaskName", "TaskStartDate", "TaskActualFixedCost", "TaskActualOvertimeWork", "TaskFinishVariance", "TaskActualCost", "TaskUID", "TaskFixedCost", "TaskOvertimeCost", "TaskWorkVariance", "TaskPhysicalPercentCompleted", "TaskIgnoresResourceCalendar", "TaskIsCritical", "TaskFreeSlack", "TaskDurationVariance", "TaskModifiedDate", "TaskBCWS", "TaskIsMarked", "TaskCost", "TaskPriority", "TaskResourcePlanWork", "TaskModifiedRevisionCounter", "TaskActualDuration", "TaskIsExternal", "TaskVAC", "TaskStatusManagerUID", "TaskIndex", "TaskIsRecurring", "TaskStartVariance", "TaskCV", "TaskClientUniqueId", "TaskParentUID", "TaskDeliverableStartDate", "TaskDuration", "TaskActualFinishDate", "TaskTCPI", "TaskDurationIsEstimated", "TaskDurationString", "TaskStartDateString", "TaskLateStart", "TaskFinishDateString", "TaskLateFinish", "TaskIsOverallocated", "TaskCreatedDate", "TaskActualOvertimeCost", "TaskCPI", "TaskIsEffortDriven", "ProjectUID", "TaskTotalSlack", "TaskPercentWorkCompleted", "TaskSPI", "TaskIsProjectSummary", "TaskBudgetWork", "TaskPercentCompleted", "TaskCostVariance", "TaskLevelingDelay", "TaskDeliverableFinishDate", "TaskIsActive", "TaskBCWP", "TaskSV");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingTaskDataSet()
	{
		BeginInit();
		InitClass();
		CollectionChangeEventHandler value = SchemaChanged;
		base.Tables.CollectionChanged += value;
		base.Relations.CollectionChanged += value;
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected ReportingTaskDataSet(SerializationInfo info, StreamingContext context)
		: base(info, context, ConstructSchema: false)
	{
		if (IsBinarySerialized(info, context))
		{
			InitVars(initTable: false);
			CollectionChangeEventHandler value = SchemaChanged;
			Tables.CollectionChanged += value;
			Relations.CollectionChanged += value;
			return;
		}
		string s = (string)info.GetValue("XmlSchema", typeof(string));
		if (DetermineSchemaSerializationMode(info, context) == SchemaSerializationMode.IncludeSchema)
		{
			DataSet dataSet = new DataSet();
			dataSet.ReadXmlSchema(new XmlTextReader(new StringReader(s)));
			if (dataSet.Tables["TaskData"] != null)
			{
				base.Tables.Add(new TaskDataDataTable(dataSet.Tables["TaskData"]));
			}
			base.DataSetName = dataSet.DataSetName;
			base.Prefix = dataSet.Prefix;
			base.Namespace = dataSet.Namespace;
			base.Locale = dataSet.Locale;
			base.CaseSensitive = dataSet.CaseSensitive;
			base.EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXmlSchema(new XmlTextReader(new StringReader(s)));
		}
		GetSerializationData(info, context);
		CollectionChangeEventHandler value2 = SchemaChanged;
		base.Tables.CollectionChanged += value2;
		Relations.CollectionChanged += value2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override void InitializeDerivedDataSet()
	{
		BeginInit();
		InitClass();
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public override DataSet Clone()
	{
		ReportingTaskDataSet reportingTaskDataSet = (ReportingTaskDataSet)base.Clone();
		reportingTaskDataSet.InitVars();
		reportingTaskDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingTaskDataSet;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override bool ShouldSerializeTables()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override bool ShouldSerializeRelations()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override void ReadXmlSerializable(XmlReader reader)
	{
		if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
		{
			Reset();
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(reader);
			if (dataSet.Tables["TaskData"] != null)
			{
				base.Tables.Add(new TaskDataDataTable(dataSet.Tables["TaskData"]));
			}
			base.DataSetName = dataSet.DataSetName;
			base.Prefix = dataSet.Prefix;
			base.Namespace = dataSet.Namespace;
			base.Locale = dataSet.Locale;
			base.CaseSensitive = dataSet.CaseSensitive;
			base.EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXml(reader);
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override XmlSchema GetSchemaSerializable()
	{
		MemoryStream memoryStream = new MemoryStream();
		WriteXmlSchema(new XmlTextWriter(memoryStream, null));
		memoryStream.Position = 0L;
		return XmlSchema.Read(new XmlTextReader(memoryStream), null);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	internal void InitVars()
	{
		InitVars(initTable: true);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	internal void InitVars(bool initTable)
	{
		tableTaskData = (TaskDataDataTable)base.Tables["TaskData"];
		if (initTable && tableTaskData != null)
		{
			tableTaskData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingTaskDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingTaskDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableTaskData = new TaskDataDataTable();
		base.Tables.Add(tableTaskData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeTaskData()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void SchemaChanged(object sender, CollectionChangeEventArgs e)
	{
		if (e.Action == CollectionChangeAction.Remove)
		{
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		ReportingTaskDataSet reportingTaskDataSet = new ReportingTaskDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingTaskDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingTaskDataSet.GetSchemaSerializable();
		if (xs.Contains(schemaSerializable.TargetNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			MemoryStream memoryStream2 = new MemoryStream();
			try
			{
				XmlSchema xmlSchema = null;
				schemaSerializable.Write(memoryStream);
				IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
				while (enumerator.MoveNext())
				{
					xmlSchema = (XmlSchema)enumerator.Current;
					memoryStream2.SetLength(0L);
					xmlSchema.Write(memoryStream2);
					if (memoryStream.Length == memoryStream2.Length)
					{
						memoryStream.Position = 0L;
						memoryStream2.Position = 0L;
						while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
						{
						}
						if (memoryStream.Position == memoryStream.Length)
						{
							return xmlSchemaComplexType;
						}
					}
				}
			}
			finally
			{
				memoryStream?.Close();
				memoryStream2?.Close();
			}
		}
		xs.Add(schemaSerializable);
		return xmlSchemaComplexType;
	}
}
