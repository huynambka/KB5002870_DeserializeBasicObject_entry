using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class ResultsMixerEvaluator : QueryPipelineEvaluatorBase<ResultsMixerOperator>
{
	internal class BlockInfo
	{
		internal string QueryId { get; set; }

		internal bool Pinned { get; set; }

		internal int Order { get; set; }

		internal int RowCount
		{
			get
			{
				if (RTable == null)
				{
					return 0;
				}
				return RTable.RowCount;
			}
		}

		internal ResultTable RTable { get; set; }

		internal double PrCk { get; set; }

		internal string Title
		{
			get
			{
				if (RTable == null)
				{
					return "";
				}
				return (string)RTable.Properties["ResultTitle"];
			}
		}

		internal DataRow InterleavedRow { get; set; }

		internal BlockInfo(ResultBlockRoutingRecord record, Dictionary<string, ResultTableCollection> results)
		{
			QueryId = record.QueryId;
			Pinned = record.AlwaysShow;
			RTable = GetResultTableFromQueryId(results, record.QueryId);
			Order = record.ResultBlockOrder;
		}

		internal string LogString()
		{
			return string.Format("QueryId:{0} \tPrCk:{1:F3} \t{2} \tOrder:{3} \tRowCount:{4} \t{5} \r\n", QueryId, PrCk, Pinned ? "Pinned" : "Floating", Order, RowCount, Title);
		}

		internal static string SubstrateLogString(string substrateQueryId, Dictionary<string, ResultTableCollection> results)
		{
			string text = null;
			ResultTable resultTableFromQueryId = GetResultTableFromQueryId(results, substrateQueryId);
			if (resultTableFromQueryId != null)
			{
				int rowCount = GetResultTableFromQueryId(results, substrateQueryId).RowCount;
				return $"QueryId:{substrateQueryId} \tRowCount:{rowCount}\t Substrate\r\n";
			}
			return $"QueryId:{substrateQueryId} \tRowCount:0\t Substrate\r\n";
		}

		internal static ResultTable GetResultTableFromQueryId(Dictionary<string, ResultTableCollection> results, string queryId)
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected O, but got Unknown
			ResultTable val = null;
			ResultTableCollection value = null;
			results.TryGetValue(queryId, out value);
			if (value != null)
			{
				val = value.Filter("TableType", KnownTableTypes.RelevantResults).FirstOrDefault();
				if (val != null && val.RowCount == 0)
				{
					val = null;
				}
			}
			return val;
		}
	}

	private sealed class ResultsMixerProducer : QueryPipelineProducerBase<ResultsMixerOperator>
	{
		private enum SlotType
		{
			Top,
			Substrate1,
			Middle,
			Substrate2,
			Bottom,
			Substrate3,
			None
		}

		private enum BlockDedupeMode
		{
			None,
			OnlySubstrate,
			Full,
			FullAndRemoveBlockIfTopResultDeduped
		}

		private int _queryRouterFieldPosition;

		private int _correlationIdInputFieldPosition;

		private int _queryIdFieldPosition;

		private int _rowLimitFieldPosition;

		private bool _pathMissingErrorLogged;

		private IUpdateableResultTableCollectionField resultField;

		private double[] ckPrThresholds = new double[6] { 0.5, 1.0, 0.18, 1.0, 0.0, 1.0 };

		public static Random _random = new Random();

		private static List<string> ResultBlockColumnsToDump = new List<string> { "DocId", "Path" };

		private static List<string> RefinementResultsColumnsToDump = new List<string> { "RefinerName", "RefinementValue", "RefinementCount" };

		private static List<string> PersonalFavoritesColumnsToDump = new List<string> { "Title", "Url" };

		private static List<string> BestBetsColumnsToDump = new List<string> { "Title", "Url" };

		private static List<string> InterleavedResultsColumnsToDump = new List<string> { "QueryId", "ResultsTableType", "StartRecord", "NumberOfRecords", "IncludeAllRecords" };

		public ResultsMixerProducer(IQueryPipelineService service)
			: base(service)
		{
		}

		protected override void Initialize(TransformationHandler handler)
		{
			resultField = (IUpdateableResultTableCollectionField)handler.GetHolderFor(((RecordProducerBase<ResultsMixerOperator>)(object)this).Operator.ResultFieldName);
			_queryRouterFieldPosition = ((RecordProducerBase<ResultsMixerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ResultsMixerOperator>)(object)this).Operator.QueryRouterResultFieldName);
			_correlationIdInputFieldPosition = ((RecordProducerBase<ResultsMixerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position("CorrelationId");
			_queryIdFieldPosition = ((RecordProducerBase<ResultsMixerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position("Id");
			_rowLimitFieldPosition = ((RecordProducerBase<ResultsMixerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ResultsMixerOperator>)(object)this).Operator.RowLimitFieldName);
			_pathMissingErrorLogged = false;
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Expected O, but got Unknown
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Expected O, but got Unknown
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Expected O, but got Unknown
			_pathMissingErrorLogged = false;
			if ((int)(IGuidField)((IFieldTuple)record)[_correlationIdInputFieldPosition] != 0)
			{
				Guid? guidValue = ((IGuidField)((IFieldTuple)record)[_correlationIdInputFieldPosition]).GuidValue;
				Guid guid = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
				QueryExecutionContext queryExecutionContext = base.QueryPipelineService.GetQueryExecutionContext(guid);
				if (queryExecutionContext == null)
				{
					ULS.SendTraceTag(1067227u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ResultsMixerEvaluator: Cannot retrieve query execution context for CorrelationId={0}", guid);
					((TransformationBasedProducer<ResultsMixerOperator>)this).SetNextRecord();
					return;
				}
				Dictionary<string, ResultTableCollection> dictionary = (Dictionary<string, ResultTableCollection>)((IFieldTuple)record)[_queryRouterFieldPosition].Value;
				ResultTableCollection val = new ResultTableCollection(true);
				val.QueryTerms = new string[1] { (string)queryExecutionContext.Configuration.QueryProperties["QueryText"] };
				ResultTableCollection val2 = val;
				if (queryExecutionContext.EvaluationOnly)
				{
					val2.Properties["QueryId"] = "Evaluation Results";
					if (dictionary != null)
					{
						MixResultsForEvaluation(dictionary, val2);
					}
					resultField.ResultTableCollectionValue = val2;
					((TransformationBasedProducer<ResultsMixerOperator>)this).SetNextRecord();
					return;
				}
				string stringValue = ((IStringField)((IFieldTuple)record)[_queryIdFieldPosition]).StringValue;
				val2.Properties["QueryId"] = stringValue;
				int num = 10;
				if (_rowLimitFieldPosition >= 0)
				{
					IInt32Field val3 = (IInt32Field)((IFieldTuple)record)[_rowLimitFieldPosition];
					if (val3 != null && !((IField)val3).IsNull())
					{
						num = val3.Int32Value;
					}
				}
				val2.Properties["RowLimit"] = num;
				val2.Properties["SourceId"] = queryExecutionContext.Configuration.QueryProperties["SourceId"];
				val2.Properties["CorrelationId"] = guid;
				val2.ContractVersion = new Version(QueryPipelineProducerBase<ResultsMixerOperator>.GetPropertyValue(null, queryExecutionContext.Configuration.QueryProperties, "PropertiesContractVersion", QueryPipelineConstants.PropertiesContractVersionDefault.ToString()));
				if (dictionary != null)
				{
					bool propertyValue = QueryPipelineProducerBase<ResultsMixerOperator>.GetPropertyValue(null, queryExecutionContext.Configuration.QueryProperties, "EnableInterleaving", defaultValue: true);
					bool flag = QueryPipelineProducerBase<ResultsMixerOperator>.GetPropertyValue(null, queryExecutionContext.Configuration.QueryProperties, "EnableStacking", defaultValue: false);
					if (propertyValue && flag)
					{
						ULS.SendTraceTag(2200097u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Both ResultTable Interleaving and Stacking are enabled. Only Interleaving will be done.");
						flag = false;
					}
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(2200098u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : enableInterleaving={0}, enableStacking={1}", new object[2] { propertyValue, flag });
					}
					if (queryExecutionContext.Configuration.QueryProperties.ContainsKey("FillIn") && !string.IsNullOrEmpty((string)queryExecutionContext.Configuration.QueryProperties["FillIn"]))
					{
						string text = ((string)queryExecutionContext.Configuration.QueryProperties["FillIn"]).ToLowerInvariant();
						if (dictionary.ContainsKey(text))
						{
							ApplyFillInToMainResult(dictionary, stringValue.ToLowerInvariant(), text, (int)queryExecutionContext.Configuration.QueryProperties["RowLimit"]);
						}
					}
					AssignTableTypeToResultTables(stringValue, queryExecutionContext, dictionary);
					List<Guid> list = new List<Guid>();
					ResultTableCollection value = null;
					dictionary.TryGetValue("BestBet Query", out value);
					if (value != null && value.KeywordInformation != null)
					{
						val2.KeywordTerm = value.KeywordInformation.Keyword;
						val2.KeywordDefinition = value.KeywordInformation.Definition;
					}
					foreach (KeyValuePair<string, ResultTableCollection> item in dictionary)
					{
						if (item.Value.TriggeredRules != null)
						{
							list.AddRange(item.Value.TriggeredRules.Distinct());
						}
						foreach (ResultTable item2 in item.Value)
						{
							if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
							{
								ULS.SendTraceTag(2200099u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Mixing in result table with TableType={0}, RowCount={1}, QueryRuleId={2}, QueryId={3}", new object[4]
								{
									item2.TableType,
									item2.Table.Rows.Count,
									item2.QueryRuleId,
									item2.QueryId
								});
							}
							val2.Add(item2);
							if (queryExecutionContext.DebugMode)
							{
								DumpResultTable(item2);
							}
						}
					}
					val2.TriggeredRules = list.Distinct().ToList();
					ResultTableCollection value2 = null;
					dictionary.TryGetValue(stringValue, out value2);
					if (value2 != null)
					{
						val2.SpellingSuggestion = value2.SpellingSuggestion;
						if (value2.QueryTerms != null)
						{
							val2.QueryTerms = value2.QueryTerms;
						}
						val2.TriggeredRules = value2.TriggeredRules;
						val2.Properties["WasGroupRestricted"] = (value2.Properties.ContainsKey("WasGroupRestricted") ? value2.Properties["WasGroupRestricted"] : ((object)false));
						val2.Properties["IsPartial"] = (value2.Properties.ContainsKey("IsPartial") ? value2.Properties["IsPartial"] : ((object)false));
						val2.Properties["HasParseException"] = (value2.Properties.ContainsKey("HasParseException") ? value2.Properties["HasParseException"] : ((object)false));
						val2.Properties["WordBreakerLanguage"] = (value2.Properties.ContainsKey("WordBreakerLanguage") ? value2.Properties["WordBreakerLanguage"] : "default");
						val2.Properties["IsPartialUpnDocIdMapping"] = (value2.Properties.ContainsKey("IsPartialUpnDocIdMapping") ? value2.Properties["IsPartialUpnDocIdMapping"] : "default");
					}
					if (propertyValue)
					{
						bool flag2 = (bool)queryExecutionContext.Configuration.QueryProperties["GenerateBlockRankLog"];
						ResultTable val4 = InterleaveResults(stringValue, queryExecutionContext, dictionary, flag2);
						if (val4 != null)
						{
							val2.Add(val4);
							val2.Properties["EnableInterleaving"] = true;
							if (flag2)
							{
								val2.Properties["BlockRankLog"] = val4.Properties["BlockRankLog"];
							}
							ULS.SendTraceTag(922633u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : ResultsMixerEvaluator: InterleavedResults table record count {0}", new object[1] { val4.RowCount });
							if (queryExecutionContext.DebugMode)
							{
								DumpResultTable(val4);
							}
						}
					}
					else if (flag)
					{
						ResultTable val5 = StackResults(stringValue, queryExecutionContext, dictionary);
						if (val5 != null)
						{
							val2.Add(val5);
							val2.Properties["EnableStacking"] = true;
							if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
							{
								ULS.SendTraceTag(1380371u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : ResultsMixerEvaluator: StackedResults table record count {0}", new object[1] { val5.RowCount });
							}
							if (queryExecutionContext.DebugMode)
							{
								DumpResultTable(val5);
							}
						}
					}
				}
				if (PeopleConditionFired(queryExecutionContext))
				{
					val2.SpellingSuggestion = string.Empty;
					ULS.SendTraceTag(2478281u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : ResultsMixerEvaluator: Supressed spelling suggestion as people condition fired");
				}
				val2.InternalQueryErrors = queryExecutionContext.QueryErrors;
				resultField.ResultTableCollectionValue = val2;
				((TransformationBasedProducer<ResultsMixerOperator>)this).SetNextRecord();
			}
			else
			{
				ULS.SendTraceTag(922632u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ResultsMixerEvaluator: Cannot retrieve query execution context. CorrelationId is null.");
				((TransformationBasedProducer<ResultsMixerOperator>)this).SetNextRecord();
			}
		}

		private void MixResultsForEvaluation(Dictionary<string, ResultTableCollection> results, ResultTableCollection mixedResult)
		{
			ResultTable val = null;
			foreach (KeyValuePair<string, ResultTableCollection> result in results)
			{
				ResultTable val2 = result.Value.Filter("TableType", "EvaluationResults").FirstOrDefault();
				if (val == null)
				{
					val = val2;
				}
				else
				{
					val.Table.Merge(val2.Table);
				}
			}
			if (val != null)
			{
				mixedResult.Add(val);
			}
		}

		private void AssignTableTypeToResultTables(string substrateQueryId, QueryExecutionContext executionContext, Dictionary<string, ResultTableCollection> results)
		{
			foreach (QueryRoutingRecord queryRoutingRecord in executionContext.QueryRoutingRecords)
			{
				if (substrateQueryId == queryRoutingRecord.QueryId)
				{
					continue;
				}
				string text = null;
				if (queryRoutingRecord.Type == QueryRoutingRecord.QueryType.ResultBlock)
				{
					ResultBlockRoutingRecord resultBlockRoutingRecord = queryRoutingRecord as ResultBlockRoutingRecord;
					if (resultBlockRoutingRecord.QueryAction != null)
					{
						text = resultBlockRoutingRecord.QueryAction.ResultTableType;
					}
				}
				if (text == null || text.Length <= 0)
				{
					continue;
				}
				ResultTableCollection value = null;
				if (!results.TryGetValue(queryRoutingRecord.QueryId, out value))
				{
					continue;
				}
				foreach (ResultTable item in value)
				{
					if (item.TableType == KnownTableTypes.RelevantResults)
					{
						item.TableType = text;
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
						{
							ULS.SendTraceTag(2200128u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Assigning TableType={0} to ResultTable with RowCount={1}, QueryRuleId={2}, QueryId={3}", new object[4]
							{
								text,
								item.Table.Rows.Count,
								item.QueryRuleId,
								item.QueryId
							});
						}
					}
				}
			}
		}

		private ResultTable DedupeAndAddTableToStackedResults(ResultTableCollection resultCollection, DataTable interleavedResults, HashSet<int> interleavedResultKeys, string tableType)
		{
			ResultTable result = null;
			if (resultCollection == null)
			{
				return result;
			}
			result = resultCollection.Filter("TableType", tableType).FirstOrDefault();
			if (result == null || result.RowCount == 0)
			{
				return result;
			}
			int num = result.Table.Columns.IndexOf("Path");
			int num2 = 0;
			int num3 = 0;
			if (interleavedResultKeys == null || num < 0)
			{
				interleavedResults.Rows.Add(CreateInterleavedResultsRow(interleavedResults, result.QueryId, result.TableType, includeAllRecords: true));
			}
			else
			{
				for (int i = 0; i < result.Table.Rows.Count; i++)
				{
					string hashString;
					int resultDupeHashKey = GetResultDupeHashKey(result, i, out hashString);
					if (interleavedResultKeys.Contains(resultDupeHashKey))
					{
						if (num3 > 0)
						{
							interleavedResults.Rows.Add(CreateInterleavedResultsRow(interleavedResults, result.QueryId, result.TableType, includeAllRecords: false, num2 + 1, num3));
							num3 = 0;
						}
						num2 = i + 1;
					}
					else
					{
						interleavedResultKeys.Add(resultDupeHashKey);
						num3++;
					}
				}
				if (num3 > 0)
				{
					if (num2 == 0)
					{
						interleavedResults.Rows.Add(CreateInterleavedResultsRow(interleavedResults, result.QueryId, result.TableType, includeAllRecords: true));
					}
					else
					{
						interleavedResults.Rows.Add(CreateInterleavedResultsRow(interleavedResults, result.QueryId, result.TableType, includeAllRecords: false, num2 + 1, num3));
					}
				}
			}
			return result;
		}

		private ResultTable StackResults(string substrateQueryId, QueryExecutionContext executionContext, Dictionary<string, ResultTableCollection> results)
		{
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Expected O, but got Unknown
			_ = executionContext.Configuration;
			HashSet<int> interleavedResultKeys = new HashSet<int>();
			DataTable dataTable = CreateInterleavedOrStackedResultsTable(interleaved: false);
			dataTable.TableName = "StackedResults";
			ResultTableCollection value = null;
			results.TryGetValue("BestBet Query", out value);
			DedupeAndAddTableToStackedResults(value, dataTable, interleavedResultKeys, KnownTableTypes.SpecialTermResults);
			IEnumerable<string> enumerable = from record in executionContext.QueryRoutingRecords
				where record.Type == QueryRoutingRecord.QueryType.ResultBlock
				orderby ((ResultBlockRoutingRecord)record).QueryAction.ResultTableType, ((ResultBlockRoutingRecord)record).AlwaysShow descending, ((ResultBlockRoutingRecord)record).ResultBlockOrder
				select record.QueryId;
			List<ResultTable> list = new List<ResultTable>();
			foreach (string item in enumerable)
			{
				ResultTableCollection value2 = null;
				results.TryGetValue(item, out value2);
				if (value2 == null)
				{
					continue;
				}
				foreach (ResultTable item2 in value2)
				{
					if (KnownTableTypes.IsKnownTableType(item2.TableType) && item2.TableType != KnownTableTypes.RelevantResults)
					{
						list.Add(item2);
						continue;
					}
					DedupeAndAddTableToStackedResults(value2, dataTable, interleavedResultKeys, item2.TableType);
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(2200129u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Adding stackable result table with TableType={0}, RowCount={1}, QueryRuleId={2}, QueryId={3}", new object[4]
						{
							item2.TableType,
							item2.Table.Rows.Count,
							item2.QueryRuleId,
							item2.QueryId
						});
					}
				}
			}
			foreach (ResultTable item3 in list)
			{
				dataTable.Rows.Add(CreateInterleavedResultsRow(dataTable, item3.QueryId, item3.TableType, includeAllRecords: true));
			}
			ResultTableCollection value3 = null;
			results.TryGetValue(substrateQueryId, out value3);
			DedupeAndAddTableToStackedResults(value3, dataTable, interleavedResultKeys, KnownTableTypes.RelevantResults);
			AddResultTableToInterleavedResults(value3, dataTable, null, KnownTableTypes.DefinitionResults);
			AddResultTableToInterleavedResults(value3, dataTable, null, KnownTableTypes.RefinementResults);
			ResultTableCollection value4 = null;
			results.TryGetValue("PersonalFavorite Query", out value4);
			AddResultTableToInterleavedResults(value4, dataTable, null, KnownTableTypes.PersonalFavoriteResults);
			ResultTable val = new ResultTable(dataTable, KnownTableTypes.InterleavingInformation, dataTable.Rows.Count, dataTable.Rows.Count, true, 0);
			val.TableType = "StackedResults";
			return val;
		}

		private ResultTable InterleaveResults(string substrateQueryId, QueryExecutionContext executionContext, Dictionary<string, ResultTableCollection> results, bool generateBlockRankLog)
		{
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Expected O, but got Unknown
			_ = executionContext.Configuration;
			HashSet<int> interleavedResultKeys = new HashSet<int>();
			DataTable dataTable = CreateInterleavedOrStackedResultsTable(interleaved: true);
			ResultTable substrateResults = null;
			ResultTableCollection value = null;
			results.TryGetValue("BestBet Query", out value);
			ResultTable val = AddResultTableToInterleavedResults(value, dataTable, interleavedResultKeys, KnownTableTypes.SpecialTermResults);
			if (val != null)
			{
				val.Properties["IsPinnedResultBlock"] = true;
			}
			int maxNumResults = 1;
			ResultTableCollection value2 = null;
			results.TryGetValue("PersonalFavorite Query", out value2);
			AddResultTableToInterleavedResults(value2, dataTable, null, KnownTableTypes.PersonalFavoriteResults, maxNumResults);
			ResultTableCollection value3 = null;
			results.TryGetValue(substrateQueryId, out value3);
			if (value3 != null)
			{
				substrateResults = value3.Filter("TableType", KnownTableTypes.RelevantResults).FirstOrDefault();
			}
			string text = InterleaveSubstrateUsingClickPredict(dataTable, interleavedResultKeys, substrateResults, substrateQueryId, results, executionContext);
			AddResultTableToInterleavedResults(value3, dataTable, null, KnownTableTypes.RefinementResults);
			AddCustomResultBlocksToInterleavedResults(executionContext, results, dataTable);
			ResultTable val2 = new ResultTable(dataTable, KnownTableTypes.InterleavingInformation, dataTable.Rows.Count, dataTable.Rows.Count, true, 0);
			val2.TableType = "InterleavedResults";
			if (text != null && generateBlockRankLog)
			{
				val2.Properties["BlockRankLog"] = text;
			}
			return val2;
		}

		private void AddCustomResultBlocksToInterleavedResults(QueryExecutionContext executionContext, Dictionary<string, ResultTableCollection> results, DataTable interleavedResults)
		{
			IEnumerable<QueryRoutingRecord> enumerable = executionContext.QueryRoutingRecords.Where((QueryRoutingRecord r) => r.Type == QueryRoutingRecord.QueryType.ResultBlock);
			foreach (QueryRoutingRecord item in enumerable)
			{
				ResultBlockRoutingRecord resultBlockRoutingRecord = item as ResultBlockRoutingRecord;
				ResultTableCollection value = null;
				if (resultBlockRoutingRecord != null && resultBlockRoutingRecord.QueryAction != null && resultBlockRoutingRecord.QueryAction.ResultTableType != null && !KnownTableTypes.IsKnownTableType(resultBlockRoutingRecord.QueryAction.ResultTableType) && results.TryGetValue(item.QueryId, out value))
				{
					AddResultTableToInterleavedResults(value, interleavedResults, null, resultBlockRoutingRecord.QueryAction.ResultTableType);
				}
			}
		}

		private string InterleaveSubstrateUsingClickPredict(DataTable interleavedResults, HashSet<int> interleavedResultKeys, ResultTable substrateResults, string substrateQueryId, Dictionary<string, ResultTableCollection> results, QueryExecutionContext executionContext)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected O, but got Unknown
			StringBuilder stringBuilder = new StringBuilder();
			QueryConfiguration configuration = executionContext.Configuration;
			QueryProperties val = (QueryProperties)configuration.QueryProperties;
			int num = 10;
			if (val.ContainsKey("RowLimit"))
			{
				num = (int)val["RowLimit"];
			}
			int num2 = 0;
			if (val.ContainsKey("StartRow"))
			{
				num2 = (int)val["StartRow"];
			}
			int lcid = ((val.Culture == null) ? 1033 : val.Culture.LCID);
			List<BlockInfo> list = (from record in executionContext.QueryRoutingRecords
				where record.Type == QueryRoutingRecord.QueryType.ResultBlock
				orderby ((ResultBlockRoutingRecord)record).AlwaysShow descending, ((ResultBlockRoutingRecord)record).ResultBlockOrder
				select new BlockInfo((ResultBlockRoutingRecord)record, results)).ToList();
			CultureInfo culture = (CultureInfo)val["Culture"];
			string userQuery = ((string)val["QueryText"]).ToLower(culture);
			HashSet<long> substrateDocHashset = GetSubstrateDocHashset(substrateResults);
			if (substrateDocHashset == null)
			{
				return "No substrate table found";
			}
			for (int num3 = 0; num3 < list.Count; num3++)
			{
				BlockInfo blockInfo = list[num3];
				if (blockInfo.QueryId != substrateQueryId && blockInfo.RowCount > 0)
				{
					try
					{
						SetExtNovelDupe(substrateDocHashset, blockInfo.RTable);
					}
					catch (Exception ex)
					{
						string text = $"ResultsMixerEvaluator: error computing dupe block ranking feature: {Logs.ExceptionInfo(ex)}";
						stringBuilder.AppendLine(text);
						ULS.SendTraceTag(1980491u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, text);
					}
					if (blockInfo.Pinned)
					{
						blockInfo.PrCk = 10.0 - 0.1 * (double)num3;
					}
					else
					{
						blockInfo.PrCk = configuration.PredictClickProbability(blockInfo.RTable, userQuery, lcid);
						blockInfo.PrCk += -1E-05 * (double)num3;
					}
					blockInfo.RTable.Properties["ProbClick"] = blockInfo.PrCk;
					blockInfo.InterleavedRow = CreateInterleavedResultsRow(interleavedResults, blockInfo.QueryId, blockInfo.RTable.TableType, includeAllRecords: true, 1, blockInfo.RowCount, isFirstBlockInSubstrate: false, isLastBlockInSubstrate: false, blockInfo.PrCk);
				}
			}
			List<BlockInfo> list2 = (from r in list
				where r.RowCount > 0
				orderby r.PrCk descending
				select r).ToList();
			if (num2 > 0)
			{
				list2 = GetBlocksForPage(num2, num, list2);
			}
			if (list2 != null && list2.Count() > 0)
			{
				try
				{
					BlockDedupeMode blockDedupeMode = (BlockDedupeMode)executionContext.Configuration.QueryProperties["BlockDedupeMode"];
					stringBuilder.AppendLine("BlockDedupeMode:" + blockDedupeMode);
					stringBuilder.AppendLine(BlockInfo.SubstrateLogString(substrateQueryId, results));
					foreach (BlockInfo item in list2)
					{
						stringBuilder.AppendLine(item.LogString());
					}
					PlaceAndDedupeMultiBlocksIn3Slots(executionContext, substrateQueryId, interleavedResults, blockDedupeMode, interleavedResultKeys, results, substrateResults, list2, num, stringBuilder);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1394569u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ResultsMixerEvaluator: PlaceAndDedupeMultiBlocksIn3Slots error: {0}", Logs.ExceptionInfo(ex2));
					if (substrateResults != null && substrateResults.RowCount > 0)
					{
						int numRecords = Math.Min(num, substrateResults.RowCount);
						interleavedResults.Rows.Add(CreateSubstrateRow(interleavedResults, substrateResults, 1, numRecords, isFirstBlockInSubstrate: true, isLastBlockInSubstrate: true));
					}
					stringBuilder.AppendLine("ERROR in ResultsMixerEvaluator.PlaceAndDedupeMultiBlocksIn3Slots");
				}
			}
			else
			{
				DedupeSubstrate(substrateQueryId, interleavedResults, interleavedResultKeys, results, substrateResults, num, stringBuilder);
				stringBuilder.AppendLine("No blocks with available results to interleave");
			}
			return stringBuilder.ToString();
		}

		private List<BlockInfo> GetBlocksForPage(int startRow, int rowLimit, List<BlockInfo> allBlocks)
		{
			if (rowLimit < 1)
			{
				return allBlocks;
			}
			int num = (int)Math.Floor((double)startRow / (double)rowLimit);
			if (num < 1)
			{
				return allBlocks;
			}
			List<BlockInfo> list = new List<BlockInfo>();
			int num2 = 0;
			for (int i = 0; i < allBlocks.Count; i++)
			{
				BlockInfo blockInfo = allBlocks[i];
				if (!blockInfo.Pinned)
				{
					int num3 = (int)Math.Floor((double)num2 / 3.0);
					if (num3 >= num && ((blockInfo.PrCk > ckPrThresholds[0] && num2 == 0) || (blockInfo.PrCk > ckPrThresholds[2] && num2 >= 1) || num2 >= 2))
					{
						list.Add(blockInfo);
					}
					num2++;
				}
			}
			return list;
		}

		private HashSet<long> GetSubstrateDocHashset(ResultTable st)
		{
			HashSet<long> hashSet = null;
			try
			{
				hashSet = new HashSet<long>();
				if (st != null && st.Table != null && st.Table.Rows != null)
				{
					for (int i = 0; i < st.Table.Rows.Count; i++)
					{
						hashSet.Add(GetResultDupeHashKey(st, i, out var _));
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1394570u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ResultsMixerProducer: problem with substrate ResultTable : {0}", Logs.ExceptionInfo(ex));
			}
			return hashSet;
		}

		private int GetResultDupeHashKey(ResultTable rt, int rowIdx, out string hashString)
		{
			int num = 0;
			hashString = "";
			try
			{
				int pathColumnIndex = GetPathColumnIndex(rt);
				if (pathColumnIndex < 0)
				{
					if (!_pathMissingErrorLogged)
					{
						_pathMissingErrorLogged = true;
						ULS.SendTraceTag(1980492u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ResultsMixerProducer: did not find column for path");
					}
					num = _random.Next();
				}
				else
				{
					DataRow dataRow = rt.Table.Rows[rowIdx];
					if (dataRow[pathColumnIndex] == DBNull.Value || dataRow[pathColumnIndex] == null)
					{
						ULS.SendTraceTag(2216077u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ResultsMixerProducer: null path value");
						num = _random.Next();
					}
					else
					{
						string text = (string)dataRow[pathColumnIndex];
						try
						{
							string stringToEscape = new Uri(text).ToString();
							hashString = Uri.EscapeUriString(stringToEscape);
						}
						catch (UriFormatException)
						{
							hashString = text;
						}
						num = hashString.GetHashCode();
						int num2 = rt.Table.Columns.IndexOf("InternalFileType");
						num ^= ((num2 < 0) ? (-1) : ((dataRow[num2] != DBNull.Value) ? ((int)dataRow[num2]) : (-1))).GetHashCode();
						string text2 = (string)rt.Properties["QueryId"];
						if (DoNotDedupeBlockResults(text2))
						{
							num ^= text2.GetHashCode();
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(2216078u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ResultsMixerProducer: could not find dedupe key : {0}", Logs.ExceptionInfo(ex2));
				num = _random.Next();
				hashString = "";
			}
			return num;
		}

		private void SetExtNovelDupe(HashSet<long> substrateDocIds, ResultTable rt)
		{
			if (rt.Properties.ContainsKey("IsExternalSource") && (bool)rt.Properties["IsExternalSource"])
			{
				rt.Properties["ExtNovelDupe"] = (byte)2;
				return;
			}
			rt.Properties["ExtNovelDupe"] = (byte)1;
			for (int i = 0; i < rt.Table.Rows.Count; i++)
			{
				string hashString;
				int resultDupeHashKey = GetResultDupeHashKey(rt, i, out hashString);
				if (substrateDocIds.Contains(resultDupeHashKey))
				{
					rt.Properties["ExtNovelDupe"] = (byte)0;
					break;
				}
			}
		}

		private bool PlaceAndDedupeMultiBlocksIn3Slots(QueryExecutionContext executionContext, string substrateQueryId, DataTable interleavedResults, BlockDedupeMode ddMode, HashSet<int> interleavedResultKeys, Dictionary<string, ResultTableCollection> results, ResultTable substrateResults, List<BlockInfo> topBlocks, int rowLimit, StringBuilder rkLog)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = ((substrateResults != null) ? substrateResults.RowCount : 0);
			int num5 = 0;
			BlockInfo[] array = topBlocks.ToArray();
			int num6 = array.Where((BlockInfo b) => b.Pinned).Count();
			int num7 = 6 + num6;
			for (num2 = 0; num2 < num7; num2++)
			{
				SlotType st = (SlotType)num2;
				DataRow dataRow = null;
				bool flag = false;
				int num8 = num2 - num6;
				if (num8 < 0)
				{
					flag = true;
				}
				else
				{
					double num9 = ((num8 < ckPrThresholds.Length) ? ckPrThresholds[num8] : 0.0);
					flag = num5 < array.Length && array[num5].PrCk > num9;
				}
				if (flag)
				{
					dataRow = array[num5].InterleavedRow;
					num5++;
				}
				else
				{
					dataRow = CreateSubstrateRow(interleavedResults, substrateResults, 1 + num3, num4 - num3);
				}
				string text = (flag ? ((string)dataRow["QueryId"]) : substrateQueryId);
				ResultTable resultTableFromQueryId = BlockInfo.GetResultTableFromQueryId(results, text);
				if (resultTableFromQueryId == null)
				{
					continue;
				}
				int num10 = 0;
				int num11 = (flag ? resultTableFromQueryId.RowCount : (num4 - num3));
				int num12 = 2;
				if (flag)
				{
					num12 = GetMaxNumResultsToPlaceInBlockFromRule(executionContext, text);
				}
				int num13 = ((num2 == num7 - 1) ? (rowLimit - num3) : num12);
				DataRow dataRow2 = null;
				bool flag2 = ddMode >= BlockDedupeMode.Full || (ddMode == BlockDedupeMode.OnlySubstrate && !flag);
				int num14 = 0;
				while (num10 < num13 && num14 < num11)
				{
					bool flag3 = false;
					int num15 = (flag ? num14 : num3);
					if (num15 < resultTableFromQueryId.RowCount)
					{
						string hashString;
						int resultDupeHashKey = GetResultDupeHashKey(resultTableFromQueryId, num15, out hashString);
						flag3 = !interleavedResultKeys.Contains(resultDupeHashKey);
						if (flag3)
						{
							interleavedResultKeys.Add(resultDupeHashKey);
						}
						else if (flag && ddMode == BlockDedupeMode.FullAndRemoveBlockIfTopResultDeduped && num14 == 0)
						{
							rkLog.AppendFormat("FullAndRemoveBlockIfTopResultDeduped rule removed block with queryId {0}\r\n", text);
							num2--;
							break;
						}
						if (!flag2 || flag3)
						{
							if (dataRow2 == null)
							{
								dataRow2 = ((!flag) ? CreateSubstrateRow(interleavedResults, substrateResults, 1 + num15, 1, num == 0) : CreateBlockRow(interleavedResults, dataRow, 1 + num15, 1, num == 0, isLastBlockInSubstrate: false, st));
							}
							else
							{
								dataRow2["NumberOfRecords"] = (int)dataRow2["NumberOfRecords"] + 1;
							}
							num10++;
							num++;
						}
						else
						{
							rkLog.AppendFormat("Removing result at rank {0} from QueryId:{1} ({2}) \t{3} \r\n", num15, text, resultTableFromQueryId.Properties["ResultTitle"], hashString);
							if (dataRow2 != null)
							{
								PushChunkToInterleavedResults(interleavedResults, dataRow2, st, rkLog);
							}
							dataRow2 = null;
						}
						if (!flag)
						{
							num3++;
						}
					}
					if (num10 >= num13 || num14 >= num11 - 1)
					{
						if (dataRow2 != null)
						{
							PushChunkToInterleavedResults(interleavedResults, dataRow2, st, rkLog);
						}
						if (flag)
						{
							resultTableFromQueryId.RowCount = num10;
						}
						dataRow2 = null;
					}
					num14++;
				}
				if (flag && num10 == 0)
				{
					rkLog?.AppendFormat("Deduping completely removed block with queryId {0}\r\n", text);
				}
			}
			interleavedResults.Rows[interleavedResults.Rows.Count - 1]["IsLastBlockInSubstrate"] = true;
			rkLog.AppendFormat("Deduping placed {0} results of which {1} were present in substrate", num, num3);
			return true;
		}

		private void PushChunkToInterleavedResults(DataTable interleavedResults, DataRow chunk, SlotType st, StringBuilder rkLog)
		{
			DataRow dataRow = CopyInterleavedResultsRow(interleavedResults, chunk);
			string text = (string)dataRow["QueryId"];
			if (interleavedResults.Rows.Count == 0)
			{
				interleavedResults.Rows.Add(dataRow);
				return;
			}
			int index = interleavedResults.Rows.Count - 1;
			DataRow dataRow2 = interleavedResults.Rows[index];
			bool flag = string.Equals((string)dataRow2["QueryId"], text, StringComparison.OrdinalIgnoreCase);
			int num = (int)dataRow2["StartRecord"] + (int)dataRow2["NumberOfRecords"] - 1;
			bool flag2 = num + 1 == (int)dataRow["StartRecord"];
			if (flag && flag2)
			{
				dataRow2["NumberOfRecords"] = (int)dataRow2["NumberOfRecords"] + (int)dataRow["NumberOfRecords"];
				return;
			}
			interleavedResults.Rows.Add(dataRow);
			if (flag)
			{
				rkLog?.AppendFormat("Deduping caused fragmentation in block at slot {0} with queryId {1}\r\n", st.ToString(), text);
			}
		}

		private bool DedupeSubstrate(string substrateQueryId, DataTable interleavedResults, HashSet<int> interleavedResultKeys, Dictionary<string, ResultTableCollection> results, ResultTable substrateResults, int rowLimit, StringBuilder rkLog)
		{
			int num = ((substrateResults != null) ? substrateResults.RowCount : 0);
			rkLog?.AppendLine("No interleaving blocks");
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			for (int i = 0; i < num; i++)
			{
				string hashString;
				int resultDupeHashKey = GetResultDupeHashKey(substrateResults, i, out hashString);
				if (!interleavedResultKeys.Contains(resultDupeHashKey))
				{
					num3++;
					num4++;
				}
				else
				{
					rkLog?.AppendFormat("Removing result at rank {0} from substrate \t{1} \r\n", i, hashString);
					if (num3 > 0)
					{
						DataRow row = CreateSubstrateRow(interleavedResults, substrateResults, 1 + num2, num3, num4 == 0);
						interleavedResults.Rows.Add(row);
					}
					num2 = i + 1;
					num3 = 0;
				}
				if (num4 >= rowLimit)
				{
					break;
				}
			}
			if (num3 > 0)
			{
				DataRow row2 = CreateSubstrateRow(interleavedResults, substrateResults, 1 + num2, num3, num4 == 0);
				interleavedResults.Rows.Add(row2);
			}
			if (interleavedResults.Rows.Count > 0)
			{
				interleavedResults.Rows[interleavedResults.Rows.Count - 1]["IsLastBlockInSubstrate"] = true;
			}
			rkLog?.AppendFormat("Deduped {0} results due to pinned results\r\n", num - num4);
			return true;
		}

		private bool DoNotDedupeBlockResults(string queryId)
		{
			if (!queryId.Equals(QueryRuleDatabaseManager.PeopleNameQueryTransformId, StringComparison.OrdinalIgnoreCase) && !queryId.Equals(QueryRuleDatabaseManager.PopularPeopleSearchQueryTransformId, StringComparison.OrdinalIgnoreCase) && !queryId.Equals(QueryRuleDatabaseManager.JobTitleOrganicQueryTransformId, StringComparison.OrdinalIgnoreCase) && !queryId.Equals(QueryRuleDatabaseManager.LocationOrganicQueryTransformId, StringComparison.OrdinalIgnoreCase) && !queryId.Equals(QueryRuleDatabaseManager.DepartmentOrganicQueryTransformId, StringComparison.OrdinalIgnoreCase))
			{
				return queryId.Equals(QueryRuleDatabaseManager.PhoneNumberOrganicQueryTransformId, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}

		private int GetMaxNumResultsToPlaceInBlock(string queryId)
		{
			int result = 2;
			if (queryId.Equals(QueryRuleDatabaseManager.PeopleNameQueryTransformId, StringComparison.OrdinalIgnoreCase) || queryId.Equals(QueryRuleDatabaseManager.PopularPeopleSearchQueryTransformId, StringComparison.OrdinalIgnoreCase) || queryId.Equals(QueryRuleDatabaseManager.JobTitleOrganicQueryTransformId, StringComparison.OrdinalIgnoreCase) || queryId.Equals(QueryRuleDatabaseManager.LocationOrganicQueryTransformId, StringComparison.OrdinalIgnoreCase) || queryId.Equals(QueryRuleDatabaseManager.DepartmentOrganicQueryTransformId, StringComparison.OrdinalIgnoreCase) || queryId.Equals(QueryRuleDatabaseManager.PhoneNumberOrganicQueryTransformId, StringComparison.OrdinalIgnoreCase))
			{
				result = 4;
			}
			return result;
		}

		private int GetMaxNumResultsToPlaceInBlockFromRule(QueryExecutionContext executionContext, string queryId)
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = GetMaxNumResultsToPlaceInBlock(queryId);
			try
			{
				IEnumerable<QueryRoutingRecord> enumerable = executionContext.QueryRoutingRecords.Where((QueryRoutingRecord record) => record.QueryId == queryId && record.Type == QueryRoutingRecord.QueryType.ResultBlock);
				if (enumerable != null)
				{
					ResultBlockRoutingRecord resultBlockRoutingRecord = (ResultBlockRoutingRecord)enumerable.FirstOrDefault();
					if (resultBlockRoutingRecord != null)
					{
						num = QueryPipelineProducerBase<ResultsMixerOperator>.GetPropertyValue((IReadOnlyPropertyCollection)(object)resultBlockRoutingRecord.Properties, executionContext.Configuration.QueryProperties, "RowLimitInterleaved", num);
						QueryTransformProperties overrideProperties = ((CreateResultBlockAction)resultBlockRoutingRecord.QueryAction).QueryTransform.OverrideProperties;
						if (overrideProperties != null && ((PropertyBag)overrideProperties).ContainsKey("RowLimit"))
						{
							num = (int)((PropertyBag)overrideProperties)["RowLimit"];
						}
					}
				}
				else
				{
					ULS.SendTraceTag(2405014u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : WARNING: failed to get RowLimit from routing record for queryId " + queryId);
				}
			}
			catch (Exception)
			{
				ULS.SendTraceTag(2200130u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Failed to get RowLimit from routing record for queryId " + queryId);
			}
			return num;
		}

		private bool PeopleConditionFired(QueryExecutionContext executionContext)
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Invalid comparison between Unknown and I4
			if (executionContext.QueryRoutingRecords != null)
			{
				IEnumerable<QueryRoutingRecord> enumerable = executionContext.QueryRoutingRecords.Where((QueryRoutingRecord record) => record.Type == QueryRoutingRecord.QueryType.ResultBlock);
				foreach (ResultBlockRoutingRecord item in enumerable)
				{
					if (item.QueryRuleEvaluation.MatchedQueryConditions == null)
					{
						continue;
					}
					foreach (QueryConditionEvaluationRecord matchedQueryCondition in item.QueryRuleEvaluation.MatchedQueryConditions)
					{
						if ((int)matchedQueryCondition.QueryCondition.Type == 1)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		private DataTable CreateInterleavedOrStackedResultsTable(bool interleaved)
		{
			DataTable dataTable = new DataTable(interleaved ? "InterleavedResults" : "StackedResults");
			dataTable.Columns.Add("QueryId", Type.GetType("System.String"));
			dataTable.Columns.Add("ResultsTableType", Type.GetType("System.String"));
			dataTable.Columns.Add("IncludeAllRecords", Type.GetType("System.Boolean"));
			dataTable.Columns.Add("StartRecord", Type.GetType("System.Int32"));
			dataTable.Columns.Add("NumberOfRecords", Type.GetType("System.Int32"));
			dataTable.Columns.Add("IsFirstBlockInSubstrate", Type.GetType("System.Boolean"));
			dataTable.Columns.Add("IsLastBlockInSubstrate", Type.GetType("System.Boolean"));
			dataTable.Columns.Add("MeanProbClick", Type.GetType("System.Double"));
			dataTable.Columns.Add("BlockSlot", Type.GetType("System.String"));
			return dataTable;
		}

		private DataRow CreateInterleavedResultsRow(DataTable interleavedResults, string queryId, string tableType, bool includeAllRecords, int startRecord = 0, int numRecords = 0, bool isFirstBlockInSubstrate = false, bool isLastBlockInSubstrate = false, double pCk = -1.0)
		{
			DataRow dataRow = interleavedResults.NewRow();
			dataRow["QueryId"] = queryId;
			dataRow["ResultsTableType"] = tableType;
			dataRow["IncludeAllRecords"] = includeAllRecords;
			dataRow["StartRecord"] = startRecord;
			dataRow["NumberOfRecords"] = numRecords;
			dataRow["IsFirstBlockInSubstrate"] = isFirstBlockInSubstrate;
			dataRow["IsLastBlockInSubstrate"] = isLastBlockInSubstrate;
			dataRow["MeanProbClick"] = pCk;
			dataRow["BlockSlot"] = SlotType.None.ToString();
			return dataRow;
		}

		private DataRow CopyInterleavedResultsRow(DataTable interleavedResults, DataRow r)
		{
			DataRow dataRow = interleavedResults.NewRow();
			dataRow["QueryId"] = r["QueryId"];
			dataRow["ResultsTableType"] = r["ResultsTableType"];
			dataRow["IncludeAllRecords"] = r["IncludeAllRecords"];
			dataRow["StartRecord"] = r["StartRecord"];
			dataRow["NumberOfRecords"] = r["NumberOfRecords"];
			dataRow["IsFirstBlockInSubstrate"] = r["IsFirstBlockInSubstrate"];
			dataRow["IsLastBlockInSubstrate"] = r["IsLastBlockInSubstrate"];
			dataRow["MeanProbClick"] = r["MeanProbClick"];
			dataRow["BlockSlot"] = r["MeanProbClick"];
			return dataRow;
		}

		private DataRow CreateBlockRow(DataTable interleavedResults, DataRow r, int startIdx, int numRecords, bool isFirstBlockInSubstrate, bool isLastBlockInSubstrate, SlotType st)
		{
			DataRow dataRow = CopyInterleavedResultsRow(interleavedResults, r);
			dataRow["IncludeAllRecords"] = false;
			dataRow["StartRecord"] = startIdx;
			dataRow["NumberOfRecords"] = numRecords;
			dataRow["IsFirstBlockInSubstrate"] = isFirstBlockInSubstrate;
			dataRow["IsLastBlockInSubstrate"] = isLastBlockInSubstrate;
			dataRow["BlockSlot"] = st.ToString();
			return dataRow;
		}

		private DataRow CreateBlockRow(DataTable interleavedResults, DataRow r, bool isFirstBlockInSubstrate, bool isLastBlockInSubstrate, SlotType bs)
		{
			return CreateBlockRow(interleavedResults, r, (int)r["StartRecord"], (int)r["NumberOfRecords"], isFirstBlockInSubstrate, isLastBlockInSubstrate, bs);
		}

		private DataRow CreateSubstrateRow(DataTable interleavedResults, ResultTable substrateResults, int startRecord, int numRecords, bool isFirstBlockInSubstrate = false, bool isLastBlockInSubstrate = false)
		{
			return CreateInterleavedResultsRow(interleavedResults, substrateResults.QueryId, substrateResults.TableType, includeAllRecords: false, startRecord, numRecords, isFirstBlockInSubstrate, isLastBlockInSubstrate);
		}

		private int GetPathColumnIndex(ResultTable rt)
		{
			int num = rt.Table.Columns.IndexOf("Path");
			if (num < 0)
			{
				num = rt.Table.Columns.IndexOf("Url");
			}
			return num;
		}

		private ResultTable AddResultTableToInterleavedResults(ResultTableCollection resultCollection, DataTable interleavedResults, HashSet<int> interleavedResultKeys, string tableType, int maxNumResults = 0)
		{
			ResultTable val = null;
			if (resultCollection != null)
			{
				val = resultCollection.Filter("TableType", tableType).FirstOrDefault();
				if (val != null && val.RowCount > 0)
				{
					int num = ((maxNumResults <= 0) ? val.Table.Rows.Count : Math.Min(val.Table.Rows.Count, maxNumResults));
					interleavedResults.Rows.Add(CreateInterleavedResultsRow(interleavedResults, val.QueryId, val.TableType, includeAllRecords: false, 1, num));
					if (interleavedResultKeys != null)
					{
						for (int i = 0; i < num; i++)
						{
							string hashString;
							int resultDupeHashKey = GetResultDupeHashKey(val, i, out hashString);
							if (!interleavedResultKeys.Contains(resultDupeHashKey))
							{
								interleavedResultKeys.Add(resultDupeHashKey);
							}
						}
					}
				}
			}
			return val;
		}

		private void ApplyFillInToMainResult(Dictionary<string, ResultTableCollection> results, string substrateQueryId, string fillInQueryId, int maxResults)
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected O, but got Unknown
			ResultTableCollection val = results[fillInQueryId];
			ResultTable val2 = val.Filter("TableType", KnownTableTypes.RelevantResults).FirstOrDefault();
			if (val2 == null || val2.Table == null || val2.Table.Rows.Count == 0)
			{
				return;
			}
			DataTable table = val2.Table;
			if (!results.ContainsKey(substrateQueryId))
			{
				results[substrateQueryId] = new ResultTableCollection(true);
			}
			ResultTableCollection val3 = results[substrateQueryId];
			ResultTable val4 = val3.Filter("TableType", KnownTableTypes.RelevantResults).FirstOrDefault();
			if (val4 == null || val4.Table == null)
			{
				ULS.SendTraceTag(922634u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ResultsMixerEvaluator: Cannot retrieve RelevantResults from main query. Fill-in results will not be applied.");
				return;
			}
			DataTable table2 = val4.Table;
			val4.AddColumn(new DataColumn("FromFillInQuery", Type.GetType("System.Boolean"))
			{
				DefaultValue = false
			});
			val2.AddColumn(new DataColumn("FromFillInQuery", Type.GetType("System.Boolean"))
			{
				DefaultValue = true
			});
			if (val4.RowCount >= maxResults || val2.RowCount == 0)
			{
				results.Remove(fillInQueryId);
				return;
			}
			if (val4.RowCount == 0)
			{
				val4.Table = val2.Table;
				val4.RowCount = val2.RowCount;
				val4.TotalRows = val2.TotalRows;
				val4.TotalRowsIncludingDuplicates = val2.TotalRowsIncludingDuplicates;
			}
			else
			{
				int count = table.Rows.Count;
				int num = 0;
				for (int i = 0; i < count; i++)
				{
					DataRow fillInRow = table.Rows[i];
					if (table2.Columns.Contains("DocId") && table.Columns.Contains("DocId") && (from myRow in table2.AsEnumerable()
						where myRow.Field<long>("DocId") == (long)fillInRow["DocId"]
						select myRow).Count() == 0)
					{
						table2.ImportRow(fillInRow);
						num++;
						if (table2.Rows.Count >= maxResults)
						{
							break;
						}
					}
				}
				UpdateTableCounts(val4, num);
			}
			CopyRefinersFromFillInToMainResult(val3, val);
			results.Remove(fillInQueryId);
		}

		private void CopyRefinersFromFillInToMainResult(ResultTableCollection main, ResultTableCollection fillIn)
		{
			ResultTable val = main.Filter("TableType", KnownTableTypes.RefinementResults).FirstOrDefault();
			ResultTable val2 = fillIn.Filter("TableType", KnownTableTypes.RefinementResults).FirstOrDefault();
			if (val2 == null || val2.RowCount == 0)
			{
				return;
			}
			if (val == null)
			{
				main.Add(val2);
				return;
			}
			for (int i = 0; i < val2.RowCount; i++)
			{
				val.Table.ImportRow(val2.Table.Rows[i]);
			}
			UpdateTableCounts(val, val2.RowCount);
		}

		private void UpdateTableCounts(ResultTable table, int count)
		{
			table.RowCount += count;
			table.TotalRows += count;
			table.TotalRowsIncludingDuplicates += count;
		}

		private void DumpResultTable(ResultTable table, int maxRowsToDump = 50)
		{
			List<string> list = null;
			list = (string.Equals(table.TableType, KnownTableTypes.RefinementResults) ? RefinementResultsColumnsToDump : (string.Equals(table.TableType, KnownTableTypes.InterleavingInformation) ? InterleavedResultsColumnsToDump : (string.Equals(table.TableType, KnownTableTypes.SpecialTermResults) ? BestBetsColumnsToDump : ((!string.Equals(table.TableType, KnownTableTypes.PersonalFavoriteResults)) ? ResultBlockColumnsToDump : PersonalFavoritesColumnsToDump))));
			IEnumerable<string> enumerable = list.Where((string columnName) => table.ContainsColumn(columnName));
			ULS.SendTraceTag(2488387u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "Result table: TableType={0}, RowCount={1}, QueryId={3}, QueryRuleId={2}", new object[4]
			{
				table.TableType,
				table.Table.Rows.Count,
				table.QueryId,
				table.QueryRuleId
			});
			if (enumerable.Count() == 0)
			{
				return;
			}
			int num = 0;
			foreach (DataRow resultRow in table.ResultRows)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("   ");
				foreach (string item in enumerable)
				{
					stringBuilder.AppendFormat("{0}={1}; ", item, resultRow[item]);
				}
				ULS.SendTraceTag(2488388u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, stringBuilder.ToString());
				if (++num > maxRowsToDump)
				{
					break;
				}
			}
		}
	}

	private static string componentName = typeof(ResultsMixerEvaluator).FullName;

	internal ResultsMixerEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(ResultsMixerOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new ResultsMixerProducer(base.QueryPipelineService);
	}
}
