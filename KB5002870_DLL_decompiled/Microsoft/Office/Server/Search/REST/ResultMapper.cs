using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.REST;

internal static class ResultMapper
{
	internal const string RefinementSchemaRefinerName = "RefinerName";

	internal const string RefinementSchemaRefinementName = "RefinementName";

	internal const string RefinementSchemaRefinementValue = "RefinementValue";

	internal const string RefinementSchemaRefinementToken = "RefinementToken";

	internal const string RefinementSchemaRefinementCount = "RefinementCount";

	internal const string RefinementSchemaRefinementScore = "Score";

	internal const string RefinementSchemaRefinementEntropy = "Entropy";

	internal const string RefinementSchemaTenantId = "TenantId";

	internal const string RefinementSchemaUrlZone = "UrlZone";

	internal const string RefinementSchemaRenderTemplateId = "RenderTemplateId";

	internal const string SpecialTermsSchemaTitle = "Title";

	internal const string SpecialTermsSchemaUrl = "Url";

	internal const string SpecialTermsSchemaDescription = "Description";

	internal const string SpecialTermsSchemaIsVisualBestBet = "IsVisualBestBet";

	internal const string SpecialTermsSchemaRenderTemplateId = "RenderTemplateId";

	internal const string SpecialTermsSchemaPiSearchResultId = "piSearchResultId";

	internal static SearchResult Map(ResultTableCollection result)
	{
		SearchResult searchResult = new SearchResult();
		searchResult.ElapsedTime = result.ElapsedTime;
		searchResult.Properties = result.Properties_Client;
		searchResult.TriggeredRules = result.TriggeredRules;
		searchResult.SpellingSuggestion = result.SpellingSuggestion;
		SearchResult searchResult2 = searchResult;
		int num = 0;
		foreach (ResultTable item in result)
		{
			if (item.QueryId == null)
			{
				throw new ResultMapperException("ResultTable.QueryId is null.");
			}
			if (item.Table == null)
			{
				throw new ResultMapperException($"ResultTable.Table property is null. ResultTable.QueryId: {item.QueryId}. ResultTable.TableType: {item.TableType}");
			}
			QueryResult orCreateQueryResult = GetOrCreateQueryResult(item, result, searchResult2);
			switch (item.TableType.ToLowerInvariant())
			{
			case "relevantresults":
				MapRelevantResults(item, orCreateQueryResult, searchResult2, num++);
				break;
			case "refinementresults":
				MapRefinementResults(item, orCreateQueryResult, num++);
				break;
			case "specialtermresults":
				MapSpecialTermResults(item, orCreateQueryResult, num++);
				break;
			default:
				MapCustomResults(item, orCreateQueryResult, num++);
				break;
			}
		}
		return searchResult2;
	}

	private static void MapRelevantResults(ResultTable table, QueryResult queryResult, SearchResult mappedResult, int order)
	{
		if (queryResult.RelevantResults != null)
		{
			if (mappedResult.SecondaryQueryResults == null)
			{
				mappedResult.SecondaryQueryResults = new List<QueryResult>();
			}
			QueryResult queryResult2 = new QueryResult();
			queryResult2.QueryId = table.QueryId;
			queryResult2.QueryRuleId = table.QueryRuleId;
			QueryResult queryResult3 = queryResult2;
			mappedResult.SecondaryQueryResults.Add(queryResult3);
			queryResult = queryResult3;
		}
		queryResult.RelevantResults = new RelevantResults
		{
			Properties = table.Properties_Client,
			RowCount = table.RowCount,
			TotalRows = table.TotalRows,
			TotalRowsIncludingDuplicates = table.TotalRowsIncludingDuplicates,
			ResultTitle = table.ResultTitle,
			ResultTitleUrl = table.ResultTitleUrl,
			GroupTemplateId = table.GroupTemplateId,
			ItemTemplateId = table.ItemTemplateId,
			Table = table.Table
		};
		if (!SPKillSwitch.IsActivated(ResultTableCollection.TableOrderTaggingKillswitch, "2017-11-21", "TableOrderTaggingKillswitch"))
		{
			queryResult.RelevantResults.Properties["MixedTableOrder"] = order;
		}
	}

