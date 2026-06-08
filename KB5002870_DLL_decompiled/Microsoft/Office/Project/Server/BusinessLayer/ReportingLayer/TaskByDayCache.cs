using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal class TaskByDayCache
{
	private class TaskByDayLeafKey
	{
		internal Guid taskUid;

		internal DateTime day;

		public override int GetHashCode()
		{
			int num = 17;
			num = num * 31 + taskUid.GetHashCode();
			return num * 31 + day.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (obj == null || GetType() != obj.GetType())
			{
				return false;
			}
			TaskByDayLeafKey taskByDayLeafKey = (TaskByDayLeafKey)obj;
			if (taskUid.Equals(taskByDayLeafKey.taskUid))
			{
				return day.Equals(taskByDayLeafKey.day);
			}
			return false;
		}
	}

	private class TaskByDayLeafValue
	{
		internal decimal taskCost;

		internal decimal taskActualCost;

		internal decimal taskBudgetCost;

		internal decimal taskWork;

		internal decimal taskOvertimeWork;

		internal decimal taskActualWork;

		internal decimal taskBudgetWork;

		internal decimal taskResourcePlanWork;

		internal int assignmentCounter;

		public override string ToString()
		{
			return "TaskActualCost: " + taskActualCost + " TaskActualWork: " + taskActualWork + " TaskBudgetCost: " + taskBudgetCost + " TaskBudgetWork: " + taskBudgetWork + " TaskResourcePlanWork: " + taskResourcePlanWork + " TaskCost: " + taskCost + " TaskWork: " + taskWork + " TaskOvertimeWork: " + taskOvertimeWork;
		}
	}

	private Dictionary<TaskByDayLeafKey, TaskByDayLeafValue> cache;

	private Dictionary<Guid, HashSet<Guid>> assignmentsAdded;

	private Dictionary<Guid, HashSet<Guid>> budgetAssignmentsAdded;

	private Dictionary<Guid, HashSet<Guid>> resourceAssignmentsAdded;

	private IPSError psError;

	public TaskByDayCache(IPlatformContext context)
	{
		cache = new Dictionary<TaskByDayLeafKey, TaskByDayLeafValue>(100);
		assignmentsAdded = new Dictionary<Guid, HashSet<Guid>>();
		budgetAssignmentsAdded = new Dictionary<Guid, HashSet<Guid>>();
		resourceAssignmentsAdded = new Dictionary<Guid, HashSet<Guid>>();
		psError = context.Error;
	}

	internal TaskByDayCache()
	{
		cache = new Dictionary<TaskByDayLeafKey, TaskByDayLeafValue>(100);
		assignmentsAdded = new Dictionary<Guid, HashSet<Guid>>();
		budgetAssignmentsAdded = new Dictionary<Guid, HashSet<Guid>>();
		resourceAssignmentsAdded = new Dictionary<Guid, HashSet<Guid>>();
	}

	private void AddAssignmentKeyToCache(Dictionary<Guid, HashSet<Guid>> cache, Guid taskUid, Guid assignmentUid)
	{
		if (cache.ContainsKey(taskUid))
		{
			cache[taskUid].Add(assignmentUid);
			return;
		}
		cache.Add(taskUid, new HashSet<Guid> { assignmentUid });
	}

	public void AddAssignment(Guid taskUid, DateTime day, Guid assignmentUid, decimal taskCost = 0m, decimal taskActualCost = 0m, decimal taskWork = 0m, decimal taskOvertimeWork = 0m, decimal taskActualWork = 0m)
	{
		AddAssignmentKeyToCache(assignmentsAdded, taskUid, assignmentUid);
		Add(taskUid, day, assignmentUid, taskCost, taskActualCost, 0m, taskWork, taskOvertimeWork, taskActualWork);
	}

	public void AddBudgetAssignment(Guid taskUid, DateTime day, Guid assignmentUid, decimal taskBudgetCost = 0m, decimal taskBudgetWork = 0m)
	{
		AddAssignmentKeyToCache(budgetAssignmentsAdded, taskUid, assignmentUid);
		Add(taskUid, day, assignmentUid, 0m, 0m, taskBudgetCost, 0m, 0m, 0m, taskBudgetWork);
	}

	public void AddResourceAssignment(Guid taskUid, DateTime day, Guid assignmentUid, decimal taskResourcePlanWork = 0m)
	{
		AddAssignmentKeyToCache(resourceAssignmentsAdded, taskUid, assignmentUid);
		Add(taskUid, day, assignmentUid, 0m, 0m, 0m, 0m, 0m, 0m, 0m, taskResourcePlanWork);
	}

	private void Add(Guid taskUid, DateTime day, Guid assignmentUid, decimal taskCost = 0m, decimal taskActualCost = 0m, decimal taskBudgetCost = 0m, decimal taskWork = 0m, decimal taskOvertimeWork = 0m, decimal taskActualWork = 0m, decimal taskBudgetWork = 0m, decimal taskResourcePlanWork = 0m)
	{
		TaskByDayLeafKey taskByDayLeafKey = new TaskByDayLeafKey();
		taskByDayLeafKey.taskUid = taskUid;
		taskByDayLeafKey.day = day;
		TaskByDayLeafKey key = taskByDayLeafKey;
		if (!cache.TryGetValue(key, out var value))
		{
			value = new TaskByDayLeafValue();
		}
		if (psError != null && ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.VerboseEx))
		{
			psError.SendTraceTag(20252642u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "Updating cached values for task {0} for day {1} with assignment {2}", new object[3] { taskUid, day, assignmentUid }));
		}
		value.taskActualCost += Math.Round(taskActualCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, 6);
		value.taskActualWork += Math.Round(taskActualWork / Microsoft.Office.Project.Server.Library.Reporting.Work, 6);
		value.taskCost += Math.Round(taskCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, 6);
		value.taskWork += Math.Round(taskWork / Microsoft.Office.Project.Server.Library.Reporting.Work, 6);
		value.taskOvertimeWork += Math.Round(taskOvertimeWork / Microsoft.Office.Project.Server.Library.Reporting.Work, 6);
		value.taskBudgetCost += Math.Round(taskBudgetCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, 6);
		value.taskBudgetWork += Math.Round(taskBudgetWork / Microsoft.Office.Project.Server.Library.Reporting.Work, 6);
		value.taskResourcePlanWork += Math.Round(taskResourcePlanWork / Microsoft.Office.Project.Server.Library.Reporting.Work, 6);
		value.assignmentCounter++;
		cache[key] = value;
	}

	public HashSet<Guid> GetAssignmentsByTask(Guid taskUid)
	{
		if (assignmentsAdded.TryGetValue(taskUid, out var value))
		{
			return value;
		}
		return new HashSet<Guid>();
	}

	public HashSet<Guid> GetBudgetAssignmentsByTask(Guid taskUid)
	{
		if (budgetAssignmentsAdded.TryGetValue(taskUid, out var value))
		{
			return value;
		}
		return new HashSet<Guid>();
	}

	public HashSet<Guid> GetResourceAssignmentsByTask(Guid taskUid)
	{
		if (resourceAssignmentsAdded.TryGetValue(taskUid, out var value))
		{
			return value;
		}
		return new HashSet<Guid>();
	}

	public void SetValues(Guid taskUid, DateTime day, ref ReportingProjectDalBase.ReportingTaskTimephasedData3UdtRecord record)
	{
		TaskByDayLeafValue value = null;
		cache.TryGetValue(new TaskByDayLeafKey
		{
			taskUid = taskUid,
			day = day
		}, out value);
		if (value != null)
		{
			record.TaskActualCost = value.taskActualCost;
			record.TaskActualWork = value.taskActualWork;
			record.TaskBudgetCost = value.taskBudgetCost;
			record.TaskBudgetWork = value.taskBudgetWork;
			record.TaskResourcePlanWork = value.taskResourcePlanWork;
			record.TaskCost = value.taskCost;
			record.TaskWork = value.taskWork;
			record.TaskOvertimeWork = value.taskOvertimeWork;
			if (psError != null && ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.VerboseEx))
			{
				psError.SendTraceTag(20252643u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "Setting values for task {0} for day {1} with {2} assignments", new object[3] { taskUid, day, value.assignmentCounter }));
			}
		}
		else
		{
			record.TaskActualCost = 0m;
			record.TaskActualWork = 0m;
			record.TaskBudgetCost = 0m;
			record.TaskBudgetWork = 0m;
			record.TaskResourcePlanWork = 0m;
			record.TaskCost = 0m;
			record.TaskWork = 0m;
			record.TaskOvertimeWork = 0m;
			if (psError != null && ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.VerboseEx))
			{
				psError.SendTraceTag(20252672u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "Setting values for task {0} to zero", new object[1] { taskUid }));
			}
		}
	}

	internal string GetCacheValues(Guid taskUid, DateTime day)
	{
		TaskByDayLeafValue value = null;
		cache.TryGetValue(new TaskByDayLeafKey
		{
			taskUid = taskUid,
			day = day
		}, out value);
		if (value == null)
		{
			return new TaskByDayLeafValue().ToString();
		}
		return value.ToString();
	}
}
