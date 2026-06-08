using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Links;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Tasks;

[Serializable]
internal class TaskCntr : ProjCntr
{
	private static readonly RelTime[] rgDurForWorkDate = (RelTime[])(object)new RelTime[5]
	{
		RelTime.FromMinutes(1),
		RelTime.FromMinutes(15),
		RelTime.FromHours(1),
		RelTime.FromDays(1),
		RelTime.FromDays(7)
	};

	public TaskCntr(SvrDoc doc, SvrDoc global)
		: base(doc, global, TaskConst.s_rg_taskprops, 76, 184549376u)
	{
	}

	public static bool IsValidCost(TaskNode taskNode)
	{
		return taskNode.fCostIsValid;
	}

	public static void InvalidateCosts(TaskNode taskNode)
	{
		taskNode.fCostIsValid = false;
	}

	public static bool HasStarted(TaskNode taskNode)
	{
		return IsInProgressTask(taskNode);
	}

	public static bool IsInProgressTask(TaskNode taskNode)
	{
		bool result = false;
		if (!CommonFunc.IsBadDate(taskNode.dtActualStart))
		{
			result = true;
		}
		return result;
	}

	public static bool IsValidResume(TaskNode taskNode)
	{
		if (CommonFunc.IsBadDate(taskNode.dtResume))
		{
			return false;
		}
		return taskNode.fResumeValid;
	}

	public int NumAssns(TaskNode taskNode)
	{
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		int result = 0;
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (taskAssignments != null)
		{
			result = taskAssignments.Length;
		}
		return result;
	}

	public static void SetTaskResumeValid(TaskNode taskNode, bool fValid)
	{
		taskNode.fResumeValid = fValid;
	}

	public static bool IsSummary(TaskNode taskNode)
	{
		return taskNode.fSummary;
	}

	public static bool IsSubProjTask(TaskNode taskNode)
	{
		return taskNode.fSubProj;
	}

	public int CheckNewTaskStart(TaskNode taskNode, DateTime dtStart)
	{
		return 0;
	}

	public int CheckNewTaskFinish(TaskNode taskNode, DateTime dtStart)
	{
		return 0;
	}

	public Guid GetCalGuid(TaskNode taskNode)
	{
		if (IsElapsed(taskNode))
		{
			return base.doc.GetElapsedCalGuid();
		}
		if (taskNode.calGuid == Guid.Empty || taskNode.calGuid == WinConst.s_null_guid)
		{
			return base.doc.GetProjectCalGuid();
		}
		return taskNode.calGuid;
	}

	internal CalNode FindCalNode(TaskNode taskNode)
	{
		CalNode calNode = base.doc.GetCalCntr().FindCalNode(GetCalGuid(taskNode), createResCalIfNotFound: false);
		if (calNode == null)
		{
			taskNode.calGuid = Guid.Empty;
			calNode = base.doc.GetCalCntr().FindCalNode(GetCalGuid(taskNode), createResCalIfNotFound: false);
		}
		return calNode;
	}

	public TaskNode GetTaskNode(Guid guid)
	{
		TaskNode result = null;
		int index = GetIndex(guid);
		if (index != -1)
		{
			result = GetNode(index);
		}
		return result;
	}