	private static void MapRefinementResults(ResultTable table, QueryResult queryResult, int order)
	{
		ResultValidator.ValidateRefinementDataTableSchema(table.Table);
		if (queryResult.RefinementResults != null)
		{
			throw new ResultMapperException("Two refinement result tables with same id.");
		}
		queryResult.RefinementResults = new RefinementResults
		{
			Properties = table.Properties_Client,
			ResultTitle = table.ResultTitle,
			ResultTitleUrl = table.ResultTitleUrl,
			GroupTemplateId = table.GroupTemplateId,
			ItemTemplateId = table.ItemTemplateId
		};
		if (!SPKillSwitch.IsActivated(ResultTableCollection.TableOrderTaggingKillswitch, "2017-11-21", "TableOrderTaggingKillswitch"))
		{
			queryResult.RefinementResults.Properties["MixedTableOrder"] = order;
		}
		List<Refiner> list = new List<Refiner>(10);
		foreach (DataRow row in table.Table.Rows)
		{
			Func<Refiner, bool> predicate = (Refiner x) => x.Name.Equals(row["RefinerName"]);
			Refiner refiner = list.Where(predicate).SingleOrDefault();
			if (refiner == null)
			{
				Refiner refiner2 = new Refiner();
				refiner2.Name = row["RefinerName"] as string;
				refiner2.Entries = new List<RefinerEntry>(10);
				refiner = refiner2;
				list.Add(refiner);
			}
			RefinerEntry refinerEntry = new RefinerEntry();
			refinerEntry.RefinementName = (string)row["RefinementName"];
			refinerEntry.RefinementValue = (string)row["RefinementValue"];
			refinerEntry.RefinementToken = (string)row["RefinementToken"];
			refinerEntry.RefinementCount = Convert.ToInt64(row["RefinementCount"]);
			RefinerEntry item = refinerEntry;
			refiner.Entries.Add(item);
		}
		queryResult.RefinementResults.Refiners = list;
	}

	private static void MapSpecialTermResults(ResultTable table, QueryResult queryResult, int order)
	{
		ResultValidator.ValidateSpecialTermsDataTableSchema(table.Table);
		if (queryResult.SpecialTermResults != null)
		{
			throw new ResultMapperException("Two specialterm result tables with same id.");
		}
		queryResult.SpecialTermResults = new SpecialTermResults
		{
			Properties = table.Properties_Client,
			ResultTitle = table.ResultTitle,
			ResultTitleUrl = table.ResultTitleUrl,
			GroupTemplateId = table.GroupTemplateId,
			ItemTemplateId = table.ItemTemplateId
		};
		if (!SPKillSwitch.IsActivated(ResultTableCollection.TableOrderTaggingKillswitch, "2017-11-21", "TableOrderTaggingKillswitch"))
		{
			queryResult.SpecialTermResults.Properties["MixedTableOrder"] = order;
		}
		List<SpecialTermResult> list = new List<SpecialTermResult>(10);
		foreach (DataRow row in table.Table.Rows)
		{
			list.Add(new SpecialTermResult
			{
				Title = (row["Title"] as string),
				Url = (row["Url"] as string),
				Description = (row["Description"] as string),
				IsVisualBestBet = (bool)row["IsVisualBestBet"],
				RenderTemplateId = (row["RenderTemplateId"] as string),
				PiSearchResultId = (table.ContainsColumn("piSearchResultId") ? (row["piSearchResultId"] as string) : null)
			});
		}
		queryResult.SpecialTermResults.Results = list;
	}

	private static void MapCustomResults(ResultTable table, QueryResult queryResult, int order)
	{
		CustomResult customResult = new CustomResult();
		customResult.TableType = table.TableType;
		customResult.Properties = table.Properties_Client;
		customResult.ResultTitle = table.ResultTitle;
		customResult.ResultTitleUrl = table.ResultTitleUrl;
		customResult.GroupTemplateId = table.GroupTemplateId;
		customResult.ItemTemplateId = table.ItemTemplateId;
		customResult.Table = table.Table;
		CustomResult customResult2 = customResult;
		if (!SPKillSwitch.IsActivated(ResultTableCollection.TableOrderTaggingKillswitch, "2017-11-21", "TableOrderTaggingKillswitch"))
		{
			customResult2.Properties["MixedTableOrder"] = order;
		}
		if (queryResult.CustomResults == null)
		{
			queryResult.CustomResults = new List<CustomResult>(2);
		}
		queryResult.CustomResults.Add(customResult2);
	}

	private static QueryResult GetOrCreateQueryResult(ResultTable table, ResultTableCollection result, SearchResult mappedResult)
	{
		if (!mappedResult.TryGetQueryResult(table.QueryId, out var result2))
		{
			QueryResult queryResult = new QueryResult();
			queryResult.QueryId = table.QueryId;
			queryResult.QueryRuleId = table.QueryRuleId;
			result2 = queryResult;
			if (result.QueryId == null)
			{
				throw new ResultMapperException("The ResultTableCollection QueryId property is null");
			}
			if (result.QueryId.Equals(table.QueryId, StringComparison.OrdinalIgnoreCase))
			{
				mappedResult.PrimaryQueryResult = result2;
			}
			else
			{
				if (mappedResult.SecondaryQueryResults == null)
				{
					mappedResult.SecondaryQueryResults = new List<QueryResult>(2);
				}
				mappedResult.SecondaryQueryResults.Add(result2);
			}
		}
		return result2;
	}
}
