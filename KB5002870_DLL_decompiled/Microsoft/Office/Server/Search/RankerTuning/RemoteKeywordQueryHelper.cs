using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.Common.Utils.Net;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class RemoteKeywordQueryHelper
{
	protected const int mMaxNumRetries = 5;

	protected SearchServiceApplicationProxy mSearchApplicationProxy;

	protected SearchObjectOwner mSearchObjectOwner;

	protected SearchObjectAccessChecker mAccessChecker;

	internal RemoteKeywordQueryHelper(SearchServiceApplicationProxy searchApplicationProxy, SearchObjectOwner searchObjectOwner)
	{
		mSearchApplicationProxy = searchApplicationProxy;
		mSearchObjectOwner = searchObjectOwner;
		mAccessChecker = new SearchObjectAccessChecker();
		mAccessChecker.CheckChildFarmRights(mSearchObjectOwner, SearchObjectRight.Read, throwException: true);
	}

	private KeywordQuery NewKeywordQuery()
	{
		KeywordQuery keywordQuery = new KeywordQuery(mSearchApplicationProxy);
		keywordQuery.Id = Guid.NewGuid().ToString();
		keywordQuery.TrimDuplicates = false;
		keywordQuery.EnableQueryRules = false;
		keywordQuery.EnableInterleaving = false;
		keywordQuery.ProcessBestBets = false;
		return keywordQuery;
	}

	private KeywordQuery GetFilledOutKeywordQuery(string userQuery, Guid rankingModelId, Guid sourceId, int numResults)
	{
		KeywordQuery keywordQuery = NewKeywordQuery();
		keywordQuery.QueryText = userQuery;
		keywordQuery.RankingModelId = rankingModelId.ToString();
		keywordQuery.SourceId = sourceId;
		keywordQuery.StartRow = 0;
		keywordQuery.RowLimit = numResults;
		keywordQuery.RowsPerPage = numResults;
		keywordQuery.TotalRowsExactMinimum = numResults * 3;
		keywordQuery.SelectProperties.Add("Path");
		keywordQuery.ResultTypes = ResultType.RelevantResults;
		return keywordQuery;
	}

	private void FillOutContext(KeywordQuery keywordQuery, List<TuningQueryContext> queryContextList)
	{
		foreach (TuningQueryContext queryContext in queryContextList)
		{
			if (queryContext.Name == RankerTuningConstants.LanguageIdQueryContextKey)
			{
				int result = -1;
				if (int.TryParse(queryContext.Value, out result))
				{
					keywordQuery.Culture = new CultureInfo(result);
					keywordQuery.Culture_Client = result;
				}
				continue;
			}
			if (queryContext.Name == RankerTuningConstants.UserIdQueryContextKey)
			{
				Guid result2 = Guid.Empty;
				if (Guid.TryParse(queryContext.Value, out result2))
				{
					keywordQuery.PersonalizationData = new QueryPersonalizationData(result2);
				}
				continue;
			}
			throw new Exception($"Unknown context for query: {queryContext.Name}");
		}
	}

	private List<string> GetResultUrlsForKeywordQuery(KeywordQuery query)
	{
		ResultTableCollection resultTableCollection = null;
		for (int i = 0; i < 5; i++)
		{
			try
			{
				SearchExecutor searchExecutor = new SearchExecutor();
				resultTableCollection = searchExecutor.ExecuteQuery(query);
			}
			catch (Exception)
			{
				continue;
			}
			break;
		}
		List<string> list = new List<string>();
		if (resultTableCollection == null)
		{
			return list;
		}
		using ResultTable resultTable = resultTableCollection[ResultType.RelevantResults];
		while (resultTable.Read())
		{
			string item = (string)resultTable["Path"];
			list.Add(item);
		}
		return list;
	}

	internal List<string> GetOrderedRelevantResultUrls(TuningQuery tuningQuery, Guid rankingModelId, Guid sourceId, int numResults)
	{
		return GetOrderedRelevantResultUrls(RankerTuningUtils.UnEscapeStringFromSql(tuningQuery.UserQuery), rankingModelId, sourceId, numResults);
	}

	internal List<string> GetOrderedRelevantResultUrls(string userQuery, Guid rankingModelId, Guid sourceId, int numResults)
	{
		try
		{
			using KeywordQuery query = GetFilledOutKeywordQuery(userQuery, rankingModelId, sourceId, numResults);
			return GetResultUrlsForKeywordQuery(query);
		}
		catch (Exception)
		{
			return new List<string>();
		}
	}

	private string GetRanklogForFilledOutKeywordQuery(KeywordQuery query, string Url)
	{
		ResultTableCollection resultTableCollection = null;
		for (int i = 0; i < 5; i++)
		{
			try
			{
				SearchExecutor searchExecutor = new SearchExecutor();
				resultTableCollection = searchExecutor.ExecuteQuery(query);
			}
			catch (Exception)
			{
				continue;
			}
			break;
		}
		string result = null;
		if (resultTableCollection == null)
		{
			return result;
		}
		using (ResultTable resultTable = resultTableCollection[ResultType.RelevantResults])
		{
			resultTable.Read();
			string text = (string)resultTable["Path"];
			string strB;
			string strA;
			try
			{
				strB = UrlNormalizationUtils.NormalizeUrl(Url);
				strA = UrlNormalizationUtils.NormalizeUrl(text);
			}
			catch (UriFormatException)
			{
				strB = Url;
				strA = text;
			}
			if (string.Compare(strA, strB, StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				result = (string)resultTable["Rankdetail"];
			}
		}
		return result;
	}

	internal string GetRankLog(TuningQuery tuningQuery, string Url, Guid rankingModelId, Guid sourceId)
	{
		return GetRankLog(RankerTuningUtils.UnEscapeStringFromSql(tuningQuery.UserQuery), Url, rankingModelId, sourceId);
	}

	internal string GetRankLog(string userQuery, string Url, Guid rankingModelId, Guid sourceId)
	{
		if (string.IsNullOrEmpty(Url))
		{
			return null;
		}
		try
		{
			using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
			{
				KeywordQuery filledOutKeywordQuery = GetFilledOutKeywordQuery(userQuery, rankingModelId, sourceId, 1);
				filledOutKeywordQuery.QueryText = filledOutKeywordQuery.QueryText + " Item=\"" + Url + "\"";
				filledOutKeywordQuery.SelectProperties.Add("Rankdetail");
				return GetRanklogForFilledOutKeywordQuery(filledOutKeywordQuery, Url);
			}
		}
		catch
		{
			return null;
		}
	}
}
