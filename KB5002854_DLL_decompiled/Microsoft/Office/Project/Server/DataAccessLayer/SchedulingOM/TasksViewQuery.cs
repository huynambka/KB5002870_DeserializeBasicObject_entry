using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer.SchedulingOM;

internal class TasksViewQuery : FilterDal.SelectQuery
{
	public static string ViewName => "Tasks";

	protected TasksViewQuery(IProjectServerSqlSessionProvider sessionProvider)
		: base(sessionProvider)
	{
	}

	public static FilterDal.SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
	{
		TasksViewQuery tasksViewQuery = new TasksViewQuery(sessionProvider);
		FilterDal.SelectQuery queryTemplate = tasksViewQuery.CreateView(store);
		tasksViewQuery.InitFromTemplate(queryTemplate);
		return tasksViewQuery;
	}

	private FilterDal.SelectQuery CreateView(DataStoreEnum store)
	{
		if (store != DataStoreEnum.PublishedStore && store != DataStoreEnum.WorkingStore)
		{
			throw new NotImplementedException("Only draft and published stores supported for this view");
		}
		Dictionary<string, FilterDal.QueryColumn> dictionary = new Dictionary<string, FilterDal.QueryColumn>();
		Dictionary<string, FilterDal.JoinClause> baseJoins = new Dictionary<string, FilterDal.JoinClause>();
		FilterDal.SqlObjectReference instance = FilterDal.SqlObjectReference.GetInstance(store, "MSP_TASKS", "TASK", base.SessionProvider);
		List<string> list = new List<string>();
		list.Add("PROJ_UID");
		list.Add("TASK_UID");
		list.Add("TASK_START_DATE");
		list.Add("TASK_FINISH_DATE");
		list.Add("TASK_DUR");
		list.Add("TASK_EVMETHOD");
		list.Add("TASK_PRIORITY");
		list.Add("TASK_CONSTRAINT_TYPE");
		list.Add("TASK_NAME");
		list.Add("TASK_OUTLINE_LEVEL");
		list.Add("TASK_IS_MANUAL");
		list.Add("TASK_ACT_COST");
		list.Add("TASK_ACT_DUR");
		list.Add("TASK_ACT_FINISH");
		list.Add("TASK_ACT_OVT_COST");
		list.Add("TASK_ACT_OVT_WORK");
		list.Add("TASK_ACT_START");
		list.Add("TASK_ACT_WORK");
		list.Add("TASK_COMPLETE_THROUGH");
		list.Add("TASK_CONSTRAINT_DATE");
		list.Add("TASK_COST");
		list.Add("TASK_DEADLINE");
		list.Add("TASK_FIXED_COST");
		list.Add("TASK_FIXED_COST_ACCRUAL");
		list.Add("TASK_IS_ACTIVE");
		list.Add("TASK_IS_EFFORT_DRIVEN");
		list.Add("TASK_IS_MILESTONE");
		list.Add("TASK_IS_NULL");
		list.Add("TASK_IS_OVERALLOCATED");
		list.Add("TASK_IS_SUMMARY");
		list.Add("TASK_OUTLINE_NUM");
		list.Add("TASK_OVT_COST");
		list.Add("TASK_OVT_WORK");
		list.Add("TASK_PARENT_UID");
		list.Add("TASK_PCT_COMP");
		list.Add("TASK_PCT_WORK_COMP");
		list.Add("TASK_PHY_PCT_COMP");
		list.Add("TASK_REG_WORK");
		list.Add("TASK_REM_COST");
		list.Add("TASK_REM_DUR");
		list.Add("TASK_REM_OVT_COST");
		list.Add("TASK_REM_OVT_WORK");
		list.Add("TASK_REM_WORK");
		list.Add("TASK_RESUME_DATE");
		list.Add("TASK_SCHED_DUR");
		list.Add("TASK_SCHED_FINISH");
		list.Add("TASK_SCHED_START");
		list.Add("TASK_STOP_DATE");
		list.Add("TASK_TYPE");
		list.Add("TASK_WORK");
		List<string> list2 = list;
		foreach (string item in list2)
		{
			FilterDal.QueryColumn.AddTo(dictionary, new FilterDal.QueryColumn(item, instance));
		}
		StringBuilder whereClauseBuffer = new StringBuilder();
		FilterDal.SelectQuery selectQuery = new FilterDal.SelectQuery(base.SessionProvider);
		selectQuery.QueryName = ViewName;
		selectQuery.MainTable = instance;
		selectQuery.BaseColumns = dictionary;
		selectQuery.BaseJoins = baseJoins;
		selectQuery.WhereClauseBuffer = whereClauseBuffer;
		selectQuery.IsCustomJoinFirst = true;
		return selectQuery;
	}
}
