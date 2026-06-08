using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.Utilities;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class QueryLogProcessor
{
	private enum QueryResultType
	{
		NoInterleaving,
		Interleaving,
		Stacking
	}

	private const string LimitLoggedResultsKillswitchDate = "2017-2-1";

	private const string OnlyFulltextQueriesLoggedKillswitchDate = "2017-2-1";

	private const string OnlyAllocateImpressionsWhenLoggingKillswitchDate = "2017-11-14";

	private const string LogPrefix = "QueryLogProcessor: ";

	private const int O14ClicksTimeDiffSeconds = 2;

	private const int O14ClicksSearchCutOffTime = 6;

	private const string _fNameQCondition = "QueryConditionType";

	private static Guid LimitLoggedResultsKillswitch = new Guid("6571E330-120B-4302-B06D-E2140D3347B2");

	private static Guid OnlyFulltextQueriesLoggedKillswitch = new Guid("B488D15B-DC57-41C9-93DB-4CBC002259E4");

	private static Guid OnlyAllocateImpressionsWhenLoggingKillswitch = new Guid("2B034454-E525-460E-8E23-1660AEE703DF");

	public SearchServiceApplication searchApp { get; set; }

	public QueryLogProcessor(SearchServiceApplication ssa)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		searchApp = ssa;
	}

	internal static string NormalizeQueryString(string queryString)
	{
		if (string.IsNullOrEmpty(queryString))
		{
			return queryString;
		}
		return queryString.Replace('\t', ' ').Replace('\n', ' ').Replace('\r', ' ');
	}

	internal void RecordPageImpression(QueryProperties properties, ResultTableCollection results)
	{
		try
		{
			if (properties == null)
			{
				ULS.SendTraceTag(2201814u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "QueryLogProcessor: query properties are not passed. Skip logging page impression.");
				return;
			}
			Guid empty = Guid.Empty;
			empty = ((!(properties.PartitionId == Guid.Empty)) ? properties.PartitionId : SPServiceApplicationUtilities.DefaultPartitionId);
			string clientType = properties.ClientType;
			int num = 0;
			if (!string.IsNullOrEmpty(clientType))
			{
				num = searchApp.GetClientTypeId(clientType);
			}
			if (QueryClientTypeUtils.UIClientTypes.Contains(num))
			{
				num = 2;
			}
			bool flag = false;
			if (!SPKillSwitch.IsActivated(OnlyAllocateImpressionsWhenLoggingKillswitch, "2017-11-14", "OnlyAllocateImpressionsWhenLoggingKillswitch"))
			{
				if (num == 25 || num == 14 || num == 15 || num == 4 || num == 0 || clientType == "DLPSearch" || clientType == "HoverPanel")
				{
					ULS.SendTraceTag(4477387u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryLogProcessor: skip logging page impression for {0} query", clientType);
					return;
				}
			}
			else if (num == 25 || num == 14 || num == 15)
			{
				flag = true;
			}
			bool flag2 = true;
			if (!SPKillSwitch.IsActivated(OnlyFulltextQueriesLoggedKillswitch, "2017-2-1", "OnlyFulltextQueriesLoggedKillswitch") && (results == null || results.QueryTerms == null || results.QueryTerms.Length == 0 || (results.QueryTerms.Length == 1 && string.Equals("*", results.QueryTerms[0], StringComparison.Ordinal))))
			{
				flag2 = false;
			}
			PageImpressionInfo pageImpressionInfo = AsynchronousQueryLogger.GetInstance().AllocatePageImpression(searchApp, empty);
			if (pageImpressionInfo == null)
			{
				ULS.SendTraceTag(25715785u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryLogProcessor: query page impression details are not retrievable. Skip logging page impression.");
				return;
			}
			QueryLogPageImpression queryLogPageImpression = new QueryLogPageImpression();
			queryLogPageImpression.ClientType = num;
			if (properties.TryGetValue("AdvancedSearch", out var value))
			{
				bool result = false;
				if (value == null || !bool.TryParse(value.ToString(), out result))
				{
					if (value != null)
					{
						ULS.SendTraceTag(2131972u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryLogProcessor: boolean AdvancedSearch property cann't be parsed");
					}
					else
					{
						ULS.SendTraceTag(2488257u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryLogProcessor: boolean AdvancedSearch property is null");
					}
				}
				queryLogPageImpression.AdvancedSearch = result;
			}
			else
			{
				queryLogPageImpression.AdvancedSearch = false;
			}
			if (properties.TryGetValue("SuggestedQuery", out var value2))
			{
				bool result2 = false;
				if (value2 == null || !bool.TryParse(value2.ToString(), out result2))
				{
					if (value2 != null)
					{
						ULS.SendTraceTag(2131973u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryLogProcessor: boolean SuggestedQuery property cann't be parsed");
					}
					else
					{
						ULS.SendTraceTag(2488258u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryLogProcessor: boolean SuggestedQuery property in null");
					}
				}
				queryLogPageImpression.SuggestedQuery = result2;
			}
			else
			{
				queryLogPageImpression.SuggestedQuery = false;
			}
			if (properties.TryGetValue("QuerySession", out var value3))
			{
				Guid result3 = Guid.Empty;
				if (value3 == null || !Guid.TryParse(value3.ToString(), out result3))
				{
					if (value3 != null)
					{
						ULS.SendTraceTag(2131974u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryLogProcessor: Guid QuerySession property cann't be parsed: '{0}'", value3.ToString());
					}
					else
					{
						ULS.SendTraceTag(2488259u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryLogProcessor: Guid QuerySession property is null");
					}
				}
				queryLogPageImpression.SessionId = result3;
			}
			else
			{
				queryLogPageImpression.SessionId = Guid.Empty;
			}
			queryLogPageImpression.LCID = ((properties.Culture == null) ? 1033 : properties.Culture.LCID);
			queryLogPageImpression.QueryString = NormalizeQueryString(properties.OriginalQueryText);
			queryLogPageImpression.SearchTime = DateTime.UtcNow;
			queryLogPageImpression.OriginalSourceId = properties.SourceId;
			queryLogPageImpression.SiteGuid = properties.SiteId;
			if (!string.IsNullOrEmpty(properties.ImpressionID))
			{
				string[] array = properties.ImpressionID.Split('_');
				queryLogPageImpression.BasePageImpressionId = long.Parse(array[0], CultureInfo.InvariantCulture);
			}
			queryLogPageImpression.TenantId = empty;
			if (results != null && results.TriggeredRules != null)
			{
				queryLogPageImpression.QueryRules = results.TriggeredRules.ToArray();
			}
			if (properties is KeywordQueryProperties { RefinementFilters: not null } keywordQueryProperties && keywordQueryProperties.RefinementFilters.Count > 0)
			{
				string[] array2 = new string[keywordQueryProperties.RefinementFilters.Count];
				keywordQueryProperties.RefinementFilters.CopyTo(array2, 0);
				queryLogPageImpression.Refiners = string.Join(";", array2);
			}
			queryLogPageImpression.WebGuid = properties.WebId;
			queryLogPageImpression.UserName = SearchAdminUtils.GetCurrentUserName();
			if (results != null)
			{
				queryLogPageImpression.DidYouMean = results.SpellingSuggestion;
			}
			Version version = null;
			string version2 = QueryPipelineConstants.PropertiesContractVersionDefault.ToString();
			if (properties.TryGetValue("PropertiesContractVersion", out var value4) && value4 != null)
			{
				version2 = (string)value4;
			}
			version = new Version(version2);
			bool flag3 = false;
			if (SPSearchUtility.IsVersionO14(version) || SPSearchUtility.IsVersionO14point5(version))
			{
				flag3 = true;
			}
			int maxLoggedResults = -1;
			if (flag3)
			{
				maxLoggedResults = 10;
			}
			else if (!SPKillSwitch.IsActivated(LimitLoggedResultsKillswitch, "2017-2-1", "LimitLoggedResultsKillswitch") && SearchAdminUtils.IsSpo())
			{
				maxLoggedResults = 10;
			}
			if (results != null)
			{
				QueryResultType queryResultType = QueryResultType.NoInterleaving;
				if (results.Properties.ContainsKey("EnableInterleaving") && (bool)results.Properties["EnableInterleaving"])
				{
					queryResultType = QueryResultType.Interleaving;
				}
				else if (results.Properties.ContainsKey("EnableStacking") && (bool)results.Properties["EnableStacking"])
				{
					queryResultType = QueryResultType.Stacking;
				}
				int num2 = 0;
				Dictionary<Guid, byte> blockTypes = new Dictionary<Guid, byte>();
				Dictionary<NGenWrapper<byte>, int> blockResultsCount = new Dictionary<NGenWrapper<byte>, int>();
				Dictionary<string, ResultTableCollection.EnumerationPositionMap> dictionary = new Dictionary<string, ResultTableCollection.EnumerationPositionMap>();
				IEnumerator<ResultTable> enumeratorInternal = results.GetEnumeratorInternal(dictionary);
				enumeratorInternal.Reset();
				while (enumeratorInternal.MoveNext())
				{
					ResultTable current = enumeratorInternal.Current;
					if (current != null && !string.Equals(current.TableType, KnownTableTypes.RefinementResults, StringComparison.OrdinalIgnoreCase))
					{
						LogPageImpressionBlock(properties, queryLogPageImpression, properties.SourceId, results, current, dictionary, queryResultType, num2, blockTypes, blockResultsCount, maxLoggedResults);
					}
					num2++;
				}
			}
			QueryLogProcessorSLAPI.RecordPageImpressionSLAPI(properties, queryLogPageImpression, pageImpressionInfo, results);
			if (!flag && flag2 && !AsynchronousQueryLogger.GetInstance().IsPageImpressionDailyLimitExceeded(searchApp, empty))
			{
				pageImpressionInfo = AsynchronousQueryLogger.GetInstance().RecordPageImpression(queryLogPageImpression, pageImpressionInfo, searchApp);
				if (results != null)
				{
					string value5 = string.Format(CultureInfo.InvariantCulture, "{0}_{1}_{2}", new object[3] { pageImpressionInfo.PageImpressionId, pageImpressionInfo.PartitionBucket, queryLogPageImpression.LCID });
					results.Properties["piPageImpression"] = value5;
				}
			}
			if (!SPKillSwitch.IsActivated(OnlyAllocateImpressionsWhenLoggingKillswitch, "2017-11-14", "OnlyAllocateImpressionsWhenLoggingKillswitch") && !flag2 && results != null)
			{
				string value6 = string.Format(CultureInfo.InvariantCulture, "{0}_{1}_{2}", new object[3] { pageImpressionInfo.PageImpressionId, pageImpressionInfo.PartitionBucket, queryLogPageImpression.LCID });
				results.Properties["piPageImpression"] = value6;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1980178u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "QueryLogProcessor::RecordPageImpression--Exception: {0}", ex.ToString());
		}
	}

	private static void LogPageImpressionBlock(QueryProperties properties, QueryLogPageImpression pageImpression, Guid sourceId, ResultTableCollection results, ResultTable logTable, Dictionary<string, ResultTableCollection.EnumerationPositionMap> recordMap, QueryResultType queryResultType, int blockInd, Dictionary<Guid, byte> blockTypes, Dictionary<NGenWrapper<byte>, int> blockResultsCount, int maxLoggedResults = -1)
	{
		QueryLogPageImpressionBlock queryLogPageImpressionBlock = null;
		bool flag = (string.Equals(sourceId.ToString(), "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", StringComparison.OrdinalIgnoreCase) ? true : false);
		string tableType = logTable.TableType;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		if (string.Equals(tableType, KnownTableTypes.RelevantResults, StringComparison.OrdinalIgnoreCase))
		{
			if (!string.Equals(properties.Id, logTable.QueryId, StringComparison.OrdinalIgnoreCase))
			{
				queryLogPageImpressionBlock = GetBlockFeatures(logTable, pageImpression.QueryString, blockInd);
			}
			else
			{
				queryLogPageImpressionBlock = new QueryLogPageImpressionBlock();
				queryLogPageImpressionBlock.BlockId = PageImpressionConstants.RelevantBlockId;
				queryLogPageImpressionBlock.BlockType = 2;
				queryLogPageImpressionBlock.BlockPosition = blockInd;
				queryLogPageImpressionBlock.TotalResultsCount = logTable.Table.Rows.Count;
				flag4 = true;
			}
		}
		else
		{
			queryLogPageImpressionBlock = new QueryLogPageImpressionBlock();
			byte blockType = byte.MaxValue;
			queryLogPageImpressionBlock.BlockId = GetDefaultBlockId(tableType, out blockType);
			if (blockType < byte.MaxValue)
			{
				queryLogPageImpressionBlock.BlockType = blockType;
			}
			queryLogPageImpressionBlock.BlockPosition = blockInd;
			queryLogPageImpressionBlock.TotalResultsCount = logTable.Table.Rows.Count;
			if (queryResultType == QueryResultType.Stacking)
			{
				queryResultType = QueryResultType.Interleaving;
			}
		}
		if (queryLogPageImpressionBlock.BlockId == Guid.Empty)
		{
			return;
		}
		if (queryLogPageImpressionBlock.BlockType == byte.MaxValue)
		{
			byte value = byte.MaxValue;
			if (!blockTypes.TryGetValue(queryLogPageImpressionBlock.BlockId, out value))
			{
				if (blockTypes.Count + 100 > 255)
				{
					return;
				}
				value = (byte)(blockTypes.Count + 100);
				blockTypes.Add(queryLogPageImpressionBlock.BlockId, value);
			}
			queryLogPageImpressionBlock.BlockType = value;
		}
		int value2 = 0;
		if (!blockResultsCount.TryGetValue(queryLogPageImpressionBlock.BlockType, out value2))
		{
			blockResultsCount.Add(queryLogPageImpressionBlock.BlockType, 0);
		}
		queryLogPageImpressionBlock.BlockSet = (byte)(flag ? 1 : 0);
		queryLogPageImpressionBlock.ResultsOrder = 0;
		if (logTable.RowCount > 0)
		{
			AddPageImpressionColumn(logTable);
			DataTable table = logTable.Table;
			int num = -1;
			int num2 = -1;
			int num3 = -1;
			int num4 = -1;
			int num5 = -1;
			int num6 = -1;
			int num7 = -1;
			int num8 = -1;
			int num9 = -1;
			int num10 = -1;
			if (!flag)
			{
				num3 = table.Columns.IndexOf("Title");
				if (num3 == -1)
				{
					num3 = table.Columns.IndexOf("PreferredName");
				}
				num2 = table.Columns.IndexOf("Path");
			}
			else
			{
				num3 = table.Columns.IndexOf("PreferredName");
				num2 = table.Columns.IndexOf("Path");
			}
			num4 = table.Columns.IndexOf("ResultTypeIdList");
			num5 = table.Columns.IndexOf("deeplinks");
			num = table.Columns.IndexOf("Rank");
			num6 = table.Columns.IndexOf("DocId");
			num7 = table.Columns.IndexOf("SiteId");
			num8 = table.Columns.IndexOf("WebId");
			num9 = table.Columns.IndexOf("ListId");
			num10 = table.Columns.IndexOf("UniqueId");
			if (num2 == -1)
			{
				num2 = table.Columns.IndexOf("Url");
			}
			if (num2 == -1 || num3 == -1)
			{
				ULS.SendTraceTag(1980179u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryLogProcessor::LogPageImpressionBlock results skip. Block={0}, clPath=<name>{1}</name>", tableType, num2);
				return;
			}
			ResultTable resultTable = null;
			ResultTableCollection.EnumerationPositionMap origTableMap = null;
			if (queryResultType != QueryResultType.Stacking)
			{
				resultTable = AddPageImpressionColumn(results, logTable.QueryId, logTable.TableType);
				if (queryResultType != QueryResultType.NoInterleaving)
				{
					origTableMap = recordMap[ResultTableCollection.EnumerationPositionMap.FormatKey(logTable.TableType, logTable.QueryId)];
				}
				AddBlockType(resultTable, queryLogPageImpressionBlock.BlockType);
				AddBlockType(logTable, queryLogPageImpressionBlock.BlockType);
			}
			if (flag4 || string.Equals(tableType, KnownTableTypes.RelevantResults, StringComparison.OrdinalIgnoreCase) || string.Equals(tableType, KnownTableTypes.SpecialTermResults, StringComparison.OrdinalIgnoreCase) || string.Equals(tableType, KnownTableTypes.PersonalFavoriteResults, StringComparison.OrdinalIgnoreCase))
			{
				flag3 = true;
			}
			if (flag4 || string.Equals(tableType, KnownTableTypes.RelevantResults, StringComparison.OrdinalIgnoreCase) || string.Equals(tableType, KnownTableTypes.SpecialTermResults, StringComparison.OrdinalIgnoreCase))
			{
				flag2 = true;
			}
			int startRow = properties.StartRow;
			int num11 = table.Rows.Count;
			if (maxLoggedResults >= 0 && num11 > maxLoggedResults)
			{
				num11 = maxLoggedResults;
			}
			for (int i = 0; i < num11; i++)
			{
				int num12 = i + startRow + value2;
				if (flag3)
				{
					QueryLogPageImpressionResult queryLogPageImpressionResult = new QueryLogPageImpressionResult();
					queryLogPageImpressionResult.BlockType = queryLogPageImpressionBlock.BlockType;
					queryLogPageImpressionResult.ResultPosition = num12;
					if (!table.Rows[i].IsNull(num2))
					{
						queryLogPageImpressionResult.Url = (string)table.Rows[i][num2];
					}
					else
					{
						ULS.SendTraceTag(2213335u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryLogProcessor::LogPageImpressionBlock skip result {0} because Url is null. Block={1}, clPath=<name>{2}</name>", i, tableType, num2);
					}
					if (!table.Rows[i].IsNull(num3))
					{
						queryLogPageImpressionResult.Title = (string)table.Rows[i][num3];
					}
					queryLogPageImpressionResult.SubResultIndex = 0;
					double score = 0.0;
					if (num >= 0 && !table.Rows[i].IsNull(num))
					{
						score = GetResultScore(table.Rows[i][num]);
					}
					queryLogPageImpressionResult.Score = score;
					if (num6 >= 0 && !table.Rows[i].IsNull(num6))
					{
						queryLogPageImpressionResult.DocId = (long)table.Rows[i][num6];
					}
					if (num7 >= 0 && !table.Rows[i].IsNull(num7))
					{
						queryLogPageImpressionResult.SiteId = table.Rows[i][num7].ToString();
					}
					if (num8 >= 0 && !table.Rows[i].IsNull(num8))
					{
						queryLogPageImpressionResult.WebId = table.Rows[i][num8].ToString();
					}
					if (num9 >= 0 && !table.Rows[i].IsNull(num9))
					{
						queryLogPageImpressionResult.ListId = table.Rows[i][num9].ToString();
					}
					if (num10 >= 0 && !table.Rows[i].IsNull(num10))
					{
						queryLogPageImpressionResult.UniqueId = table.Rows[i][num10].ToString();
					}
					if (num4 >= 0 && !table.Rows[i].IsNull(num4))
					{
						string text = (string)table.Rows[i][num4];
						string[] array = text.Split(';');
						string[] array2 = array;
						foreach (string text2 in array2)
						{
							int result = -1;
							if (!string.IsNullOrEmpty(text2) && !int.TryParse(text2, out result))
							{
								ULS.SendTraceTag(1980180u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryLogProcessor::LogPageImpressionBlock can't parse result type '{0}'. Block={1}, clPath=<name>{2}</name>", text2, tableType, num2);
							}
							if (result >= 0)
							{
								queryLogPageImpressionResult.ResultTypes.Add(result);
							}
						}
					}
					pageImpression.Results.Add(queryLogPageImpressionResult);
					if (num5 >= 0 && !table.Rows[i].IsNull(num5))
					{
						byte b = 1;
						List<string> list = ParseDeepLinkResults((string)table.Rows[i][num5]);
						for (int k = 0; k < list.Count; k += 2)
						{
							QueryLogPageImpressionResult queryLogPageImpressionResult2 = new QueryLogPageImpressionResult();
							queryLogPageImpressionResult2.BlockType = queryLogPageImpressionBlock.BlockType;
							queryLogPageImpressionResult2.ResultPosition = num12;
							queryLogPageImpressionResult2.Url = list[k];
							queryLogPageImpressionResult2.Title = null;
							queryLogPageImpressionResult2.SubResultIndex = b;
							queryLogPageImpressionResult2.Score = 0.0;
							pageImpression.Results.Add(queryLogPageImpressionResult2);
							b++;
						}
					}
				}
				string resultClickId = ((!flag3) ? string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { -1, 0 }) : string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
				{
					num12,
					flag2 ? 1 : 0
				}));
				SetClickData(results, queryResultType, recordMap, origTableMap, logTable, i, resultTable, resultClickId, queryLogPageImpressionBlock.BlockType);
			}
			value2 += num11;
			blockResultsCount[queryLogPageImpressionBlock.BlockType] = value2;
		}
		pageImpression.Blocks.Add(queryLogPageImpressionBlock);
	}

	private static void SetClickData(ResultTableCollection results, QueryResultType queryResultType, Dictionary<string, ResultTableCollection.EnumerationPositionMap> recordMap, ResultTableCollection.EnumerationPositionMap origTableMap, ResultTable logTable, int rowInd, ResultTable origResultTable, string resultClickId, byte blockType)
	{
		if (queryResultType == QueryResultType.Stacking)
		{
			DataTable table = logTable.Table;
			int num = table.Columns.IndexOf("QueryId");
			if (num < 0)
			{
				ULS.SendTraceTag(2451668u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryLogProcessor::SetClickData can't find QueryId column for stacked results");
				return;
			}
			string text = string.Empty;
			if (!table.Rows[rowInd].IsNull(num))
			{
				text = (string)table.Rows[rowInd][num];
			}
			if (string.IsNullOrEmpty(text))
			{
				origResultTable = AddPageImpressionColumn(results, logTable.QueryId, logTable.TableType);
				origTableMap = recordMap[ResultTableCollection.EnumerationPositionMap.FormatKey(logTable.TableType, logTable.QueryId)];
			}
			else
			{
				origResultTable = AddPageImpressionColumn(results, text, logTable.TableType);
				origTableMap = recordMap[ResultTableCollection.EnumerationPositionMap.FormatKey(logTable.TableType, text)];
			}
			AddBlockType(origResultTable, blockType);
			AddBlockType(logTable, blockType);
		}
		if (origTableMap == null)
		{
			AddClickInfo(origResultTable, rowInd, resultClickId);
			AddClickInfo(logTable, rowInd, resultClickId);
		}
		else if (origResultTable != null)
		{
			int rowPosition = origTableMap.GetRowPosition(logTable.Table.Rows[rowInd]);
			AddClickInfo(origResultTable, rowPosition, resultClickId);
			AddClickInfo(logTable, rowInd, resultClickId);
		}
	}

	private static void AddBlockType(ResultTable resultTable, byte blockType)
	{
		if (resultTable != null && !resultTable.Properties.ContainsKey("piPageImpressionBlockType"))
		{
			resultTable.Properties["piPageImpressionBlockType"] = blockType;
		}
	}

	private static void AddClickInfo(ResultTable resultTable, int row, string clickInfo)
	{
		if (resultTable != null)
		{
			if (row < 0 || row >= resultTable.Table.Rows.Count)
			{
				throw new ArgumentOutOfRangeException("row");
			}
			resultTable.Table.Rows[row]["piSearchResultId"] = clickInfo;
		}
	}

	private static ResultTable AddPageImpressionColumn(ResultTableCollection results, string queryId, string tableType)
	{
		ResultTable resultTable = results.Filter(queryId, "TableType", tableType).FirstOrDefault();
		return AddPageImpressionColumn(resultTable);
	}

	private static ResultTable AddPageImpressionColumn(ResultTable resultTable)
	{
		if (resultTable != null)
		{
			DataTable table = resultTable.Table;
			if (!table.Columns.Contains("piSearchResultId"))
			{
				table.Columns.Add("piSearchResultId");
				resultTable.Table = table;
			}
			return resultTable;
		}
		return null;
	}

	internal static Guid GetDefaultBlockId(string tableType, out byte blockType)
	{
		blockType = byte.MaxValue;
		if (PageImpressionConstants.BlockTypeToId.ContainsKey(tableType))
		{
			blockType = PageImpressionConstants.BlockTypeToId[tableType].Value.Key;
			return PageImpressionConstants.BlockTypeToId[tableType].Value.Value;
		}
		return Guid.Empty;
	}

	internal static List<string> ParseDeepLinkResults(string DeepLinkData)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(DeepLinkData))
		{
			return list;
		}
		string[] array = DeepLinkData.Split(' ');
		StringBuilder stringBuilder = new StringBuilder();
		string[] array2 = array;
		foreach (string text in array2)
		{
			stringBuilder.Clear();
			for (int j = 0; j < text.Length; j++)
			{
				if (text[j] == '%')
				{
					if (j + 1 < text.Length && text[j + 1] == '%')
					{
						stringBuilder.Append('%');
						j++;
					}
					else if (j + 2 < text.Length && text[j + 1] == '2' && text[j + 2] == '0')
					{
						stringBuilder.Append(' ');
						j += 2;
					}
					else
					{
						stringBuilder.Append('%');
					}
				}
				else
				{
					stringBuilder.Append(text[j]);
				}
			}
			list.Add(stringBuilder.ToString());
		}
		return list;
	}

	private static double GetResultScore(object rankField)
	{
		double result = 0.0;
		try
		{
			result = Convert.ToDouble(rankField, CultureInfo.InvariantCulture);
		}
		catch (InvalidCastException)
		{
		}
		catch (FormatException)
		{
		}
		catch (OverflowException)
		{
		}
		return result;
	}

	private static Guid GetBlockId(ResultTable rt, out byte blockType)
	{
		Guid empty = Guid.Empty;
		blockType = byte.MaxValue;
		if (rt.QueryId != null)
		{
			return Guid.Parse(rt.QueryId);
		}
		return GetDefaultBlockId(rt.TableType, out blockType);
	}

	internal static QueryLogPageImpressionBlock GetBlockFeatures(ResultTable rt, string userQuery, int blockIndex)
	{
		return GetBlockFeatures(rt, userQuery, blockIndex, loggingImpression: true, -1);
	}

	internal static QueryLogPageImpressionBlock GetBlockFeatures(ResultTable rt, string userQuery, int blockIndex, bool loggingImpression, int lcid)
	{
		QueryLogPageImpressionBlock queryLogPageImpressionBlock = new QueryLogPageImpressionBlock();
		try
		{
			byte blockType = byte.MaxValue;
			Guid blockId = GetBlockId(rt, out blockType);
			if (loggingImpression)
			{
				queryLogPageImpressionBlock.BlockPosition = blockIndex;
			}
			else
			{
				queryLogPageImpressionBlock.QueryHash = QueryLogUtility.GetHash(Ranking.CrcInit.Crc, userQuery, lcid);
				queryLogPageImpressionBlock.BlockPosition = 0;
			}
			queryLogPageImpressionBlock.BlockId = blockId;
			queryLogPageImpressionBlock.BlockType = blockType;
			if (rt.Properties.ContainsKey("QueryConditionType") && rt.Properties["QueryConditionType"] != null)
			{
				QueryConditionType queryConditionRuleType = (QueryConditionType)rt.Properties["QueryConditionType"];
				queryLogPageImpressionBlock.QueryConditionRuleType = (short)queryConditionRuleType;
			}
			queryLogPageImpressionBlock.TotalResultsCount = rt.Table.Rows.Count;
			if (rt.Properties.ContainsKey("ExtNovelDupe"))
			{
				queryLogPageImpressionBlock.ExternalNovelOrDupe = (QueryLogPageImpressionBlock.ExtNovelDupe)rt.Properties["ExtNovelDupe"];
			}
			else
			{
				queryLogPageImpressionBlock.ExternalNovelOrDupe = QueryLogPageImpressionBlock.ExtNovelDupe.Novel;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1980181u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryLogProcessor: GetClickPredictFeatures error: {0}", ex.ToString());
		}
		return queryLogPageImpressionBlock;
	}

	public void ProcessRawQueryLogs()
	{
		ULS.SendTraceTag(1626249u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QueryLogProcessor: MoveFromUnprocessedToTemp.");
		MoveFromUnprocessedToTemp(searchApp);
		ULS.SendTraceTag(1626250u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QueryLogProcessor: ProcessDocs.");
		try
		{
			ProcessDocs(searchApp);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2381154u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryLogProcessor: ProcessDocs error: {0}", ex.ToString());
		}
		ULS.SendTraceTag(1626251u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QueryLogProcessor: AssignDocIdsToResults.");
		try
		{
			AssignDocIdsToResults(searchApp);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2381155u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryLogProcessor: AssignDocIdsToResults error: {0}", ex2.ToString());
		}
		ULS.SendTraceTag(2213336u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QueryLogProcessor: ProcessO14Clicks.");
		try
		{
			ProcessO14Clicks(searchApp);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(2381184u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryLogProcessor: ProcessO14Clicks error: {0}", ex3.ToString());
		}
		ULS.SendTraceTag(1626252u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QueryLogProcessor: PostProcess.");
		PostProcess(searchApp);
	}

	internal static void MoveFromUnprocessedToTemp(SearchServiceApplication searchApp)
	{
		List<IAsyncResult> list = new List<IAsyncResult>();
		try
		{
			foreach (LinksStore item2 in (IEnumerable<LinksStore>)searchApp.LinksStores)
			{
				ULS.SendTraceTag(1626253u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QueryLogProcessor: MoveFromUnprocessedToTemp in links store: server {0}, database {1}", ((SPPersistedObject)((SPDatabase)item2.Database).Server).Name, ((SPPersistedObject)item2.Database).Name);
				AsyncSqlSession asyncSqlSession = new AsyncSqlSession(item2.Database.SqlSession);
				using SqlCommand sqlCommand = new SqlCommand("proc_MSS_QLog_MoveUnprocToTemp");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandTimeout = 60;
				IAsyncResult item = asyncSqlSession.BeginExecuteNonQuery(asyncSqlSession, null, sqlCommand);
				list.Add(item);
			}
		}
		catch (SqlException ex)
		{
			AsyncSqlSession.WaitAllAsyncResults(list);
			ULS.SendTraceTag(1626254u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryLogProcessor: Error in MoveFromUnprocessedToTemp {0} : {1}", ((SPPersistedObject)searchApp).Name, ex.ToString());
			throw;
		}
		catch (InvalidOperationException ex2)
		{
			AsyncSqlSession.WaitAllAsyncResults(list);
			ULS.SendTraceTag(1626255u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryLogProcessor: Error in MoveFromUnprocessedToTemp {0} : {1}", ((SPPersistedObject)searchApp).Name, ex2.ToString());
			throw;
		}
		finally
		{
			if (list != null && list.Count > 0)
			{
				AsyncSqlSession.WaitAllAsyncResults(list);
				foreach (IAsyncResult item3 in list)
				{
					if (item3 is AsyncReaderRequest ar)
					{
						AsyncSqlSession.EndExecuteNonQuery(ar);
					}
				}
			}
		}
	}

	private static int InitializeNextDocId(SearchServiceApplication searchApp, int poolSize)
	{
		int nextDocIdFromLinkStore = GetNextDocIdFromLinkStore(searchApp);
		try
		{
			SqlSession searchSettingsStoreSqlSession = searchApp.SearchSettingsStoreSqlSession;
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_QLog_SetNextDocId");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@nextDocId", nextDocIdFromLinkStore + poolSize));
			sqlCommand.CommandTimeout = 1800;
			using SqlDataReader sqlDataReader = searchSettingsStoreSqlSession.ExecuteReader(sqlCommand);
			if (!sqlDataReader.Read())
			{
				throw new InvalidOperationException("QueryLogProcessor: Failed to initialize nextDocId.");
			}
			_ = (int)sqlDataReader[0];
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7450636u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryLogProcessor: Failed to initialize nextDocId: {0}", ex.ToString());
		}
		return nextDocIdFromLinkStore;
	}

	private static int GetNextDocId(SearchServiceApplication searchApp, int poolSize = 1)
	{
		int num = -1;
		try
		{
			num = GetNextDocIdFromSearchAdmin(searchApp, poolSize);
			if (num == 0)
			{
				num = InitializeNextDocId(searchApp, poolSize);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7450637u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryLogProcessor: Failed to get nextDocId from SearchAdmin. Fetching from LinkDB: {0}", ex.ToString());
			num = GetNextDocIdFromLinkStore(searchApp);
		}
		return num;
	}

	private static int GetNextDocIdFromSearchAdmin(SearchServiceApplication searchApp, int poolSize)
	{
		int num = -1;
		SqlSession searchSettingsStoreSqlSession = searchApp.SearchSettingsStoreSqlSession;
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_QLog_AllocateDocIds");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@numIds", poolSize));
		sqlCommand.CommandTimeout = 1800;
		using SqlDataReader sqlDataReader = searchSettingsStoreSqlSession.ExecuteReader(sqlCommand);
		if (sqlDataReader.Read())
		{
			return (int)sqlDataReader[0];
		}
		throw new InvalidOperationException("QueryLogProcessor: Failed to allocate DocIds. NextId wasn't returned.");
	}

	private static int GetNextDocIdFromLinkStore(SearchServiceApplication searchApp)
	{
		int num = -1;
		foreach (LinksStore item in (IEnumerable<LinksStore>)searchApp.LinksStores)
		{
			SqlSession sqlSession = item.Database.SqlSession;
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_QLog_GetMaxDocId");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandTimeout = 1800;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read() && sqlDataReader[0] != DBNull.Value)
			{
				int num2 = (int)sqlDataReader[0];
				if (num2 > num)
				{
					num = num2;
				}
			}
		}
		return num + 1;
	}

	internal static void ProcessDocs(SearchServiceApplication searchApp)
	{
		foreach (LinksStore item in (IEnumerable<LinksStore>)searchApp.LinksStores)
		{
			SqlSession sqlSession = item.Database.SqlSession;
			int num = 0;
			using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_QLog_ProcessDocsResolveExisting"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandTimeout = 1800;
				using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
				if (!sqlDataReader.Read())
				{
					throw new InvalidOperationException("QueryLogProcessor: Failed to read number of new documents.");
				}
				num = (int)sqlDataReader[0];
			}
			if (num > 0)
			{
				int nextDocId = GetNextDocId(searchApp, num);
				if (nextDocId == -1)
				{
					throw new InvalidOperationException("QueryLogProcessor: Failed to get new value for nextDocId");
				}
				using SqlCommand sqlCommand2 = new SqlCommand("proc_MSS_QLog_ProcessDocsInsertNew");
				sqlCommand2.CommandType = CommandType.StoredProcedure;
				sqlCommand2.Parameters.Add("@NewDocIdStartInd", SqlDbType.Int).Value = nextDocId;
				sqlCommand2.CommandTimeout = 1800;
				sqlSession.ExecuteNonQuery(sqlCommand2);
			}
		}
	}

	internal static void AssignDocIdsToResults(SearchServiceApplication searchApp)
	{
		using DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		List<IAsyncResult> list = new List<IAsyncResult>();
		try
		{
			foreach (LinksStore item3 in (IEnumerable<LinksStore>)searchApp.LinksStores)
			{
				ULS.SendTraceTag(1626256u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QueryLogProcessor: AssignDocIdsToResults get map in links store: server {0}, database {1}", ((SPPersistedObject)((SPDatabase)item3.Database).Server).Name, ((SPPersistedObject)item3.Database).Name);
				AsyncSqlSession asyncSqlSession = new AsyncSqlSession(item3.Database.SqlSession);
				using SqlCommand sqlCommand = new SqlCommand("proc_MSS_QLog_GetSearchResult2DocMap");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandTimeout = 300;
				IAsyncResult item = asyncSqlSession.BeginExecuteReader(null, null, sqlCommand, CommandBehavior.Default);
				list.Add(item);
			}
		}
		catch (SqlException ex)
		{
			AsyncSqlSession.WaitAllAsyncResults(list);
			ULS.SendTraceTag(1626257u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryLogProcessor: Error in AssignDocIdsToResults {0} : {1}", ((SPPersistedObject)searchApp).Name, ex.ToString());
			throw;
		}
		catch (InvalidOperationException ex2)
		{
			AsyncSqlSession.WaitAllAsyncResults(list);
			ULS.SendTraceTag(1626258u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryLogProcessor: Error in AssignDocIdsToResults {0} : {1}", ((SPPersistedObject)searchApp).Name, ex2.ToString());
			throw;
		}
		finally
		{
			if (list != null && list.Count > 0)
			{
				AsyncSqlSession.WaitAllAsyncResults(list);
				foreach (IAsyncResult item4 in list)
				{
					AsyncReaderRequest asyncReaderRequest = item4 as AsyncReaderRequest;
					if (asyncReaderRequest != null)
					{
						using DataReaderAdapter dataReaderAdapter = new DataReaderAdapter();
						using SqlDataReader dataReader = AsyncSqlSession.EndExecuteReader(asyncReaderRequest);
						dataReaderAdapter.FillFromReader(dataTable, dataReader);
					}
					asyncReaderRequest.Connection.Close();
				}
			}
		}
		if (dataTable.Rows.Count <= 0)
		{
			return;
		}
		ULS.SendTraceTag(1626259u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QueryLogProcessor: AssignDocIdsToResults map contains {0} items", dataTable.Rows.Count);
		list = new List<IAsyncResult>();
		int num = 0;
		try
		{
			foreach (LinksStore item5 in (IEnumerable<LinksStore>)searchApp.LinksStores)
			{
				ULS.SendTraceTag(1626260u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QueryLogProcessor: AssignDocIdsToResults apply map in links store: server {0}, database {1}", ((SPPersistedObject)((SPDatabase)item5.Database).Server).Name, ((SPPersistedObject)item5.Database).Name);
				AsyncSqlSession asyncSqlSession2 = new AsyncSqlSession(item5.Database.SqlSession);
				using SqlCommand sqlCommand2 = new SqlCommand("proc_MSS_QLog_ApplySearchResult2DocMap");
				sqlCommand2.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand2.Parameters.AddWithValue("searchResult2DocMap", dataTable);
				sqlParameter.SqlDbType = SqlDbType.Structured;
				sqlCommand2.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
				sqlCommand2.CommandTimeout = 300;
				IAsyncResult item2 = asyncSqlSession2.BeginExecuteNonQuery(asyncSqlSession2, null, sqlCommand2);
				list.Add(item2);
			}
		}
		catch (SqlException ex3)
		{
			AsyncSqlSession.WaitAllAsyncResults(list);
			ULS.SendTraceTag(1626261u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryLogProcessor: Error in AssignDocIdsToResults {0} : {1}", ((SPPersistedObject)searchApp).Name, ex3.ToString());
			throw;
		}
		catch (InvalidOperationException ex4)
		{
			AsyncSqlSession.WaitAllAsyncResults(list);
			ULS.SendTraceTag(1626262u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryLogProcessor: Error in AssignDocIdsToResults {0} : {1}", ((SPPersistedObject)searchApp).Name, ex4.ToString());
			throw;
		}
		finally
		{
			if (list != null && list.Count > 0)
			{
				AsyncSqlSession.WaitAllAsyncResults(list);
				foreach (IAsyncResult item6 in list)
				{
					if (item6 is AsyncReaderRequest asyncReaderRequest2)
					{
						AsyncSqlSession.EndExecuteNonQuery(asyncReaderRequest2);
						num = (int)asyncReaderRequest2.Command.Parameters["@ReturnValue"].Value;
					}
				}
			}
		}
		if (num > 0)
		{
			ULS.SendTraceTag(2213337u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryLogProcessor: AssignDocIdsToResults failed to resolve {0} document ids.", num);
		}
	}

	internal static void ProcessO14Clicks(SearchServiceApplication searchApp)
	{
		List<IAsyncResult> list = new List<IAsyncResult>();
		try
		{
			foreach (LinksStore item2 in (IEnumerable<LinksStore>)searchApp.LinksStores)
			{
				ULS.SendTraceTag(2213338u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QueryLogProcessor: ProcessO14Clicks in links store: server {0}, database {1}", ((SPPersistedObject)((SPDatabase)item2.Database).Server).Name, ((SPPersistedObject)item2.Database).Name);
				AsyncSqlSession asyncSqlSession = new AsyncSqlSession(item2.Database.SqlSession);
				using SqlCommand sqlCommand = new SqlCommand("proc_MSS_QLog_ProcessO14Clicks");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@timeDiffSeconds", SqlDbType.Int).Value = 2;
				sqlCommand.Parameters.Add("@cutOffTimeMinutes", SqlDbType.Int).Value = 6;
				sqlCommand.CommandTimeout = 60;
				IAsyncResult item = asyncSqlSession.BeginExecuteNonQuery(asyncSqlSession, null, sqlCommand);
				list.Add(item);
			}
		}
		catch (SqlException ex)
		{
			AsyncSqlSession.WaitAllAsyncResults(list);
			ULS.SendTraceTag(2213339u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryLogProcessor: Error in ProcessO14Clicks {0} : {1}", ((SPPersistedObject)searchApp).Name, ex.ToString());
			throw;
		}
		catch (InvalidOperationException ex2)
		{
			AsyncSqlSession.WaitAllAsyncResults(list);
			ULS.SendTraceTag(2213340u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryLogProcessor: Error in ProcessO14Clicks {0} : {1}", ((SPPersistedObject)searchApp).Name, ex2.ToString());
			throw;
		}
		finally
		{
			if (list != null && list.Count > 0)
			{
				AsyncSqlSession.WaitAllAsyncResults(list);
				foreach (IAsyncResult item3 in list)
				{
					if (item3 is AsyncReaderRequest ar)
					{
						AsyncSqlSession.EndExecuteNonQuery(ar);
					}
				}
			}
		}
	}

	internal static void PostProcess(SearchServiceApplication searchApp)
	{
		List<IAsyncResult> list = new List<IAsyncResult>();
		try
		{
			foreach (LinksStore item2 in (IEnumerable<LinksStore>)searchApp.LinksStores)
			{
				ULS.SendTraceTag(1626263u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QueryLogProcessor: PostProcess in links store: server {0}, database {1}", ((SPPersistedObject)((SPDatabase)item2.Database).Server).Name, ((SPPersistedObject)item2.Database).Name);
				AsyncSqlSession asyncSqlSession = new AsyncSqlSession(item2.Database.SqlSession);
				using SqlCommand sqlCommand = new SqlCommand("proc_MSS_QLog_PostProcDocs");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandTimeout = 60;
				IAsyncResult item = asyncSqlSession.BeginExecuteNonQuery(asyncSqlSession, null, sqlCommand);
				list.Add(item);
			}
		}
		catch (SqlException ex)
		{
			AsyncSqlSession.WaitAllAsyncResults(list);
			ULS.SendTraceTag(1626269u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryLogProcessor: Error in PostProcess {0} : {1}", ((SPPersistedObject)searchApp).Name, ex.ToString());
			throw;
		}
		catch (InvalidOperationException ex2)
		{
			AsyncSqlSession.WaitAllAsyncResults(list);
			ULS.SendTraceTag(1626310u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryLogProcessor: Error in PostProcess {0} : {1}", ((SPPersistedObject)searchApp).Name, ex2.ToString());
			throw;
		}
		finally
		{
			if (list != null && list.Count > 0)
			{
				AsyncSqlSession.WaitAllAsyncResults(list);
				foreach (IAsyncResult item3 in list)
				{
					if (item3 is AsyncReaderRequest ar)
					{
						AsyncSqlSession.EndExecuteNonQuery(ar);
					}
				}
			}
		}
	}

	internal static void RemoveQueryLoggingForTenant(LinksStore linkStore, Guid tenantId)
	{
		ULS.SendTraceTag(2392352u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QueryLogProcessor:  Removing tenant {0} data from {1}", tenantId, linkStore.Name);
		SqlSession sqlSession = linkStore.Database.SqlSession;
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_QLog_RemoveTenantData");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@tenantId", SqlDbType.UniqueIdentifier)).Value = tenantId;
		sqlSession.ExecuteNonQuery(sqlCommand);
	}
}
