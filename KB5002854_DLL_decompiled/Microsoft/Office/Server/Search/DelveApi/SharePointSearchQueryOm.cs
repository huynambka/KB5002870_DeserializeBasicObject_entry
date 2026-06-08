using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.DelveApi;

internal class SharePointSearchQueryOm : SharePointSearchQuery
{
	internal SPSite SpSite { get; set; }

	internal override object InternalGetQuery()
	{
		CleanupSelectProperties();
		KeywordQuery keywordQuery = new KeywordQuery(SpSite);
		keywordQuery.QueryText = base.QueryText ?? "*";
		keywordQuery.QueryTemplate = base.QueryTemplate;
		keywordQuery.RowLimit = base.RowLimit;
		keywordQuery.StartRow = base.StartRow;
		keywordQuery.ClientType = base.ClientType;
		keywordQuery.BypassResultTypes = true;
		keywordQuery.EnableQueryRules = false;
		keywordQuery.ProcessBestBets = false;
		keywordQuery.ProcessPersonalFavorites = false;
		keywordQuery.RankingModelId = base.RankingModelId;
		keywordQuery.TrimDuplicates = base.TrimDuplicates;
		KeywordQuery keywordQuery2 = keywordQuery;
		if (base.UseFql)
		{
			keywordQuery2.EnableFQL = true;
		}
		if (!string.IsNullOrEmpty(base.SourceId))
		{
			keywordQuery2.SourceId = new Guid(base.SourceId);
		}
		keywordQuery2.SelectProperties.AddRange(base.DefaultSelectProperties.ToArray());
		if (base.AdditionalSelectProperties != null)
		{
			keywordQuery2.SelectProperties.AddRange(base.AdditionalSelectProperties.Except(base.DefaultSelectProperties).ToArray());
		}
		foreach (KeyValuePair<string, string> property in base.Properties)
		{
			SetStringQueryProperty(keywordQuery2, property.Key, property.Value);
		}
		foreach (KeyValuePair<string, Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.SortDirection> sort in base.SortList)
		{
			string key = sort.Key;
			Microsoft.Office.Server.Search.Query.SortDirection direction = ((!sort.Value.Equals(Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.SortDirection.Ascending)) ? Microsoft.Office.Server.Search.Query.SortDirection.Descending : Microsoft.Office.Server.Search.Query.SortDirection.Ascending);
			keywordQuery2.SortList.Add(key, direction);
		}
		return keywordQuery2;
	}

	private void SetStringQueryProperty(KeywordQuery keywordQuery, string key, string value)
	{
		QueryPropertyValue queryPropertyValue = new QueryPropertyValue();
		queryPropertyValue.StrVal = value;
		queryPropertyValue.QueryPropertyValueTypeIndex = 1;
		QueryPropertyValue val = queryPropertyValue;
		keywordQuery.KeywordQueryProperties_Client.SetQueryPropertyValue(key, val);
	}
}
