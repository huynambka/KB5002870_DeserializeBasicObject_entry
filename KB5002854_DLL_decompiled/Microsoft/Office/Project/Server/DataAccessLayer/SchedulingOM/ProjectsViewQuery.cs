using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer.SchedulingOM;

internal class ProjectsViewQuery : FilterDal.SelectQuery
{
	public static string ViewName => "Projects";

	protected ProjectsViewQuery(IProjectServerSqlSessionProvider sessionProvider)
		: base(sessionProvider)
	{
	}

	public static FilterDal.SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
	{
		ProjectsViewQuery projectsViewQuery = new ProjectsViewQuery(sessionProvider);
		FilterDal.SelectQuery queryTemplate = projectsViewQuery.CreateView(store);
		projectsViewQuery.InitFromTemplate(queryTemplate);
		return projectsViewQuery;
	}

	private FilterDal.SelectQuery CreateView(DataStoreEnum store)
	{
		if (store != DataStoreEnum.PublishedStore && store != DataStoreEnum.WorkingStore)
		{
			throw new NotImplementedException("Only draft and published stores supported for this view");
		}
		Dictionary<string, FilterDal.QueryColumn> dictionary = new Dictionary<string, FilterDal.QueryColumn>();
		Dictionary<string, FilterDal.JoinClause> baseJoins = new Dictionary<string, FilterDal.JoinClause>();
		FilterDal.SqlObjectReference instance = FilterDal.SqlObjectReference.GetInstance(store, "MSP_PROJECTS", "PROJ", base.SessionProvider);
		List<string> list = new List<string>();
		list.Add("PROJ_UID");
		list.Add("PROJ_SESSION_UID");
		list.Add("PROJ_SESSION_DESCRIPTION");
		list.Add("PROJ_NAME");
		list.Add("PROJ_INFO_CURRENT_DATE");
		list.Add("PROJ_INFO_SCHED_FROM");
		list.Add("PROJ_INFO_START_DATE");
		list.Add("PROJ_INFO_STATUS_DATE");
		list.Add("PROJ_INFO_FINISH_DATE");
		list.Add("PROJ_LAST_SAVED");
		list.Add("PROJ_NEW_TASKS_ARE_MANUAL");
		list.Add("PROJ_OPT_DEF_FINISH_TIME");
		list.Add("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
		list.Add("PROJ_OPT_DEF_OVT_RATE");
		list.Add("PROJ_OPT_DEF_START_TIME");
		list.Add("PROJ_OPT_DEF_STD_RATE");
		list.Add("PROJ_OPT_DEF_TASK_TYPE");
		list.Add("PROJ_OPT_TASK_UPDATES_RES");
		list.Add("PROJ_TYPE");
		list.Add("WPROJ_DESCRIPTION");
		list.Add("WPROJ_LAST_PUB");
		List<string> list2 = list;
		foreach (string item in list2)
		{
			FilterDal.QueryColumn.AddTo(dictionary, new FilterDal.QueryColumn(item, instance));
		}
		StringBuilder whereClauseBuffer = new StringBuilder();
		FilterDal.SelectQuery selectQuery = new FilterDal.SelectQuery(base.SessionProvider);
		selectQuery.QueryName = TasksViewQuery.ViewName;
		selectQuery.MainTable = instance;
		selectQuery.BaseColumns = dictionary;
		selectQuery.BaseJoins = baseJoins;
		selectQuery.WhereClauseBuffer = whereClauseBuffer;
		selectQuery.IsCustomJoinFirst = true;
		return selectQuery;
	}
}
