using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.SearchSettings;
using Microsoft.Office.Server.Search.SearchSettings.SqlOM.Query;
using Microsoft.Office.Server.Search.SearchSettings.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class RankParamCollection : IEnumerable
{
	private Dictionary<string, RankingParameter> rankingParameters;

	internal Ranking parent;

	public int Count => rankingParameters.Count;

	public RankingParameter this[int index]
	{
		get
		{
			if (index < 0 || index >= rankingParameters.Count)
			{
				throw new IndexOutOfRangeException(index.ToString());
			}
			int num = 0;
			foreach (RankingParameter value in rankingParameters.Values)
			{
				if (num == index)
				{
					return value;
				}
				num++;
			}
			throw new IndexOutOfRangeException(num.ToString());
		}
	}

	public RankingParameter this[string paramName]
	{
		get
		{
			RankingParameter value = null;
			if (paramName != null && rankingParameters.TryGetValue(paramName, out value))
			{
				return value;
			}
			return null;
		}
	}

	internal RankParamCollection(Ranking parent)
	{
		this.parent = parent;
		rankingParameters = ((!FlightHelper.IsAccessorEnabled<RankingSearchSettings>()) ? ((IRankingDatabase)new RankingDatabase(parent.SearchApplication)) : ((IRankingDatabase)SearchSettingsAccessor.GetSearchSettingsConfiguration<RankingSearchSettings>(new SearchServiceApplicationAccessor(parent.SearchApplication)))).GetSchemaRankingParameters(this);
	}

	public IEnumerator GetEnumerator()
	{
		return rankingParameters.Values.GetEnumerator();
	}
}
