using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer.SchedulingOM;

internal class ProjectResourcesViewQuery : FilterDal.SelectQuery
{
	public static string ViewName => "ProjectResources";

	protected ProjectResourcesViewQuery(IProjectServerSqlSessionProvider sessionProvider)
		: base(sessionProvider)
	{
	}

	public static FilterDal.SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
	{
		ProjectResourcesViewQuery projectResourcesViewQuery = new ProjectResourcesViewQuery(sessionProvider);
		FilterDal.SelectQuery queryTemplate = projectResourcesViewQuery.CreateView(store);
		projectResourcesViewQuery.InitFromTemplate(queryTemplate);
		return projectResourcesViewQuery;
	}

	private FilterDal.SelectQuery CreateView(DataStoreEnum store)
	{
		if (store != DataStoreEnum.PublishedStore && store != DataStoreEnum.WorkingStore)
		{
			throw new NotImplementedException("Only draft and published stores supported for this view");
		}
		Dictionary<string, FilterDal.QueryColumn> dictionary = new Dictionary<string, FilterDal.QueryColumn>();
		Dictionary<string, FilterDal.JoinClause> baseJoins = new Dictionary<string, FilterDal.JoinClause>();
		FilterDal.SqlObjectReference instance = FilterDal.SqlObjectReference.GetInstance(store, "MSP_PROJECT_RESOURCES", "PROJRES", base.SessionProvider);
		List<string> list = new List<string>();
		list.Add("PROJ_UID");
		list.Add("RES_UID");
		list.Add("RES_MAX_UNITS");
		list.Add("RES_NAME");
		list.Add("RES_ACCRUE_AT");
		list.Add("RES_ACT_COST");
		list.Add("RES_ACT_OVT_COST");
		list.Add("RES_ACT_OVT_WORK");
		list.Add("RES_ACT_WORK");
		list.Add("RES_ASSN_FINISH");
		list.Add("RES_ASSN_START");
		list.Add("RES_AVAIL_FROM");
		list.Add("RES_AVAIL_TO");
		list.Add("RES_BOOKING_TYPE");
		list.Add("RES_COST");
		list.Add("RES_COST_PER_USE");
		list.Add("RES_IS_OVERALLOCATED");
		list.Add("RES_MATERIAL_LABEL");
		list.Add("RES_OVT_COST");
		list.Add("RES_OVT_RATE");
		list.Add("RES_OVT_RATE_FMT");
		list.Add("RES_OVT_WORK");
		list.Add("RES_PCT_WORK_COMPLETE");
		list.Add("RES_PEAK");
		list.Add("RES_REG_WORK");
		list.Add("RES_REM_COST");
		list.Add("RES_REM_OVT_COST");
		list.Add("RES_REM_OVT_WORK");
		list.Add("RES_REM_WORK");
		list.Add("RES_STD_RATE");
		list.Add("RES_STD_RATE_FMT");
		list.Add("RES_WORK");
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
