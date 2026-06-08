using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer.SchedulingOM;

internal class AssignmentsViewQuery : FilterDal.SelectQuery
{
	public static string ViewName => "Assignments";

	protected AssignmentsViewQuery(IProjectServerSqlSessionProvider sessionProvider)
		: base(sessionProvider)
	{
	}

	public static FilterDal.SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
	{
		AssignmentsViewQuery assignmentsViewQuery = new AssignmentsViewQuery(sessionProvider);
		FilterDal.SelectQuery queryTemplate = assignmentsViewQuery.CreateView(store);
		assignmentsViewQuery.InitFromTemplate(queryTemplate);
		return assignmentsViewQuery;
	}

	private FilterDal.SelectQuery CreateView(DataStoreEnum store)
	{
		if (store != DataStoreEnum.PublishedStore && store != DataStoreEnum.WorkingStore)
		{
			throw new NotImplementedException("Only draft and published stores supported for this view");
		}
		Dictionary<string, FilterDal.QueryColumn> dictionary = new Dictionary<string, FilterDal.QueryColumn>();
		Dictionary<string, FilterDal.JoinClause> baseJoins = new Dictionary<string, FilterDal.JoinClause>();
		FilterDal.SqlObjectReference instance = FilterDal.SqlObjectReference.GetInstance(store, "MSP_ASSIGNMENTS", "ASSN", base.SessionProvider);
		List<string> list = new List<string>();
		list.Add("PROJ_UID");
		list.Add("ASSN_UID");
		list.Add("TASK_UID");
		list.Add("RES_UID");
		list.Add("ASSN_UNITS");
		list.Add("ASSN_BOOKING_TYPE");
		list.Add("ASSN_RES_TYPE");
		list.Add("ASSN_ACT_COST");
		list.Add("ASSN_ACT_FINISH");
		list.Add("ASSN_ACT_OVT_COST");
		list.Add("ASSN_ACT_OVT_WORK");
		list.Add("ASSN_ACT_START");
		list.Add("ASSN_ACT_WORK");
		list.Add("ASSN_COST");
		list.Add("ASSN_DELAY");
		list.Add("ASSN_FINISH_DATE");
		list.Add("ASSN_IS_OVERALLOCATED");
		list.Add("ASSN_OVT_COST");
		list.Add("ASSN_OVT_WORK");
		list.Add("ASSN_PCT_WORK_COMPLETE");
		list.Add("ASSN_REG_WORK");
		list.Add("ASSN_REM_COST");
		list.Add("ASSN_REM_OVT_COST");
		list.Add("ASSN_REM_OVT_WORK");
		list.Add("ASSN_REM_WORK");
		list.Add("ASSN_RESUME_DATE");
		list.Add("ASSN_START_DATE");
		list.Add("ASSN_STOP_DATE");
		list.Add("ASSN_WORK");
		list.Add("ASSN_WORK_CONTOUR");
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
