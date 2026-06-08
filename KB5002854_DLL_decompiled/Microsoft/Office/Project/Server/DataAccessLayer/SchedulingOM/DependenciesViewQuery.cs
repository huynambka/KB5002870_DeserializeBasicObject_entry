using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer.SchedulingOM;

internal class DependenciesViewQuery : FilterDal.SelectQuery
{
	public static string ViewName => "Dependencies";

	protected DependenciesViewQuery(IProjectServerSqlSessionProvider sessionProvider)
		: base(sessionProvider)
	{
	}

	public static FilterDal.SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
	{
		DependenciesViewQuery dependenciesViewQuery = new DependenciesViewQuery(sessionProvider);
		FilterDal.SelectQuery queryTemplate = dependenciesViewQuery.CreateView(store);
		dependenciesViewQuery.InitFromTemplate(queryTemplate);
		return dependenciesViewQuery;
	}

	private FilterDal.SelectQuery CreateView(DataStoreEnum store)
	{
		if (store != DataStoreEnum.PublishedStore && store != DataStoreEnum.WorkingStore)
		{
			throw new NotImplementedException("Only draft and published stores supported for this view");
		}
		Dictionary<string, FilterDal.QueryColumn> dictionary = new Dictionary<string, FilterDal.QueryColumn>();
		Dictionary<string, FilterDal.JoinClause> baseJoins = new Dictionary<string, FilterDal.JoinClause>();
		FilterDal.SqlObjectReference instance = FilterDal.SqlObjectReference.GetInstance(store, "MSP_LINKS", "LINK", base.SessionProvider);
		List<string> list = new List<string>();
		list.Add("PROJ_UID");
		list.Add("LINK_UID");
		list.Add("LINK_PRED_UID");
		list.Add("LINK_SUCC_UID");
		list.Add("LINK_TYPE");
		list.Add("LINK_LAG");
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