	public TaskNode CreateTask(Guid guid, Guid guidParent)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		TaskNode taskNode = new TaskNode(guid);
		CalCntr calCntr = base.doc.GetCalCntr();
		bool flag = base.doc.IsScheduleFromStart();
		Guid projectCalGuid = base.doc.GetProjectCalGuid();
		int minsPerDay = base.doc.GetMinsPerDay();
		taskNode.guid = guid;
		taskNode.publishedGuid = guid;
		InitWork(taskNode);
		taskNode.durActual = WinConst.s_zero_duration;
		taskNode.durDelay = WinConst.s_zero_duration;
		taskNode.durTotal = RelTime.FromMinutes(minsPerDay);
		taskNode.durRemaining = taskNode.durTotal;
		taskNode.wrkTotal = 0.0;
		taskNode.wrkRemaining = 0.0;
		taskNode.wrkRemainingOvt = 0.0;
		taskNode.wrkActual = 0.0;
		taskNode.wrkActualOvt = 0.0;
		taskNode.fixedCostAccrual = base.doc.fixedCostAccrual;
		if (flag)
		{
			taskNode.consType = 0;
			taskNode.dtStart = calCntr.GetNextStartDate(projectCalGuid, base.doc.GetProjStart());
			taskNode.dtFinish = calCntr.GetDateEnd(projectCalGuid, taskNode.dtStart, taskNode.durTotal);
		}
		else
		{
			taskNode.consType = 1;
			taskNode.dtFinish = calCntr.GetPrevFinishDate(projectCalGuid, base.doc.GetProjFinish());
			taskNode.dtStart = calCntr.GetDateStart(projectCalGuid, taskNode.dtFinish, taskNode.durTotal);
		}
		taskNode.dtStop = WinConst.s_bad_date;
		taskNode.dtResume = WinConst.s_bad_date;
		taskNode.fSummary = false;
		taskNode.parentGuid = guidParent;
		taskNode.pctComplete = 0.0;
		taskNode.pctWrkComplete = 0.0;
		taskNode.phyPctComplete = 0.0;
		taskNode.fResumeValid = true;
		taskNode.type = base.doc.taskType;
		taskNode.durFormat = base.doc.durFormat;
		taskNode.fMilestone = false;
		taskNode.fElapsed = false;
		taskNode.dtActualStart = WinConst.s_bad_date;
		taskNode.dtActualFinish = WinConst.s_bad_date;
		taskNode.budgetWork = 0.0;
		taskNode.budgetCost = 0.0;
		taskNode.fNewTask = true;
		taskNode.outlineLevel = 0;
		taskNode.outlineNumber = null;
		taskNode.displayId = 0;
		taskNode.winprojUniqueId = -1;
		taskNode.wbs = null;
		taskNode.fActive = true;
		taskNode.fFreeform = !taskNode.IsProjectSummaryTask && base.doc.fNewTasksAreManual;
		taskNode.Priority = 500;
		taskNode.EffortDriven = base.doc.fEffortDriven;
		taskNode.External = false;
		taskNode.LevelingAdjustsAssignment = true;
		SetNodeDirty(taskNode, fDirty: true);
		if (taskNode.fFreeform)
		{
			taskNode.durFreeformFormat = taskNode.durFormat;
			taskNode.freeformStartString = "";
			taskNode.freeformFinishString = "";
			taskNode.freeformDurationString = "";
			SetAssumedValues(taskNode, fExtendAssignments: true, fForceUseOfCurrentDuration: false);
		}
		return taskNode;
	}

	public override int DeleteElement(Guid guid)
	{
		TaskNode taskNode = FindTaskNode(guid);
		Guid parentGuid = taskNode.parentGuid;
		TaskNode taskNode2 = FindTaskNode(parentGuid);
		if (taskNode2 != null)
		{
			TaskNode[] taskChildren = GetTaskChildren(taskNode2);
			if (taskChildren != null && taskChildren.Length == 1 && taskNode2.guid != taskNode2.parentGuid)
			{
				SetTaskSummary(taskNode2, fSummary: false);
			}
		}
		return base.DeleteElement(guid);
	}

	public static double PeekNonOvertimeActualWork(TaskNode taskNode)
	{
		return taskNode.wrkActual - taskNode.wrkActualOvt;
	}

	public static double PeekNonOvertimeRemainingWork(TaskNode taskNode)
	{
		return taskNode.wrkRemaining - taskNode.wrkRemainingOvt;
	}

	public static double PeekRegularWork(TaskNode taskNode)
	{
		taskNode.wrkRegular = PeekNonOvertimeActualWork(taskNode) + PeekNonOvertimeRemainingWork(taskNode);
		return taskNode.wrkRegular;
	}

	public static double PeekRegularRemainingWork(TaskNode taskNode)
	{
		return taskNode.wrkRemaining - taskNode.wrkRemainingOvt;
	}

	public static double PeekRegularActualWork(TaskNode taskNode)
	{
		return taskNode.wrkActual - taskNode.wrkActualOvt;
	}

	public static double PeekOvtWork(TaskNode taskNode)
	{
		taskNode.wrkOvertime = taskNode.wrkRemainingOvt + taskNode.wrkActualOvt;
		return taskNode.wrkOvertime;
	}

	public static double PeekNonOvertimeActualCost(TaskNode taskNode)
	{
		return taskNode.costActual - taskNode.costActualOvt;
	}

	public static double PeekNonOvertimeRemainingCost(TaskNode taskNode)
	{
		return taskNode.costRemaining - taskNode.costRemainingOvt;
	}

	public static double PeekRegularCost(TaskNode taskNode)
	{
		taskNode.costRegular = PeekNonOvertimeActualCost(taskNode) + PeekNonOvertimeRemainingCost(taskNode);
		return taskNode.costRegular;
	}

	public static double PeekRegularRemainingCost(TaskNode taskNode)
	{
		return taskNode.costRemaining - taskNode.costRemainingOvt;
	}

	public static double PeekRegularActualCost(TaskNode taskNode)
	{
		return taskNode.costActual - taskNode.costActualOvt;
	}

	public static double PeekOvtCost(TaskNode taskNode)
	{
		taskNode.costOvertime = taskNode.costRemainingOvt + taskNode.costActualOvt;
		return taskNode.costOvertime;
	}

	public static int InitWork(TaskNode taskNode)
	{
		int result = 0;
		taskNode.wrkActual = 0.0;
		taskNode.wrkRemaining = 0.0;
		taskNode.wrkTotal = 0.0;
		taskNode.wrkRemainingOvt = 0.0;
		taskNode.wrkActualOvt = 0.0;
		taskNode.pctWrkComplete = 0.0;
		return result;
	}

	public int InitUnAssigned(TaskNode taskNode, RelTime durTask)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode unAssignedNodeForTask = assnCntr.GetUnAssignedNodeForTask(taskNode);
		if (unAssignedNodeForTask == null)
		{
			return 134217738;
		}
		double wrk = CommonFunc.ComputeWork(durTask, unAssignedNodeForTask.units);
		assnCntr.ClearActuals(unAssignedNodeForTask);
		return assnCntr.SetAssnSchedWork(unAssignedNodeForTask.guid, wrk);
	}

	public int SetRollupAssn(TaskNode taskNode, bool fRollup)
	{
		taskNode.fAssnRollup = fRollup;
		return 0;
	}

	public int SetRollupAssn(Guid guid, bool fRollup)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (!fRollup && (taskNode.wrkTotal > 0.0 || HasRealAssn(base.doc.GetAssnCntr().GetTaskAssignments(taskNode))))
		{
			fRollup = true;
		}
		if (taskNode.fAssnRollup != fRollup)
		{
			result = SetRollupAssn(taskNode, fRollup);
			SetNodeDirty(taskNode, fDirty: true);
		}
		return result;
	}

	public static bool IsCompleted(TaskNode taskNode)
	{
		bool result = false;
		if (!CommonFunc.IsBadDate(taskNode.dtActualFinish))
		{
			result = true;
		}
		return result;
	}

	public static bool IsElapsed(TaskNode taskNode)
	{
		return taskNode.fElapsed;
	}

	public static bool IsFixedDuration(TaskNode taskNode)
	{
		bool result = false;
		if ((taskNode.fFixedDur || IsElapsed(taskNode)) && !taskNode.fFreeform)
		{
			result = true;
		}
		return result;
	}

	public static bool IsFixedWork(TaskNode taskNode)
	{
		return taskNode.fFixedWork;
	}

	public bool IsAnchoredDuration(TaskNode taskNode)
	{
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (!HasRealAssn(taskAssignments))
		{
			return true;
		}
		if (!HasStarted(taskNode))
		{
			return false;
		}
		if (taskNode.consType != 3)
		{
			return taskNode.consType == 7;
		}
		return true;
	}

	public static int InvalidateOvertime(TaskNode taskNode)
	{
		taskNode.fOvertimeValid = false;
		return 0;
	}

	public static bool CanRollupAssn(TaskNode taskNode)
	{
		return taskNode.fAssnRollup;
	}

	public bool HasActualAssns(AssnNode[] taskAssns)
	{
		bool result = false;
		int num = taskAssns.Length;
		if (taskAssns.Length == 0)
		{
			result = false;
		}
		else
		{
			for (int i = 0; i < num; i++)
			{
				AssnNode assnNode = taskAssns[i];
				if (AssnCntr.HasStarted(assnNode))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public static bool HasAssn(AssnNode[] taskAssns)
	{
		bool result = true;
		if (taskAssns.Length == 0)
		{
			result = false;
		}
		return result;
	}

	public bool HasRealAssn(AssnNode[] taskAssns)
	{
		bool result = false;
		int num = taskAssns.Length;
		if (taskAssns.Length == 0)
		{
			result = false;
		}
		else
		{
			for (int i = 0; i < num; i++)
			{
				AssnNode assnNode = taskAssns[i];
				if (!AssnCntr.IsUnAssigned(assnNode))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public bool HasRealWorkAssn(AssnNode[] taskAssns)
	{
		bool result = false;
		int num = taskAssns.Length;
		if (taskAssns.Length == 0)
		{
			result = false;
		}
		else
		{
			for (int i = 0; i < num; i++)
			{
				AssnNode assnNode = taskAssns[i];
				if (AssnCntr.IsWorkResource(assnNode))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public bool HasRealMaterialAssn(AssnNode[] taskAssns)
	{
		bool result = false;
		int num = taskAssns.Length;
		if (num == 0)
		{
			result = false;
		}
		else
		{
			for (int i = 0; i < num; i++)
			{
				AssnNode assnNode = taskAssns[i];
				if (AssnCntr.IsMaterialResource(assnNode))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public static bool HasRealCostAssn(AssnNode[] taskAssns)
	{
		bool result = false;
		int num = ((taskAssns != null) ? taskAssns.Length : 0);
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssns[i];
			if (AssnCntr.IsCostResource(assnNode))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool HasOnlyCostAssn(AssnNode[] taskAssns)
	{
		bool result = true;
		int num = ((taskAssns != null) ? taskAssns.Length : 0);
		if (num == 0)
		{
			result = false;
		}
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssns[i];
			if (!AssnCntr.IsCostResource(assnNode))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public static bool HasOnlyObserverAssn(AssnNode[] taskAssns)
	{
		bool result = false;
		int num = ((taskAssns != null) ? taskAssns.Length : 0);
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssns[i];
			if (assnNode != null)
			{
				if (!AssnCntr.IsObserver(assnNode))
				{
					result = false;
					break;
				}
				result = true;
			}
		}
		return result;
	}

	public static bool IsFinishingAssn(AssnCntr assnCntr, TaskNode taskNode, AssnNode assnNode)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		if (IsSummary(taskNode) || assnNode.dtFinish >= GetFinish(taskNode) || assnCntr.WorkTimeBetween(assnNode, assnNode.dtFinish, GetFinish(taskNode)) == WinConst.s_zero_duration)
		{
			result = true;
		}
		return result;
	}

	public static bool IsStartingAssn(AssnCntr assnCntr, TaskNode taskNode, AssnNode assnNode)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		if (IsSummary(taskNode) || assnNode.dtStart <= GetStart(taskNode) || assnCntr.WorkTimeBetween(assnNode, assnNode.dtStart, GetStart(taskNode)) == WinConst.s_zero_duration)
		{
			result = true;
		}
		return result;
	}

	public int RollupAssnWork(TaskNode taskNode, bool fSummaryOK)
	{
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		if ((IsSummary(taskNode) || IsSubProjTask(taskNode)) && !fSummaryOK)
		{
			return result;
		}
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		int num6 = taskAssignments.Length;
		if (!IsSummary(taskNode))
		{
			for (int i = 0; i < num6; i++)
			{
				AssnNode assnNode = taskAssignments[i];
				if (!AssnCntr.IsUnAssigned(assnNode) && assnNode.taskGuid == taskNode.guid)
				{
					taskNode.fAssnRollup = true;
				}
				if (AssnCntr.IsWorkResource(assnNode))
				{
					num2 += assnNode.wrkActual;
					num5 += assnNode.wrkActualOvt;
					num3 += assnNode.wrkRemaining;
					num4 += assnNode.wrkRemainingOvt;
					num += assnNode.wrkTotal;
				}
			}
		}
		if (num3 != 0.0 && IsCompleted(taskNode))
		{
			taskNode.dtActualFinish = WinConst.s_bad_date;
		}
		if (CanRollupAssn(taskNode))
		{
			taskNode.wrkActual = num2;
			taskNode.wrkActualOvt = num5;
			taskNode.wrkRemaining = num3;
			taskNode.wrkRemainingOvt = num4;
			taskNode.wrkTotal = num;
			PeekRegularWork(taskNode);
		}
		else if (IsCompleted(taskNode))
		{
			taskNode.pctWrkComplete = 100.0;
		}
		InvalidateADur(taskNode, fValid: true);
		return result;
	}

	public int ComputeCosts(TaskNode taskNode)
	{
		int result = 0;
		if (IsSubProjTask(taskNode))
		{
			return result;
		}
		result = RollupAssnCost(taskNode, fSummaryOK: true);
		if (IsSummary(taskNode))
		{
			int num = RollupTaskCost(taskNode);
			if (result == 0)
			{
				result = num;
			}
		}
		taskNode.costRemaining = CommonFunc.GetValidCost(taskNode.costRemaining);
		taskNode.costRemainingOvt = CommonFunc.GetValidCost(taskNode.costRemainingOvt);
		taskNode.costActual = CommonFunc.GetValidCost(taskNode.costActual);
		taskNode.costActualOvt = CommonFunc.GetValidCost(taskNode.costActualOvt);
		taskNode.costTotal = CommonFunc.GetValidCost(taskNode.costTotal);
		taskNode.fCostIsValid = true;
		return result;
	}

	public int RollupAssnCost(TaskNode taskNode, bool fSummaryOK)
	{
		int num = 0;
		double num2 = taskNode.fixedCost;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		if (num2 > 0.0)
		{
			if (!CommonFunc.IsBadDate(taskNode.dtActualStart))
			{
				num3 = ((!CommonFunc.IsBadDate(taskNode.dtActualFinish)) ? num2 : GetPeriodFixedCost(taskNode, taskNode.dtActualStart, taskNode.dtStop));
			}
			num4 = num2 - num3;
		}
		if ((!IsSummary(taskNode) && !IsSubProjTask(taskNode)) || fSummaryOK)
		{
			AssnCntr assnCntr = base.doc.GetAssnCntr();
			AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
			int num7 = taskAssignments.Length;
			for (int i = 0; i < num7; i++)
			{
				AssnNode assnNode = taskAssignments[i];
				if (!assnNode.fCostIsValid)
				{
					int num8 = assnCntr.ComputeCosts(assnNode);
					if (num == 0)
					{
						num = num8;
					}
				}
				num3 += assnNode.costActual;
				num6 += assnNode.costActualOvt;
				num4 += assnNode.costRemaining;
				num5 += assnNode.costRemainingOvt;
				num2 += assnNode.costTotal;
			}
		}
		taskNode.costActual = num3;
		taskNode.costActualOvt = num6;
		taskNode.costRemaining = num4;
		taskNode.costRemainingOvt = num5;
		taskNode.costTotal = num2;
		return num;
	}

	public int RollupTaskCost(TaskNode taskNode)
	{
		int num = 0;
		if (!IsSummary(taskNode))
		{
			return num;
		}
		TaskNode[] taskChildren = GetTaskChildren(taskNode);
		if (taskChildren == null)
		{
			ULS.ShipAssertTag(926316902u, ULSCat.msoulscat_PS_ProjectOperations, base.doc.dataAccess == null, "No children for summary task");
			return num;
		}
		double num2 = taskNode.costActual;
		double num3 = taskNode.costActualOvt;
		double num4 = taskNode.costRemaining;
		double num5 = taskNode.costRemainingOvt;
		double num6 = taskNode.costTotal;
		TaskNode[] array = taskChildren;
		foreach (TaskNode taskNode2 in array)
		{
			if (taskNode2.guid == taskNode.guid)
			{
				continue;
			}
			if (!taskNode2.fCostIsValid)
			{
				int num7 = ComputeCosts(taskNode2);
				if (num == 0)
				{
					num = num7;
				}
			}
			num2 += taskNode2.costActual;
			num3 += taskNode2.costActualOvt;
			num4 += taskNode2.costRemaining;
			num5 += taskNode2.costRemainingOvt;
			num6 += taskNode2.costTotal;
		}
		taskNode.costActual = num2;
		taskNode.costActualOvt = num3;
		taskNode.costRemaining = num4;
		taskNode.costRemainingOvt = num5;
		taskNode.costTotal = num6;
		return num;
	}

	public int RecomputeTaskWork(Guid guid, bool fAssignmentsChanging = false)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode != null)
		{
			result = ((!fAssignmentsChanging || CommonFunc.IsZeroWork(taskNode.wrkRemaining) || !taskNode.EffortDriven) ? RollupAssnWork(taskNode, fSummaryOK: false) : DistributeEffort(taskNode));
			ComputePctWorkComplete(taskNode);
		}
		return result;
	}

	public int RecomputeAssnFromTaskDates(AssnNode assnNode)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		TaskNode taskNode = FindTaskNode(assnNode.taskGuid);
		if (taskNode != null)
		{
			assnNode.dtStart = GetStart(taskNode);
			if (assnNode.durDelay != WinConst.s_zero_duration)
			{
				assnNode.dtStart = assnCntr.GetDateEnd(assnNode, assnNode.dtStart, assnNode.durDelay);
				assnNode.dtStart = assnCntr.GetNextStartDate(assnNode, assnNode.dtStart);
			}
			result = assnCntr.RecomputeAssnFromStartDate(assnNode);
		}
		return result;
	}

	public int RecomputeAssnDates(TaskNode taskNode)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		int num = taskAssignments.Length;
		bool flag = false;
		DateTime s_bad_date = WinConst.s_bad_date;
		DateTime finish = GetFinish(taskNode);
		if (taskNode.consType == 1)
		{
			flag = true;
			RecomputeTaskWork(taskNode.guid);
		}
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssignments[i];
			bool flag2 = true;
			if (flag)
			{
				if (taskNode.wrkActual != 0.0 && GetStart(taskNode) < assnNode.dtStart)
				{
					assnNode.durDelay = assnCntr.WorkTimeBetween(assnNode, GetStart(taskNode), assnNode.dtStart);
				}
			}
			else if (AssnCntr.IsCostResource(assnNode) || AssnCntr.IsMaterialResource(assnNode))
			{
				flag2 = false;
			}
			else if (AssnCntr.HasStarted(assnNode))
			{
				if (GetStart(taskNode) < assnNode.dtActualStart)
				{
					assnNode.durDelay = assnCntr.WorkTimeBetween(assnNode, GetStart(taskNode), assnNode.dtStart);
				}
			}
			else if (GetStart(taskNode) < assnNode.dtStart)
			{
				assnNode.durDelay = assnCntr.WorkTimeBetween(assnNode, GetStart(taskNode), assnNode.dtStart);
			}
			if (!flag && (AssnCntr.IsCostResource(assnNode) || AssnCntr.IsMaterialResource(assnNode)))
			{
				if (GetStart(taskNode) > assnNode.dtStart)
				{
					assnNode.dtStart = GetStart(taskNode);
					flag2 = true;
				}
			}
			else
			{
				assnNode.dtStart = GetStart(taskNode);
			}
			if (assnNode.durDelay != WinConst.s_zero_duration && flag2)
			{
				assnNode.dtStart = assnCntr.GetDateEnd(assnNode, assnNode.dtStart, assnNode.durDelay);
			}
			assnNode.dtStart = assnCntr.GetNextStartDate(assnNode, assnNode.dtStart);
			if (!base.doc.IsScheduleFromStart())
			{
				assnCntr.RecomputeAssnFromStartDate(assnNode);
				s_bad_date = assnCntr.GetDateStart(assnNode, finish, assnNode.remainingWorkContour.TotalDuration);
				if (!CommonFunc.IsBadDate(assnNode.dtResume) && assnNode.dtResume < s_bad_date)
				{
					assnNode.dtResume = s_bad_date;
					if (!AssnCntr.HasStarted(assnNode))
					{
						assnNode.dtStop = assnNode.dtResume;
						assnNode.dtStart = assnNode.dtResume;
					}
				}
			}
			assnCntr.RecomputeAssnFromStartDate(assnNode);
			assnCntr.SetNodeDirty(assnNode, fDirty: true);
		}
		return result;
	}

	public int ForceNewStart(TaskNode taskNode, DateTime dtNewStart)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		int num = 0;
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (taskAssignments != null)
		{
			num = taskAssignments.Length;
		}
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssignments[i];
			if (AssnCntr.HasStarted(assnNode) && assnNode.dtActualStart > dtNewStart)
			{
				assnNode.durDelay = assnCntr.WorkTimeBetween(assnNode, dtNewStart, assnNode.dtActualStart);
				continue;
			}
			assnNode.dtStart = dtNewStart;
			if (assnNode.durDelay != WinConst.s_zero_duration)
			{
				assnNode.dtStart = assnCntr.GetDateEnd(assnNode, assnNode.dtStart, assnNode.durDelay);
				assnNode.dtStart = assnCntr.GetNextStartDate(assnNode, assnNode.dtStart);
			}
			result = assnCntr.RecomputeAssnFromStartDate(assnNode);
		}
		return result;
	}

	public int ForceNewFinish(TaskNode taskNode, AssnNode assnNode, DateTime dtNewFinish, bool fExt)
	{
		int result = 0;
		base.doc.GetAssnCntr();
		bool flag = base.doc.IsScheduleFromStart();
		bool fExtendSpan = false;
		if (GetFinish(taskNode) == dtNewFinish)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		DateTime finish = GetFinish(taskNode);
		SetFinish(taskNode, dtNewFinish);
		AssnNode[] taskAssns = new AssnNode[1] { assnNode };
		if (!IsSummary(taskNode))
		{
			if (flag)
			{
				if (taskNode.consType == 6)
				{
					taskNode.consType = 0;
				}
			}
			else if (taskNode.consType == 7)
			{
				taskNode.consType = 1;
			}
		}
		result = FinishDateChanged(taskNode, taskAssns, finish, fExtendSpan, fMoveAllAssn: true);
		if (!IsSummary(taskNode))
		{
			if (flag)
			{
				taskNode.consType = 6;
			}
			else
			{
				taskNode.consType = 7;
			}
			taskNode.dtConstraint = dtNewFinish;
		}
		return result;
	}

	public int TaskFinishDateChanged(TaskNode taskNode, DateTime dtOldFinish, bool fMoveAllAssn)
	{
		int num = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		return FinishDateChanged(taskNode, taskAssignments, dtOldFinish, fExtendSpan: true, fMoveAllAssn);
	}

	public int TaskStartDateChanged(TaskNode taskNode, DateTime dtOldStart)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (taskAssignments == null || taskAssignments.Length == 0)
		{
			return result;
		}
		int num = taskAssignments.Length;
		DateTime dateTime = ((taskNode.wrkActual != 0.0) ? dtOldStart : GetStart(taskNode));
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssignments[i];
			DateTime dtStart = assnNode.dtStart;
			if (!(dateTime < dtStart))
			{
				continue;
			}
			RelTime val = assnNode.durDelay;
			if ((taskNode.consType == 5 || taskNode.consType == 2) && CommonFunc.IsBadDate(assnNode.dtActualStart))
			{
				if (taskNode.dtConstraint < dateTime)
				{
					ULS.ShipAssertTag(926316904u, ULSCat.msoulscat_PS_ProjectOperations, taskNode.dtConstraint == dateTime, "when does this happen");
					val = assnCntr.WorkTimeBetween(assnNode, taskNode.dtConstraint, dateTime);
				}
				else
				{
					val = WinConst.s_zero_duration;
				}
			}
			else if (AssnCntr.HasStarted(assnNode))
			{
				val = assnCntr.WorkTimeBetween(assnNode, dateTime, dtStart);
			}
			if (val >= assnNode.levelingDelay)
			{
				val -= assnNode.levelingDelay;
			}
			else
			{
				assnNode.levelingDelay -= val;
				val = RelTime.op_Implicit(0);
			}
			assnNode.durDelay = val;
		}
		return StartDateChanged(taskNode, taskAssignments, dtOldStart);
	}

	public void ChangingTaskStart(TaskNode taskNode, AssnNode[] assns)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode[] array = ((assns == null) ? assnCntr.GetTaskAssignments(taskNode) : assns);
		int num = ((array != null) ? array.Length : 0);
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = array[i];
			if (AssnCntr.IsCostResource(assnNode))
			{
				continue;
			}
			DateTime dtStart = assnNode.dtStart;
			DateTime dateTime = (IsInProgressTask(taskNode) ? taskNode.dtActualStart : taskNode.dtStart);
			if (dateTime < dtStart)
			{
				RelTime val = assnCntr.WorkTimeBetween(assnNode, dateTime, dtStart);
				val -= assnNode.levelingDelay;
				if (val < RelTime.op_Implicit(0))
				{
					assnNode.levelingDelay += val;
					val = RelTime.op_Implicit(0);
				}
				assnNode.durDelay = val;
			}
			else if (dateTime >= dtStart)
			{
				assnNode.levelingDelay = RelTime.op_Implicit(0);
				assnNode.durDelay = RelTime.op_Implicit(0);
				assnNode.dtStart = dateTime;
			}
			assnCntr.RecomputeAssnFromStartDate(assnNode);
		}
	}

	public int RecomputeAssnDelay(TaskNode taskNode)
	{
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		int num = 0;
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (taskAssignments != null)
		{
			num = taskAssignments.Length;
		}
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssignments[i];
			result = assnCntr.RecomputeDelay(assnNode, taskNode);
		}
		return result;
	}

	public int SetActualStartFromAssn(TaskNode taskNode, AssnNode assnNode, DateTime dtStart, bool fUseAssnDelay = true)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		DateTime dtActualStart = taskNode.dtActualStart;
		if (CommonFunc.IsBadDate(dtActualStart))
		{
			if (dtStart == GetStart(taskNode))
			{
				SetActualStart(taskNode, dtStart);
			}
			else if (dtStart <= GetStart(taskNode))
			{
				result = MoveActualStart(taskNode, dtStart);
			}
			else
			{
				DateTime dateTime = dtStart;
				if (AssnCntr.PeekTotalDelay(assnNode) != RelTime.Zero && fUseAssnDelay)
				{
					AssnCntr assnCntr = base.doc.GetAssnCntr();
					CalendarFunctionality freeFormCalendar = assnCntr.GetFreeFormCalendar(assnNode);
					dateTime = freeFormCalendar.GetDateStart(dtStart, AssnCntr.PeekTotalDelay(assnNode));
					if (dateTime != GetStart(taskNode))
					{
						dateTime = dtStart;
					}
				}
				result = MoveActualStart(taskNode, dateTime);
			}
		}
		else if (dtActualStart > dtStart)
		{
			result = MoveActualStart(taskNode, dtStart);
		}
		return result;
	}

	private int MoveActualStart(TaskNode taskNode, DateTime dtNewActualStart)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		SetActualStart(taskNode, dtNewActualStart);
		if (IsValidResume(taskNode))
		{
			CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(taskNode, GetStart(taskNode), GetFinish(taskNode));
			if (freeFormCalendar == null)
			{
				return 134217743;
			}
			RelTime zero = RelTime.Zero;
			if (taskNode.dtActualStart > GetStart(taskNode))
			{
				zero = freeFormCalendar.WorkTimeBetween(GetStart(taskNode), taskNode.dtActualStart);
				if (zero != RelTime.Zero)
				{
					DateTime s_bad_date = WinConst.s_bad_date;
					s_bad_date = freeFormCalendar.GetDateEnd(taskNode.dtResume, zero);
					taskNode.dtResume = s_bad_date;
				}
			}
			else
			{
				zero = freeFormCalendar.WorkTimeBetween(taskNode.dtActualStart, GetStart(taskNode));
				if (zero != RelTime.Zero)
				{
					DateTime s_bad_date2 = WinConst.s_bad_date;
					s_bad_date2 = freeFormCalendar.GetDateStart(taskNode.dtResume, zero);
					taskNode.dtResume = s_bad_date2;
				}
			}
		}
		if (taskNode.fFreeform && !IsFinishOnlyPlaceholder(taskNode))
		{
			PokeFreeformDate(taskNode, fStart: true, taskNode.dtActualStart);
		}
		else
		{
			SetStart(taskNode, taskNode.dtActualStart);
		}
		bool flag = false;
		if (IsSummary(taskNode))
		{
			return num;
		}
		if (IsCompleted(taskNode))
		{
			SetActualFinish(taskNode, WinConst.s_bad_date);
			flag = true;
		}
		if (num == 0)
		{
			taskNode.durDelay = RelTime.Zero;
			RollupAssnWork(taskNode, fSummaryOK: false);
			SetPctCompleteStart(taskNode, taskNode.dtActualStart);
		}
		if (flag)
		{
			AssnCntr assnCntr = base.doc.GetAssnCntr();
			AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
			num = RecomputeTaskDates(taskNode, taskAssignments);
			SetActualFinish(taskNode, GetFinish(taskNode));
		}
		return num;
	}

	public int RecomputeTaskDur(Guid guid, bool fSetAssnDirty)
	{
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode != null)
		{
			InvalidateCosts(taskNode);
			AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
			result = RecomputeTaskDates(taskNode, taskAssignments);
			ComputePctComplete(taskNode);
			if (IsNodeDirty(taskNode) && taskAssignments != null && fSetAssnDirty)
			{
				int num = taskAssignments.Length;
				for (int i = 0; i < num; i++)
				{
					AssnNode projNode = taskAssignments[i];
					assnCntr.SetNodeDirty(projNode, fDirty: true);
				}
			}
		}
		return result;
	}

	public int RecomputeTaskDates(TaskNode taskNode, AssnNode[] taskAssns)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0945: Unknown result type (might be due to invalid IL or missing references)
		//IL_094d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0955: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0974: Unknown result type (might be due to invalid IL or missing references)
		//IL_076c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0781: Unknown result type (might be due to invalid IL or missing references)
		//IL_0786: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_099e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0853: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_0847: Unknown result type (might be due to invalid IL or missing references)
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_080e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0813: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_0706: Unknown result type (might be due to invalid IL or missing references)
		//IL_0708: Unknown result type (might be due to invalid IL or missing references)
		//IL_070a: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0711: Unknown result type (might be due to invalid IL or missing references)
		//IL_085a: Unknown result type (might be due to invalid IL or missing references)
		//IL_085c: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_0939: Unknown result type (might be due to invalid IL or missing references)
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_093d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_0870: Unknown result type (might be due to invalid IL or missing references)
		//IL_0873: Unknown result type (might be due to invalid IL or missing references)
		//IL_0883: Unknown result type (might be due to invalid IL or missing references)
		//IL_0888: Unknown result type (might be due to invalid IL or missing references)
		//IL_0801: Unknown result type (might be due to invalid IL or missing references)
		//IL_0806: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_074e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0750: Unknown result type (might be due to invalid IL or missing references)
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0906: Unknown result type (might be due to invalid IL or missing references)
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_0915: Unknown result type (might be due to invalid IL or missing references)
		//IL_0918: Unknown result type (might be due to invalid IL or missing references)
		//IL_0924: Unknown result type (might be due to invalid IL or missing references)
		//IL_0926: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		DateTime dateTime = WinConst.s_max_date;
		DateTime dateTime2 = WinConst.s_max_date;
		DateTime dateTime3 = WinConst.s_max_date;
		DateTime dateTime4 = WinConst.s_min_date;
		DateTime dateTime5 = WinConst.s_max_date;
		DateTime dateTime6 = WinConst.s_min_date;
		RelTime val = WinConst.s_zero_duration;
		RelTime val2 = WinConst.s_zero_duration;
		RelTime val3 = WinConst.s_zero_duration;
		CalendarFunctionality calendar = GetCalendar(taskNode);
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		bool flag = false;
		int num = 0;
		if (taskAssns != null)
		{
			num = taskAssns.Length;
		}
		if (IsFixedDuration(taskNode) && taskNode.IsDirty(taskNode.fFreeform ? 184549405 : 67))
		{
			dateTime4 = GetFinish(taskNode);
		}
		if (num > 0)
		{
			flag = !HasRealWorkAssn(taskAssns);
		}
		if (num >= 1 && !HasRealAssn(taskAssns))
		{
			AssnNode assnNode = taskAssns[0];
			dateTime = assnNode.dtStart;
			dateTime2 = assnNode.dtStop;
			dateTime3 = assnNode.dtResume;
			dateTime4 = assnNode.dtFinish;
			dateTime5 = assnNode.dtActualStart;
			dateTime6 = assnNode.dtActualFinish;
		}
		if (taskNode.consType == 2)
		{
			for (int i = 0; i < num; i++)
			{
				AssnNode assnNode = taskAssns[i];
				if (assnNode.dtStart > taskNode.dtConstraint && assnCntr.WorkTimeBetween(assnNode, taskNode.dtConstraint, assnNode.dtStart) == WinConst.s_zero_duration)
				{
					dateTime = taskNode.dtConstraint;
					if (!CommonFunc.IsBadDate(dateTime5))
					{
						dateTime5 = taskNode.dtConstraint;
					}
				}
			}
		}
		if (IsSummary(taskNode) || num == 0)
		{
			dateTime = GetStart(taskNode);
			dateTime2 = taskNode.dtStop;
			dateTime3 = taskNode.dtResume;
			dateTime4 = GetFinish(taskNode);
			dateTime5 = taskNode.dtActualStart;
			dateTime6 = taskNode.dtActualFinish;
			val = GetDuration(taskNode);
			val2 = taskNode.durActual;
			val3 = taskNode.durRemaining;
			if (IsCompleted(taskNode) && CommonFunc.IsBadDate(dateTime2))
			{
				dateTime2 = taskNode.dtActualFinish;
				dateTime3 = taskNode.dtActualFinish;
			}
		}
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssns[i];
			if (assnNode.wrkTotal > 0.0 && assnNode.wrkRemaining > 0.0)
			{
				dateTime6 = WinConst.s_min_date;
				break;
			}
			if (dateTime6 < assnNode.dtActualFinish)
			{
				dateTime6 = assnNode.dtActualFinish;
			}
		}
		if (dateTime6 == WinConst.s_min_date)
		{
			taskNode.dtActualFinish = WinConst.s_bad_date;
		}
		else
		{
			taskNode.dtActualFinish = dateTime6;
		}
		dateTime6 = WinConst.s_min_date;
		bool flag2 = false;
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssns[i];
			if (CommonFunc.IsBadDate(assnNode.dtStart))
			{
				continue;
			}
			DateTime dateTime7 = assnNode.dtStart;
			if (assnNode.durDelay != WinConst.s_zero_duration)
			{
				dateTime7 = ((!taskNode.fFreeform) ? assnCntr.GetDateStart(assnNode, dateTime7, assnNode.durDelay) : calendar.GetDateStart(dateTime7, assnNode.durDelay));
			}
			if (dateTime7 < dateTime)
			{
				dateTime = dateTime7;
			}
			if (assnNode.dtFinish > dateTime4)
			{
				dateTime4 = assnNode.dtFinish;
			}
			if (AssnCntr.IsCostResource(assnNode))
			{
				continue;
			}
			if (AssnCntr.HasFinished(assnNode))
			{
				flag2 = true;
				if (!AssnCntr.IsCostResource(assnNode) && dateTime2 > assnNode.dtFinish && IsCompleted(taskNode))
				{
					dateTime2 = assnNode.dtFinish;
				}
				if (!AssnCntr.IsCostResource(assnNode) && dateTime3 > assnNode.dtFinish && IsCompleted(taskNode))
				{
					dateTime3 = assnNode.dtFinish;
				}
			}
			else
			{
				DateTime dateTime8;
				DateTime dateTime9;
				if (CommonFunc.IsBadDate(assnNode.dtActualStart))
				{
					dateTime8 = assnNode.dtStart;
					dateTime9 = assnNode.dtResume;
				}
				else
				{
					flag2 = true;
					dateTime8 = (CommonFunc.IsBadDate(assnNode.dtStop) ? assnNode.dtStart : assnNode.dtStop);
					dateTime9 = assnNode.dtResume;
					if (assnNode.wrkRemainingOvt == 0.0)
					{
						dateTime9 = assnCntr.GetNextStartDate(assnNode, dateTime8);
					}
					if (!CommonFunc.IsBadDate(assnNode.dtResume) && assnNode.dtResume > dateTime9)
					{
						dateTime9 = assnNode.dtResume;
					}
				}
				if (!CommonFunc.IsBadDate(dateTime8) && dateTime8 < dateTime2)
				{
					dateTime2 = dateTime8;
				}
				if (!CommonFunc.IsBadDate(dateTime9) && dateTime9 < dateTime3)
				{
					dateTime3 = dateTime9;
				}
			}
			if (!CommonFunc.IsBadDate(assnNode.dtActualStart))
			{
				if (CommonFunc.IsBadDate(dateTime5) || assnNode.dtActualStart < dateTime5)
				{
					dateTime5 = assnNode.dtActualStart;
				}
				if (assnNode.durDelay != WinConst.s_zero_duration && dateTime5 > dateTime)
				{
					dateTime5 = dateTime;
				}
			}
			if (!CommonFunc.IsBadDate(assnNode.dtActualFinish) && (CommonFunc.IsBadDate(dateTime6) || assnNode.dtActualFinish > dateTime6))
			{
				dateTime6 = assnNode.dtActualFinish;
			}
			AssnCntr.RecomputePctWorkComplete(assnNode);
		}
		if (!flag2)
		{
			dateTime2 = (dateTime3 = WinConst.s_max_date);
		}
		if (taskNode.wrkTotal != 0.0 && taskNode.wrkActual == taskNode.wrkTotal && !HasRealMaterialAssn(taskAssns))
		{
			dateTime2 = dateTime4;
			dateTime3 = dateTime4;
		}
		if (dateTime2 == WinConst.s_max_date)
		{
			dateTime2 = dateTime;
		}
		if (dateTime3 == WinConst.s_max_date || dateTime3 < dateTime2)
		{
			dateTime3 = dateTime2;
		}
		if (taskNode.wrkActual == 0.0 && (dateTime3 == WinConst.s_max_date || dateTime2 == WinConst.s_max_date || dateTime2 == WinConst.s_bad_date || dateTime2 == dateTime) && (CommonFunc.IsBadDate(dateTime5) || dateTime5 == WinConst.s_max_date))
		{
			taskNode.dtStop = WinConst.s_bad_date;
			taskNode.dtResume = WinConst.s_bad_date;
		}
		else
		{
			taskNode.dtStop = dateTime2;
			taskNode.dtResume = dateTime3;
		}
		if (dateTime5 == WinConst.s_max_date)
		{
			dateTime5 = WinConst.s_bad_date;
		}
		if (dateTime6 == WinConst.s_min_date)
		{
			dateTime6 = WinConst.s_bad_date;
		}
		if (dateTime == WinConst.s_max_date)
		{
			dateTime = GetStart(taskNode);
		}
		if (dateTime4 == WinConst.s_min_date)
		{
			dateTime4 = GetFinish(taskNode);
		}
		if (taskNode.fFreeform && dateTime != taskNode.dtFreeformStart)
		{
			DateTime dateTime10 = CommonFunc.Min(taskNode.dtFreeformStart, dateTime);
			DateTime dateTime11 = CommonFunc.Max(taskNode.dtFreeformStart, dateTime);
			if (calendar != null)
			{
				RelTime val4 = calendar.WorkTimeBetween(dateTime10, dateTime11);
				if (((RelTime)(ref val4)).IsZero && !AssignmentsHaveActualWorkingTime(taskAssns, dateTime10, dateTime11))
				{
					dateTime = taskNode.dtFreeformStart;
				}
			}
		}
		if (taskNode.fFreeform)
		{
			PokeFreeformDate(taskNode, fStart: true, dateTime);
			PokeFreeformDate(taskNode, fStart: false, dateTime4);
		}
		else
		{
			taskNode.dtStart = dateTime;
			taskNode.dtFinish = dateTime4;
		}
		taskNode.dtActualStart = dateTime5;
		if (flag)
		{
			if (dateTime6 != WinConst.s_bad_date)
			{
				taskNode.dtActualFinish = dateTime6;
			}
		}
		else if (taskNode.wrkRemaining == 0.0)
		{
			taskNode.dtActualFinish = dateTime6;
		}
		if (!IsSummary(taskNode))
		{
			if (!taskNode.fFixedDur && !taskNode.fFreeform)
			{
				if ((num > 0 && taskNode.wrkActual != 0.0) || (taskNode.wrkActual == 0.0 && dateTime2 > dateTime) || flag)
				{
					val2 = assnCntr.ComputeActualSpanOfAssns(taskNode, taskAssns);
					val += val2;
				}
				if ((num > 0 && taskNode.wrkRemaining != 0.0) || dateTime3 == WinConst.s_bad_date || dateTime3 < dateTime4)
				{
					val3 = assnCntr.ComputeRemainingSpanOfAssns(taskNode, taskAssns);
					val += val3;
				}
			}
			else
			{
				val = calendar.WorkTimeBetween(GetStart(taskNode), GetFinish(taskNode)) - assnCntr.GetSplitDuration(taskNode, GetStart(taskNode), GetFinish(taskNode), taskAssns);
				if (num > 0 && (taskNode.wrkActual != 0.0 || (taskNode.wrkActual == 0.0 && dateTime2 > dateTime) || flag))
				{
					if (taskNode.fFreeform && taskNode.wrkActual != 0.0 && !flag && num > 1)
					{
						DateTime workDate = GetWorkDate(taskNode, taskNode.wrkActual, taskAssns, fUseMaterialRsc: false);
						val2 = calendar.WorkTimeBetween(taskNode.dtFreeformStart, workDate);
					}
					else
					{
						val2 = assnCntr.ComputeActualSpanOfAssns(taskNode, taskAssns);
					}
				}
				else
				{
					val2 = (CommonFunc.IsBadDate(taskNode.dtStop) ? RelTime.Zero : (calendar.WorkTimeBetween(GetStart(taskNode), taskNode.dtStop) - assnCntr.GetSplitDuration(taskNode, GetStart(taskNode), taskNode.dtStop, taskAssns)));
				}
				val3 = val - val2;
				if (!taskNode.fFreeform && val < GetDuration(taskNode))
				{
					val = GetDuration(taskNode);
					if (base.doc.IsScheduleFromStart() || HasStarted(taskNode))
					{
						DateTime dateEnd = calendar.GetDateEnd(GetStart(taskNode), val);
						SetFinish(taskNode, (dateEnd > dateTime4) ? dateEnd : dateTime4);
					}
					else
					{
						DateTime dateStart = calendar.GetDateStart(GetFinish(taskNode), val);
						SetStart(taskNode, (dateStart < dateTime) ? dateStart : dateTime);
					}
					if (taskNode.wrkRemaining == 0.0 && val3 == RelTime.op_Implicit(0) && val2 != RelTime.op_Implicit(0))
					{
						val2 = val;
						dateTime6 = calendar.GetDateEnd(GetStart(taskNode), val);
					}
				}
				val3 = val - val2;
			}
		}
		SetDuration(taskNode, val);
		taskNode.durActual = val2;
		taskNode.durRemaining = val3;
		if (taskNode.wrkRemaining == 0.0 && taskNode.durRemaining == RelTime.op_Implicit(0))
		{
			taskNode.dtActualFinish = dateTime6;
		}
		else
		{
			taskNode.dtActualFinish = WinConst.s_bad_date;
		}
		if (!IsSummary(taskNode))
		{
			if (GetDuration(taskNode) == WinConst.s_zero_duration)
			{
				if (taskNode.wrkActualOvt == 0.0 && taskNode.wrkRemainingOvt == 0.0)
				{
					taskNode.fMilestone = true;
				}
			}
			else if (taskNode.fAssnRollup)
			{
				taskNode.fMilestone = false;
			}
			if (taskNode.fMilestone && taskNode.pctComplete > 0.0)
			{
				taskNode.dtActualStart = GetStart(taskNode);
			}
		}
		if ((taskNode.consType == 3 || taskNode.consType == 6) && !taskNode.fFreeform && GetFinish(taskNode) < taskNode.dtConstraint)
		{
			SetFinish(taskNode, taskNode.dtConstraint);
		}
		if (HasAssn(taskAssns) && AllAssnsComplete(taskAssns))
		{
			SetActualFinish(taskNode, GetFinish(taskNode));
			ComputeStopResume(taskNode, fResetResume: true);
		}
		return result;
	}

	private bool AssignmentsHaveActualWorkingTime(AssnNode[] taskAssns, DateTime dtStart, DateTime dtEnd)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (taskAssns == null)
		{
			return false;
		}
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		for (int i = 0; i < taskAssns.Length; i++)
		{
			if (assnCntr.ActualWorkTimeBetween(taskAssns[i], dtStart, dtEnd, fRestrict: false) > RelTime.Zero)
			{
				return true;
			}
		}
		return false;
	}

	public static int SetTotalWork(TaskNode taskNode, double wrk)
	{
		int result = 0;
		taskNode.wrkTotal = wrk;
		return result;
	}

	public int SetActualWork(TaskNode taskNode, double wrk)
	{
		int result = 0;
		if (taskNode.wrkActual != wrk)
		{
			taskNode.wrkActual = wrk;
			InvalidateOvertime(taskNode);
			SetRollupAssn(taskNode, fRollup: true);
		}
		return result;
	}

	public int SetRemainingWork(TaskNode taskNode, double wrk)
	{
		int result = 0;
		if (taskNode.wrkRemaining != wrk)
		{
			taskNode.wrkRemaining = wrk;
			InvalidateOvertime(taskNode);
			SetRollupAssn(taskNode, fRollup: true);
		}
		return result;
	}

	public static int SetActualStart(TaskNode taskNode, DateTime dt)
	{
		int result = 0;
		taskNode.dtActualStart = dt;
		if (dt == WinConst.s_bad_date)
		{
			taskNode.dtActualFinish = dt;
		}
		return result;
	}

	public int SetActualFinish(TaskNode taskNode, DateTime dt)
	{
		int result = 0;
		taskNode.dtActualFinish = dt;
		return result;
	}

	public int DistributeSummaryActualWork(TaskNode taskNode)
	{
		return 0;
	}

	public int DistributeActualWork(TaskNode taskNode, AssnNode[] taskAssns)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		DateTime dateTime = WinConst.s_bad_date;
		DateTime s_bad_date = WinConst.s_bad_date;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double[] array = null;
		RelTime[] array2 = (RelTime[])(object)new RelTime[4]
		{
			RelTime.op_Implicit(10),
			RelTime.op_Implicit(600),
			RelTime.op_Implicit(14400),
			RelTime.op_Implicit(100800)
		};
		if (IsSummary(taskNode))
		{
			return DistributeSummaryActualWork(taskNode);
		}
		if (IsSubProjTask(taskNode))
		{
			return result;
		}
		if (taskAssns == null || taskAssns.Length == 0)
		{
			return result;
		}
		int num5 = taskAssns.Length;
		double num6 = 0.0;
		double wrkActual = taskNode.wrkActual;
		array = new double[num5];
		for (int i = 0; i < num5; i++)
		{
			AssnNode assnNode = taskAssns[i];
			array[i] = 0.0;
			if (AssnCntr.IsWorkResource(assnNode))
			{
				num6 += assnNode.wrkActual;
			}
		}
		if (num6 == wrkActual)
		{
			return result;
		}
		if (taskNode.wrkRemaining == 0.0)
		{
			if (wrkActual > num6)
			{
				DateTime dtActualFinish = taskNode.dtActualFinish;
				double pctWrkComplete = taskNode.pctWrkComplete;
				taskNode.wrkActual = num6;
				taskNode.wrkRemaining = wrkActual - num6;
				taskNode.wrkTotal = wrkActual;
				RemainingWorkChanged(taskNode, taskAssns, fRespectFinish: false);
				RecomputeTaskDates(taskNode, taskAssns);
				taskNode.dtActualFinish = dtActualFinish;
				taskNode.wrkRemaining = 0.0;
				taskNode.pctWrkComplete = pctWrkComplete;
				for (int i = 0; i < num5; i++)
				{
					AssnNode assnNode = taskAssns[i];
					if (!AssnCntr.IsCostResource(assnNode))
					{
						assnNode.wrkActual = assnNode.wrkTotal;
						result = assnCntr.RecomputeAssn(assnNode, 10u);
						result = assnCntr.RecomputeAssn(assnNode, 12u);
					}
				}
				return result;
			}
			flag = true;
		}
		else if (wrkActual > num6)
		{
			flag2 = true;
		}
		else
		{
			flag = true;
		}
		if (flag2)
		{
			flag4 = IsInProgressTask(taskNode) || HasActualAssns(taskAssns);
			flag3 = true;
			num = wrkActual;
			dateTime = GetStart(taskNode);
		}
		if (flag)
		{
			flag4 = true;
			flag3 = true;
			num = wrkActual;
			dateTime = taskNode.dtActualStart;
		}
		for (int i = 0; i < num5; i++)
		{
			AssnNode assnNode = taskAssns[i];
			if (AssnCntr.IsWorkResource(assnNode))
			{
				assnNode.wrkActual = 0.0;
				if (num == 0.0)
				{
					result = assnCntr.RecomputeAssn(assnNode, 10u);
					result = assnCntr.RecomputeAssn(assnNode, 12u);
				}
			}
		}
		if (num == 0.0)
		{
			return result;
		}
		num4 = taskNode.wrkTotal - num6;
		if (taskNode.wrkRemainingOvt == num4 && taskNode.wrkRemainingOvt > 0.0)
		{
			double num7 = taskNode.wrkRemaining / num4;
			for (int i = 0; i < num5; i++)
			{
				AssnNode assnNode = taskAssns[i];
				double wrk = assnNode.wrkTotal - assnNode.wrkRemaining * num7;
				assnCntr.SetAssnActualWork(assnNode.guid, wrk);
			}
			return result;
		}
		if (num5 == 1)
		{
			AssnNode assnNode = taskAssns[0];
			if (AssnCntr.IsWorkResource(assnNode))
			{
				assnNode.wrkActual = taskNode.wrkActual;
				result = assnCntr.RecomputeAssn(assnNode, 10u);
				result = assnCntr.RecomputeAssn(assnNode, 12u);
			}
			return result;
		}
		DateTime finish = GetFinish(taskNode);
		int num8 = array2.Length - 1;
		num2 = 0.0;
		num3 = 0.0;
		bool flag5 = false;
		double num9 = 1.0;
		int num10 = num8;
		do
		{
			int num11 = 0;
			bool flag6 = true;
			while (num11 <= 1)
			{
				if (num11 > 0)
				{
					flag6 = false;
				}
				RelTime dur = array2[num8];
				s_bad_date = CommonFunc.AddDurToDate(dateTime, dur);
				DateTime dateTime2 = s_bad_date;
				if (s_bad_date > finish)
				{
					s_bad_date = finish;
				}
				for (int i = 0; i < num5; i++)
				{
					RelTime timeStart_ = WinConst.s_zero_duration;
					RelTime timeEnd_ = WinConst.s_zero_duration;
					RelTime s_zero_duration = WinConst.s_zero_duration;
					double num12 = 0.0;
					AssnNode assnNode = taskAssns[i];
					if (!AssnCntr.IsWorkResource(assnNode))
					{
						continue;
					}
					if (flag4)
					{
						bool flag7 = false;
						CturWork actualWorkContour = assnNode.actualWorkContour;
						if (actualWorkContour != null)
						{
							flag7 = true;
							if (CommonFunc.IsBadDate(assnNode.dtActualStart))
							{
								assnNode.dtActualStart = assnNode.dtStart;
							}
							timeStart_ = assnCntr.GetDurFromActualStart(assnNode, dateTime);
							timeEnd_ = assnCntr.GetDurFromActualStart(assnNode, s_bad_date);
							num12 += actualWorkContour.GetValueBetween(timeStart_, timeEnd_, s_zero_duration);
						}
						CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
						if (actualOvtWorkContour != null)
						{
							if (!flag7)
							{
								if (CommonFunc.IsBadDate(assnNode.dtActualStart))
								{
									assnNode.dtActualStart = assnNode.dtStart;
								}
								timeStart_ = assnCntr.GetDurFromActualStart(assnNode, dateTime);
								timeEnd_ = assnCntr.GetDurFromActualStart(assnNode, s_bad_date);
							}
							num12 += actualOvtWorkContour.GetValueBetween(timeStart_, timeEnd_, s_zero_duration);
						}
					}
					if (flag3)
					{
						CturWork remainingWorkContour = assnNode.remainingWorkContour;
						if (remainingWorkContour != null && assnCntr.GetRemainderStartDate(assnNode) < s_bad_date && assnNode.dtFinish > dateTime)
						{
							timeStart_ = ((!(dateTime < assnCntr.GetRemainderStartDate(assnNode))) ? assnCntr.GetDurFromRemainingStart(assnNode, dateTime) : RelTime.op_Implicit(0));
							timeEnd_ = assnCntr.GetDurFromRemainingStart(assnNode, s_bad_date);
							num12 += remainingWorkContour.GetValueBetween(timeStart_, timeEnd_, s_zero_duration);
						}
					}
					num2 += num12;
					if (!flag6)
					{
						array[i] = num12;
					}
				}
				if (flag6)
				{
					bool flag8 = true;
					if (num2 >= num)
					{
						if (num2 != num)
						{
							if (num8 == 0)
							{
								num9 = (num - num3) / (num2 - num3);
							}
							else
							{
								num2 = num3;
								num8--;
								if (num2 == 0.0)
								{
									num10 = num8;
								}
								flag8 = false;
							}
						}
					}
					else
					{
						if (dateTime2 > GetFinish(taskNode))
						{
							num8--;
						}
						else
						{
							dateTime = s_bad_date;
						}
						flag8 = false;
					}
					if (flag8)
					{
						num11++;
						num2 = 0.0;
						num3 = 0.0;
						flag5 = false;
						num8 = num10;
						dateTime = GetStart(taskNode);
					}
					num3 = num2;
					continue;
				}
				if (num2 > num)
				{
					if (num8 == 0)
					{
						flag5 = true;
						s_bad_date = dateTime;
						for (int i = 0; i < num5; i++)
						{
							AssnNode assnNode = taskAssns[i];
							double num12 = array[i];
							num12 *= num9;
							assnNode.wrkActual += num12;
						}
						break;
					}
					num2 = num3;
					num8--;
				}
				else
				{
					for (int i = 0; i < num5; i++)
					{
						AssnNode assnNode = taskAssns[i];
						double num12 = array[i];
						assnNode.wrkActual += num12;
					}
					dateTime = s_bad_date;
					if (Math.Abs(num2 - num) <= 0.01)
					{
						flag5 = true;
						s_bad_date = dateTime;
						break;
					}
				}
				num3 = num2;
			}
		}
		while (!flag5);
		for (int i = 0; i < num5; i++)
		{
			AssnNode assnNode = taskAssns[i];
			if (AssnCntr.IsWorkResource(assnNode))
			{
				result = assnCntr.RecomputeAssn(assnNode, 10u);
				result = assnCntr.RecomputeAssn(assnNode, 12u);
			}
		}
		if (HasRealMaterialAssn(taskAssns))
		{
			RecomputeTaskWork(taskNode.guid);
			for (int i = 0; i < num5; i++)
			{
				AssnNode assnNode = taskAssns[i];
				if (AssnCntr.IsMaterialResource(assnNode))
				{
					double wrk2 = assnNode.wrkTotal * taskNode.pctWrkComplete / 100.0;
					assnCntr.SetAssnActualWork(assnNode.guid, wrk2);
				}
			}
		}
		return result;
	}

	public int ActualWorkChanged(TaskNode taskNode, AssnNode[] taskAssns)
	{
		return DistributeActualWork(taskNode, taskAssns);
	}

	public int RemainingWorkChanged(TaskNode taskNode, AssnNode[] taskAssns, bool fRespectFinish)
	{
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		bool flag = false;
		int num = 0;
		if (!HasRealAssn(taskAssns) && !CanRollupAssn(taskNode))
		{
			return result;
		}
		if (!HasRealWorkAssn(taskAssns))
		{
			return result;
		}
		int num2 = taskAssns.Length;
		double wrkRemaining = taskNode.wrkRemaining;
		if (wrkRemaining == 0.0)
		{
			for (int i = 0; i < num2; i++)
			{
				AssnNode assnNode = taskAssns[i];
				if (AssnCntr.IsWorkResource(assnNode))
				{
					assnNode.wrkRemaining = 0.0;
					result = assnCntr.RecomputeAssn(assnNode, 8u);
					result = assnCntr.RecomputeAssn(assnNode, 12u);
				}
			}
			return result;
		}
		if (IsCompleted(taskNode))
		{
			taskNode.dtActualFinish = WinConst.s_bad_date;
		}
		double num3 = 0.0;
		double num4 = 0.0;
		for (int i = 0; i < num2; i++)
		{
			AssnNode assnNode = taskAssns[i];
			if (AssnCntr.IsWorkResource(assnNode))
			{
				num4 += assnNode.wrkRemaining;
				num3 += assnNode.wrkTotal;
				num++;
			}
		}
		double num5 = 1.0;
		if (num4 == 0.0)
		{
			if (num3 != 0.0)
			{
				flag = true;
				num5 = num3;
			}
		}
		else
		{
			num5 = num4;
		}
		double num6 = ((num == 0) ? (wrkRemaining / (double)num2) : (wrkRemaining / (double)num));
		for (int i = 0; i < num2; i++)
		{
			AssnNode assnNode = taskAssns[i];
			if (AssnCntr.IsWorkResource(assnNode))
			{
				DateTime dtFinish = WinConst.s_bad_date;
				if (fRespectFinish)
				{
					dtFinish = assnCntr.GetPrevFinishDate(assnNode, assnNode.dtFinish);
				}
				if (num3 != 0.0)
				{
					double num7 = ((!flag) ? assnNode.wrkRemaining : assnNode.wrkTotal);
					num6 = num7 * wrkRemaining / num5;
				}
				if (AssnCntr.IsUnAssigned(assnNode) && taskNode.wrkTotal > 0.0)
				{
					taskNode.fAssnRollup = true;
				}
				assnNode.wrkTotal = num6 + assnNode.wrkActual;
				result = assnCntr.RecomputeAssn(assnNode, 6u);
				if (fRespectFinish)
				{
					assnNode.dtFinish = dtFinish;
					result = assnCntr.RecomputeAssn(assnNode, 13u);
				}
				else
				{
					result = assnCntr.RecomputeAssn(assnNode, 12u);
				}
			}
		}
		result = RollupAssnWork(taskNode, fSummaryOK: true);
		if (HasRealMaterialAssn(taskAssns))
		{
			DateTime dateTime = WinConst.s_min_date;
			for (int i = 0; i < num2; i++)
			{
				AssnNode assnNode = taskAssns[i];
				if (AssnCntr.IsWorkResource(assnNode) && assnNode.wrkTotal > assnNode.wrkOvertime && dateTime < assnNode.dtFinish)
				{
					dateTime = assnNode.dtFinish;
				}
			}
			if (dateTime != WinConst.s_min_date)
			{
				for (int i = 0; i < num2; i++)
				{
					AssnNode assnNode = taskAssns[i];
					if (AssnCntr.IsMaterialResource(assnNode) && !AssnCntr.HasFinished(assnNode))
					{
						short consType = taskNode.consType;
						DateTime dtConstraint = taskNode.dtConstraint;
						result = assnCntr.SetAssnFinishDate(assnNode.guid, dateTime);
						taskNode.dtConstraint = dtConstraint;
						taskNode.consType = consType;
					}
				}
			}
		}
		return result;
	}

	public int RecomputeMaterialAssn(TaskNode taskNode, bool fRscNeedToRollupAssnWork)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		RelTime duration = GetDuration(taskNode);
		if (IsFixedDuration(taskNode))
		{
			return num;
		}
		RecomputeTaskDur(taskNode.guid, fSetAssnDirty: true);
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (GetDuration(taskNode) != RelTime.Zero && duration != RelTime.Zero)
		{
			double num2 = (double)RelTime.op_Implicit(GetDuration(taskNode)) / (double)RelTime.op_Implicit(duration);
			if (num2 != 1.0)
			{
				AssnNode[] array = taskAssignments;
				foreach (AssnNode assnNode in array)
				{
					if (AssnCntr.IsMaterialOrCostResource(assnNode) && !AssnCntr.IsFixedMaterialUnits(assnNode))
					{
						if (CommonFunc.IsZeroWork(AssnCntr.PeekRegularActualWork(assnNode)))
						{
							double num3 = AssnCntr.PeekRegularRemainingWork(assnNode);
							assnNode.wrkRemaining = num3 * num2 + AssnCntr.PeekRemainingOvtWork(assnNode);
						}
						else
						{
							double num4 = AssnCntr.PeekRegularActualWork(assnNode) + AssnCntr.PeekRegularRemainingWork(assnNode);
							double num5 = num4 * num2;
							if (num5 > AssnCntr.PeekRegularActualWork(assnNode))
							{
								assnNode.wrkRemaining = num5 - AssnCntr.PeekRegularActualWork(assnNode) + AssnCntr.PeekRemainingOvtWork(assnNode);
							}
						}
						num = assnCntr.RemainingWorkChanged(assnNode);
						if (fRscNeedToRollupAssnWork)
						{
							base.doc.GetRscCntr().RollupAssnWork(assnNode.rscGuid);
						}
					}
					else if (AssnCntr.IsMaterialOrCostResource(assnNode) && AssnCntr.IsFixedMaterialUnits(assnNode))
					{
						if (CommonFunc.IsZeroWork(AssnCntr.PeekRegularActualWork(assnNode)))
						{
							assnNode.remainingWorkContour?.ScaleLoadVSNewDur(GetDuration(taskNode), forceScale: false);
						}
						else
						{
							CturWork actualWorkContour = assnNode.actualWorkContour;
							CturWork remainingWorkContour = assnNode.remainingWorkContour;
							if (actualWorkContour != null && remainingWorkContour != null)
							{
								RelTime totalDuration = actualWorkContour.TotalDuration;
								if (totalDuration < GetDuration(taskNode))
								{
									remainingWorkContour.ScaleLoadVSNewDur(GetDuration(taskNode) - totalDuration, forceScale: false);
								}
							}
						}
						num = assnCntr.RemainingWorkChanged(assnNode);
						if (fRscNeedToRollupAssnWork)
						{
							base.doc.GetRscCntr().RollupAssnWork(assnNode.rscGuid);
						}
					}
					if (num != 0)
					{
						break;
					}
				}
			}
		}
		return num;
	}

	public int DistributeEffort(TaskNode taskNode, bool fResourcesNeedToRollupAssnWork = true)
	{
		int num = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		int num2 = 0;
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (!HasAssn(taskAssignments))
		{
			return num;
		}
		double num4;
		double num5;
		double num6;
		double num3 = (num4 = (num5 = (num6 = 0.0)));
		AssnNode[] array = taskAssignments;
		foreach (AssnNode assnNode in array)
		{
			if (AssnCntr.IsWorkResource(assnNode))
			{
				double num7 = AssnCntr.PeekRegularRemainingWork(assnNode);
				num3 += num7;
				num7 = AssnCntr.PeekActualWork(assnNode);
				num4 += num7;
				num7 = AssnCntr.PeekRegularActualWork(assnNode);
				num5 += num7;
				num7 = AssnCntr.PeekRemainingOvtWork(assnNode);
				num6 += num7;
				num2++;
			}
		}
		double num8 = num4;
		double num9 = num6;
		if (taskNode.wrkActual > num8)
		{
			double num10 = taskNode.wrkActual - num8;
			SetActualWork(taskNode, num8);
			SetRemainingWork(taskNode, taskNode.wrkRemaining + num10);
		}
		bool flag = num3 == 0.0;
		double num11 = taskNode.wrkRemaining;
		if (IsSummary(taskNode))
		{
			double num12 = RollupSubTaskRemWork(taskNode);
			num11 -= num12;
		}
		num11 = ((!(num9 > num11)) ? (num11 - num9) : WinConst.s_zero_work);
		double num13 = num11;
		double num14 = (flag ? num5 : num3);
		if (num14 == 0.0)
		{
			if (num2 != 0)
			{
				double num15 = num11 / (double)num2;
			}
			else
			{
				double num15 = WinConst.s_zero_work;
			}
		}
		AssnNode[] array2 = taskAssignments;
		foreach (AssnNode assnNode2 in array2)
		{
			if (AssnCntr.IsWorkResource(assnNode2))
			{
				double num16 = (flag ? AssnCntr.PeekRegularActualWork(assnNode2) : AssnCntr.PeekRegularRemainingWork(assnNode2));
				double num15 = ((num13 == 0.0) ? WinConst.s_zero_work : ((num14 == 0.0) ? 0.0 : (num13 * num16 / num14)));
				assnNode2.wrkRemaining = num15 + AssnCntr.PeekRemainingOvtWork(assnNode2);
				num = assnCntr.RemainingWorkChanged(assnNode2);
				if (fResourcesNeedToRollupAssnWork)
				{
					base.doc.GetRscCntr().RollupAssnWork(assnNode2.rscGuid);
				}
			}
			if (num != 0)
			{
				break;
			}
		}
		RollupAssnWork(taskNode, fSummaryOK: false);
		return RecomputeMaterialAssn(taskNode, fResourcesNeedToRollupAssnWork);
	}

	public int ClearActuals(TaskNode taskNode, AssnNode[] taskAssns)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		int num = taskAssns.Length;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssns[i];
			if (!AssnCntr.IsCostResource(assnNode))
			{
				assnCntr.ClearActuals(assnNode);
			}
		}
		taskNode.wrkActual = 0.0;
		taskNode.wrkRemaining = taskNode.wrkTotal;
		taskNode.pctWrkComplete = 0.0;
		taskNode.dtActualStart = WinConst.s_bad_date;
		taskNode.dtActualFinish = WinConst.s_bad_date;
		taskNode.durRemaining = GetDuration(taskNode);
		taskNode.pctComplete = 0.0;
		return result;
	}

	private void ClearWork(TaskNode taskNode, AssnNode[] taskAssns)
	{
		int num = taskAssns.Length;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		RscCntr rscCntr = base.doc.GetRscCntr();
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssns[i];
			if (assnNode.remainingWorkContour != null)
			{
				assnNode.remainingWorkContour = new CturWork();
			}
			if (assnNode.actualWorkContour != null)
			{
				assnNode.actualWorkContour = new CturWork();
			}
			if (assnNode.actualOvtWorkContour != null)
			{
				assnNode.actualOvtWorkContour = new CturWork();
			}
			assnNode.wrkRemaining = 0.0;
			assnNode.wrkRemainingOvt = 0.0;
			assnNode.wrkActual = 0.0;
			assnNode.wrkActualOvt = 0.0;
			assnNode.wrkOvertime = 0.0;
			assnNode.wrkTotal = 0.0;
			assnCntr.RecomputeTotalWork(assnNode);
			rscCntr.RollupAssnWork(assnNode.rscGuid);
			if (IsCompleted(taskNode))
			{
				assnNode.dtStart = taskNode.dtActualStart;
				assnNode.dtFinish = taskNode.dtActualStart;
				assnNode.dtActualStart = taskNode.dtActualStart;
				assnNode.dtActualFinish = taskNode.dtActualStart;
				assnNode.dtStop = taskNode.dtActualStart;
				assnNode.dtResume = taskNode.dtActualStart;
			}
		}
		taskNode.wrkActual = 0.0;
		taskNode.wrkActualOvt = 0.0;
		taskNode.wrkRemaining = 0.0;
		taskNode.wrkRemainingOvt = 0.0;
		taskNode.wrkOvertime = 0.0;
		taskNode.wrkRegular = 0.0;
		taskNode.wrkTotal = 0.0;
		taskNode.pctWrkComplete = 0.0;
	}

	public int ActualDurationChanged(TaskNode taskNode, AssnNode[] taskAssns, RelTime durOldActual)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		base.doc.GetRscCntr();
		int num = taskAssns.Length;
		if (taskNode.durActual == RelTime.op_Implicit(0))
		{
			return ClearActuals(taskNode, taskAssns);
		}
		double num2;
		if (GetDuration(taskNode) == WinConst.s_zero_duration)
		{
			num2 = 0.0;
		}
		else
		{
			double num3 = taskNode.durActual.Units;
			double num4 = GetDuration(taskNode).Units;
			num2 = num3 / num4;
		}
		if (num2 > 1.0)
		{
			num2 = 1.0;
		}
		DateTime dateTime;
		if (taskNode.fFreeform)
		{
			if (IsSummary(taskNode))
			{
				CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(taskNode, GetStart(taskNode), GetFinish(taskNode));
				if (freeFormCalendar == null)
				{
					return 134217743;
				}
				dateTime = freeFormCalendar.GetDateEnd(GetStart(taskNode), taskNode.durActual);
			}
			else
			{
				dateTime = GetDateEnd(taskNode, taskNode.durActual, fIgnoreFFFinish: false);
			}
		}
		else if (IsFixedDuration(taskNode))
		{
			CalCntr calCntr = base.doc.GetCalCntr();
			Guid calGuid = GetCalGuid(taskNode);
			dateTime = calCntr.GetDateEnd(calGuid, taskNode.dtStart, taskNode.durActual);
		}
		else
		{
			dateTime = assnCntr.GetWorkSpanFinishDate(taskNode, taskAssns, taskNode.durActual);
		}
		if (dateTime < taskNode.dtStop)
		{
			SetTaskResumeValid(taskNode, fValid: false);
		}
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssns[i];
			if (!AssnCntr.IsCostResource(assnNode))
			{
				DateTime dtStop = assnNode.dtStop;
				assnNode.dtStop = dateTime;
				result = assnCntr.RecomputeAssnFromStopDate(assnNode, taskNode, dtStop);
			}
		}
		RollupAssnWork(taskNode, fSummaryOK: false);
		return result;
	}

	public int DurationChanged(TaskNode taskNode, AssnNode[] taskAssns, RelTime durOldTotal, bool fIncreaseRemWork)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		CalCntr calCntr = base.doc.GetCalCntr();
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		bool flag = HasRealWorkAssn(taskAssns);
		DateTime dateTime = WinConst.s_min_date;
		int num = taskAssns.Length;
		if (!HasAssn(taskAssns))
		{
			if (!CommonFunc.IsBadDate(taskNode.dtActualFinish) || (!CommonFunc.IsBadDate(taskNode.dtActualStart) && taskNode.durRemaining == WinConst.s_zero_duration))
			{
				DateTime start = GetStart(taskNode);
				DateTime dateEnd = calCntr.GetDateEnd(GetCalGuid(taskNode), start, GetDuration(taskNode));
				taskNode.dtActualFinish = dateEnd;
			}
			return result;
		}
		DateTime finish = GetFinish(taskNode);
		DateTime start2 = GetStart(taskNode);
		if (GetDuration(taskNode) != WinConst.s_zero_duration && GetDuration(taskNode) > taskNode.durActual)
		{
			double num2 = RelTime.op_Implicit(taskNode.durActual / RelTime.op_Implicit(GetDuration(taskNode)));
			ScalePctCompleteCurve(taskNode, num2 * 100.0);
		}
		RelTime durNeeded;
		bool flag2;
		if (GetDuration(taskNode) > durOldTotal)
		{
			durNeeded = GetDuration(taskNode) - durOldTotal;
			flag2 = true;
		}
		else
		{
			durNeeded = durOldTotal - GetDuration(taskNode);
			flag2 = false;
		}
		if (base.doc.IsScheduleFromStart() || !CommonFunc.IsBadDate(taskNode.dtActualStart))
		{
			DateTime dateEnd;
			if (IsFixedDuration(taskNode))
			{
				dateEnd = calCntr.GetDateEnd(GetCalGuid(taskNode), taskNode.dtStart, GetDuration(taskNode));
				dateTime = finish;
			}
			else if (flag2)
			{
				bool flag3 = false;
				bool fSkipMaterialRsc = flag;
				for (int i = 0; i < num; i++)
				{
					AssnNode assnNode = taskAssns[i];
					if (AssnCntr.IsWorkResource(assnNode) && assnNode.dtFinish > dateTime)
					{
						dateTime = assnNode.dtFinish;
					}
					if (!IsFinishingAssn(assnCntr, taskNode, assnNode) && AssnCntr.IsWorkResource(assnNode))
					{
						flag3 = true;
					}
				}
				if (!flag3)
				{
					fSkipMaterialRsc = false;
				}
				if (dateTime == WinConst.s_min_date)
				{
					dateTime = finish;
				}
				dateEnd = assnCntr.GetEndDateFromAssns(taskNode, dateTime, durNeeded, taskAssns, fSkipMaterialRsc, out var _);
			}
			else
			{
				dateEnd = assnCntr.GetWorkSpanFinishDate(taskNode, taskAssns, GetDuration(taskNode));
			}
			if (dateTime == WinConst.s_min_date)
			{
				dateTime = finish;
			}
			if (!CommonFunc.IsBadDate(dateEnd))
			{
				SetFinish(taskNode, dateEnd);
				if (GetDuration(taskNode) == taskNode.durActual)
				{
					if (GetDuration(taskNode) == WinConst.s_zero_duration)
					{
						if (!CommonFunc.IsBadDate(taskNode.dtActualFinish))
						{
							taskNode.dtActualFinish = dateEnd;
						}
					}
					else
					{
						taskNode.dtActualFinish = dateEnd;
					}
					fIncreaseRemWork = false;
				}
				if (!CommonFunc.IsBadDate(taskNode.dtActualFinish))
				{
					if (flag2 && fIncreaseRemWork)
					{
						taskNode.dtActualFinish = WinConst.s_bad_date;
						for (int i = 0; i < num; i++)
						{
							AssnNode assnNode = taskAssns[i];
							assnNode.dtActualFinish = WinConst.s_bad_date;
						}
						result = FinishDateChanged(taskNode, taskAssns, dateTime, fExtendSpan: true, fMoveAllAssn: false);
					}
					else
					{
						SetActualFinish(taskNode, dateEnd);
						result = ActualFinishDateChanged(taskNode, taskAssns, dateTime);
					}
				}
				else
				{
					result = FinishDateChanged(taskNode, taskAssns, dateTime, fExtendSpan: true, fMoveAllAssn: false);
				}
			}
		}
		else
		{
			DateTime dateTime2;
			if (IsFixedDuration(taskNode) || !HasRealAssn(taskAssns))
			{
				dateTime2 = calCntr.GetDateStart(GetCalGuid(taskNode), GetFinish(taskNode), GetDuration(taskNode));
			}
			else if (flag2)
			{
				bool flag4 = false;
				bool fSkipMaterialRsc2 = flag;
				DateTime dateTime3 = WinConst.s_max_date;
				for (int i = 0; i < num; i++)
				{
					AssnNode assnNode = taskAssns[i];
					if (!IsStartingAssn(assnCntr, taskNode, assnNode))
					{
						if (AssnCntr.IsWorkResource(assnNode) && assnNode.dtStart < dateTime3)
						{
							dateTime3 = assnNode.dtStart;
						}
					}
					else if (AssnCntr.IsWorkResource(assnNode))
					{
						flag4 = true;
					}
				}
				if (dateTime3 == WinConst.s_max_date)
				{
					dateTime3 = GetStart(taskNode);
				}
				if (!flag4)
				{
					fSkipMaterialRsc2 = false;
				}
				dateTime2 = assnCntr.GetStartDateFromAssns(taskNode, dateTime3, durNeeded, taskAssns, fSkipMaterialRsc2);
			}
			else
			{
				dateTime2 = assnCntr.GetWorkSpanStartDate(taskNode, taskAssns, GetDuration(taskNode), flag, fIncludeSplits: false);
			}
			if (!CommonFunc.IsBadDate(dateTime2))
			{
				SetStart(taskNode, dateTime2);
				for (int i = 0; i < num; i++)
				{
					bool flag5 = false;
					AssnNode assnNode = taskAssns[i];
					if (taskNode.consType == 2)
					{
						RelTime durSpan = assnCntr.WorkTimeBetween(assnNode, dateTime2, assnNode.dtFinish);
						DateTime dateEnd2 = assnCntr.GetDateEnd(assnNode, assnNode.dtStart, durSpan);
						assnNode.dtFinish = dateEnd2;
						flag5 = true;
					}
					else if (flag2)
					{
						if (assnNode.dtStart == start2)
						{
							assnNode.dtStart = dateTime2;
							flag5 = true;
						}
					}
					else if (assnNode.dtStart < dateTime2)
					{
						assnNode.dtStart = dateTime2;
						flag5 = true;
					}
					if (flag5)
					{
						assnCntr.RecomputeSpan(assnNode);
						assnCntr.RecomputeAssnFromStartDate(assnNode);
					}
				}
			}
		}
		return result;
	}

	public int FinishDateChanged(TaskNode taskNode, AssnNode[] taskAssns, DateTime dtOldFinish, bool fExtendSpan, bool fMoveAllAssn)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		int num = taskAssns.Length;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		bool flag = false;
		DateTime finish = GetFinish(taskNode);
		if (!base.doc.IsScheduleFromStart() && !fExtendSpan && !HasStarted(taskNode))
		{
			for (int i = 0; i < num; i++)
			{
				AssnNode assnNode = taskAssns[i];
				assnNode.dtFinish = GetFinish(taskNode);
				assnCntr.RecomputeAssnFromFinishDate(assnNode);
			}
			return result;
		}
		flag = GetFinish(taskNode) > dtOldFinish;
		for (int i = 0; i < num; i++)
		{
			RelTime val = WinConst.s_zero_duration;
			AssnNode assnNode = taskAssns[i];
			if (AssnCntr.IsCostResource(assnNode))
			{
				continue;
			}
			if (assnNode.dtFinish < dtOldFinish)
			{
				val = assnCntr.WorkTimeBetween(assnNode, assnNode.dtFinish, dtOldFinish);
			}
			if ((!flag && assnNode.dtFinish < finish) || ((num > 1 || IsFixedDuration(taskNode)) && !fMoveAllAssn && assnNode.dtFinish < dtOldFinish && flag && val != WinConst.s_zero_duration && assnNode.dtFinish != dtOldFinish))
			{
				continue;
			}
			if (assnNode.dtStart > finish)
			{
				assnNode.dtStart = finish;
				assnCntr.RecomputeDelay(assnNode, taskNode);
				if (!CommonFunc.IsBadDate(taskNode.dtActualStart))
				{
					assnNode.dtActualStart = finish;
				}
			}
			assnNode.dtFinish = finish;
			if (AssnCntr.HasFinished(assnNode))
			{
				if (base.doc.IncreaseActualWorkOnCompletedTaskDurationIncrease() || !flag)
				{
					assnNode.dtActualFinish = finish;
				}
				else
				{
					assnNode.dtActualFinish = WinConst.s_bad_date;
				}
			}
			if (AssnCntr.HasStarted(assnNode))
			{
				assnCntr.RecomputeStopDate(assnNode);
			}
			if (fExtendSpan)
			{
				assnCntr.RecomputeSpan(assnNode);
			}
			else
			{
				assnCntr.RecomputeAssnFromFinishDate(assnNode);
			}
		}
		return result;
	}

	public int ActualFinishDateChanged(TaskNode taskNode, AssnNode[] taskAssns, DateTime dtOldFinish)
	{
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		bool flag = false;
		bool flag2 = base.doc.IsScheduleFromStart();
		bool flag3 = false;
		int num = taskAssns.Length;
		RscCntr rscCntr = base.doc.GetRscCntr();
		DateTime dtActualFinish = taskNode.dtActualFinish;
		if (CommonFunc.IsBadDate(taskNode.dtActualStart))
		{
			if (taskNode.fFreeform)
			{
				taskNode.freeformStartString = null;
			}
			taskNode.dtActualStart = GetStart(taskNode);
		}
		DateTime dtActualStart = taskNode.dtActualStart;
		SetFinish(taskNode, dtActualFinish);
		taskNode.dtActualStart = dtActualStart;
		taskNode.dtActualFinish = dtActualFinish;
		if (taskNode.dtResume > taskNode.dtActualFinish || (taskNode.dtResume == WinConst.s_bad_date && taskNode.dtActualFinish != WinConst.s_bad_date))
		{
			taskNode.dtResume = taskNode.dtActualFinish;
		}
		if (taskNode.dtStop > taskNode.dtResume || (taskNode.dtStop == WinConst.s_bad_date && taskNode.dtResume != WinConst.s_bad_date))
		{
			taskNode.dtStop = taskNode.dtResume;
		}
		if (taskAssns.Length == 0 && !taskNode.fFreeform)
		{
			CalendarFunctionality calendar = GetCalendar(taskNode);
			if (calendar == null)
			{
				return 134217743;
			}
			RelTime val = calendar.WorkTimeBetween(taskNode.dtActualStart, taskNode.dtActualFinish);
			SetDuration(taskNode, val);
			taskNode.durActual = val;
			taskNode.durRemaining = WinConst.s_zero_duration;
		}
		else
		{
			flag = dtActualFinish > dtOldFinish;
			for (int i = 0; i < num; i++)
			{
				AssnNode assnNode = taskAssns[i];
				if (assnNode.dtFinish >= taskNode.dtActualFinish)
				{
					flag3 = true;
					break;
				}
			}
			for (int i = 0; i < num; i++)
			{
				AssnNode assnNode = taskAssns[i];
				if (AssnCntr.IsCostResource(assnNode))
				{
					continue;
				}
				if (!assnNode.HasFinished())
				{
					if (AssnCntr.IsUnAssigned(assnNode) || flag || !(assnNode.dtFinish <= dtActualFinish))
					{
						if (!flag2)
						{
							DateTime dateTime = ((!flag) ? dtActualFinish : assnCntr.GetDateStart(assnNode, dtActualFinish, AssnCntr.PeekTotalDelay(assnNode)));
							if (dateTime < assnNode.dtStart)
							{
								assnNode.dtStart = dateTime;
							}
							assnNode.dtFinish = dateTime;
							assnCntr.RecomputeDelay(assnNode, taskNode);
						}
						else
						{
							if (dtActualFinish < assnNode.dtStart)
							{
								assnNode.dtStart = dtActualFinish;
							}
							if ((!flag3 || !(assnNode.dtStart < dtActualFinish) || !(assnNode.dtFinish < dtActualFinish)) && (!IsFixedDuration(taskNode) || !(dtActualFinish == dtOldFinish)))
							{
								assnNode.dtFinish = dtActualFinish;
							}
						}
						if (assnNode.dtStart == assnNode.dtFinish && assnNode.wrkRemainingOvt != 0.0 && AssnCntr.PeekRegularRemainingWork(assnNode) == 0.0)
						{
							double wrkActualOvt = assnNode.wrkActualOvt;
							assnNode.wrkActualOvt = assnNode.wrkRemainingOvt;
							assnCntr.RecomputeAssnFromActualOvtWork(assnNode, wrkActualOvt);
						}
						result = ((!assnCntr.IsFreeform(assnNode)) ? assnCntr.RecomputeSpan(assnNode) : assnCntr.FreeformAssnFinishChanged(assnNode, fIsActualFinishChanged: false, flag2));
					}
					if (!flag2)
					{
						assnCntr.RecomputeDelay(assnNode, taskNode);
					}
					if (assnNode.wrkTotal != 0.0)
					{
						assnCntr.XferRemainingWorkToActualWork(assnNode, assnNode.wrkRemaining);
					}
					if (!AssnCntr.HasStarted(assnNode))
					{
						assnNode.dtActualStart = assnNode.dtStart;
					}
					if (!AssnCntr.HasFinished(assnNode))
					{
						assnNode.dtActualFinish = assnNode.dtFinish;
						assnNode.dtStop = assnNode.dtFinish;
						assnNode.dtResume = assnNode.dtFinish;
						assnNode.pctWrkComplete = 100.0;
					}
				}
				else if (dtActualFinish != dtOldFinish)
				{
					DateTime dateTime2;
					if (!flag2)
					{
						dateTime2 = ((!flag) ? dtActualFinish : assnCntr.GetDateStart(assnNode, dtActualFinish, AssnCntr.PeekTotalDelay(assnNode)));
						if (dateTime2 < assnNode.dtStart)
						{
							assnNode.dtActualStart = dateTime2;
							taskNode.dtActualFinish = dtActualFinish;
							taskNode.dtFinish = dtActualFinish;
						}
						assnNode.dtActualFinish = dateTime2;
						assnCntr.RecomputeDelay(assnNode, taskNode);
					}
					else
					{
						if (flag && !taskNode.fSummary && assnNode.dtFinish < dtOldFinish && assnCntr.WorkTimeBetween(assnNode, assnNode.dtFinish, dtOldFinish) != WinConst.s_zero_duration)
						{
							continue;
						}
						dateTime2 = dtActualFinish;
						AssnNode assnNode2 = assnNode;
						DateTime dtFinish = (assnNode.dtActualFinish = dateTime2);
						assnNode2.dtFinish = dtFinish;
					}
					if (dateTime2 < assnNode.dtActualStart)
					{
						assnNode.dtActualStart = dateTime2;
					}
					assnCntr.RecomputeStopDate(assnNode);
					result = ((!assnCntr.IsFreeform(assnNode)) ? assnCntr.RecomputeSpan(assnNode) : assnCntr.FreeformAssnFinishChanged(assnNode, fIsActualFinishChanged: true, flag2));
				}
				rscCntr.RollupAssnWork(assnNode.rscGuid);
			}
			RollupAssnWork(taskNode, fSummaryOK: false);
		}
		if (taskNode.dtActualStart != dtActualStart)
		{
			taskNode.dtActualStart = dtActualStart;
		}
		if (taskNode.dtActualFinish != dtActualFinish)
		{
			taskNode.dtActualFinish = dtActualFinish;
		}
		if (taskNode.dtResume != taskNode.dtActualFinish)
		{
			taskNode.dtResume = taskNode.dtActualFinish;
		}
		if (taskNode.dtStop != taskNode.dtResume)
		{
			taskNode.dtStop = taskNode.dtResume;
		}
		return result;
	}

	public int MoveTaskToNewFinish(TaskNode taskNode, AssnNode[] taskAssns, DateTime dtOldFinish)
	{
		int result = 0;
		int num = taskAssns.Length;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssns[i];
			if (!AssnCntr.HasFinished(assnNode))
			{
				assnNode.dtFinish = GetFinish(taskNode);
				result = assnCntr.RecomputeAssnFromFinishDate(assnNode);
			}
		}
		return result;
	}

	public int StartDateChanged(TaskNode taskNode, AssnNode[] taskAssns, DateTime dtOldStart)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		int num = taskAssns.Length;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssns[i];
			assnNode.dtStart = GetStart(taskNode);
			if (assnNode.durDelay != WinConst.s_zero_duration)
			{
				assnNode.dtStart = assnCntr.GetDateEnd(assnNode, assnNode.dtStart, assnNode.durDelay);
				assnNode.dtStart = assnCntr.GetNextStartDate(assnNode, assnNode.dtStart);
			}
			assnCntr.RecomputeAssnFromStartDate(assnNode);
		}
		return result;
	}

	public int ActualStartDateChanged(TaskNode taskNode, AssnNode[] taskAssns, DateTime dtOldActStart, bool fKeepAssnActStart)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		int num = taskAssns.Length;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssns[i];
			if (fKeepAssnActStart && GetStart(taskNode) < assnNode.dtStart && !CommonFunc.IsBadDate(assnNode.dtActualStart))
			{
				assnNode.durDelay = assnCntr.WorkTimeBetween(assnNode, GetStart(taskNode), assnNode.dtStart);
			}
			else
			{
				assnNode.dtActualStart = taskNode.dtActualStart;
				assnNode.dtStart = assnNode.dtActualStart;
				assnNode.durDelay = WinConst.s_zero_duration;
			}
			assnCntr.RecomputeAssnFromStartDate(assnNode);
		}
		return result;
	}

	public int StopDateChanged(TaskNode taskNode, AssnNode[] taskAssns, DateTime dtOldStop)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		int num = taskAssns.Length;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		if (!CommonFunc.IsBadDate(taskNode.dtActualFinish) && taskNode.dtStop < taskNode.dtActualFinish)
		{
			taskNode.dtActualFinish = WinConst.s_bad_date;
		}
		if (GetDuration(taskNode) == RelTime.op_Implicit(0))
		{
			taskNode.pctComplete = 100.0;
			PctCompleteChanged(taskNode);
			return result;
		}
		if (num == 1)
		{
			AssnNode assnNode = taskAssns[0];
			if (AssnCntr.IsUnAssigned(assnNode))
			{
				RelTime duration = WinConst.s_zero_duration;
				if (taskNode.dtStop > GetStart(taskNode))
				{
					duration = assnCntr.WorkTimeBetween(assnNode, GetStart(taskNode), taskNode.dtStop);
				}
				return SetTaskActualDuration(taskNode.guid, duration);
			}
		}
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssns[i];
			DateTime dtStop = assnNode.dtStop;
			assnNode.dtStop = taskNode.dtStop;
			result = assnCntr.RecomputeAssnFromStopDate(assnNode, taskNode, dtStop);
		}
		if (taskNode.fFreeform)
		{
			result = FreeformTaskAssnsChanged(taskNode);
		}
		return result;
	}

	public int ResumeDateChanged(TaskNode taskNode, AssnNode[] taskAssns, DateTime dtOldStop)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		int num = taskAssns.Length;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		if (GetDuration(taskNode) == RelTime.op_Implicit(0))
		{
			taskNode.pctComplete = 100.0;
			PctCompleteChanged(taskNode);
			return result;
		}
		if (num == 1)
		{
			AssnNode assnNode = taskAssns[0];
			if (AssnCntr.IsUnAssigned(assnNode))
			{
				RelTime duration = WinConst.s_zero_duration;
				if (taskNode.dtResume < GetStart(taskNode))
				{
					duration = assnCntr.WorkTimeBetween(assnNode, taskNode.dtResume, GetFinish(taskNode));
				}
				return SetTaskRemainingDuration(taskNode.guid, duration);
			}
		}
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssns[i];
			DateTime dtResume = assnNode.dtResume;
			assnNode.dtResume = taskNode.dtResume;
			result = assnCntr.RecomputeAssnFromResumeDate(assnNode, taskNode, dtResume);
		}
		if (taskNode.fFreeform)
		{
			result = FreeformTaskAssnsChanged(taskNode);
		}
		return result;
	}

	public int PctCompleteChanged(TaskNode taskNode)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		double pctComplete = taskNode.pctComplete;
		if (pctComplete == 0.0)
		{
			ClearActuals(taskNode, taskAssignments);
			SetPercentCompleteToCurve(taskNode, 0.0);
			return result;
		}
		if (pctComplete >= 100.0)
		{
			if (taskNode.dtActualFinish == WinConst.s_bad_date)
			{
				taskNode.dtActualFinish = GetFinish(taskNode);
				ActualFinishDateChanged(taskNode, taskAssignments, GetFinish(taskNode));
				SetPercentCompleteToCurve(taskNode, 100.0);
				taskNode.durActual = GetDuration(taskNode);
				taskNode.durRemaining = WinConst.s_zero_duration;
			}
		}
		else
		{
			taskNode.dtActualFinish = WinConst.s_bad_date;
			if (taskNode.dtActualStart == WinConst.s_bad_date)
			{
				taskNode.dtActualStart = GetStart(taskNode);
				taskNode.durDelay = WinConst.s_zero_duration;
			}
			double num = GetDuration(taskNode).Units;
			num = num * pctComplete / 100.0;
			RelTime val = default(RelTime);
			((RelTime)(ref val))._002Ector((int)num);
			RelTime durRemaining = GetDuration(taskNode) - val;
			RelTime durActual = taskNode.durActual;
			taskNode.durActual = val;
			taskNode.durRemaining = durRemaining;
			if (GetDuration(taskNode) != WinConst.s_zero_duration)
			{
				ActualDurationChanged(taskNode, taskAssignments, durActual);
			}
			else
			{
				taskNode.dtStop = taskNode.dtActualStart;
				SetPercentCompleteToCurve(taskNode, pctComplete);
				taskNode.fCostIsValid = true;
			}
		}
		if (taskNode.fFreeform)
		{
			FreeformTaskPctCompleteChanged(taskNode);
		}
		return result;
	}

	public static int ScalePctCompleteCurve(TaskNode taskNode, double dpct)
	{
		return 0;
	}

	public int SetPercentCompleteToCurve(TaskNode taskNode, double dpct)
	{
		return 0;
	}

	public int SetPctCompleteStart(TaskNode taskNode, DateTime dt)
	{
		return 0;
	}

	public int ComputePctComplete(TaskNode taskNode)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		RelTime durActual = taskNode.durActual;
		RelTime duration = GetDuration(taskNode);
		double num = 0.0;
		if (GetDuration(taskNode) == WinConst.s_zero_duration)
		{
			if (CommonFunc.IsBadDate(taskNode.dtActualFinish))
			{
				num = (CommonFunc.IsBadDate(taskNode.dtActualStart) ? 0.0 : taskNode.pctComplete);
			}
			else
			{
				num = (taskNode.pctComplete = 100.0);
				SetPercentCompleteToCurve(taskNode, 100.0);
			}
		}
		else
		{
			double num3 = durActual.Units;
			double num4 = duration.Units;
			num = num3 * 100.0 / num4;
			if (num > 100.0)
			{
				num = 100.0;
			}
		}
		if (num == 100.0)
		{
			AssnCntr assnCntr = base.doc.GetAssnCntr();
			int num5 = 0;
			AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
			if (taskAssignments != null)
			{
				num5 = taskAssignments.Length;
			}
			for (int i = 0; i < num5; i++)
			{
				AssnNode assnNode = taskAssignments[i];
				if (AssnCntr.IsMaterialResource(assnNode) && assnNode.pctWrkComplete != 100.0)
				{
					num = 99.0;
				}
				if (AssnCntr.IsWorkResource(assnNode) && assnNode.wrkTotal == assnNode.wrkActual + assnNode.wrkRemainingOvt && assnNode.wrkRemainingOvt > 0.0)
				{
					num = 99.0;
				}
			}
		}
		if (num == 100.0)
		{
			taskNode.pctComplete = 100.0;
			taskNode.dtActualFinish = GetFinish(taskNode);
		}
		else
		{
			taskNode.dtActualFinish = WinConst.s_bad_date;
			if (num == 0.0 && GetStart(taskNode) != taskNode.dtActualStart)
			{
				taskNode.dtActualStart = WinConst.s_bad_date;
			}
			taskNode.pctComplete = num;
		}
		double num6 = taskNode.pctComplete + 0.5;
		int num7 = (int)num6;
		taskNode.pctComplete = num7;
		return result;
	}

	public int ComputePctWorkComplete(TaskNode taskNode)
	{
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		int num = taskAssignments.Length;
		if (taskNode.pctComplete == 100.0)
		{
			taskNode.pctWrkComplete = 100.0;
		}
		else if (taskNode.wrkActual == 0.0)
		{
			if (!CanRollupAssn(taskNode) && taskNode.wrkTotal != 0.0)
			{
				taskNode.pctWrkComplete = taskNode.pctComplete;
			}
			else if (!HasRealWorkAssn(taskAssignments) && HasRealMaterialAssn(taskAssignments))
			{
				taskNode.pctWrkComplete = taskNode.pctComplete;
			}
			else if (taskNode.wrkTotal == 0.0)
			{
				if (taskNode.pctComplete == 100.0)
				{
					taskNode.pctWrkComplete = 100.0;
				}
				else
				{
					taskNode.pctWrkComplete = 0.0;
				}
			}
			else
			{
				taskNode.pctWrkComplete = 0.0;
			}
		}
		else
		{
			bool flag = false;
			for (int i = 0; i < num; i++)
			{
				AssnNode assnNode = taskAssignments[i];
				AssnCntr.RecomputePctWorkComplete(assnNode);
				if (AssnCntr.IsMaterialResource(assnNode) && !assnNode.HasFinished())
				{
					flag = true;
				}
			}
			if (taskNode.wrkTotal != 0.0)
			{
				double num2 = taskNode.wrkActual * 100.0 / taskNode.wrkTotal;
				if (Math.Abs(num2 - 100.0) < double.Epsilon && flag)
				{
					num2 = 99.0;
				}
				taskNode.pctWrkComplete = num2;
			}
			else
			{
				taskNode.pctWrkComplete = 0.0;
			}
		}
		double num3 = taskNode.pctWrkComplete + 0.5;
		int num4 = (int)num3;
		taskNode.pctWrkComplete = num4;
		return result;
	}

	public bool IsAutoTrackRsc(TaskNode taskNode)
	{
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (!HasRealAssn(taskAssignments) && !CommonFunc.IsZeroWork(taskNode.wrkActual))
		{
			return true;
		}
		return false;
	}

	public static int InvalidateADur(TaskNode taskNode, bool fValid)
	{
		int result = 0;
		taskNode.fADurValid = fValid;
		return result;
	}

	public int InvalidateADurRollupWork(TaskNode taskNode)
	{
		int result = 0;
		if (IsAutoTrackRsc(taskNode) && !IsFixedDuration(taskNode))
		{
			result = InvalidateADur(taskNode, fValid: true);
		}
		return result;
	}

	public int SetTaskSchedWork(Guid guid, double wrk)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		double num = 0.0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.wrkTotal == wrk)
		{
			return result;
		}
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (!HasRealWorkAssn(taskAssignments))
		{
			return 134217745;
		}
		SetNodeDirty(taskNode, fDirty: true);
		InvalidateCosts(taskNode);
		num = taskNode.wrkTotal;
		taskNode.wrkTotal = wrk;
		if (!CanRollupAssn(taskNode))
		{
			double wrkTotal = taskNode.wrkTotal;
			SetRollupAssn(taskNode, fRollup: true);
			RollupAssnWork(taskNode, fSummaryOK: false);
			taskNode.wrkTotal = wrkTotal;
		}
		else if (!HasRealAssn(taskAssignments) && taskNode.wrkTotal == 0.0)
		{
			InitWork(taskNode);
			SetRollupAssn(taskNode, fRollup: false);
			InitUnAssigned(taskNode, GetDuration(taskNode));
			return result;
		}
		if (taskNode.wrkActual > taskNode.wrkTotal)
		{
			double wrkTotal2 = taskNode.wrkTotal;
			SetTotalWork(taskNode, taskNode.wrkActual + taskNode.wrkRemaining);
			SetActualWork(taskNode, wrkTotal2);
			ActualWorkChanged(taskNode, taskAssignments);
			SetRemainingWork(taskNode, 0.0);
		}
		else
		{
			if (num == 0.0 && !HasRealAssn(taskAssignments) && taskNode.pctComplete != 0.0)
			{
				SetRollupAssn(taskNode, fRollup: true);
				RollupAssnWork(taskNode, fSummaryOK: false);
				taskNode.wrkTotal = wrk;
			}
			SetRemainingWork(taskNode, taskNode.wrkTotal - taskNode.wrkActual);
		}
		if (taskAssignments != null && taskAssignments.Length > 0 && !HasRealAssn(taskAssignments))
		{
			taskAssignments[0].dtStop = WinConst.s_bad_date;
			assnCntr.RecomputeStopDate(taskAssignments[0]);
		}
		return RemainingWorkChanged(taskNode, taskAssignments, fRespectFinish: false);
	}

	public int SetTaskOvtWork(Guid guid, double wrk)
	{
		return 0;
	}

	public int SetTaskRemainingWork(Guid guid, double wrk)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		base.doc.GetTaskCntr();
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.wrkRemaining == wrk)
		{
			return result;
		}
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (!HasRealWorkAssn(taskAssignments))
		{
			return 134217745;
		}
		SetNodeDirty(taskNode, fDirty: true);
		taskNode.wrkRemaining = wrk;
		if (!CanRollupAssn(taskNode))
		{
			double wrkRemaining = taskNode.wrkRemaining;
			SetRollupAssn(taskNode, fRollup: true);
			RollupAssnWork(taskNode, fSummaryOK: false);
			taskNode.wrkRemaining = wrkRemaining;
		}
		else if (!HasRealAssn(taskAssignments) && taskNode.wrkRemaining == 0.0 && taskNode.wrkActual == 0.0)
		{
			InitWork(taskNode);
			SetRollupAssn(taskNode, fRollup: false);
			InitUnAssigned(taskNode, GetDuration(taskNode));
			return result;
		}
		SetTotalWork(taskNode, taskNode.wrkRemaining + taskNode.wrkActual);
		return RemainingWorkChanged(taskNode, taskAssignments, fRespectFinish: false);
	}

	public static int SetTaskRemainingOvtWork(Guid guid, double wrk)
	{
		return 0;
	}

	public int SetTaskActualWork(Guid guid, double wrk)
	{
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.wrkActual == wrk)
		{
			return result;
		}
		if (!taskNode.fActive)
		{
			return 134217741;
		}
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (!HasRealWorkAssn(taskAssignments))
		{
			return 134217745;
		}
		SetNodeDirty(taskNode, fDirty: true);
		double wrkActual = taskNode.wrkActual;
		taskNode.wrkActual = wrk;
		if (!CanRollupAssn(taskNode))
		{
			double wrkActual2 = taskNode.wrkActual;
			SetRollupAssn(taskNode, fRollup: true);
			RollupAssnWork(taskNode, fSummaryOK: false);
			taskNode.wrkActual = wrkActual2;
		}
		if (taskNode.wrkActual > taskNode.wrkTotal)
		{
			bool fRespectFinish = !base.doc.IsScheduleFromStart();
			int num = taskAssignments.Length;
			taskNode.wrkActual = wrkActual;
			taskNode.wrkRemaining = wrk - taskNode.wrkActual;
			result = RemainingWorkChanged(taskNode, taskAssignments, fRespectFinish);
			result = RecomputeTaskDates(taskNode, taskAssignments);
			taskNode.wrkActual = wrk;
			result = ActualWorkChanged(taskNode, taskAssignments);
			if (HasRealMaterialAssn(taskAssignments))
			{
				for (int i = 0; i < num; i++)
				{
					AssnNode assnNode = taskAssignments[i];
					if (AssnCntr.IsMaterialResource(assnNode))
					{
						assnNode.wrkActual = assnNode.wrkTotal;
						result = assnCntr.RecomputeAssn(assnNode, 10u);
						result = assnCntr.RecomputeAssn(assnNode, 12u);
					}
				}
			}
		}
		else
		{
			taskNode.wrkRemaining = taskNode.wrkTotal - taskNode.wrkActual;
			result = ActualWorkChanged(taskNode, taskAssignments);
		}
		return result;
	}

	public int SetTaskActualOvtWork(Guid guid, double wrk)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (!taskNode.fActive)
		{
			return 134217741;
		}
		return result;
	}

	public static int SetTaskRegularWork(Guid guid, double wrk)
	{
		return 134217741;
	}

	public int SetTaskMilestone(Guid guid, bool fMilestone)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.fMilestone == fMilestone)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		taskNode.fMilestone = fMilestone;
		return result;
	}

	private static void SetMilestone(TaskNode taskNode, RelTime durOld)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!(durOld == GetDuration(taskNode)))
		{
			bool fMilestone = taskNode.fMilestone;
			bool flag = (GetDuration(taskNode) == WinConst.s_zero_duration && (durOld != WinConst.s_zero_duration || fMilestone)) || (durOld != WinConst.s_zero_duration && fMilestone);
			if (fMilestone != flag)
			{
				taskNode.fMilestone = flag;
			}
		}
	}

	public int SetTaskSchedDuration(Guid guid, RelTime duration)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		RelTime s_zero_duration = WinConst.s_zero_duration;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.fFreeform)
		{
			return SetTaskTotalDuration(taskNode, duration);
		}
		if (GetDuration(taskNode).Units == duration.Units)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		s_zero_duration = GetDuration(taskNode);
		SetDuration(taskNode, duration);
		if (IsCompleted(taskNode) && base.doc.IncreaseActualWorkOnCompletedTaskDurationIncrease())
		{
			taskNode.durActual = GetDuration(taskNode);
			taskNode.durRemaining = WinConst.s_zero_duration;
		}
		if (CommonFunc.IsBadDate(taskNode.dtActualStart))
		{
			taskNode.dtActualFinish = WinConst.s_bad_date;
			foreach (AssnNode assnNode in taskAssignments)
			{
				assnNode.dtActualFinish = WinConst.s_bad_date;
			}
		}
		if (taskAssignments != null && base.doc.GetProjectCalGuid() != Guid.Empty)
		{
			result = DurationChanged(taskNode, taskAssignments, s_zero_duration, !base.doc.IncreaseActualWorkOnCompletedTaskDurationIncrease());
		}
		else if (GetDuration(taskNode) > taskNode.durActual)
		{
			taskNode.durRemaining = GetDuration(taskNode) - taskNode.durActual;
		}
		else
		{
			taskNode.durActual = GetDuration(taskNode);
			taskNode.durRemaining = WinConst.s_zero_duration;
		}
		SetMilestone(taskNode, s_zero_duration);
		return result;
	}

	public int SetTaskActualDuration(Guid guid, RelTime duration)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		RelTime s_zero_duration = WinConst.s_zero_duration;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.durActual.Units == duration.Units)
		{
			return result;
		}
		if (!taskNode.fActive)
		{
			return 134217741;
		}
		SetNodeDirty(taskNode, fDirty: true);
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		RelTime duration2 = GetDuration(taskNode);
		s_zero_duration = taskNode.durActual;
		taskNode.durActual = duration;
		SetTaskResumeValid(taskNode, fValid: false);
		if (GetDuration(taskNode) >= taskNode.durActual)
		{
			taskNode.durRemaining = GetDuration(taskNode) - taskNode.durActual;
			ActualDurationChanged(taskNode, taskAssignments, s_zero_duration);
		}
		else
		{
			SetDuration(taskNode, duration2);
			taskNode.durActual = s_zero_duration;
			SetTaskTotalDuration(taskNode, duration);
			taskNode.durActual = duration;
			taskNode.durRemaining = GetDuration(taskNode) - taskNode.durActual;
			ActualDurationChanged(taskNode, taskAssignments, s_zero_duration);
		}
		SetMilestone(taskNode, duration2);
		return result;
	}

	public int SetTaskRemainingDuration(Guid guid, RelTime duration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.durRemaining.Units == duration.Units)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		RelTime duration2 = GetDuration(taskNode);
		taskNode.durRemaining = duration;
		RelTime val = taskNode.durActual + taskNode.durRemaining;
		if (taskNode.fFreeform)
		{
			SetTaskTotalDuration(taskNode, val);
		}
		else
		{
			SetDuration(taskNode, val);
			result = DurationChanged(taskNode, taskAssignments, duration2, fIncreaseRemWork: true);
		}
		SetMilestone(taskNode, duration2);
		return result;
	}

	public int SetTaskSchedStartDate(Guid guid, DateTime dt)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		bool flag = base.doc.IsScheduleFromStart();
		CalCntr calCntr = base.doc.GetCalCntr();
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (GetStart(taskNode) == dt)
		{
			return result;
		}
		if (IsSummary(taskNode))
		{
			return 134217741;
		}
		SetNodeDirty(taskNode, fDirty: true);
		taskNode.durDelay = WinConst.s_zero_duration;
		if (IsInProgressTask(taskNode))
		{
			return SetTaskActualStartDate(guid, dt, fKeepAssnActStart: true);
		}
		bool flag2 = false;
		DateTime dateTime = WinConst.s_bad_date;
		if (!taskNode.fFreeform && !IsFixedDuration(taskNode) && taskNode.consType == 6 && !CommonFunc.IsBadDate(taskNode.dtConstraint) && dt <= taskNode.dtConstraint)
		{
			dateTime = taskNode.dtConstraint;
			flag2 = true;
		}
		taskNode.dtConstraint = dt;
		Guid calGuid = GetCalGuid(taskNode);
		dt = calCntr.GetNextStartDate(calGuid, dt);
		DateTime start = GetStart(taskNode);
		SetStart(taskNode, dt);
		if (flag)
		{
			taskNode.consType = 4;
		}
		else
		{
			taskNode.consType = 5;
		}
		result = TaskStartDateChanged(taskNode, start);
		if (result == 0 && flag2)
		{
			RecomputeTaskDur(taskNode.guid, fSetAssnDirty: true);
			DateTime finish = GetFinish(taskNode);
			if (finish < dateTime)
			{
				AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
				SetFinish(taskNode, dateTime);
				result = FinishDateChanged(taskNode, taskAssignments, dateTime, fExtendSpan: false, fMoveAllAssn: false);
			}
		}
		return result;
	}

	public DateTime GetWorkDate(TaskNode taskNode, double wrkSet, AssnNode[] taskAssns, bool fUseMaterialRsc)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		if (wrkSet <= 0.0)
		{
			return GetStart(taskNode);
		}
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		bool flag = true;
		bool flag2 = true;
		DateTime dateTime = GetStart(taskNode);
		DateTime finish = GetFinish(taskNode);
		int num = rgDurForWorkDate.Length - 1;
		double num2 = 0.0;
		double num3 = 0.0;
		DateTime dateTime2;
		while (true)
		{
			RelTime val = rgDurForWorkDate[num];
			while (true)
			{
				dateTime2 = dateTime.Add(((RelTime)(ref val)).ToTimeSpan());
				if (dateTime2 > finish)
				{
					dateTime2 = finish;
				}
				foreach (AssnNode assnNode in taskAssns)
				{
					if ((fUseMaterialRsc || !AssnCntr.IsWorkResource(assnNode)) && (!fUseMaterialRsc || !AssnCntr.IsMaterialResource(assnNode)))
					{
						continue;
					}
					double num4 = 0.0;
					if (flag)
					{
						CturWork actualPlusActualOvtWorkContour = AssnCntr.GetActualPlusActualOvtWorkContour(assnNode);
						if (!CommonFunc.IsBadDate(assnNode.dtActualStart) && !(dateTime2 <= assnNode.dtActualStart) && (!(dateTime >= assnNode.dtStop) || CommonFunc.IsBadDate(assnNode.dtStop)))
						{
							RelTime totalDuration = actualPlusActualOvtWorkContour.TotalDuration;
							if (!((RelTime)(ref totalDuration)).IsZero)
							{
								RelTime durFromActualStart = assnCntr.GetDurFromActualStart(assnNode, dateTime);
								RelTime durFromActualStart2 = assnCntr.GetDurFromActualStart(assnNode, dateTime2);
								ULS.ShipAssertTag(926316905u, ULSCat.msoulscat_PS_ProjectOperations, durFromActualStart <= durFromActualStart2);
								if (!(durFromActualStart == durFromActualStart2))
								{
									num4 += actualPlusActualOvtWorkContour.GetValueBetween(durFromActualStart, durFromActualStart2, RelTime.Zero);
								}
							}
						}
					}
					if (flag2)
					{
						CturWork remainingWorkContour = assnNode.remainingWorkContour;
						ULS.ShipAssertTag(926316906u, ULSCat.msoulscat_PS_ProjectOperations, remainingWorkContour != null);
						if (remainingWorkContour != null && !(dateTime2 <= assnCntr.GetRemainderStartDate(assnNode)) && !(dateTime >= assnNode.dtFinish))
						{
							RelTime totalDuration2 = remainingWorkContour.TotalDuration;
							if (!((RelTime)(ref totalDuration2)).IsZero)
							{
								RelTime durFromActualStart = ((!(dateTime < assnCntr.GetRemainderStartDate(assnNode))) ? assnCntr.GetDurFromRemainingStart(assnNode, dateTime) : RelTime.Zero);
								RelTime durFromActualStart2 = assnCntr.GetDurFromRemainingStart(assnNode, dateTime2);
								ULS.ShipAssertTag(926316907u, ULSCat.msoulscat_PS_ProjectOperations, durFromActualStart <= durFromActualStart2);
								if (!(durFromActualStart == durFromActualStart2))
								{
									num4 += remainingWorkContour.GetValueBetween(durFromActualStart, durFromActualStart2, RelTime.Zero);
								}
							}
						}
					}
					num2 += num4;
				}
				if (num2 >= wrkSet || dateTime2 >= finish)
				{
					break;
				}
				num3 = num2;
				ULS.ShipAssertTag(926316908u, ULSCat.msoulscat_PS_ProjectOperations, dateTime2 <= finish);
				dateTime = dateTime2;
			}
			if (num == 0)
			{
				break;
			}
			num2 = num3;
			num--;
		}
		ULS.ShipAssertTag(926316909u, ULSCat.msoulscat_PS_ProjectOperations, dateTime2 <= finish);
		return dateTime2;
	}

	public int SetTaskSchedFinishDate(Guid guid, DateTime dt, bool keepDuration = false)
	{
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		bool flag = base.doc.IsScheduleFromStart();
		CalCntr calCntr = base.doc.GetCalCntr();
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.fFreeform)
		{
			return 134217741;
		}
		if (GetFinish(taskNode) == dt)
		{
			return result;
		}
		if (IsSummary(taskNode))
		{
			return 134217741;
		}
		SetNodeDirty(taskNode, fDirty: true);
		DateTime finish = GetFinish(taskNode);
		Guid calGuid = GetCalGuid(taskNode);
		SetFinish(taskNode, calCntr.GetPrevFinishDate(calGuid, dt));
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (!IsSummary(taskNode))
		{
			if (flag)
			{
				if (taskNode.consType == 6)
				{
					taskNode.consType = 0;
				}
			}
			else if (taskNode.consType == 7)
			{
				taskNode.consType = 1;
			}
		}
		result = FinishDateChanged(taskNode, taskAssignments, finish, !keepDuration, fMoveAllAssn: false);
		if (!IsSummary(taskNode))
		{
			if (flag)
			{
				taskNode.consType = 6;
			}
			else
			{
				taskNode.consType = 7;
			}
			taskNode.dtConstraint = dt;
		}
		return result;
	}

	public int SetTaskActualStartDate(Guid guid, DateTime dt, bool fKeepAssnActStart)
	{
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		base.doc.IsScheduleFromStart();
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.dtActualStart == dt)
		{
			return result;
		}
		if (!taskNode.fActive)
		{
			return 134217741;
		}
		if (IsSummary(taskNode))
		{
			return 134217741;
		}
		SetNodeDirty(taskNode, fDirty: true);
		DateTime dtActualStart = taskNode.dtActualStart;
		taskNode.dtActualStart = dt;
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (taskNode.dtActualStart == WinConst.s_bad_date)
		{
			return ClearActuals(taskNode, taskAssignments);
		}
		if (taskNode.fFreeform)
		{
			PokeFreeformDate(taskNode, fStart: true, dt);
		}
		else
		{
			SetStart(taskNode, dt);
		}
		return ActualStartDateChanged(taskNode, taskAssignments, dtActualStart, fKeepAssnActStart);
	}

	public int SetTaskActualFinishDate(Guid guid, DateTime dt)
	{
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		base.doc.IsScheduleFromStart();
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.dtActualFinish == dt)
		{
			return num;
		}
		if (IsSummary(taskNode))
		{
			return 134217741;
		}
		if (!taskNode.fActive)
		{
			return 134217741;
		}
		SetNodeDirty(taskNode, fDirty: true);
		DateTime dtActualFinish = taskNode.dtActualFinish;
		taskNode.dtActualFinish = dt;
		DateTime dtActualFinish2 = taskNode.dtActualFinish;
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (CommonFunc.IsBadDate(taskNode.dtActualStart))
		{
			SetActualStart(taskNode, (GetStart(taskNode) <= taskNode.dtActualFinish) ? GetStart(taskNode) : taskNode.dtActualFinish);
			SetStart(taskNode, taskNode.dtActualStart);
		}
		else if (taskNode.dtActualStart > taskNode.dtActualFinish)
		{
			SetActualStart(taskNode, taskNode.dtActualFinish);
			SetStart(taskNode, taskNode.dtActualFinish);
		}
		taskNode.dtActualFinish = dtActualFinish2;
		if (taskNode.dtActualStart == taskNode.dtActualFinish && !taskNode.fFreeform)
		{
			SetFinish(taskNode, taskNode.dtActualFinish);
			ClearWork(taskNode, taskAssignments);
			SetDuration(taskNode, WinConst.s_zero_duration);
			taskNode.durRemaining = WinConst.s_zero_duration;
			taskNode.durActual = WinConst.s_zero_duration;
			taskNode.durDelay = WinConst.s_zero_duration;
			taskNode.pctComplete = 0.0;
			SetPercentCompleteToCurve(taskNode, 100.0);
			taskNode.pctWrkComplete = 100.0;
		}
		else
		{
			num = ActualFinishDateChanged(taskNode, taskAssignments, dtActualFinish);
			if (num != 0)
			{
				return num;
			}
			taskNode.durRemaining = WinConst.s_zero_duration;
			taskNode.durActual = taskNode.durTotal;
			taskNode.durDelay = WinConst.s_zero_duration;
		}
		return num;
	}

	public int SetTaskStopDate(Guid guid, DateTime dt)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.dtStop == dt)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		DateTime dtStop = taskNode.dtStop;
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		taskNode.dtStop = dt;
		if (CommonFunc.IsBadDate(dt))
		{
			return SetTaskActualDuration(guid, WinConst.s_zero_duration);
		}
		return StopDateChanged(taskNode, taskAssignments, dtStop);
	}

	public int SetTaskName(Guid guid, string name)
	{
		int result = 0;
		base.doc.GetTaskCntr();
		TaskNode taskNode = FindTaskNode(guid);
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		if (taskNode == null)
		{
			return 134217734;
		}
		if (name != null && name.Length > 255)
		{
			return 134217739;
		}
		if (taskNode.name == name)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		taskNode.name = name;
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		ULS.ShipAssertTag(926316910u, ULSCat.msoulscat_PS_ProjectOperations, taskAssignments != null);
		int num = taskAssignments.Length;
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssignments[i];
			assnNode.name = name;
			SetNodeDirty(assnNode, fDirty: true);
		}
		return result;
	}

	public int SetTaskResumeDate(Guid guid, DateTime dt)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		base.doc.IsScheduleFromStart();
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.dtResume == dt)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		DateTime dtResume = taskNode.dtResume;
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		taskNode.dtResume = dt;
		if (CommonFunc.IsBadDate(dt) || dt <= GetStart(taskNode))
		{
			return SetTaskActualDuration(guid, WinConst.s_zero_duration);
		}
		return ResumeDateChanged(taskNode, taskAssignments, dtResume);
	}

	public int SetTaskElapsed(Guid guid, bool fElapsed)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		bool flag = false;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (fElapsed == taskNode.fElapsed)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		flag = taskNode.fElapsed;
		taskNode.fElapsed = fElapsed;
		int num = taskAssignments.Length;
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssignments[i];
			taskNode.fElapsed = flag;
			assnCntr.WorkTimeBetween(assnNode, assnNode.dtStart, assnNode.dtFinish);
			DateTime dtStop = assnNode.dtStop;
			taskNode.fElapsed = fElapsed;
			RelTime duration = assnCntr.WorkTimeBetween(assnNode, assnNode.dtStart, assnNode.dtFinish);
			double num2 = ((!assnNode.fMaterial) ? CommonFunc.ComputeWork(duration, assnNode.units) : CommonFunc.ComputeWork(RelTime.op_Implicit(600), assnNode.units));
			double num3 = ((assnNode.wrkTotal <= 0.0) ? 0.0 : (num2 / assnNode.wrkTotal));
			assnNode.wrkTotal *= num3;
			assnCntr.RecomputeSpan(assnNode);
			if (assnNode.wrkActual != 0.0)
			{
				DateTime dtStop2 = assnNode.dtStop;
				assnNode.dtStop = dtStop;
				assnCntr.RecomputeAssnFromStopDate(assnNode, taskNode, dtStop2);
			}
		}
		return result;
	}

	public int SetTaskConsDate(Guid guid, DateTime dt)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		DateTime dtConstraint = dt;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.fFreeform)
		{
			return 134217741;
		}
		SetNodeDirty(taskNode, fDirty: true);
		taskNode.durDelay = WinConst.s_zero_duration;
		if (dt == WinConst.s_bad_date)
		{
			taskNode.consType = ((!base.doc.IsScheduleFromStart()) ? ((short)1) : ((short)0));
			taskNode.dtConstraint = WinConst.s_bad_date;
			return result;
		}
		bool flag = false;
		bool flag2 = false;
		short consType = taskNode.consType;
		switch ((TaskConst.ConstraintType)taskNode.consType)
		{
		case TaskConst.ConstraintType.s_tid_mso:
		case TaskConst.ConstraintType.s_tid_snet:
		case TaskConst.ConstraintType.s_tid_snlt:
			flag = true;
			break;
		case TaskConst.ConstraintType.s_tid_mfo:
		case TaskConst.ConstraintType.s_tid_fnet:
		case TaskConst.ConstraintType.s_tid_fnlt:
			flag2 = true;
			break;
		}
		if (flag && !IsInProgressTask(taskNode))
		{
			if (taskNode.consType == 4)
			{
				CalendarFunctionality calendar = GetCalendar(taskNode);
				if (calendar == null)
				{
					return 134217743;
				}
				dt = calendar.GetNextStartDate(dt);
			}
			result = SetTaskStartDate(guid, dt, fResetConstraints: false);
		}
		if (flag2)
		{
			if (IsInProgressTask(taskNode) && dt > GetFinish(taskNode))
			{
				DateTime finish = GetFinish(taskNode);
				SetFinish(taskNode, dt);
				AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
				MoveTaskToNewFinish(taskNode, taskAssignments, finish);
			}
			else
			{
				result = SetTaskFinishDate(guid, dt, fResetConstraints: false, keepDuration: true);
			}
		}
		if (consType == 0 || consType == 1)
		{
			taskNode.consType = 4;
		}
		else
		{
			taskNode.consType = consType;
		}
		taskNode.dtConstraint = dtConstraint;
		return result;
	}

	public int SetTaskDelay(Guid guid, RelTime durDelay)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (durDelay == taskNode.durDelay)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		taskNode.durDelay = durDelay;
		return result;
	}

	public int SetTaskConsType(Guid guid, short consType)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.fFreeform)
		{
			return 134217741;
		}
		if (consType == taskNode.consType)
		{
			return result;
		}
		taskNode.consType = consType;
		SetNodeDirty(taskNode, fDirty: true);
		taskNode.durDelay = WinConst.s_zero_duration;
		switch ((TaskConst.ConstraintType)consType)
		{
		case TaskConst.ConstraintType.s_tid_mso:
		case TaskConst.ConstraintType.s_tid_snet:
		case TaskConst.ConstraintType.s_tid_snlt:
			taskNode.dtConstraint = GetStart(taskNode);
			break;
		case TaskConst.ConstraintType.s_tid_mfo:
		case TaskConst.ConstraintType.s_tid_fnet:
		case TaskConst.ConstraintType.s_tid_fnlt:
			taskNode.dtConstraint = GetFinish(taskNode);
			break;
		default:
		{
			AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
			int num = taskAssignments.Length;
			taskNode.dtConstraint = WinConst.s_bad_date;
			for (int i = 0; i < num; i++)
			{
				AssnNode assnNode = taskAssignments[i];
				assnCntr.RecomputeStopDate(assnNode);
			}
			break;
		}
		}
		return result;
	}

	public int SetTaskPctComplete(Guid guid, double pct)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.pctComplete == pct)
		{
			return result;
		}
		if (!taskNode.fActive)
		{
			return 134217741;
		}
		if (!CommonFunc.EnsureValidPctComplete(ref pct))
		{
			return 134217739;
		}
		taskNode.pctComplete = pct;
		SetNodeDirty(taskNode, fDirty: true);
		return PctCompleteChanged(taskNode);
	}

	public int SetTaskPctWorkComplete(Guid guid, double pct)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.pctWrkComplete == pct)
		{
			return result;
		}
		if (!taskNode.fActive)
		{
			return 134217741;
		}
		if (!CommonFunc.EnsureValidPctComplete(ref pct))
		{
			return 134217739;
		}
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		int num = ((taskAssignments != null) ? taskAssignments.Length : 0);
		if (num == 0 || !HasRealWorkAssn(taskAssignments))
		{
			return 134217745;
		}
		if (!CanRollupAssn(taskNode))
		{
			result = SetTaskPctComplete(guid, pct);
		}
		else
		{
			SetNodeDirty(taskNode, fDirty: true);
			if (taskNode.wrkTotal == 0.0)
			{
				if (taskNode.pctWrkComplete != pct)
				{
					for (int i = 0; i < num; i++)
					{
						AssnNode assnNode = taskAssignments[i];
						if (!AssnCntr.IsCostResource(assnNode))
						{
							assnCntr.SetAssnPctWorkComplete(assnNode.guid, pct);
							if (assnNode.wrkTotal == 0.0)
							{
								assnNode.pctWrkComplete = pct;
							}
						}
					}
					taskNode.pctWrkComplete = pct;
					taskNode.pctComplete = pct;
				}
			}
			else
			{
				double wrk = taskNode.wrkTotal * pct / 100.0;
				result = SetTaskActualWork(guid, wrk);
				if (HasRealMaterialAssn(taskAssignments))
				{
					HasRealWorkAssn(taskAssignments);
					for (int j = 0; j < num; j++)
					{
						AssnNode assnNode2 = taskAssignments[j];
						if (AssnCntr.IsMaterialResource(assnNode2))
						{
							if (pct == 100.0)
							{
								assnNode2.wrkActual = assnNode2.wrkTotal;
							}
							else
							{
								assnNode2.wrkActual = assnNode2.wrkTotal * pct / 100.0;
							}
							assnCntr.RecomputeAssnFromActualWork(assnNode2);
							assnCntr.RecomputeAssnFromStartDate(assnNode2);
						}
					}
				}
			}
		}
		return result;
	}

	public int SetTaskPhyPctComplete(Guid guid, double pct)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (!CommonFunc.EnsureValidPctComplete(ref pct))
		{
			return 134217739;
		}
		if (taskNode.phyPctComplete == pct)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		taskNode.phyPctComplete = pct;
		return result;
	}

	public int SetTaskSchedCost(Guid guid, double cost)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		ComputeCosts(taskNode);
		if (taskNode.costTotal == cost)
		{
			return result;
		}
		taskNode.fixedCost += cost - taskNode.costTotal;
		SetNodeDirty(taskNode, fDirty: true);
		taskNode.fCostIsValid = false;
		return result;
	}

	public int SetTaskActualCost(Guid guid, double cost)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		if (taskNode == null)
		{
			return 134217734;
		}
		if (cost < 0.0)
		{
			return 134217747;
		}
		if (taskNode.costActual == cost)
		{
			return result;
		}
		if (!taskNode.fActive)
		{
			return 134217741;
		}
		SetNodeDirty(taskNode, fDirty: true);
		if (!IsValidCost(taskNode))
		{
			ComputeCosts(taskNode);
		}
		if (!base.doc.IsEditableActualCosts())
		{
			return 134217741;
		}
		double costActual = taskNode.costActual;
		int num = 0;
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		num = taskAssignments.Length;
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssignments[i];
			if (costActual == 0.0)
			{
				assnCntr.SetAssnActualCost(assnNode.guid, cost / (double)num);
				continue;
			}
			assnCntr.SetAssnActualCost(assnNode.guid, assnNode.costActual * cost / costActual);
			assnCntr.ComputeCosts(assnNode);
		}
		taskNode.fCostIsValid = false;
		return result;
	}

	public int SetPublishedGuid(Guid guid, Guid publishedGuid)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.publishedGuid == publishedGuid)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		taskNode.publishedGuid = publishedGuid;
		return result;
	}

	public int SetTaskParentGuid(Guid guid, Guid parentGuid)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.parentGuid == parentGuid)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		base.doc.dataAccess.SetTaskParentGuid(base.doc.docGuid, parentGuid, taskNode.parentGuid, guid);
		taskNode.parentGuid = parentGuid;
		TaskNode taskNode2 = FindTaskNode(parentGuid);
		if (taskNode2 != null && !taskNode2.fSummary)
		{
			result = SetTaskSummary(taskNode2, fSummary: true);
		}
		return result;
	}

	public int SetTaskSummary(TaskNode taskNode, bool fSummary)
	{
		return SetTaskSummary(taskNode, fSummary, fHandleAssignments: true);
	}

	public int SetTaskSummary(TaskNode taskNode, bool fSummary, bool fHandleAssignments)
	{
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (taskNode.fSummary == fSummary)
		{
			return result;
		}
		ULS.ShipAssertTag(1681010744u, ULSCat.msoulscat_PS_ProjectOperations, taskNode.guid != taskNode.parentGuid, "we should never change the summary flag in the project summary task");
		SetNodeDirty(taskNode, fDirty: true);
		if (fSummary)
		{
			if (fHandleAssignments)
			{
				AssnCntr assnCntr = base.doc.GetAssnCntr();
				AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
				if (taskAssignments != null && taskAssignments.Length > 0)
				{
					for (int i = 0; i < taskAssignments.Length; i++)
					{
						if (taskAssignments[i].rscGuid == WinConst.s_unassigned_guid)
						{
							base.doc.DeleteData(3, taskAssignments[i].guid);
							continue;
						}
						return 134217748;
					}
				}
			}
			taskNode.Rolledup = true;
			taskNode.EffortDriven = false;
			taskNode.fSummary = true;
			taskNode.fHasRealAssn = false;
			taskNode.dtActualStart = WinConst.s_bad_date;
			taskNode.dtActualFinish = WinConst.s_bad_date;
			taskNode.dtStop = WinConst.s_bad_date;
			taskNode.dtResume = WinConst.s_bad_date;
			taskNode.pctComplete = 0.0;
			taskNode.consType = ((!base.doc.IsScheduleFromStart()) ? ((short)1) : ((short)0));
			taskNode.dtConstraint = WinConst.s_bad_date;
			taskNode.type = 1;
			if (taskNode.fFreeform)
			{
				HandleFreeformSummaryTask(taskNode);
				return result;
			}
		}
		else
		{
			taskNode.Rolledup = false;
			taskNode.EffortDriven = false;
			taskNode.fSummary = false;
			if (GetDuration(taskNode) == RelTime.op_Implicit(0))
			{
				taskNode.fMilestone = true;
			}
			taskNode.durRemaining = GetDuration(taskNode);
			taskNode.durActual = WinConst.s_zero_duration;
			taskNode.durDelay = WinConst.s_zero_duration;
			taskNode.pctComplete = 0.0;
			taskNode.phyPctComplete = 0.0;
			taskNode.wrkTotal = 0.0;
			taskNode.wrkRemaining = 0.0;
			taskNode.wrkRegular = 0.0;
			taskNode.wrkActual = 0.0;
			taskNode.wrkActualOvt = 0.0;
			taskNode.wrkRemainingOvt = 0.0;
			taskNode.wrkOvertime = 0.0;
			taskNode.dtResume = GetStart(taskNode);
			taskNode.dtActualStart = WinConst.s_bad_date;
			taskNode.dtActualFinish = WinConst.s_bad_date;
			taskNode.dtStop = WinConst.s_bad_date;
			taskNode.remainingWorkContour = null;
			taskNode.actualWorkContour = null;
			taskNode.costActual = 0.0;
			taskNode.costActualOvt = 0.0;
			taskNode.costOvertime = 0.0;
			taskNode.costRegular = 0.0;
			taskNode.costRemaining = 0.0;
			taskNode.costRemainingOvt = 0.0;
			taskNode.costTotal = 0.0;
			taskNode.type = base.doc.taskType;
			if (fHandleAssignments)
			{
				AssnCntr assnCntr2 = base.doc.GetAssnCntr();
				AssnNode[] taskAssignments2 = assnCntr2.GetTaskAssignments(taskNode);
				if (taskAssignments2.Length <= 0)
				{
					Guid guid = base.doc.CreateNewAssignmentGuidForTask(taskNode.guid);
					IAssnData assnData = base.doc.CreateAssignmentForStatusing(guid, taskNode.guid, WinConst.s_unassigned_guid, base.doc.docGuid);
					if (assnData != null)
					{
						base.doc.dataAccess.CreateAssignment(base.doc.docGuid, assnData);
					}
				}
			}
		}
		taskNode.fCostIsValid = false;
		RecomputeTaskWork(taskNode.guid);
		return result;
	}

	private void HandleFreeformSummaryTask(TaskNode taskNode)
	{
		bool flag = !taskNode.fFreeformStartStringNull && taskNode.freeformStartString.Length == 0;
		bool flag2 = !taskNode.fFreeformFinishStringNull && taskNode.freeformFinishString.Length == 0;
		bool flag3 = !taskNode.fFreeformDurationStringNull && taskNode.freeformDurationString.Length == 0;
		ComputeTaskDateRollUps(taskNode, out var rollUpStart, out var rollUpFinish);
		if (taskNode.fFreeformStartStringNull && taskNode.fFreeformFinishStringNull && taskNode.fFreeformDurationStringNull)
		{
			return;
		}
		if (flag && flag2 && flag3)
		{
			taskNode.fFreeform = false;
			taskNode.dtStart = rollUpStart;
			taskNode.dtFinish = rollUpFinish;
			SetNodeDirty(taskNode, fDirty: true);
		}
		else if (taskNode.fFreeformStartStringNull && flag2 && flag3)
		{
			if (taskNode.dtFreeformStart < rollUpFinish)
			{
				PokeFreeformDate(taskNode, fStart: false, rollUpFinish);
				ComputeFreeformTaskDurations(taskNode);
				taskNode.freeformFinishString = null;
				taskNode.freeformDurationString = null;
				SetNodeDirty(taskNode, fDirty: true);
			}
		}
		else if (flag && taskNode.fFreeformFinishStringNull && flag3)
		{
			if (taskNode.dtFreeformFinish > rollUpStart)
			{
				PokeFreeformDate(taskNode, fStart: true, rollUpStart);
				ComputeFreeformTaskDurations(taskNode);
				taskNode.freeformStartString = null;
				taskNode.freeformDurationString = null;
				SetNodeDirty(taskNode, fDirty: true);
			}
		}
		else if (flag && flag2 && taskNode.fFreeformDurationStringNull)
		{
			Guid[] allAssnForTask = base.doc.dataAccess.GetAllAssnForTask(base.doc.docGuid, taskNode.guid);
			ULS.ShipAssertTag(943022967u, ULSCat.msoulscat_PS_ProjectOperations, allAssnForTask == null || allAssnForTask.Length == 0, "summary tasks should never have assignments");
			if (base.doc.fSchedFromStart)
			{
				SetFreeformDate(taskNode, fStart: true, rollUpStart, fExtendAssignments: false, TaskConst.DurationPolicy.s_dur_policy_use);
			}
			else
			{
				SetFreeformDate(taskNode, fStart: false, rollUpFinish, fExtendAssignments: false, TaskConst.DurationPolicy.s_dur_policy_use);
			}
			SetNodeDirty(taskNode, fDirty: true);
		}
		else if (string.IsNullOrEmpty(taskNode.freeformStartString) && string.IsNullOrEmpty(taskNode.freeformFinishString))
		{
			string.IsNullOrEmpty(taskNode.freeformDurationString);
		}
	}

	private void ComputeTaskDateRollUps(TaskNode taskNode, out DateTime rollUpStart, out DateTime rollUpFinish)
	{
		TaskNode[] taskChildren = GetTaskChildren(taskNode);
		rollUpStart = DateTime.MaxValue;
		rollUpFinish = DateTime.MinValue;
		TaskNode[] array = taskChildren;
		foreach (TaskNode taskNode2 in array)
		{
			if (taskNode2.fFreeform)
			{
				if (taskNode2.dtStart < rollUpStart)
				{
					rollUpStart = taskNode2.dtFreeformStart;
				}
				if (taskNode2.dtFinish > rollUpFinish)
				{
					rollUpFinish = taskNode2.dtFreeformFinish;
				}
			}
			else
			{
				if (taskNode2.dtStart < rollUpStart)
				{
					rollUpStart = taskNode2.dtStart;
				}
				if (taskNode2.dtFinish > rollUpFinish)
				{
					rollUpFinish = taskNode2.dtFinish;
				}
			}
		}
	}

	public int SetTaskCalGuid(Guid guid, Guid calGuid)
	{
		int result = 0;
		CalCntr calCntr = base.doc.GetCalCntr();
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		TaskNode taskNode = FindTaskNode(guid);
		CalNode calNode = calCntr.FindCalNode(calGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.calGuid == calGuid)
		{
			return result;
		}
		if (calGuid != Guid.Empty && (calNode == null || !calNode.fIsBase))
		{
			return 134217734;
		}
		SetNodeDirty(taskNode, fDirty: true);
		if (calGuid == base.doc.GetProjectCalGuid())
		{
			calGuid = Guid.Empty;
		}
		taskNode.calGuid = calGuid;
		if (taskNode.fFreeform)
		{
			return OnFreeformTaskCalendarChanged(taskNode);
		}
		int num = 0;
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (taskAssignments != null)
		{
			num = taskAssignments.Length;
		}
		for (int i = 0; i < num; i++)
		{
			AssnNode assn = taskAssignments[i];
			assnCntr.RecomputeAssnFromStartDate(assn);
		}
		return result;
	}

	public int SetTaskFixedCostAccrual(Guid guid, short fixedCostAccrual)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.fixedCostAccrual == fixedCostAccrual)
		{
			return result;
		}
		taskNode.fixedCostAccrual = fixedCostAccrual;
		SetNodeDirty(taskNode, fDirty: true);
		InvalidateCosts(taskNode);
		return result;
	}

	public static bool IsFormatElapsed(short eFormat)
	{
		if ((eFormat & 1) == 0)
		{
			return true;
		}
		return false;
	}

	public int SetTaskSchedDurationFormat(Guid guid, short durationFormat)
	{
		int result = 0;
		if (!Enum.IsDefined(typeof(Task.DurationFormat), (int)durationFormat))
		{
			return 134217760;
		}
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.fFreeform)
		{
			return 134217741;
		}
		if (taskNode.durFormat == durationFormat)
		{
			return result;
		}
		short durFormat = taskNode.durFormat;
		taskNode.durFormat = durationFormat;
		taskNode.durFreeformFormat = durationFormat;
		if (IsFormatElapsed(durFormat) != IsFormatElapsed(durationFormat))
		{
			result = SetTaskElapsed(guid, IsFormatElapsed(durationFormat));
		}
		SetNodeDirty(taskNode, fDirty: true);
		return result;
	}

	public int SetFixedCost(Guid guid, double cost)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.fixedCost == cost)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		taskNode.fixedCost = cost;
		InvalidateCosts(taskNode);
		return result;
	}

	public int SetTaskType(Guid guid, short taskType)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.type == taskType)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		taskNode.type = taskType;
		return result;
	}

	public int SetTaskDeadline(Guid guid, DateTime dtDeadline)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.dtDeadline == dtDeadline)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		taskNode.dtDeadline = dtDeadline;
		return result;
	}

	public int SetTaskIsMarked(Guid guid, bool fIsMarked)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.fIsMarked == fIsMarked)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		taskNode.fIsMarked = fIsMarked;
		return result;
	}

	private int SetDescendentOutlineLevel(TaskNode parentNode)
	{
		int num = 0;
		TaskNode[] taskChildren = GetTaskChildren(parentNode);
		if (taskChildren != null && taskChildren.Length > 0)
		{
			foreach (TaskNode taskNode in taskChildren)
			{
				if (taskNode == null)
				{
					return 134217734;
				}
				SetNodeDirty(taskNode, fDirty: true);
				taskNode.outlineLevel = (short)(parentNode.outlineLevel + 1);
				num = SetDescendentOutlineLevel(taskNode);
				if (num != 0)
				{
					return num;
				}
			}
		}
		return num;
	}

	public int SetTaskIsActive(Guid guid, bool fActive)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null || (taskNode.IsProjectSummaryTask && !fActive))
		{
			return 134217734;
		}
		if (taskNode.fActive == fActive)
		{
			return result;
		}
		return SetTaskIsActive(taskNode, fActive, fChangeChildren: true);
	}

	public int SetTaskStatusManager(Guid guid, Guid mgrGuid)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		taskNode.mgrGuid = mgrGuid;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		int num = ((taskAssignments != null) ? taskAssignments.Length : 0);
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssignments[i];
			assnNode.mgrGuid = mgrGuid;
			assnCntr.SetNodeDirty(assnNode, fDirty: true);
		}
		return result;
	}

	private int SetTaskIsActive(TaskNode taskNode, bool fActive, bool fChangeChildren)
	{
		int num = 0;
		if (taskNode.fActive == fActive)
		{
			return num;
		}
		if (!fActive)
		{
			return 134217741;
		}
		taskNode.fActive = fActive;
		SetNodeDirty(taskNode, fDirty: true);
		if (taskNode.fSummary && fChangeChildren)
		{
			TaskNode[] taskChildren = GetTaskChildren(taskNode);
			if (taskChildren != null && taskChildren.Length > 0)
			{
				foreach (TaskNode taskNode2 in taskChildren)
				{
					if (taskNode2 == null)
					{
						return 134217734;
					}
					if (taskNode2.fActive != fActive)
					{
						num = SetTaskIsActive(taskNode2, fActive, fChangeChildren: true);
						if (num != 0)
						{
							return num;
						}
					}
				}
			}
		}
		if (fActive)
		{
			TaskNode taskNode3 = FindTaskNode(taskNode.parentGuid);
			if (taskNode3 == null)
			{
				return 134217734;
			}
			if (!taskNode3.IsProjectSummaryTask && taskNode3.fActive != fActive)
			{
				num = SetTaskIsActive(taskNode3, fActive, fChangeChildren: false);
				if (num != 0)
				{
					return num;
				}
			}
		}
		return num;
	}

	public int SetTaskIsFreeForm(Guid guid, bool fFreeform)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.IsProjectSummaryTask)
		{
			return 134217741;
		}
		if (taskNode.fFreeform == fFreeform)
		{
			return result;
		}
		taskNode.fFreeform = fFreeform;
		return FreeformChanged(taskNode);
	}

	public int SetTaskStartDate(Guid guid, DateTime dtFreeformStart, bool fResetConstraints = true)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (!taskNode.fFreeform)
		{
			return SetTaskSchedStartDate(guid, dtFreeformStart);
		}
		if (taskNode.dtFreeformStart == dtFreeformStart && taskNode.fFreeformStartStringNull)
		{
			return result;
		}
		taskNode.durDelay = WinConst.s_zero_duration;
		return SetFreeformDate(taskNode, fStart: true, dtFreeformStart, fExtendAssignments: true, TaskConst.DurationPolicy.s_dur_policy_auto, fResetConstraints);
	}

	internal int SetTaskFinishDate(Guid guid, DateTime dtFreeformFinish)
	{
		return SetTaskFinishDate(guid, dtFreeformFinish, fResetConstraints: true, keepDuration: false);
	}

	public int SetTaskFinishDate(Guid guid, DateTime dtFreeformFinish, bool fResetConstraints = true, bool keepDuration = false)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (!taskNode.fFreeform)
		{
			return SetTaskSchedFinishDate(guid, dtFreeformFinish, keepDuration);
		}
		if (taskNode.dtFreeformFinish == dtFreeformFinish && taskNode.fFreeformFinishStringNull)
		{
			return result;
		}
		return SetFreeformDate(taskNode, fStart: false, dtFreeformFinish, fExtendAssignments: true, TaskConst.DurationPolicy.s_dur_policy_auto, fResetConstraints);
	}

	public int SetTaskTotalDuration(Guid guid, RelTime durValue)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		return SetTaskTotalDuration(taskNode, durValue);
	}

	private int SetTaskTotalDuration(TaskNode taskNode, RelTime durValue)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (!taskNode.fFreeform)
		{
			if (!taskNode.fSummary)
			{
				return SetTaskSchedDuration(taskNode.guid, durValue);
			}
			if (taskNode.IsProjectSummaryTask)
			{
				return result;
			}
			SetTaskIsFreeForm(taskNode.guid, fFreeform: true);
		}
		if (taskNode.durFreeform == durValue && taskNode.fFreeformDurationStringNull)
		{
			return result;
		}
		taskNode.freeformDurationString = null;
		if (durValue > taskNode.durActual)
		{
			taskNode.durRemaining = durValue - taskNode.durActual;
		}
		else
		{
			taskNode.durRemaining = WinConst.s_zero_duration;
			taskNode.durActual = durValue;
		}
		RelTime durFreeform = taskNode.durFreeform;
		taskNode.durFreeform = durValue;
		taskNode.durTotal = durValue;
		SetNodeDirty(taskNode, fDirty: true);
		TaskDatesChangeInfo taskDatesChangeInfo = new TaskDatesChangeInfo(taskNode.dtFreeformStart, taskNode.dtFreeformFinish, fExtendAssignments: true);
		bool flag = true;
		bool flag2 = taskNode.fFreeformStartStringNull;
		bool fFreeformFinishStringNull = taskNode.fFreeformFinishStringNull;
		bool flag3 = base.doc.IsScheduleFromStart();
		if (!flag3)
		{
			flag2 = (flag2 && !fFreeformFinishStringNull) || HasStarted(taskNode);
		}
		if (flag2)
		{
			if (!flag3 && !HasStarted(taskNode))
			{
				SetAssumedValues(taskNode, fExtendAssignments: true, fForceUseOfCurrentDuration: true);
			}
			DateTime s_bad_date = WinConst.s_bad_date;
			if (IsSummary(taskNode))
			{
				CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(taskNode, GetStart(taskNode), (durValue > durFreeform) ? WinConst.s_bad_date : GetFinish(taskNode));
				if (freeFormCalendar == null)
				{
					return 134217743;
				}
				s_bad_date = freeFormCalendar.GetDateEnd(GetStart(taskNode), durValue);
			}
			else
			{
				bool fIgnoreFFFinish = durValue > durFreeform;
				s_bad_date = GetDateEnd(taskNode, durValue, fIgnoreFFFinish);
			}
			PokeFreeformDate(taskNode, fStart: false, s_bad_date);
			taskNode.freeformFinishString = null;
		}
		else if (fFreeformFinishStringNull)
		{
			if (flag3)
			{
				SetAssumedValues(taskNode, fExtendAssignments: true, fForceUseOfCurrentDuration: true);
			}
			DateTime s_bad_date2 = WinConst.s_bad_date;
			if (IsSummary(taskNode))
			{
				CalendarFunctionality freeFormCalendar2 = GetFreeFormCalendar(taskNode, (durValue > durFreeform) ? WinConst.s_bad_date : GetStart(taskNode), GetFinish(taskNode));
				if (freeFormCalendar2 == null)
				{
					return 134217743;
				}
				s_bad_date2 = freeFormCalendar2.GetDateStart(GetFinish(taskNode), durValue);
			}
			else
			{
				s_bad_date2 = GetDateStart(taskNode, durValue);
			}
			PokeFreeformDate(taskNode, fStart: true, s_bad_date2);
			taskNode.freeformStartString = null;
		}
		else
		{
			result = SetAssumedValues(taskNode, fExtendAssignments: true, fForceUseOfCurrentDuration: false, fForceUseOfCurrentDates: false, taskDatesChangeInfo);
			flag = false;
		}
		if (flag)
		{
			FreeformDatesChanged(taskNode, taskDatesChangeInfo);
		}
		SetMilestone(taskNode, durFreeform);
		if (taskNode.fMilestone)
		{
			AssnNode[] taskAssignments = base.doc.GetAssnCntr().GetTaskAssignments(taskNode);
			int num = taskAssignments.Length;
			for (int i = 0; i < num; i++)
			{
				AssnNode assnNode = taskAssignments[i];
				if (!AssnCntr.IsCostResource(assnNode))
				{
					assnNode.levelingDelay = WinConst.s_zero_duration;
				}
			}
		}
		return result;
	}

	public int SetTaskFreeFormStartString(Guid guid, string freeformStartString)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (!taskNode.fFreeform)
		{
			return 134217741;
		}
		if (taskNode.freeformStartString == freeformStartString)
		{
			return result;
		}
		if (taskNode.freeformStartString == null && HasStarted(taskNode))
		{
			SetTaskPctComplete(guid, 0.0);
		}
		if (taskNode.freeformStartString == null && freeformStartString == string.Empty && taskNode.freeformDurationString == null)
		{
			taskNode.freeformDurationString = string.Empty;
		}
		taskNode.freeformStartString = freeformStartString;
		SetNodeDirty(taskNode, fDirty: true);
		if (freeformStartString != null)
		{
			SetAssumedValues(taskNode, fExtendAssignments: true, fForceUseOfCurrentDuration: true);
		}
		return result;
	}

	public int SetTaskFreeFormFinishString(Guid guid, string freeformFinishString)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (!taskNode.fFreeform)
		{
			return 134217741;
		}
		if (taskNode.freeformFinishString == freeformFinishString)
		{
			return result;
		}
		if (taskNode.freeformFinishString == null && HasStarted(taskNode))
		{
			SetTaskPctComplete(guid, 0.0);
		}
		if (taskNode.freeformFinishString == null && freeformFinishString == string.Empty && taskNode.freeformDurationString == null)
		{
			taskNode.freeformDurationString = string.Empty;
		}
		taskNode.freeformFinishString = freeformFinishString;
		SetNodeDirty(taskNode, fDirty: true);
		return result;
	}

	public int SetTaskFreeFormDurationString(Guid guid, string freeformDurationString)
	{
		int result = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (!taskNode.fFreeform)
		{
			return 134217741;
		}
		if (taskNode.freeformDurationString == freeformDurationString)
		{
			return result;
		}
		if (taskNode.freeformDurationString == null && HasStarted(taskNode))
		{
			SetTaskPctComplete(guid, 0.0);
		}
		if (taskNode.freeformDurationString == null && freeformDurationString == string.Empty)
		{
			if (base.doc.IsScheduleFromStart())
			{
				if (taskNode.freeformFinishString == null)
				{
					taskNode.freeformFinishString = string.Empty;
				}
			}
			else if (taskNode.freeformStartString == null)
			{
				taskNode.freeformStartString = string.Empty;
			}
		}
		taskNode.freeformDurationString = freeformDurationString;
		SetNodeDirty(taskNode, fDirty: true);
		return result;
	}

	public int SetTaskDurationFormat(Guid guid, short durationFormat)
	{
		int result = 0;
		if (!Enum.IsDefined(typeof(Task.DurationFormat), (int)durationFormat))
		{
			return 134217760;
		}
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (!taskNode.fFreeform)
		{
			return SetTaskSchedDurationFormat(guid, durationFormat);
		}
		if (taskNode.durFreeformFormat == durationFormat)
		{
			return result;
		}
		short durFreeformFormat = taskNode.durFreeformFormat;
		taskNode.durFreeformFormat = durationFormat;
		taskNode.durFormat = durationFormat;
		if (IsFormatElapsed(durFreeformFormat) != IsFormatElapsed(durationFormat))
		{
			result = SetTaskElapsed(guid, IsFormatElapsed(durationFormat));
		}
		SetNodeDirty(taskNode, fDirty: true);
		return result;
	}

	private void FreeformTaskPctCompleteChanged(TaskNode taskNode)
	{
		SetNodeDirty(taskNode, fDirty: true);
		if (!CommonFunc.IsBadDate(taskNode.dtActualFinish))
		{
			EnsureTaskDatesAreEntered(taskNode);
		}
		bool fFreeformStartStringNull = taskNode.fFreeformStartStringNull;
		bool fFreeformFinishStringNull = taskNode.fFreeformFinishStringNull;
		bool fFreeformDurationStringNull = taskNode.fFreeformDurationStringNull;
		if (!CommonFunc.IsBadDate(taskNode.dtActualStart) && !fFreeformStartStringNull)
		{
			PokeFreeformDate(taskNode, fStart: true, taskNode.dtActualStart);
			taskNode.freeformStartString = null;
			if (fFreeformDurationStringNull && !IsFreeformStringValid(taskNode.freeformFinishString))
			{
				taskNode.freeformFinishString = null;
			}
			else if (fFreeformFinishStringNull && !IsFreeformStringValid(taskNode.freeformDurationString))
			{
				taskNode.freeformDurationString = null;
			}
		}
		if (!CommonFunc.IsBadDate(taskNode.dtActualFinish) && !fFreeformFinishStringNull)
		{
			PokeFreeformDate(taskNode, fStart: false, taskNode.dtActualFinish);
			taskNode.freeformFinishString = null;
			if (fFreeformDurationStringNull)
			{
				taskNode.freeformStartString = null;
			}
		}
		if ((fFreeformStartStringNull && fFreeformFinishStringNull) || (fFreeformStartStringNull && fFreeformDurationStringNull) || (fFreeformFinishStringNull && fFreeformDurationStringNull))
		{
			EnsureTaskDatesAreEntered(taskNode);
		}
	}

	private int OnFreeformTaskCalendarChanged(TaskNode taskNode)
	{
		int num = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		bool flag = base.doc.IsScheduleFromStart();
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		int num2 = ((taskAssignments != null) ? taskAssignments.Length : 0);
		for (int i = 0; i < num2; i++)
		{
			AssnNode assnNode = taskAssignments[i];
			if (flag || AssnCntr.HasStarted(assnNode))
			{
				assnCntr.RecomputeAssnFromStartDate(assnNode);
			}
			else
			{
				assnCntr.RecomputeAssnFromFinishDate(assnNode);
			}
		}
		return assnCntr.SnapTaskBoundariesToAssignments(taskNode);
	}

	public int FreeformChanged(TaskNode taskNode)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (taskNode == null)
		{
			return 134217734;
		}
		SetNodeDirty(taskNode, fDirty: true);
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		bool flag = base.doc.IsScheduleFromStart();
		taskNode.freeformStartString = null;
		taskNode.freeformFinishString = null;
		taskNode.freeformDurationString = null;
		if (taskNode.fFreeform)
		{
			PokeFreeformDate(taskNode, fStart: true, taskNode.dtStart);
			PokeFreeformDate(taskNode, fStart: false, taskNode.dtFinish);
			CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(taskNode, GetStart(taskNode), GetFinish(taskNode));
			if (freeFormCalendar == null)
			{
				return 134217743;
			}
			taskNode.durFreeform = base.doc.GetAssnCntr().ComputeWorkSpanFromAssns(taskNode, taskNode.dtFreeformStart, taskNode.dtFreeformFinish, null);
			taskNode.durFreeformFormat = taskNode.durFormat;
		}
		else
		{
			if (taskNode.durTotal == WinConst.s_zero_duration)
			{
				SetMilestone(taskNode, taskNode.durFreeform);
			}
			taskNode.SetDirty(65, fset: true);
			taskNode.SetDirty(66, fset: true);
			taskNode.SetDirty(67, fset: true);
		}
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		int num = ((taskAssignments != null) ? taskAssignments.Length : 0);
		for (int i = 0; i < num; i++)
		{
			AssnNode assn = taskAssignments[i];
			if (taskNode.fFreeform)
			{
				assnCntr.SetFreeform(taskNode, assn);
			}
			else
			{
				assnCntr.ClearFreeform(taskNode, assn);
			}
		}
		if (!taskNode.fFreeform && CommonFunc.IsBadDate(taskNode.dtActualStart))
		{
			if (flag)
			{
				if (taskNode.dtFreeformStart != taskNode.dtStart)
				{
					StartDateChanged(taskNode, taskAssignments, taskNode.dtFreeformStart);
				}
			}
			else if (taskNode.dtFreeformFinish != taskNode.dtFinish)
			{
				FinishDateChanged(taskNode, taskAssignments, taskNode.dtFreeformFinish, fExtendSpan: false, fMoveAllAssn: true);
			}
		}
		bool fSummaryOK = IsSummary(taskNode) && HasRealAssn(taskAssignments);
		RollupAssnWork(taskNode, fSummaryOK);
		return result;
	}

	internal static void EnsureTaskDatesAreEntered(TaskNode taskNode)
	{
		taskNode.freeformStartString = null;
		taskNode.freeformFinishString = null;
		taskNode.freeformDurationString = null;
	}

	internal int FreeformRefreshTaskDates(TaskNode taskNode, AssnNode[] taskAssns)
	{
		int result = 0;
		SetNodeDirty(taskNode, fDirty: true);
		if (taskAssns == null)
		{
			AssnCntr assnCntr = base.doc.GetAssnCntr();
			taskAssns = assnCntr.GetTaskAssignments(taskNode);
		}
		taskNode.dtActualStart = (HasActualAssns(taskAssns) ? GetStart(taskNode) : WinConst.s_bad_date);
		if (taskNode.dtActualStart != WinConst.s_bad_date)
		{
			taskNode.dtActualFinish = (AllAssnsComplete(taskAssns) ? GetFinish(taskNode) : WinConst.s_bad_date);
		}
		if (taskNode.dtActualStart != WinConst.s_bad_date)
		{
			taskNode.freeformStartString = null;
		}
		if (taskNode.dtActualFinish != WinConst.s_bad_date)
		{
			taskNode.freeformFinishString = null;
		}
		bool fFreeformStartStringNull = taskNode.fFreeformStartStringNull;
		bool fFreeformFinishStringNull = taskNode.fFreeformFinishStringNull;
		bool fFreeformDurationStringNull = taskNode.fFreeformDurationStringNull;
		if ((fFreeformStartStringNull && fFreeformFinishStringNull) || (fFreeformStartStringNull && fFreeformDurationStringNull) || (fFreeformFinishStringNull && fFreeformDurationStringNull))
		{
			EnsureTaskDatesAreEntered(taskNode);
		}
		return result;
	}

	internal int FindTaskExtents(TaskNode taskNode, out DateTime dtTaskStart, out DateTime dtTaskFinish)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		dtTaskStart = WinConst.s_max_date;
		dtTaskFinish = WinConst.s_min_date;
		CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(taskNode, GetStart(taskNode), GetFinish(taskNode));
		if (freeFormCalendar == null)
		{
			return 134217743;
		}
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		bool flag = base.doc.IsScheduleFromStart();
		int num = taskAssignments.Length;
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssignments[i];
			DateTime dateTime = assnNode.dtStart;
			DateTime dateTime2 = assnNode.dtFinish;
			RelTime val = assnNode.durDelay + assnNode.levelingDelay;
			if (val != WinConst.s_zero_duration && !AssnCntr.IsStructuralMilestone(assnNode))
			{
				if (flag)
				{
					dateTime = freeFormCalendar.GetDateStart(dateTime, val);
				}
				else
				{
					dateTime2 = freeFormCalendar.GetDateEnd(dateTime2, val);
				}
			}
			if (dateTime < dtTaskStart)
			{
				dtTaskStart = dateTime;
			}
			if (dateTime2 > dtTaskFinish)
			{
				dtTaskFinish = dateTime2;
			}
		}
		if (num == 0)
		{
			dtTaskStart = GetStart(taskNode);
			dtTaskFinish = GetFinish(taskNode);
		}
		ULS.ShipAssertTag(896887909u, ULSCat.msoulscat_PS_ProjectOperations, dtTaskStart != WinConst.s_max_date && dtTaskFinish != WinConst.s_min_date, "we should always find an assn");
		return result;
	}

	internal static bool AllAssnsComplete(AssnNode[] taskAssns)
	{
		bool result = true;
		if (taskAssns != null)
		{
			for (int i = 0; i < taskAssns.Length; i++)
			{
				if (!AssnCntr.HasFinished(taskAssns[i]))
				{
					result = false;
					break;
				}
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	internal static bool IsPlaceHolder(TaskNode taskNode)
	{
		if (!taskNode.fFreeform)
		{
			return false;
		}
		if (taskNode.fFreeformDurationStringNull && taskNode.fFreeformStartStringNull)
		{
			return !taskNode.fFreeformFinishStringNull;
		}
		return true;
	}

	internal static bool IsBlankPlaceHolder(TaskNode taskNode)
	{
		if (taskNode.fFreeform)
		{
			if (!taskNode.fFreeformDurationStringNull && !taskNode.fFreeformStartStringNull)
			{
				return !taskNode.fFreeformFinishStringNull;
			}
			return false;
		}
		return false;
	}

	internal bool IsFinishOnlyPlaceholder(TaskNode taskNode)
	{
		if (taskNode.fFreeform && taskNode.fFreeformDurationStringNull && !taskNode.fFreeformStartStringNull)
		{
			return taskNode.fFreeformFinishStringNull;
		}
		return false;
	}

	private int FreeformTaskAssnsChanged(TaskNode taskNode)
	{
		int num = 0;
		SetNodeDirty(taskNode, fDirty: true);
		DateTime dtTaskStart = WinConst.s_bad_date;
		DateTime dtTaskFinish = WinConst.s_bad_date;
		num = FindTaskExtents(taskNode, out dtTaskStart, out dtTaskFinish);
		if (dtTaskStart != GetStart(taskNode))
		{
			num = SetFreeformDate(taskNode, fStart: true, dtTaskStart, fExtendAssignments: false);
			if (num != 0)
			{
				return num;
			}
		}
		if (dtTaskFinish != GetFinish(taskNode))
		{
			num = SetFreeformDate(taskNode, fStart: false, dtTaskFinish, fExtendAssignments: false);
			if (num != 0)
			{
				return num;
			}
		}
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		return assnCntr.SnapTaskBoundariesToAssignments(taskNode);
	}

	private int SetAssumedValues(TaskNode taskNode, bool fExtendAssignments, bool fForceUseOfCurrentDuration, bool fForceUseOfCurrentDates = false, TaskDatesChangeInfo changeInfo = null)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		TaskDatesChangeInfo taskDatesChangeInfo = new TaskDatesChangeInfo(taskNode.dtFreeformStart, taskNode.dtFreeformFinish, fExtendAssignments);
		DateTime dtStart = changeInfo?.dtOldFreeformStart ?? taskDatesChangeInfo.dtOldFreeformStart;
		DateTime dtEnd = changeInfo?.dtOldFreeformFinish ?? taskDatesChangeInfo.dtOldFreeformFinish;
		RelTime val = (IsSummary(taskNode) ? WinConst.s_zero_duration : assnCntr.GetSplitDuration(taskNode, dtStart, dtEnd, null));
		DateTime dateTime = WinConst.s_bad_date;
		DateTime dateTime2 = WinConst.s_bad_date;
		bool flag = base.doc.IsScheduleFromStart();
		bool flag2 = true;
		if (!taskNode.IsProjectSummaryTask)
		{
			TaskNode taskNode2 = FindTaskNode(taskNode.parentGuid);
			if (taskNode2 != null)
			{
				dateTime = GetStart(taskNode2);
				dateTime2 = GetFinish(taskNode2);
				flag2 = false;
			}
		}
		if (flag2)
		{
			dateTime = base.doc.dtStart;
			dateTime2 = dateTime;
		}
		bool fFreeformStartStringNull = taskNode.fFreeformStartStringNull;
		bool fFreeformFinishStringNull = taskNode.fFreeformFinishStringNull;
		bool fFreeformDurationStringNull = taskNode.fFreeformDurationStringNull;
		CalNode calNode = FindCalNode(taskNode);
		if (calNode == null)
		{
			return 134217743;
		}
		DateTime statusDate = base.doc.GetStatusDate();
		statusDate = ((CalendarFunctionality)calNode.calInfo).GetNextStartDate(statusDate);
		DayInfo dayInfo = ((CalendarFunctionality)calNode.calInfo).GetDayInfo(new DayType(statusDate));
		if (dayInfo.ShiftCount == 0)
		{
			return 134217743;
		}
		RelTime durFreeform = default(RelTime);
		((RelTime)(ref durFreeform))._002Ector(new TimeSpan(0, dayInfo.TotalWork, 0));
		if (fForceUseOfCurrentDuration || fFreeformDurationStringNull || (CanRollupAssn(taskNode) && taskNode.wrkTotal != 0.0))
		{
			durFreeform = taskNode.durFreeform;
		}
		DateTime dateTime3 = GetStart(taskNode);
		DateTime dateTime4 = GetFinish(taskNode);
		if (fFreeformStartStringNull || (fForceUseOfCurrentDates && flag))
		{
			CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(taskNode, dateTime3, WinConst.s_bad_date);
			if (freeFormCalendar == null)
			{
				return 134217743;
			}
			dateTime4 = freeFormCalendar.GetDateEnd(dateTime3, durFreeform + val);
		}
		else if (fFreeformFinishStringNull || (fForceUseOfCurrentDates && !flag))
		{
			CalendarFunctionality freeFormCalendar2 = GetFreeFormCalendar(taskNode, WinConst.s_bad_date, dateTime4);
			if (freeFormCalendar2 == null)
			{
				return 134217743;
			}
			dateTime3 = freeFormCalendar2.GetDateStart(dateTime4, durFreeform + val);
		}
		else if (flag)
		{
			CalendarFunctionality freeFormCalendar3 = GetFreeFormCalendar(taskNode, dateTime, WinConst.s_bad_date);
			if (freeFormCalendar3 == null)
			{
				return 134217743;
			}
			dateTime3 = dateTime;
			dateTime4 = freeFormCalendar3.GetDateEnd(dateTime3, durFreeform + val);
		}
		else
		{
			CalendarFunctionality freeFormCalendar4 = GetFreeFormCalendar(taskNode, WinConst.s_bad_date, dateTime2);
			if (freeFormCalendar4 == null)
			{
				return 134217743;
			}
			dateTime4 = dateTime2;
			dateTime3 = freeFormCalendar4.GetDateStart(dateTime4, durFreeform + val);
		}
		PokeFreeformDate(taskNode, fStart: true, dateTime3);
		PokeFreeformDate(taskNode, fStart: false, dateTime4);
		taskNode.durFreeform = durFreeform;
		FreeformDatesChanged(taskNode, (changeInfo != null) ? changeInfo : taskDatesChangeInfo);
		return result;
	}

	private static bool IsFreeformStringValid(string freeformString)
	{
		if (freeformString != null && freeformString.Length > 0)
		{
			return freeformString[0] != '\0';
		}
		return false;
	}

	internal int SetFreeformDate(TaskNode taskNode, bool fStart, DateTime dtValue, bool fExtendAssignments = true, TaskConst.DurationPolicy durationPolicy = TaskConst.DurationPolicy.s_dur_policy_auto, bool fResetConstraints = false)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		SetNodeDirty(taskNode, fDirty: true);
		if (!taskNode.fFreeform)
		{
			if (!taskNode.fSummary)
			{
				if (fStart)
				{
					taskNode.dtStart = dtValue;
				}
				else
				{
					taskNode.dtFinish = dtValue;
				}
				return result;
			}
			SetTaskIsFreeForm(taskNode.guid, fFreeform: true);
		}
		if (fStart)
		{
			taskNode.freeformStartString = null;
		}
		else
		{
			taskNode.freeformFinishString = null;
		}
		TaskDatesChangeInfo taskDatesChangeInfo = new TaskDatesChangeInfo(taskNode.dtFreeformStart, taskNode.dtFreeformFinish, fExtendAssignments);
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		DateTime dtTaskStart = WinConst.s_bad_date;
		DateTime dtTaskFinish = WinConst.s_bad_date;
		result = FindTaskExtents(taskNode, out dtTaskStart, out dtTaskFinish);
		RelTime val = (IsSummary(taskNode) ? WinConst.s_zero_duration : assnCntr.GetSplitDuration(taskNode, dtTaskStart, dtTaskFinish, null));
		PokeFreeformDate(taskNode, fStart, dtValue);
		RelTime durFreeform = taskNode.durFreeform;
		DateTime dateTime = taskNode.dtFreeformStart;
		DateTime dateTime2 = taskNode.dtFreeformFinish;
		bool flag = false;
		bool flag2 = base.doc.IsScheduleFromStart();
		bool fFreeformStartStringNull = taskNode.fFreeformStartStringNull;
		bool fFreeformFinishStringNull = taskNode.fFreeformFinishStringNull;
		bool fFreeformDurationStringNull = taskNode.fFreeformDurationStringNull;
		bool flag3 = HasStarted(taskNode);
		bool flag4 = (flag2 || flag3) && fStart;
		bool flag5 = !flag2 && !flag3 && !fStart;
		bool flag6 = (fFreeformStartStringNull && !fFreeformFinishStringNull) || (!fFreeformStartStringNull && fFreeformFinishStringNull);
		bool flag7 = false;
		switch (durationPolicy)
		{
		case TaskConst.DurationPolicy.s_dur_policy_use:
			flag7 = true;
			break;
		default:
			flag7 = fFreeformDurationStringNull && fExtendAssignments && (flag4 || flag5 || flag6);
			break;
		case TaskConst.DurationPolicy.s_dur_policy_ignore:
			break;
		}
		bool flag8 = true;
		if (flag7)
		{
			if (fStart)
			{
				CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(taskNode, dateTime, dateTime2);
				if (freeFormCalendar == null)
				{
					return 134217743;
				}
				dateTime2 = freeFormCalendar.GetDateEnd(dateTime, durFreeform + val);
				PokeFreeformDate(taskNode, fStart: false, dateTime2);
				taskNode.freeformFinishString = null;
			}
			else
			{
				CalendarFunctionality val2 = null;
				val2 = ((!IsPlaceHolder(taskNode)) ? GetNaturalTimeMap(taskNode) : GetFreeFormCalendar(taskNode, dateTime, dateTime2));
				if (val2 == null)
				{
					return 134217743;
				}
				dateTime = val2.GetDateStart(dateTime2, durFreeform + val);
				PokeFreeformDate(taskNode, fStart: true, dateTime);
				taskNode.freeformStartString = null;
			}
		}
		else if (fStart && fFreeformFinishStringNull)
		{
			if (dateTime > dateTime2)
			{
				if (IsPlaceHolder(taskNode))
				{
					CalendarFunctionality freeFormCalendar2 = GetFreeFormCalendar(taskNode, GetStart(taskNode), GetFinish(taskNode));
					if (freeFormCalendar2 == null)
					{
						return 134217743;
					}
					dateTime2 = freeFormCalendar2.GetDateEnd(dateTime, durFreeform);
				}
				else
				{
					dateTime2 = dateTime;
				}
				PokeFreeformDate(taskNode, fStart: false, dateTime2);
			}
			flag = true;
		}
		else if (!fStart && fFreeformStartStringNull)
		{
			if (dateTime2 < dateTime)
			{
				if (IsPlaceHolder(taskNode))
				{
					CalendarFunctionality freeFormCalendar3 = GetFreeFormCalendar(taskNode, GetStart(taskNode), GetFinish(taskNode));
					if (freeFormCalendar3 == null)
					{
						return 134217743;
					}
					dateTime = freeFormCalendar3.GetDateStart(dateTime2, durFreeform);
				}
				else
				{
					dateTime = dateTime2;
				}
				PokeFreeformDate(taskNode, fStart: true, dateTime);
			}
			flag = true;
		}
		else
		{
			bool flag9 = CanRollupAssn(taskNode);
			bool flag10 = (fStart && !fFreeformStartStringNull) || (!fStart && !fFreeformFinishStringNull);
			bool fForceUseOfCurrentDuration = flag9;
			bool fForceUseOfCurrentDates = flag10;
			SetAssumedValues(taskNode, fExtendAssignments, fForceUseOfCurrentDuration, fForceUseOfCurrentDates, taskDatesChangeInfo);
			flag8 = false;
		}
		if (flag)
		{
			CalendarFunctionality freeFormCalendar4 = GetFreeFormCalendar(taskNode, GetStart(taskNode), GetFinish(taskNode));
			if (freeFormCalendar4 == null)
			{
				return 134217743;
			}
			taskNode.durFreeform = assnCntr.ComputeWorkSpanFromAssns(taskNode, dateTime, dateTime2, null);
			taskNode.freeformDurationString = null;
		}
		if (flag8)
		{
			result = FreeformDatesChanged(taskNode, taskDatesChangeInfo);
		}
		if (fResetConstraints)
		{
			result = FreeformResetConstraints(taskNode, fStart);
		}
		return result;
	}

	internal int FreeformResetConstraints(TaskNode taskNode, bool fStart)
	{
		int result = 0;
		if (WinConst.s_bad_date == taskNode.dtConstraint)
		{
			return result;
		}
		bool flag = base.doc.IsScheduleFromStart();
		if (IsSummary(taskNode))
		{
			return result;
		}
		if (fStart)
		{
			if (!IsSubProjTask(taskNode) && flag)
			{
				short consType = (short)(flag ? 4 : 5);
				taskNode.consType = consType;
				taskNode.dtConstraint = taskNode.dtFreeformStart;
			}
		}
		else if (!IsSubProjTask(taskNode) && !flag)
		{
			short consType2 = (short)(flag ? 6 : 7);
			taskNode.consType = consType2;
			taskNode.dtConstraint = taskNode.dtFreeformFinish;
		}
		return result;
	}

	internal int PokeFreeformDate(TaskNode taskNode, bool fStart, DateTime dtValue)
	{
		int result = 0;
		if (fStart)
		{
			if (taskNode.dtFreeformStart == dtValue)
			{
				return result;
			}
			taskNode.dtFreeformStart = dtValue;
		}
		else
		{
			if (taskNode.dtFreeformFinish == dtValue)
			{
				return result;
			}
			taskNode.dtFreeformFinish = dtValue;
		}
		return result;
	}

	public int FreeformDatesChanged(TaskNode taskNode, TaskDatesChangeInfo info)
	{
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0750: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_0827: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_082e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_0759: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0879: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (!CommonFunc.IsBadDate(taskNode.dtActualStart))
		{
			SetActualStart(taskNode, taskNode.dtFreeformStart);
		}
		if (!CommonFunc.IsBadDate(taskNode.dtActualFinish))
		{
			SetActualFinish(taskNode, taskNode.dtFreeformFinish);
		}
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (taskAssignments == null || taskAssignments.Length == 0)
		{
			return num;
		}
		bool flag = false;
		if (info.dtOldFreeformStart == WinConst.s_bad_date)
		{
			info.dtOldFreeformStart = taskNode.dtFreeformStart;
			flag = true;
		}
		if (info.dtOldFreeformFinish == WinConst.s_bad_date)
		{
			info.dtOldFreeformFinish = taskNode.dtFreeformFinish;
			flag = true;
		}
		CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(taskNode, info.dtOldFreeformStart, info.dtOldFreeformFinish);
		if (freeFormCalendar == null)
		{
			return 134217743;
		}
		CalendarFunctionality freeFormCalendar2 = GetFreeFormCalendar(taskNode, GetStart(taskNode), GetFinish(taskNode));
		if (freeFormCalendar2 == null)
		{
			return 134217743;
		}
		bool flag2 = base.doc.IsScheduleFromStart();
		int num2 = taskAssignments.Length;
		for (int i = 0; i < num2; i++)
		{
			AssnNode assnNode = taskAssignments[i];
			bool flag3 = AssnCntr.IsStructuralMilestone(assnNode);
			if (taskNode.dtFreeformStart == taskNode.dtFreeformFinish)
			{
				assnNode.dtStart = GetFinish(taskNode);
				assnNode.dtFinish = assnNode.dtStart;
				AssnCntr.EnsureDelay(assnNode, WinConst.s_zero_duration);
				if (assnNode.wrkTotal != 0.0)
				{
					if (assnNode.wrkActual != 0.0)
					{
						DateTime dtActualFinish = (assnNode.dtActualStart = taskNode.dtFreeformStart);
						assnNode.dtActualFinish = dtActualFinish;
					}
					assnNode.wrkTotal = 0.0;
					assnNode.wrkActual = 0.0;
					assnNode.wrkRemaining = 0.0;
					assnNode.wrkRemainingOvt = 0.0;
					assnNode.wrkRegular = 0.0;
					assnNode.wrkOvertime = 0.0;
					assnNode.wrkActualOvt = 0.0;
				}
				assnCntr.FreeformSetContoursForNewAssn(assnNode, fIsFirstRealAssnOnTsk: false);
				num = assnCntr.FreeformRecomputeContours(assnNode);
				if (num != 0)
				{
					return num;
				}
				continue;
			}
			DateTime dtStart = assnNode.dtStart;
			DateTime dtFinish = assnNode.dtFinish;
			DateTime dtStop = assnNode.dtStop;
			DateTime dtResume = assnNode.dtResume;
			RelTime val = assnNode.durDelay + assnNode.levelingDelay;
			CalendarFunctionality freeFormCalendar3 = assnCntr.GetFreeFormCalendar(assnNode);
			if (freeFormCalendar3 == null)
			{
				return 134217743;
			}
			RelTime val2 = assnCntr.ActualWorkTimeBetween(assnNode, dtStart, dtFinish, fRestrict: false);
			RelTime durSpan = assnCntr.ActualWorkTimeBetween(assnNode, dtStart, dtStop, fRestrict: false);
			RelTime val3 = assnCntr.RemainingWorkTimeBetween(assnNode, dtResume, dtFinish, fRestrict: false);
			RelTime val4 = WinConst.s_zero_duration;
			if (!CommonFunc.IsBadDate(assnNode.dtStop) && !CommonFunc.IsBadDate(assnNode.dtResume) && assnNode.dtStop < assnNode.dtResume)
			{
				val4 = freeFormCalendar3.WorkTimeBetween(assnNode.dtStop, assnNode.dtResume);
			}
			bool flag4 = dtFinish > info.dtOldFreeformFinish || freeFormCalendar3.WorkTimeBetween(dtFinish, info.dtOldFreeformFinish) == WinConst.s_zero_duration;
			bool flag5 = dtStart < info.dtOldFreeformStart || freeFormCalendar3.WorkTimeBetween(info.dtOldFreeformStart, dtStart) == WinConst.s_zero_duration;
			DateTime s_bad_date = WinConst.s_bad_date;
			DateTime s_bad_date2 = WinConst.s_bad_date;
			if (flag2)
			{
				s_bad_date = GetStart(taskNode);
				if (val != WinConst.s_zero_duration)
				{
					RelTime val5 = WinConst.s_zero_duration;
					if (GetStart(taskNode) < dtStart)
					{
						val5 = freeFormCalendar2.WorkTimeBetween(GetStart(taskNode), dtStart);
					}
					if (val5 == val)
					{
						s_bad_date = dtStart;
					}
					else
					{
						s_bad_date = freeFormCalendar2.GetDateEnd(GetStart(taskNode), val);
						s_bad_date = freeFormCalendar2.GetNextStartDate(s_bad_date);
					}
				}
				s_bad_date2 = GetFinish(taskNode);
				if (s_bad_date >= s_bad_date2)
				{
					s_bad_date = s_bad_date2;
					val = freeFormCalendar2.WorkTimeBetween(GetStart(taskNode), s_bad_date);
					AssnCntr.EnsureDelay(assnNode, val);
				}
			}
			else
			{
				s_bad_date2 = GetFinish(taskNode);
				if (val != WinConst.s_zero_duration)
				{
					RelTime val6 = WinConst.s_zero_duration;
					if (dtFinish < GetFinish(taskNode))
					{
						val6 = freeFormCalendar2.WorkTimeBetween(dtFinish, GetFinish(taskNode));
					}
					if (val6 == val)
					{
						s_bad_date2 = dtFinish;
					}
					else
					{
						s_bad_date2 = freeFormCalendar2.GetDateStart(GetFinish(taskNode), val);
						s_bad_date2 = freeFormCalendar2.GetPrevFinishDate(s_bad_date2);
					}
				}
				s_bad_date = GetStart(taskNode);
				if (s_bad_date2 <= s_bad_date)
				{
					s_bad_date2 = s_bad_date;
					val = freeFormCalendar2.WorkTimeBetween(s_bad_date2, GetFinish(taskNode));
					AssnCntr.EnsureDelay(assnNode, val);
				}
			}
			assnNode.dtStart = s_bad_date;
			assnNode.dtFinish = s_bad_date2;
			RelTime val7 = assnCntr.ActualWorkTimeBetween(assnNode, s_bad_date, s_bad_date2, fRestrict: false);
			if (val7 >= val2 && !flag && ((!flag4 && flag2) || (!flag5 && !flag2) || !info.fExtendAssignments))
			{
				if (flag2)
				{
					s_bad_date2 = assnCntr.GetDateEnd(assnNode, s_bad_date, val2);
				}
				else
				{
					s_bad_date = assnCntr.GetDateStart(assnNode, s_bad_date2, val2);
				}
				val7 = assnCntr.ActualWorkTimeBetween(assnNode, s_bad_date, s_bad_date2, fRestrict: false);
				if (val7 == val2)
				{
					if (flag2)
					{
						assnNode.dtStart = s_bad_date;
						assnCntr.RecomputeAssnFromStartDate(assnNode);
					}
					else
					{
						assnNode.dtFinish = s_bad_date2;
						assnCntr.RecomputeAssnFromFinishDate(assnNode);
					}
					continue;
				}
			}
			assnNode.dtStart = s_bad_date;
			assnNode.dtFinish = s_bad_date2;
			if (AssnCntr.HasStarted(assnNode))
			{
				assnNode.dtActualStart = assnNode.dtStart;
			}
			if (AssnCntr.HasFinished(assnNode))
			{
				assnNode.dtActualFinish = assnNode.dtFinish;
			}
			DateTime dateEnd = assnCntr.GetDateEnd(assnNode, assnNode.dtStart, durSpan);
			dateEnd = ((dateEnd > assnNode.dtFinish) ? assnNode.dtFinish : dateEnd);
			DateTime dateTime = dateEnd;
			if (!AssnCntr.HasFinished(assnNode))
			{
				if (val4 != WinConst.s_zero_duration)
				{
					dateTime = assnCntr.GetDateEnd(assnNode, dateTime, val4);
				}
				dateTime = assnCntr.GetNextStartDate(assnNode, dateEnd);
			}
			dateTime = ((dateTime > assnNode.dtFinish) ? assnNode.dtFinish : dateTime);
			assnNode.dtStop = dateEnd;
			assnNode.dtResume = dateTime;
			RelTime val8 = assnCntr.RemainingWorkTimeBetween(assnNode, dateTime, assnNode.dtFinish, fRestrict: false);
			if (flag3 && WinConst.s_zero_duration != val8)
			{
				assnNode.dtActualStart = WinConst.s_bad_date;
				assnNode.dtActualFinish = WinConst.s_bad_date;
			}
			if (assnNode.dtStart == assnNode.dtFinish)
			{
				assnNode.wrkTotal = 0.0;
				assnNode.wrkActual = 0.0;
				assnNode.wrkRemaining = 0.0;
				assnNode.wrkRegular = 0.0;
			}
			else if (val3 != val8 && HasAssn(taskAssignments))
			{
				double num3 = 0.0;
				if (assnNode.units < 0.0 || assnNode.units == 9999.0)
				{
					assnNode.units = RscCntr.GetDefaultUnits(base.doc.GetRscCntr().GetRscNode(assnNode.rscGuid), assnNode.dtStart);
				}
				if (AssnCntr.IsMaterialResource(assnNode) && AssnCntr.IsFixedMaterialUnits(assnNode) && !base.doc.GetRscCntr().IsBudgetResource(assnNode.rscGuid))
				{
					if (WinConst.s_zero_duration == val3 && val8 > val3)
					{
						assnNode.units = 10000.0;
					}
					num3 = CommonFunc.ComputeWork(RelTime.op_Implicit(600), assnNode.units);
				}
				else if (!AssnCntr.IsCostResource(assnNode))
				{
					assnNode.dtStart = dtStart;
					assnNode.dtFinish = dtFinish;
					assnNode.dtStop = dtStop;
					assnNode.dtResume = dtResume;
					DateTime dtStart2 = CommonFunc.Max(info.dtOldFreeformStart, dateTime);
					DateTime dtEnd = CommonFunc.Min(info.dtOldFreeformFinish, assnNode.dtFinish);
					RelTime val9 = (IsSummary(taskNode) ? WinConst.s_zero_duration : assnCntr.GetSplitDuration(taskNode, dtStart2, dtEnd, taskAssignments));
					assnNode.dtStart = s_bad_date;
					assnNode.dtFinish = s_bad_date2;
					assnNode.dtStop = dateEnd;
					assnNode.dtResume = dateTime;
					val8 -= val9;
					num3 = ((val8 == WinConst.s_zero_duration) ? 0.0 : ((!AssnCntr.IsUnAssigned(assnNode) || !CanRollupAssn(taskNode) || AssnCntr.PeekRegularRemainingWork(assnNode) == 0.0) ? CommonFunc.ComputeWork(val8, assnNode.units) : assnNode.wrkRemaining));
					assnNode.wrkRemaining = num3;
					assnCntr.FreeformAssnRemainingWorkChanged(assnNode);
				}
			}
			SetNodeDirty(assnNode, fDirty: true);
			num = assnCntr.FreeformRecomputeContours(assnNode);
			if (num != 0)
			{
				return num;
			}
		}
		bool fSummaryOK = IsSummary(taskNode) && HasRealAssn(taskAssignments);
		RollupAssnWork(taskNode, fSummaryOK);
		return num;
	}

	internal CalendarFunctionality GetCalendar(TaskNode taskNode)
	{
		if (taskNode == null)
		{
			return null;
		}
		if (taskNode.fFreeform)
		{
			return GetFreeFormCalendar(taskNode, WinConst.s_bad_date, WinConst.s_bad_date);
		}
		CalCntr calCntr = base.doc.GetCalCntr();
		if (calCntr == null)
		{
			return null;
		}
		return (CalendarFunctionality)(object)FindCalNode(taskNode)?.calInfo;
	}

	internal CalendarFunctionality GetFreeFormCalendar(TaskNode taskNode)
	{
		return GetFreeFormCalendar(taskNode, WinConst.s_bad_date, WinConst.s_bad_date);
	}

	internal CalendarFunctionality GetFreeFormCalendar(TaskNode taskNode, DateTime dtStart, DateTime dtFinish)
	{
		if (taskNode == null)
		{
			return null;
		}
		CalNode calNode = FindCalNode(taskNode);
		if (calNode == null)
		{
			return null;
		}
		if (taskNode.fFreeform)
		{
			if (dtStart == WinConst.s_bad_date && dtFinish == WinConst.s_bad_date)
			{
				dtStart = taskNode.dtFreeformStart;
				dtFinish = taskNode.dtFreeformFinish;
			}
			return GetTimeMapWorker(taskNode.fFreeform, taskNode.fElapsed, (CalendarFunctionality)(object)calNode.calInfo, dtStart, dtFinish);
		}
		return (CalendarFunctionality)(object)calNode.calInfo;
	}

	private CalendarFunctionality GetTimeMapWorker(bool fFreeform, bool fElapsed, CalendarFunctionality cal, DateTime dtStart, DateTime dtFinish)
	{
		CalCntr calCntr = base.doc.GetCalCntr();
		bool flag = dtStart == WinConst.s_bad_date && dtFinish == WinConst.s_bad_date;
		if (!fFreeform || flag)
		{
			if (fElapsed)
			{
				return (CalendarFunctionality)(object)calCntr.ElapsedCalendarNode.calInfo;
			}
			return cal;
		}
		if (fFreeform)
		{
			return TimeMap.GetTimeMap(cal, dtStart, dtFinish);
		}
		return cal;
	}

	internal CalendarFunctionality GetNaturalTimeMap(TaskNode taskNode)
	{
		CalNode calNode = FindCalNode(taskNode);
		if (calNode == null)
		{
			return null;
		}
		return GetTimeMapWorker(taskNode.fFreeform, taskNode.fElapsed, (CalendarFunctionality)(object)calNode.calInfo, WinConst.s_bad_date, WinConst.s_bad_date);
	}

	internal static DateTime GetStart(TaskNode taskNode)
	{
		if (!taskNode.fFreeform)
		{
			return taskNode.dtStart;
		}
		return taskNode.dtFreeformStart;
	}

	internal static DateTime GetFinish(TaskNode taskNode)
	{
		if (!taskNode.fFreeform)
		{
			return taskNode.dtFinish;
		}
		return taskNode.dtFreeformFinish;
	}

	internal static RelTime GetDuration(TaskNode taskNode)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (!taskNode.fFreeform)
		{
			return taskNode.durTotal;
		}
		return taskNode.durFreeform;
	}

	internal int SetStart(TaskNode taskNode, DateTime dtNewStart, bool fExtendAssignments = true)
	{
		int result = 0;
		if (taskNode.fFreeform)
		{
			if (taskNode.dtFreeformStart == dtNewStart)
			{
				return result;
			}
			return SetFreeformDate(taskNode, fStart: true, dtNewStart, fExtendAssignments);
		}
		taskNode.dtStart = dtNewStart;
		return result;
	}

	internal int SetFinish(TaskNode taskNode, DateTime dtNewFinish, bool fExtendAssignments = true)
	{
		int result = 0;
		if (taskNode.fFreeform)
		{
			if (taskNode.dtFreeformFinish == dtNewFinish)
			{
				return result;
			}
			return SetFreeformDate(taskNode, fStart: false, dtNewFinish, fExtendAssignments);
		}
		taskNode.dtFinish = dtNewFinish;
		return result;
	}

	internal static void SetDuration(TaskNode taskNode, RelTime durNew)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (taskNode.fFreeform)
		{
			taskNode.durFreeform = durNew;
		}
		else
		{
			taskNode.durTotal = durNew;
		}
	}

	private int SetFreeformPctCompleteDate(TaskNode taskNode, DateTime dtPctCompleteDate)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(taskNode, GetStart(taskNode), GetFinish(taskNode));
		if (freeFormCalendar == null)
		{
			return 134217743;
		}
		DateTime dtFreeformStart = taskNode.dtFreeformStart;
		DateTime dtFreeformFinish = taskNode.dtFreeformFinish;
		if (dtPctCompleteDate >= dtFreeformFinish)
		{
			result = SetFreeformDate(taskNode, fStart: false, dtPctCompleteDate);
			taskNode.pctComplete = 100.0;
		}
		else if (dtPctCompleteDate <= dtFreeformStart)
		{
			taskNode.pctComplete = 0.0;
		}
		else
		{
			RelTime durFreeform = taskNode.durFreeform;
			double pctComplete = (double)base.doc.GetAssnCntr().ComputeWorkSpanFromAssns(taskNode, dtFreeformStart, dtPctCompleteDate, null).Units / (double)durFreeform.Units * 100.0;
			taskNode.pctComplete = pctComplete;
		}
		return result;
	}

	internal void ComputeFreeformTaskDurations(TaskNode taskNode)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(taskNode);
		if (freeFormCalendar == null)
		{
			return;
		}
		RelTime val = freeFormCalendar.WorkTimeBetween(taskNode.dtFreeformStart, taskNode.dtFreeformFinish);
		RelTime val2 = WinConst.s_zero_duration;
		if (IsInProgressTask(taskNode) && taskNode.dtStop != WinConst.s_bad_date)
		{
			AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
			int num = ((taskAssignments != null) ? taskAssignments.Length : 0);
			if (num == 1)
			{
				val2 = freeFormCalendar.WorkTimeBetween(taskNode.dtFreeformStart, taskNode.dtStop);
			}
			else
			{
				DateTime workDate = GetWorkDate(taskNode, taskNode.wrkActual, taskAssignments, fUseMaterialRsc: true);
				val2 = freeFormCalendar.WorkTimeBetween(taskNode.dtFreeformStart, workDate);
			}
		}
		RelTime durRemaining = val - val2;
		taskNode.durFreeform = val;
		taskNode.durTotal = val;
		taskNode.durActual = val2;
		taskNode.durRemaining = durRemaining;
		ComputePctComplete(taskNode);
	}

	internal void ComputeStopResume(TaskNode taskNode, bool fResetResume)
	{
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		DateTime dtResume = taskNode.dtResume;
		if (IsCompleted(taskNode))
		{
			taskNode.dtStop = taskNode.dtActualFinish;
			if (!fResetResume || taskNode.dtActualFinish != dtResume)
			{
				taskNode.dtResume = taskNode.dtActualFinish;
			}
			else
			{
				taskNode.dtResume = dtResume;
			}
			return;
		}
		if (!IsInProgressTask(taskNode))
		{
			taskNode.dtStop = WinConst.s_bad_date;
			if (!fResetResume || !CommonFunc.IsBadDate(dtResume))
			{
				taskNode.dtResume = WinConst.s_bad_date;
			}
			else
			{
				taskNode.dtResume = dtResume;
			}
			return;
		}
		if (fResetResume)
		{
			taskNode.dtResume = WinConst.s_bad_date;
		}
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		int num = ((taskAssignments != null) ? taskAssignments.Length : 0);
		if (num > 0)
		{
			DateTime s_bad_date = WinConst.s_bad_date;
			DateTime dateTime = WinConst.s_max_date;
			DateTime dateTime2 = WinConst.s_max_date;
			DateTime dateTime3 = WinConst.s_min_date;
			foreach (AssnNode assnNode in taskAssignments)
			{
				if (AssnCntr.IsCostResource(assnNode))
				{
					continue;
				}
				if (AssnCntr.HasFinished(assnNode))
				{
					if (assnNode.dtFinish > dateTime3)
					{
						dateTime3 = assnNode.dtFinish;
					}
					continue;
				}
				DateTime dateTime4;
				if (AssnCntr.HasStarted(assnNode))
				{
					dateTime4 = assnNode.dtStop;
					if (!fResetResume)
					{
						s_bad_date = assnNode.dtResume;
					}
					else
					{
						s_bad_date = assnCntr.DateAlign(assnNode, dateTime4, fForward: true);
						if (s_bad_date > assnNode.dtFinish)
						{
							s_bad_date = dateTime4;
						}
					}
				}
				else
				{
					dateTime4 = (s_bad_date = assnNode.dtStart);
					if (s_bad_date < taskNode.dtActualStart)
					{
						dateTime4 = (s_bad_date = taskNode.dtActualStart);
					}
				}
				if (dateTime4 < dateTime)
				{
					dateTime = dateTime4;
				}
				if (s_bad_date < dateTime2)
				{
					dateTime2 = s_bad_date;
				}
			}
			if (dateTime == WinConst.s_max_date)
			{
				dateTime2 = (dateTime = dateTime3);
			}
			taskNode.dtStop = dateTime;
			if (!fResetResume || dateTime2 != dtResume)
			{
				taskNode.dtResume = dateTime2;
			}
			else
			{
				taskNode.dtResume = dtResume;
			}
		}
		else
		{
			CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(taskNode);
			if (freeFormCalendar == null)
			{
				return;
			}
			DateTime dateTime5 = (taskNode.dtStop = freeFormCalendar.GetDateEnd(taskNode.dtActualStart, taskNode.durActual));
			dateTime5 = freeFormCalendar.GetNextStartDate(dateTime5);
			DateTime dateTime6 = ((!CommonFunc.IsBadDate(taskNode.dtResume) && !(taskNode.dtResume == WinConst.s_max_date)) ? ((dateTime5 >= taskNode.dtResume) ? dateTime5 : taskNode.dtResume) : dateTime5);
			if (!fResetResume || dateTime6 != dtResume)
			{
				taskNode.dtResume = dateTime6;
			}
			else
			{
				taskNode.dtResume = dtResume;
			}
			if (taskNode.dtResume > GetFinish(taskNode))
			{
				taskNode.dtResume = GetFinish(taskNode);
			}
		}
		if (taskNode.dtResume == WinConst.s_min_date || taskNode.dtResume == WinConst.s_max_date)
		{
			taskNode.dtResume = GetStart(taskNode);
		}
		if (taskNode.dtStop == WinConst.s_min_date)
		{
			taskNode.dtStop = GetStart(taskNode);
		}
	}

	public int SetTaskPriority(Guid guid, short taskPriority)
	{
		int result = 0;
		int num = Convert.ToInt32(taskPriority, CultureInfo.InvariantCulture);
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (num < 0 || num > 1000)
		{
			return 134217758;
		}
		if (taskNode.Priority == num)
		{
			return result;
		}
		taskNode.Priority = num;
		SetNodeDirty(taskNode, fDirty: true);
		return result;
	}

	public int IndentTask(Guid guid, bool indentOut)
	{
		int num = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		short num2 = (indentOut ? ((short)(taskNode.outlineLevel + 1)) : ((short)(taskNode.outlineLevel - 1)));
		if (num2 > 200)
		{
			return 134217746;
		}
		if (num2 < 1)
		{
			return 134217746;
		}
		if (taskNode.outlineLevel == 0)
		{
			return 134217746;
		}
		TaskNode taskNode2 = null;
		if (taskNode.outlineLevel < num2)
		{
			Guid prevTaskGuid = Guid.Empty;
			num = GetPreviousTask(guid, out prevTaskGuid);
			if (num != 0)
			{
				return num;
			}
			if (prevTaskGuid == Guid.Empty)
			{
				return 134217746;
			}
			TaskNode taskNode3 = FindTaskNode(prevTaskGuid);
			if (taskNode3 == null)
			{
				return 134217734;
			}
			if (num2 > 1 + taskNode3.outlineLevel)
			{
				return 134217746;
			}
			taskNode2 = taskNode3;
			while (taskNode2.outlineLevel > num2 - 1)
			{
				TaskNode taskNode4 = FindTaskNode(taskNode2.parentGuid);
				if (taskNode4 == null)
				{
					return 134217734;
				}
				taskNode2 = taskNode4;
			}
		}
		else
		{
			taskNode2 = taskNode;
			while (taskNode2.outlineLevel > num2 - 1)
			{
				TaskNode taskNode5 = FindTaskNode(taskNode2.parentGuid);
				if (taskNode5 == null)
				{
					return 134217734;
				}
				taskNode2 = taskNode5;
			}
		}
		Guid parentGuid = taskNode.parentGuid;
		TaskNode taskNode6 = FindTaskNode(parentGuid);
		if (taskNode6 == null)
		{
			return 134217734;
		}
		TaskNode[] taskChildren = GetTaskChildren(taskNode6);
		if (taskChildren == null || taskChildren.Length < 1)
		{
			return 134217734;
		}
		bool flag = false;
		double optindx = taskChildren[0].optindx;
		for (int i = 1; i < taskChildren.Length; i++)
		{
			if (optindx > taskChildren[i].optindx)
			{
				optindx = taskChildren[i].optindx;
			}
		}
		flag = taskNode.optindx == optindx;
		Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
		LinkCntr linkCntr = base.doc.GetLinkCntr();
		LinkNode[] taskDependencies = linkCntr.GetTaskDependencies(guid);
		if (taskDependencies != null && taskDependencies.Length > 0)
		{
			foreach (LinkNode linkNode in taskDependencies)
			{
				if (linkNode != null)
				{
					if (guid == linkNode.successorTaskGuid)
					{
						dictionary[linkNode.predecessorTaskGuid] = linkNode.guid;
					}
					else
					{
						dictionary[linkNode.successorTaskGuid] = linkNode.guid;
					}
				}
			}
		}
		num = SetTaskParentGuid(guid, taskNode2.guid);
		if (num != 0)
		{
			return num;
		}
		taskNode.outlineLevel = num2;
		num = SetDescendentOutlineLevel(taskNode);
		if (num != 0)
		{
			return num;
		}
		for (TaskNode taskNode7 = taskNode2; taskNode7 != null; taskNode7 = (taskNode7.IsProjectSummaryTask ? null : FindTaskNode(taskNode7.parentGuid)))
		{
			if (dictionary.ContainsKey(taskNode7.guid))
			{
				base.doc.DeleteData(6, dictionary[taskNode7.guid]);
			}
		}
		if (flag)
		{
			num = SetTaskSummary(taskNode6, fSummary: false);
			if (num != 0)
			{
				return num;
			}
		}
		if (!indentOut)
		{
			foreach (TaskNode taskNode8 in taskChildren)
			{
				if (taskNode8 == null)
				{
					return 134217734;
				}
				if (taskNode8.guid != guid && taskNode8.optindx > taskNode.optindx)
				{
					num = SetTaskParentGuid(taskNode8.guid, guid);
					if (num != 0)
					{
						return num;
					}
					if (dictionary.ContainsKey(taskNode8.guid))
					{
						base.doc.DeleteData(6, dictionary[taskNode8.guid]);
					}
				}
			}
		}
		return num;
	}

	internal TaskNode[] GetPredecessorTasks(Guid taskGuid)
	{
		ISvrDataAccess dataAccess = base.doc.dataAccess;
		if (dataAccess == null)
		{
			return null;
		}
		Guid[] linksWhereTaskIsSuccessor = dataAccess.GetLinksWhereTaskIsSuccessor(base.doc.docGuid, taskGuid);
		if (linksWhereTaskIsSuccessor == null || linksWhereTaskIsSuccessor.Length <= 0)
		{
			return null;
		}
		LinkCntr linkCntr = base.doc.GetLinkCntr();
		if (linkCntr == null)
		{
			return null;
		}
		List<TaskNode> list = new List<TaskNode>(linksWhereTaskIsSuccessor.Length);
		for (int i = 0; i < linksWhereTaskIsSuccessor.Length; i++)
		{
			LinkNode linkNode = linkCntr.FindLinkNode(linksWhereTaskIsSuccessor[i]);
			if (linkNode != null)
			{
				TaskNode taskNode = FindTaskNode(linkNode.predecessorTaskGuid);
				if (taskNode != null)
				{
					list.Add(taskNode);
				}
			}
		}
		return list.ToArray();
	}

	internal TaskNode[] GetSuccessorTasks(Guid taskGuid)
	{
		ISvrDataAccess dataAccess = base.doc.dataAccess;
		if (dataAccess == null)
		{
			return null;
		}
		Guid[] linksWhereTaskIsPredecessor = dataAccess.GetLinksWhereTaskIsPredecessor(base.doc.docGuid, taskGuid);
		if (linksWhereTaskIsPredecessor == null || linksWhereTaskIsPredecessor.Length <= 0)
		{
			return null;
		}
		LinkCntr linkCntr = base.doc.GetLinkCntr();
		if (linkCntr == null)
		{
			return null;
		}
		List<TaskNode> list = new List<TaskNode>(linksWhereTaskIsPredecessor.Length);
		for (int i = 0; i < linksWhereTaskIsPredecessor.Length; i++)
		{
			LinkNode linkNode = linkCntr.FindLinkNode(linksWhereTaskIsPredecessor[i]);
			if (linkNode != null)
			{
				TaskNode taskNode = FindTaskNode(linkNode.successorTaskGuid);
				if (taskNode != null)
				{
					list.Add(taskNode);
				}
			}
		}
		return list.ToArray();
	}

	public TaskNode LoadNode(Guid guid)
	{
		ULS.ShipAssertTag(926316911u, ULSCat.msoulscat_PS_ProjectOperations, GetIndex(guid) == -1, "LoadNode called for existing node");
		ISvrDataAccess dataAccess = base.doc.dataAccess;
		if (dataAccess == null)
		{
			return null;
		}
		ITaskData dataForTask = dataAccess.GetDataForTask(base.doc.docGuid, guid);
		if (dataForTask == null)
		{
			return null;
		}
		TaskNode taskNode = new TaskNode(dataForTask);
		AddElement(-1, new TaskHelem(taskNode));
		taskNode.fnew = false;
		return taskNode;
	}

	public TaskNode FindTaskNode(Guid guid)
	{
		TaskNode taskNode = (TaskNode)FindProjNode(guid);
		if (taskNode == null)
		{
			if (guid != Guid.Empty)
			{
				taskNode = LoadNode(guid);
			}
			if (base.doc.LoggingEnabled && (base.doc.LoadChangeLogOnLoad || base.doc.ApplyLogOnLoad))
			{
				ChangeLog changeLog = base.doc.dataAccess.GetChangeLog(base.doc.docGuid, 1, guid);
				if (changeLog != null)
				{
					if (base.doc.ApplyLogOnLoad)
					{
						if (base.doc.Apply(1, guid, changeLog).Result != 0)
						{
							return null;
						}
					}
					else
					{
						taskNode.ChangeLog = changeLog;
					}
				}
			}
		}
		return taskNode;
	}

	public TaskNode GetNode(int indx)
	{
		return (TaskNode)GetHelem(indx).node;
	}

	public void EnsureBaselines(TaskNode node)
	{
		if (!node.fIsBaselinesLoaded)
		{
			AssnNode[] taskAssignments = base.doc.GetAssnCntr().GetTaskAssignments(node);
			node.fHasRealAssn = HasRealAssn(taskAssignments);
			ITaskData taskData = LoadBaselines(node);
			if (taskData != null)
			{
				node.SetTaskBaselines(taskData);
			}
		}
	}

	private ITaskData LoadBaselines(TaskNode node)
	{
		return base.doc.dataAccess?.GetBaselinesForTask(base.doc.docGuid, node.guid);
	}

	private static void FixBaselineCountourCumulative(Int64ContourEx contour)
	{
		if (contour != null)
		{
			Int64ContourSegment val = null;
			long num = 0L;
			for (int i = 0; i < ((Int64Contour)contour).SegmentCount; i++)
			{
				val = ((Int64Contour)contour).Segment(i);
				num += val.Value;
				val.CumulativeValue = num;
			}
		}
	}

	private static void SplitBaselineCountour(Baseline[] baselines, short k, bool fWork, Int64ContourEx assnContour)
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		if (baselines[k] == null)
		{
			baselines[k] = new Baseline();
		}
		Int64ContourEx int64ContourEx = (fWork ? ((Int64ContourEx)baselines[k].workContour) : ((Int64ContourEx)baselines[k].costContour));
		if (int64ContourEx == null)
		{
			if (fWork)
			{
				baselines[k].workContour = new CturWork();
				int64ContourEx = baselines[k].workContour;
			}
			else
			{
				baselines[k].costContour = new CturCost();
				int64ContourEx = baselines[k].costContour;
			}
			int64ContourEx.CopyFrom(assnContour);
			((Int64Contour)int64ContourEx).startDate = ((Int64Contour)assnContour).startDate;
			((Int64Contour)int64ContourEx).finishDate = ((Int64Contour)assnContour).finishDate;
			Int64ContourSegment val = null;
			int segmentCount = ((Int64Contour)int64ContourEx).SegmentCount;
			for (int i = 0; i < segmentCount; i++)
			{
				val = ((Int64Contour)int64ContourEx).Segment(i);
				val.Load = 0.0;
				val.CumulativeValue = 0.0;
				val.Value = 0L;
			}
		}
		else
		{
			if (((Int64Contour)int64ContourEx).startDate > ((Int64Contour)assnContour).startDate)
			{
				int64ContourEx.InsertValue(RelTime.op_Implicit(0), new RelTime(((Int64Contour)int64ContourEx).startDate - ((Int64Contour)assnContour).startDate), 0.0, (ContourSegmentFlags)0);
				((Int64Contour)int64ContourEx).startDate = ((Int64Contour)assnContour).startDate;
			}
			RelTime val2 = default(RelTime);
			((RelTime)(ref val2))._002Ector(((Int64Contour)assnContour).startDate - ((Int64Contour)int64ContourEx).startDate);
			int segmentCount2 = ((Int64Contour)assnContour).SegmentCount;
			for (int j = 0; j < segmentCount2; j++)
			{
				int64ContourEx.SplitContourAtTime(val2 + ((Int64Contour)assnContour).Segment(j).SegEnd);
			}
			if (((Int64Contour)int64ContourEx).finishDate < ((Int64Contour)assnContour).finishDate)
			{
				((Int64Contour)int64ContourEx).finishDate = ((Int64Contour)assnContour).finishDate;
			}
		}
	}

	private void AddBaselineCountourData(Int64ContourEx contour, Int64ContourEx assnContour)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		if (assnContour == null)
		{
			return;
		}
		ULS.ShipAssertTag(926316912u, ULSCat.msoulscat_PS_ProjectOperations, contour != null, "Summary contour should be present");
		Int64ContourSegment val = null;
		Int64ContourSegment val2 = null;
		RelTime val3 = default(RelTime);
		((RelTime)(ref val3))._002Ector(((Int64Contour)assnContour).startDate - ((Int64Contour)contour).startDate);
		int segmentCount = ((Int64Contour)assnContour).SegmentCount;
		for (int i = 0; i < segmentCount; i++)
		{
			val2 = ((Int64Contour)assnContour).Segment(i);
			int num = contour.FindSegment(val3 + val2.SegStart);
			ULS.ShipAssertTag(926316913u, ULSCat.msoulscat_PS_ProjectOperations, num < ((Int64Contour)contour).SegmentCount, "Segment should be present");
			DateTime startDate = ((Int64Contour)assnContour).startDate;
			RelTime segEnd = val2.SegEnd;
			DateTime dateTime = startDate + new TimeSpan(0, ((RelTime)(ref segEnd)).Minutes, 0);
			do
			{
				val = ((Int64Contour)contour).Segment(num);
				DateTime startDate2 = ((Int64Contour)contour).startDate;
				RelTime segStart = val.SegStart;
				DateTime dateTime2 = startDate2 + new TimeSpan(0, ((RelTime)(ref segStart)).Minutes, 0);
				if (dateTime2 >= dateTime)
				{
					break;
				}
				Int64ContourSegment obj = val;
				long value = obj.Value;
				SvrDoc svrDoc = base.doc;
				CalendarFunctionality calendarFunctionality = base.doc.GetCalCntr().GetCalendarFunctionality(base.doc.GetBaselineCalGuid());
				DateTime startDate3 = ((Int64Contour)contour).startDate;
				RelTime segEnd2 = val.SegEnd;
				obj.Value = value + (long)CommonFunc.GetPeriodBaselineValue(svrDoc, calendarFunctionality, assnContour, dateTime2, startDate3 + new TimeSpan(0, ((RelTime)(ref segEnd2)).Minutes, 0), fRound: false);
			}
			while (++num < ((Int64Contour)contour).SegmentCount);
		}
	}

	private ITaskData RollupAssnBaselines(TaskNode taskNode, AssnNode[] taskAssns)
	{
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		int num = taskAssns.Length;
		bool flag = false;
		Int64ContourEx int64ContourEx = null;
		ITaskData taskData = new TaskData();
		taskData.baselines = new Baseline[11];
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssns[i];
			ULS.ShipAssertTag(946431079u, ULSCat.msoulscat_PS_ProjectOperations, !AssnCntr.IsUnAssigned(assnNode), "Should not get any dummy assignments here");
			assnCntr.EnsureBaselines(assnNode);
			for (short num2 = 0; num2 <= 10; num2++)
			{
				Baseline baseline = assnNode.GetBaseline(num2);
				if (baseline != null)
				{
					int64ContourEx = baseline.workContour;
					if (int64ContourEx != null)
					{
						flag = true;
						SplitBaselineCountour(taskData.baselines, num2, fWork: true, int64ContourEx);
					}
					int64ContourEx = baseline.costContour;
					if (int64ContourEx != null)
					{
						flag = true;
						SplitBaselineCountour(taskData.baselines, num2, fWork: false, int64ContourEx);
					}
				}
			}
		}
		if (!flag)
		{
			return null;
		}
		for (int j = 0; j < num; j++)
		{
			AssnNode assnNode2 = taskAssns[j];
			for (short num3 = 0; num3 <= 10; num3++)
			{
				Baseline baseline2 = assnNode2.GetBaseline(num3);
				if (baseline2 != null)
				{
					AddBaselineCountourData(taskData.baselines[num3].workContour, baseline2.workContour);
					AddBaselineCountourData(taskData.baselines[num3].costContour, baseline2.costContour);
				}
			}
		}
		ITaskData taskData2 = null;
		ISvrDataAccess dataAccess = base.doc.dataAccess;
		if (dataAccess != null)
		{
			taskData2 = dataAccess.GetBaselinesForTask(base.doc.docGuid, taskNode.guid);
		}
		for (short num4 = 0; num4 <= 10; num4++)
		{
			if (taskData.baselines[num4] != null)
			{
				FixBaselineCountourCumulative(taskData.baselines[num4].workContour);
				FixBaselineCountourCumulative(taskData.baselines[num4].costContour);
				if (taskData2 != null && taskData2.baselines != null && taskData2.baselines[num4] != null)
				{
					taskData.baselines[num4].fixedCost = taskData2.baselines[num4].fixedCost;
					taskData.baselines[num4].fixedCostAccrual = taskData2.baselines[num4].fixedCostAccrual;
				}
			}
		}
		return taskData;
	}

	public TaskNode[] GetTaskChildren(TaskNode taskNode)
	{
		if (!IsSummary(taskNode) || base.doc.dataAccess == null)
		{
			return new TaskNode[0];
		}
		List<Guid> taskChildren = base.doc.dataAccess.GetTaskChildren(base.doc.docGuid, taskNode.guid);
		if (taskChildren == null || taskChildren.Count <= 0)
		{
			return new TaskNode[0];
		}
		List<TaskNode> list = new List<TaskNode>();
		foreach (Guid item in taskChildren)
		{
			TaskNode taskNode2 = FindTaskNode(item);
			if (taskNode2 != null)
			{
				list.Add(taskNode2);
			}
		}
		return list.ToArray();
	}

	public double RollupSubTaskRemWork(TaskNode taskNode)
	{
		if (!IsSummary(taskNode))
		{
			return WinConst.s_zero_work;
		}
		double num = WinConst.s_zero_work;
		TaskNode[] taskChildren = GetTaskChildren(taskNode);
		if (taskChildren == null)
		{
			ULS.ShipAssertTag(926316915u, ULSCat.msoulscat_PS_ProjectOperations, taskChildren == null, "No children for summary task");
		}
		else
		{
			TaskNode[] array = taskChildren;
			foreach (TaskNode taskNode2 in array)
			{
				num += taskNode2.wrkRemaining;
			}
		}
		return num;
	}

	public int RollupTaskWork(TaskNode taskNode, bool fRollupChildren)
	{
		int result = 0;
		if (!IsSummary(taskNode))
		{
			return result;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		TaskNode[] taskChildren = GetTaskChildren(taskNode);
		if (taskChildren == null)
		{
			ULS.ShipAssertTag(313473u, ULSCat.msoulscat_PS_ProjectOperations, base.doc.dataAccess == null, "No children for summary task");
		}
		else
		{
			TaskNode[] array = taskChildren;
			foreach (TaskNode taskNode2 in array)
			{
				if (fRollupChildren && IsSummary(taskNode2))
				{
					RollupTaskWork(taskNode2, fRollupChildren: true);
				}
				num2 += taskNode2.wrkActual;
				num5 += taskNode2.wrkActualOvt;
				num3 += taskNode2.wrkRemaining;
				num4 += taskNode2.wrkRemainingOvt;
				num += taskNode2.wrkTotal;
			}
		}
		if (num3 != 0.0 && IsCompleted(taskNode))
		{
			taskNode.dtActualFinish = WinConst.s_bad_date;
		}
		taskNode.wrkActual = num2;
		taskNode.wrkActualOvt = num5;
		taskNode.wrkRemaining = num3;
		taskNode.wrkRemainingOvt = num4;
		taskNode.wrkTotal = num;
		InvalidateADur(taskNode, fValid: true);
		return result;
	}

	public double ComputeActualFixedCost(TaskNode taskNode)
	{
		double result = 0.0;
		if (base.doc.fEditableActualCosts)
		{
			return 0.0;
		}
		switch (taskNode.fixedCostAccrual)
		{
		case 1:
			if (taskNode.dtActualStart != WinConst.s_bad_date || taskNode.pctComplete > 0.0)
			{
				result = taskNode.fixedCost;
			}
			break;
		case 2:
			if (taskNode.dtActualFinish != WinConst.s_bad_date)
			{
				result = taskNode.fixedCost;
			}
			break;
		case 3:
			result = taskNode.fixedCost * taskNode.pctComplete / 100.0;
			break;
		}
		return result;
	}

	public double ComputeRemainingFixedCost(TaskNode taskNode)
	{
		double result = 0.0;
		switch (taskNode.fixedCostAccrual)
		{
		case 1:
			if (taskNode.dtActualStart == WinConst.s_bad_date && taskNode.pctComplete == 0.0)
			{
				result = taskNode.fixedCost;
			}
			break;
		case 2:
			if (taskNode.dtActualFinish == WinConst.s_bad_date)
			{
				result = taskNode.fixedCost;
			}
			break;
		case 3:
			result = taskNode.fixedCost * (100.0 - taskNode.pctComplete) / 100.0;
			break;
		}
		return result;
	}

	public double GetPeriodFixedCost(TaskNode taskNode, DateTime dtStart, DateTime dtEnd)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		double result = 0.0;
		if (dtStart > dtEnd || taskNode.fixedCost == 0.0)
		{
			return result;
		}
		DateTime start = GetStart(taskNode);
		DateTime finish = GetFinish(taskNode);
		double num = ComputeActualFixedCost(taskNode);
		double num2 = ComputeRemainingFixedCost(taskNode);
		switch (taskNode.fixedCostAccrual)
		{
		case 1:
			if (dtStart <= start && dtEnd > start)
			{
				result = num + num2;
			}
			break;
		case 2:
			if ((dtStart < finish && dtEnd >= finish) || (GetDuration(taskNode) == WinConst.s_zero_duration && dtStart == finish))
			{
				result = num + num2;
			}
			break;
		case 3:
		{
			CalCntr calCntr = base.doc.GetCalCntr();
			Guid projCalendar = base.doc.projCalendar;
			RelTime val = calCntr.WorkTimeBetween(projCalendar, start, finish);
			if (val == WinConst.s_zero_duration)
			{
				if (dtStart <= start && dtEnd > start)
				{
					result = num + num2;
				}
				break;
			}
			if (!(taskNode.dtActualStart != WinConst.s_bad_date) || !base.doc.fEditableActualCosts)
			{
				if (dtStart < start)
				{
					dtStart = start;
				}
				if (dtEnd > finish)
				{
					dtEnd = finish;
				}
				if (dtStart < finish && dtEnd > start)
				{
					RelTime val2 = calCntr.WorkTimeBetween(projCalendar, dtStart, dtEnd);
					if (val2 != WinConst.s_zero_duration && val != WinConst.s_zero_duration)
					{
						result = taskNode.fixedCost * (double)val2.Units / (double)val.Units;
					}
				}
				break;
			}
			DateTime dtResume = taskNode.dtResume;
			DateTime dateTime = ((dtStart < dtResume) ? dtResume : dtStart);
			DateTime dateTime2 = ((dtEnd > finish) ? finish : dtEnd);
			RelTime val3 = calCntr.WorkTimeBetween(projCalendar, dtResume, finish);
			if (dateTime < finish && dateTime2 > dtResume)
			{
				RelTime val4 = calCntr.WorkTimeBetween(projCalendar, dateTime, dateTime2);
				if (val4 != WinConst.s_zero_duration && val3 != WinConst.s_zero_duration)
				{
					result = num2 * (double)val4.Units / (double)val3.Units;
				}
			}
			break;
		}
		}
		return result;
	}

	public double GetPeriodBaselineWork(TaskNode taskNode, short baselineNum, DateTime dtStart, DateTime dtFinish)
	{
		EnsureBaselines(taskNode);
		Baseline baseline = taskNode.GetBaseline(baselineNum);
		if (baseline == null || baseline.workContour == null || dtStart >= ((Int64Contour)baseline.workContour).finishDate || dtFinish <= ((Int64Contour)baseline.workContour).startDate)
		{
			return 0.0;
		}
		return CommonFunc.GetPeriodBaselineValue(base.doc, base.doc.GetCalCntr().GetCalendarFunctionality(base.doc.GetBaselineCalGuid()), baseline.workContour, dtStart, dtFinish, fRound: false);
	}

	public double GetPeriodBaselineCost(TaskNode taskNode, short baselineNum, DateTime dtStart, DateTime dtFinish)
	{
		double num = 0.0;
		EnsureBaselines(taskNode);
		Baseline baseline = taskNode.GetBaseline(baselineNum);
		if (baseline != null && baseline.costContour != null && !(dtStart >= ((Int64Contour)baseline.costContour).finishDate) && !(dtFinish <= ((Int64Contour)baseline.costContour).startDate))
		{
			num += CommonFunc.GetPeriodBaselineValue(base.doc, base.doc.GetCalCntr().GetCalendarFunctionality(base.doc.GetBaselineCalGuid()), baseline.costContour, dtStart, dtFinish, fRound: false);
		}
		return num;
	}

	public double GetPeriodBaselineFixedCost(TaskNode taskNode, short baselineNum, DateTime dtStart, DateTime dtFinish)
	{
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		double result = 0.0;
		EnsureBaselines(taskNode);
		Baseline baseline = taskNode.GetBaseline(baselineNum);
		if (baseline != null && baseline.costContour != null)
		{
			ULS.ShipAssertTag(926316916u, ULSCat.msoulscat_PS_ProjectOperations, ((Int64Contour)baseline.costContour).startDate != WinConst.s_bad_date && ((Int64Contour)baseline.costContour).finishDate != WinConst.s_bad_date, "Cost baseline contour dates are not set");
			DateTime startDate = ((Int64Contour)baseline.costContour).startDate;
			DateTime finishDate = ((Int64Contour)baseline.costContour).finishDate;
			if (!(dtStart > finishDate) && !(dtFinish < startDate) && baseline.fixedCost != 0.0)
			{
				baseline.fixedCostAccrual = (short)((baseline.fixedCostAccrual == 0) ? 3 : baseline.fixedCostAccrual);
				switch (baseline.fixedCostAccrual)
				{
				case 1:
					if (dtStart <= startDate && dtFinish > startDate)
					{
						result = baseline.fixedCost;
					}
					break;
				case 2:
					if (dtStart < finishDate && dtFinish >= finishDate)
					{
						result = baseline.fixedCost;
					}
					break;
				case 3:
				{
					DateTime dateTime = dtStart;
					DateTime dateTime2 = dtFinish;
					if (dtStart < startDate)
					{
						dtStart = startDate;
					}
					if (dtFinish > finishDate)
					{
						dtFinish = finishDate;
					}
					if (!(dtStart < finishDate) || !(dtFinish > startDate))
					{
						break;
					}
					double num = RelTime.op_Implicit(base.doc.GetCalCntr().WorkTimeBetween(base.doc.GetBaselineCalGuid(), dtStart, dtFinish));
					double num2 = RelTime.op_Implicit(base.doc.GetCalCntr().WorkTimeBetween(base.doc.GetBaselineCalGuid(), startDate, finishDate));
					if (num == num2)
					{
						if (num > 0.0 || (dateTime <= startDate && dateTime2 > finishDate))
						{
							result = baseline.fixedCost;
						}
					}
					else if (num > 0.0 && num2 > 0.0)
					{
						result = baseline.fixedCost * num / num2;
					}
					break;
				}
				}
			}
		}
		return result;
	}

	public double GetPeriodBaselineBudgetWork(TaskNode taskNode, short baselineNum, DateTime dtStart, DateTime dtFinish)
	{
		EnsureBaselines(taskNode);
		Baseline baseline = taskNode.GetBaseline(baselineNum);
		if (baseline == null || baseline.budgetWorkContour == null || dtStart >= ((Int64Contour)baseline.budgetWorkContour).finishDate || dtFinish <= ((Int64Contour)baseline.budgetWorkContour).startDate)
		{
			return 0.0;
		}
		return CommonFunc.GetPeriodBaselineValue(base.doc, base.doc.GetCalCntr().GetCalendarFunctionality(base.doc.GetBaselineCalGuid()), baseline.budgetWorkContour, dtStart, dtFinish, fRound: false);
	}

	public double GetPeriodBaselineBudgetCost(TaskNode taskNode, short baselineNum, DateTime dtStart, DateTime dtFinish)
	{
		EnsureBaselines(taskNode);
		Baseline baseline = taskNode.GetBaseline(baselineNum);
		if (baseline == null || baseline.budgetCostContour == null || dtStart >= ((Int64Contour)baseline.budgetCostContour).finishDate || dtFinish <= ((Int64Contour)baseline.budgetCostContour).startDate)
		{
			return 0.0;
		}
		return CommonFunc.GetPeriodBaselineValue(base.doc, base.doc.GetCalCntr().GetCalendarFunctionality(base.doc.GetBaselineCalGuid()), baseline.budgetCostContour, dtStart, dtFinish, fRound: false);
	}

	public object GetBudgetWork(Guid guid)
	{
		object result = null;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode != null)
		{
			result = taskNode.budgetWork;
		}
		return result;
	}

	public object GetBudgetCost(Guid guid)
	{
		object result = null;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode != null)
		{
			result = taskNode.budgetCost;
		}
		return result;
	}

	public int SetBudgetWork(TaskNode taskNode, double work)
	{
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.budgetWork == work)
		{
			return 0;
		}
		SetNodeDirty(taskNode, fDirty: true);
		taskNode.budgetWork = work;
		return 0;
	}

	public int SetBudgetCost(TaskNode taskNode, double cost)
	{
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.budgetCost == cost)
		{
			return 0;
		}
		SetNodeDirty(taskNode, fDirty: true);
		taskNode.budgetCost = cost;
		return 0;
	}

	public int RollupBudgetWorkFromAssignments(TaskNode taskNode)
	{
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		if (taskNode == null || assnCntr == null)
		{
			return 134217734;
		}
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		double num = 0.0;
		for (uint num2 = 0u; num2 < taskAssignments.Length; num2++)
		{
			AssnNode assnNode = taskAssignments[num2];
			if (assnNode != null)
			{
				num += assnNode.budgetWork;
			}
		}
		SetBudgetWork(taskNode, num);
		return 0;
	}

	public int RollupBudgetCostFromAssignments(TaskNode taskNode)
	{
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		if (taskNode == null || assnCntr == null)
		{
			return 134217734;
		}
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		double num = 0.0;
		for (uint num2 = 0u; num2 < taskAssignments.Length; num2++)
		{
			AssnNode assnNode = taskAssignments[num2];
			if (assnNode != null)
			{
				num += assnNode.budgetCost;
			}
		}
		SetBudgetCost(taskNode, num);
		return 0;
	}

	public DateTime AssnDateAlign(TaskNode taskNode, AssnNode[] taskAssns, DateTime dtInput, bool fAlignNext)
	{
		DateTime dateTime = WinConst.s_bad_date;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		if (HasRealWorkAssn(taskAssns))
		{
			foreach (AssnNode assnNode in taskAssns)
			{
				if (AssnCntr.IsMaterialOrCostResource(assnNode))
				{
					continue;
				}
				DateTime dateTime2 = assnCntr.DateAlign(assnNode, dtInput, fAlignNext);
				if (fAlignNext)
				{
					if (CommonFunc.IsBadDate(dateTime) || dateTime2 < dateTime)
					{
						dateTime = dateTime2;
					}
				}
				else if (CommonFunc.IsBadDate(dateTime) || dateTime2 > dateTime)
				{
					dateTime = dateTime2;
				}
			}
		}
		if (CommonFunc.IsBadDate(dateTime))
		{
			CalendarFunctionality calendar = GetCalendar(taskNode);
			if (calendar == null)
			{
				return dateTime;
			}
			dateTime = ((!fAlignNext) ? calendar.GetPrevFinishDate(dtInput) : calendar.GetNextStartDate(dtInput));
		}
		return dateTime;
	}

	public int SetSummary(Guid guid, bool fSummary)
	{
		int num = 0;
		TaskNode taskNode = FindTaskNode(guid);
		if (taskNode == null)
		{
			return 134217734;
		}
		return SetTaskSummary(taskNode, fSummary, fHandleAssignments: false);
	}

	public int GetPreviousTask(Guid taskGuid, out Guid prevTaskGuid)
	{
		int num = 0;
		prevTaskGuid = Guid.Empty;
		TaskNode taskNode = FindTaskNode(taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.IsProjectSummaryTask)
		{
			return 0;
		}
		TaskNode taskNode2 = FindTaskNode(taskNode.parentGuid);
		if (taskNode2 == null)
		{
			return 134217734;
		}
		double optindx = taskNode.optindx;
		double optindx2 = taskNode2.optindx;
		TaskNode taskNode3 = taskNode2;
		TaskNode[] array = GetTaskChildren(taskNode2);
		while (array != null && array.Length > 0)
		{
			foreach (TaskNode taskNode4 in array)
			{
				if (taskNode4 == null)
				{
					return 134217734;
				}
				if (optindx2 < taskNode4.optindx && optindx > taskNode4.optindx)
				{
					taskNode3 = taskNode4;
					optindx2 = taskNode4.optindx;
				}
			}
			if (taskNode3.guid != taskNode2.guid)
			{
				taskNode2 = taskNode3;
				array = GetTaskChildren(taskNode3);
			}
			else
			{
				array = null;
			}
		}
		prevTaskGuid = taskNode3.guid;
		return 0;
	}

	private DateTime GetDateEnd(TaskNode taskNode, RelTime durSpan, bool fIgnoreFFFinish)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		if (taskAssignments.Length == 0 || RelTime.Zero == assnCntr.GetSplitDuration(taskNode, GetStart(taskNode), GetFinish(taskNode), taskAssignments))
		{
			CalendarFunctionality val = (fIgnoreFFFinish ? GetFreeFormCalendar(taskNode, GetStart(taskNode), WinConst.s_bad_date) : GetFreeFormCalendar(taskNode));
			if (val == null)
			{
				return WinConst.s_bad_date;
			}
			return val.GetDateEnd(GetStart(taskNode), durSpan);
		}
		return assnCntr.GetWorkSpanFinishDate(taskNode, taskAssignments, durSpan, fIncludeSplit: false, fGoAfterSpan: true, fIgnoreFFFinish);
	}

	private DateTime GetDateStart(TaskNode taskNode, RelTime durSpan)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
		bool fSkipMaterialRsc = !HasRealAssn(taskAssignments) || HasRealWorkAssn(taskAssignments);
		return assnCntr.GetWorkSpanStartDate(taskNode, taskAssignments, durSpan, fSkipMaterialRsc, fIncludeSplits: false, fGoBeforeSpan: true);
	}

	public int GetPctCompleteDate(Guid taskGuid, out DateTime pctCompDate)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		TaskNode taskNode = FindTaskNode(taskGuid);
		pctCompDate = DateTime.MinValue;
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.fFreeform)
		{
			return GetFreeformPctCompleteDate(taskNode, out pctCompDate);
		}
		switch ((int)(taskNode.pctComplete + 0.5))
		{
		case 100:
			pctCompDate = GetFinish(taskNode);
			break;
		case 0:
			pctCompDate = GetStart(taskNode);
			break;
		default:
			pctCompDate = GetDateEnd(taskNode, taskNode.durActual, fIgnoreFFFinish: false);
			pctCompDate = GetCalendar(taskNode).GetNextStartDate(pctCompDate);
			break;
		}
		return 0;
	}

	internal int GetFreeformPctCompleteDate(TaskNode taskNode, out DateTime pctCompDate)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (!AreDatesEntered(taskNode) || taskNode.pctComplete == 0.0)
		{
			pctCompDate = taskNode.dtFreeformStart;
			return 0;
		}
		if (taskNode.pctComplete == 100.0)
		{
			pctCompDate = taskNode.dtFreeformFinish;
			return 0;
		}
		RelTime durFreeform = taskNode.durFreeform;
		if (durFreeform != RelTime.Zero)
		{
			if (IsSummary(taskNode))
			{
				pctCompDate = GetCalendar(taskNode).GetDateEnd(taskNode.dtFreeformStart, taskNode.durActual);
			}
			else
			{
				pctCompDate = GetDateEnd(taskNode, taskNode.durActual, fIgnoreFFFinish: false);
			}
		}
		else
		{
			pctCompDate = taskNode.dtFreeformFinish;
		}
		return 0;
	}

	private static bool AreDatesEntered(TaskNode taskNode)
	{
		if (taskNode.fFreeform && taskNode.fFreeformStartStringNull)
		{
			return taskNode.fFreeformFinishStringNull;
		}
		return false;
	}
}
