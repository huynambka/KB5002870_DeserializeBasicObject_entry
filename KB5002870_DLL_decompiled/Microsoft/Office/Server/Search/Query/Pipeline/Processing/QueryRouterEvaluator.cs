using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using BihConsumerInterop;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;
using Microsoft.Office.Server.Search.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class QueryRouterEvaluator : QueryPipelineEvaluatorBase<QueryRouterOperator>
{
	private delegate ResultTableCollection ExecuteFlowDelegate(string flowName, KeywordQueryProperties input);

	private delegate ResultTableCollection EvaluateQueryRulesDelegate(QueryExecutionContext executionContext);

	private sealed class QueryRouterProducer : QueryPipelineProducerBase<QueryRouterOperator>
	{
		private sealed class ExpectedResultsMutex
		{
		}

		private class AsyncQueryState
		{
			public string QueryId { get; set; }

			public IReadOnlyPropertyCollection QueryProperties { get; set; }

			public QueryRoutingRecord QueryRoutingRecord { get; set; }

			public IUpdateableDictionaryField<string, ResultTableCollection> ResultField { get; set; }

			public IDictionary<string, Exception> Failures { get; set; }

			public object SyncObject { get; set; }

			public ManualResetEventSlim ResetEvent { get; set; }

			public List<Guid> TriggeredRules { get; set; }

			public int QueryFlowDelegateStartTick { get; set; }

			public bool? IsRemote { get; set; }

			public int TotalExecutionTimeMs { get; set; }

			public int FlowExecutionTimeMs { get; set; }

			public long SqlExecutionTimeMs { get; set; }

			public int NumResults { get; set; }

			public List<NumResultsInfo> NumResultsInfos { get; set; }

			public AsyncQueryState()
			{
				TotalExecutionTimeMs = -1;
				FlowExecutionTimeMs = -1;
				SqlExecutionTimeMs = -1L;
				NumResults = -1;
				NumResultsInfos = new List<NumResultsInfo>();
			}
		}

		private class AsyncQueryWaitState
		{
			public IAsyncResult AsyncResult { get; set; }

			public string QueryId { get; set; }

			public Guid SourceId { get; set; }

			public SearchProvider Provider { get; set; }

			public IReadOnlyPropertyCollection QueryProperties { get; set; }

			public bool IsSubstrate { get; set; }
		}

		private class NumResultsInfo
		{
			public string TableType;

			public int RowCount;

			public int TotalHits;

			public int TotalHitsIncludingDuplicates;
		}

		private int _correlationIdInputFieldPosition;

		private int _queryIdFieldPosition;

		private int _sourceIdFieldPosition;

		private IUpdateableDictionaryField<string, ResultTableCollection> resultField;

		private readonly ExpectedResultsMutex expectedResultsMutex = new ExpectedResultsMutex();

		private HashSet<QueryRoutingRecord> expectedResults = new HashSet<QueryRoutingRecord>();

		private static BihConsumerRetail bihConsumer = new BihConsumerRetail("", "QueryRouterProducer");

		internal QueryRouterProducer(IQueryPipelineService service)
			: base(service)
		{
		}

		protected override void Initialize(TransformationHandler handler)
		{
			resultField = (IUpdateableDictionaryField<string, ResultTableCollection>)(object)handler.GetHolderFor(((RecordProducerBase<QueryRouterOperator>)(object)this).Operator.ResultFieldName);
			_correlationIdInputFieldPosition = ((RecordProducerBase<QueryRouterOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryRouterOperator>)(object)this).Operator.CorrelationIdFieldName);
			_queryIdFieldPosition = ((RecordProducerBase<QueryRouterOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryRouterOperator>)(object)this).Operator.QueryIdFieldName);
			_sourceIdFieldPosition = ((RecordProducerBase<QueryRouterOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryRouterOperator>)(object)this).Operator.SourceIdFieldName);
		}

		private static bool LogCorrelationId(Guid correlationIdToSet)
		{
			bool result = false;
			if (ULS.CorrelationGet() != correlationIdToSet && correlationIdToSet != Guid.Empty)
			{
				ULS.CorrelationStart(correlationIdToSet);
				result = true;
			}
			else
			{
				ULS.SendTraceTag(2213595u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryRouterEvaluator::CorrelationStart, Not starting a correlation as either the id for correlation is already set or its value is Guid.Empty ");
			}
			return result;
		}

		private void VerifyEmptyExpectedResults()
		{
			int count;
			lock (expectedResultsMutex)
			{
				count = expectedResults.Count;
				if (count > 0)
				{
					expectedResults = new HashSet<QueryRoutingRecord>();
				}
			}
			if (count > 0)
			{
				ULS.SendTraceTag(4208024u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "The query router was still waiting for old results of queries when we started processing a new one. Ignoring these.");
			}
		}

		private void AddExpectedResults(params QueryRoutingRecord[] records)
		{
			lock (expectedResultsMutex)
			{
				foreach (QueryRoutingRecord item in records)
				{
					expectedResults.Add(item);
				}
			}
		}

		private void AddExpectedResult(QueryRoutingRecord record)
		{
			lock (expectedResultsMutex)
			{
				expectedResults.Add(record);
			}
		}

		private bool TryRemoveFromExpectedResults(QueryRoutingRecord record)
		{
			lock (expectedResultsMutex)
			{
				return expectedResults.Remove(record);
			}
		}

		private HashSet<QueryRoutingRecord> RemoveAllExpectedResults()
		{
			lock (expectedResultsMutex)
			{
				HashSet<QueryRoutingRecord> result = new HashSet<QueryRoutingRecord>(expectedResults);
				expectedResults.Clear();
				return result;
			}
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			((IUpdateableDictionaryField)resultField).Clear();
			VerifyEmptyExpectedResults();
			if ((int)(IGuidField)((IFieldTuple)record)[_correlationIdInputFieldPosition] != 0)
			{
				Guid? guidValue = ((IGuidField)((IFieldTuple)record)[_correlationIdInputFieldPosition]).GuidValue;
				Guid guid = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
				QueryExecutionContext queryExecutionContext = base.QueryPipelineService.GetQueryExecutionContext(guid);
				if (queryExecutionContext == null)
				{
					ULS.SendTraceTag(922586u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryRouterEvaluator: Cannot retrieve query execution context for CorrelationId={0}.", guid);
					((TransformationBasedProducer<QueryRouterOperator>)this).SetNextRecord();
				}
				else
				{
					IEnumerable<QueryRoutingRecord> queryRoutingRecords = queryExecutionContext.QueryRoutingRecords;
					ExecuteQueries(record, queryRoutingRecords, queryExecutionContext, resultField);
					((TransformationBasedProducer<QueryRouterOperator>)this).SetNextRecord();
				}
			}
			else
			{
				ULS.SendTraceTag(922585u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryRouterEvaluator: Cannot retrieve query execution context. CorrelationId is null.");
				((TransformationBasedProducer<QueryRouterOperator>)this).SetNextRecord();
			}
		}

		private ResultTableCollection EvaluateQueryRules(QueryExecutionContext executionContext)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected O, but got Unknown
			//IL_0478: Unknown result type (might be due to invalid IL or missing references)
			//IL_047f: Expected O, but got Unknown
			_ = (int)executionContext.Configuration.QueryProperties["timeZoneId"];
			ResultTableCollection val = new ResultTableCollection();
			DataTable dataTable = new DataTable("EvaluationResults");
			dataTable.Columns.Add("QueryRuleId", Type.GetType("System.Guid"));
			dataTable.Columns.Add("MatchedConditionId", Type.GetType("System.Guid"));
			dataTable.Columns.Add("BoundVariables", Type.GetType("System.String"));
			dataTable.Columns.Add("QueryActionQueries", Type.GetType("System.String"));
			dataTable.Columns.Add("QueryActionTooltips", Type.GetType("System.String"));
			dataTable.Columns.Add("QueryActionBlockTitles", Type.GetType("System.String"));
			foreach (QueryRuleEvaluationRecord evalRecord in executionContext.QueryRuleEvaluationRecords.Where((QueryRuleEvaluationRecord i) => i.Triggered))
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["QueryRuleId"] = evalRecord.QueryRule.Id;
				QueryConditionEvaluationRecord queryConditionEvaluationRecord = null;
				if (evalRecord.MatchedQueryConditions != null)
				{
					queryConditionEvaluationRecord = evalRecord.MatchedQueryConditions.FirstOrDefault();
				}
				if (queryConditionEvaluationRecord != null)
				{
					dataRow["MatchedConditionId"] = queryConditionEvaluationRecord.QueryCondition.Id;
					StringBuilder stringBuilder = new StringBuilder(string.Format("<{{{0}}}=<{1}>>", "searchboxquery", SPSearchUtility.EncodeQueryRuleEvaluationFieldValue((string)executionContext.Configuration.QueryProperties["OriginalQueryText"])));
					stringBuilder.Append(",");
					stringBuilder.Append(string.Format("<{{{0}}}=<{1}>>", "searchTerms", SPSearchUtility.EncodeQueryRuleEvaluationFieldValue((string)executionContext.Configuration.QueryProperties["QueryText"])));
					foreach (BoundVariable boundVariable in queryConditionEvaluationRecord.BoundVariables)
					{
						if (boundVariable.Definition != null && !string.IsNullOrEmpty(boundVariable.Definition.Name))
						{
							stringBuilder.Append(",");
							stringBuilder.Append($"<{{{boundVariable.Definition.Name}}}=<{SPSearchUtility.EncodeQueryRuleEvaluationFieldValue(boundVariable.StringValue)}>>");
						}
					}
					dataRow["BoundVariables"] = stringBuilder.ToString();
				}
				IEnumerable<QueryRoutingRecord> enumerable = executionContext.QueryRoutingRecords.Where((QueryRoutingRecord x) => x.QueryRule != null && x.QueryRule.Id == evalRecord.QueryRule.Id);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
				foreach (QueryRoutingRecord item in enumerable)
				{
					Guid? guid = null;
					string value = null;
					string text = null;
					string value2 = null;
					if (item.Type == QueryRoutingRecord.QueryType.ResultBlock)
					{
						ResultBlockRoutingRecord resultBlockRoutingRecord = item as ResultBlockRoutingRecord;
						guid = resultBlockRoutingRecord.QueryAction.Id;
						value = resultBlockRoutingRecord.Properties.QueryText;
						value2 = resultBlockRoutingRecord.ResultTitle;
					}
					else if (item.Type == QueryRoutingRecord.QueryType.Substrate)
					{
						SubstrateRoutingRecord substrateRoutingRecord = item as SubstrateRoutingRecord;
						guid = ((substrateRoutingRecord.QueryAction != null) ? new Guid?(substrateRoutingRecord.QueryAction.Id) : ((Guid?)null));
						value = substrateRoutingRecord.Properties.QueryText;
						text = substrateRoutingRecord.UI_MatchedActionTooltip;
					}
					if (guid.HasValue)
					{
						dictionary.Add(guid.Value.ToString(), value);
						if (text != null)
						{
							dictionary2.Add(guid.Value.ToString(), text);
						}
						if (!string.IsNullOrWhiteSpace(value2))
						{
							dictionary3.Add(guid.Value.ToString(), value2);
						}
					}
				}
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				dataRow["QueryActionQueries"] = javaScriptSerializer.Serialize(dictionary);
				dataRow["QueryActionTooltips"] = javaScriptSerializer.Serialize(dictionary2);
				dataRow["QueryActionBlockTitles"] = javaScriptSerializer.Serialize(dictionary3);
				dataTable.Rows.Add(dataRow);
			}
			ResultTable val2 = new ResultTable();
			val2.Table = dataTable;
			val2.RowCount = dataTable.Rows.Count;
			val2.TotalRows = dataTable.Rows.Count;
			val2.IsTotalRowsExact = true;
			val2.TableType = "EvaluationResults";
			ResultTable val3 = val2;
			val.Add(val3);
			return val;
		}

		private void ExecuteQueries(IRecord originalQueryRecord, IEnumerable<QueryRoutingRecord> routingRecords, QueryExecutionContext executionContext, IUpdateableDictionaryField<string, ResultTableCollection> resultField)
		{
			List<WaitHandle> list = new List<WaitHandle>(1);
			QueryRoutingRecord[] array = routingRecords.ToArray();
			List<WaitHandle> list2 = new List<WaitHandle>(array.Count() - 1);
			List<AsyncQueryWaitState> list3 = new List<AsyncQueryWaitState>(array.Count());
			List<AsyncQueryState> list4 = new List<AsyncQueryState>(array.Count());
			bool flag = false;
			if ((bool)executionContext.Configuration.QueryProperties["BestBetQuery"])
			{
				flag = true;
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(18952388u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Best bet query, running only the best bet flow.");
				}
			}
			BehaviorPointData behaviorPointData = bihConsumer.BehaveAndGetData("QueryRouterProducer_ExecuteQueries_PartitionId");
			if (behaviorPointData == null || string.IsNullOrEmpty(behaviorPointData.String) || !executionContext.Configuration.QueryProperties.ContainsKey("PartitionId") || behaviorPointData.String.Equals(executionContext.Configuration.QueryProperties["PartitionId"].ToString(), StringComparison.OrdinalIgnoreCase))
			{
				bihConsumer.Behave("QueryRouterProducer::ExecuteQueries");
			}
			ExecuteFlowDelegate executeFlowDelegate = ExecuteQueryFlow;
			IAsyncResult asyncResult = null;
			int num = -1;
			int num2 = Environment.TickCount - executionContext.StartTick;
			object syncObject = new object();
			QueryConfiguration configuration = executionContext.Configuration;
			ConcurrentDictionary<string, Exception> concurrentDictionary = new ConcurrentDictionary<string, Exception>();
			IEnumerable<Guid> collection = from record in executionContext.QueryRuleEvaluationRecords
				where record.Triggered
				select record.QueryRule.Id;
			try
			{
				QueryRoutingRecord[] array2;
				if (!executionContext.EvaluationOnly)
				{
					array2 = array;
					object obj = default(object);
					foreach (QueryRoutingRecord queryRoutingRecord in array2)
					{
						if (flag && (queryRoutingRecord.Type == QueryRoutingRecord.QueryType.Substrate || queryRoutingRecord.Type == QueryRoutingRecord.QueryType.PersonalFavorite || queryRoutingRecord.Type == QueryRoutingRecord.QueryType.FillIn))
						{
							continue;
						}
						AddExpectedResult(queryRoutingRecord);
						queryRoutingRecord.Properties["ParentCorrelationId"] = executionContext.Configuration.QueryProperties["CorrelationId"];
						if ((!flag && !(queryRoutingRecord is SubstrateRoutingRecord)) || (flag && !(queryRoutingRecord is BestBetRoutingRecord)))
						{
							queryRoutingRecord.Properties["CorrelationId"] = Guid.NewGuid();
							if (!queryRoutingRecord.Properties.ValidateConfigurableLimitsForResultBlockQuery(base.QueryPipelineService.SearchApplication, (IPropertyCollection)(object)((queryRoutingRecord.QueryTranform != null) ? queryRoutingRecord.QueryTranform.OverrideProperties : null), executionContext.Configuration.QueryProperties))
							{
								ULS.SendTraceTag(1978506u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception while verifying query properties for QueryId {0}, QueryRuleId {1}, CorrelationId {2}, ParentCorrelationId {3}, SourceId {4}", queryRoutingRecord.QueryId ?? string.Empty, (queryRoutingRecord.QueryRule == null) ? string.Empty : queryRoutingRecord.QueryRule.Id.ToString(), queryRoutingRecord.Properties.CorrelationId.ToString(), queryRoutingRecord.Properties["ParentCorrelationId"].ToString(), queryRoutingRecord.SourceId.ToString());
								continue;
							}
							if (queryRoutingRecord.Properties.ContainsKey("SearchApplicationId"))
							{
								string text = null;
								if (queryRoutingRecord.Properties.TryGetValue("Constellation", ref obj))
								{
									text = obj as string;
								}
								ULSEvent.eventQueryTags.Send(queryRoutingRecord.Properties["SearchApplicationId"].ToString(), queryRoutingRecord.Properties["CorrelationId"].ToString(), queryRoutingRecord.Properties["ParentCorrelationId"].ToString(), string.Empty, string.Empty, string.Empty, string.Empty, queryRoutingRecord.QueryId ?? string.Empty, queryRoutingRecord.SourceId.ToString(), string.Empty, "IMS", (queryRoutingRecord.QueryRule == null) ? string.Empty : queryRoutingRecord.QueryRule.DisplayName, text ?? string.Empty);
							}
							ULS.SendTraceTag(1437848u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryRouterEvaluator: QueryId {0}, QueryRule {1}, CorrelationId {2}, ParentCorrelationId {3}, SourceId {4}", queryRoutingRecord.QueryId ?? string.Empty, (queryRoutingRecord.QueryRule == null) ? string.Empty : queryRoutingRecord.QueryRule.Id.ToString(), queryRoutingRecord.Properties["CorrelationId"].ToString(), queryRoutingRecord.Properties["ParentCorrelationId"].ToString(), queryRoutingRecord.SourceId.ToString());
							if (executionContext.DebugMode)
							{
								ULS.SendTraceTag(2488386u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryProperties");
							}
						}
						SearchProvider providerForQuery = GetProviderForQuery(queryRoutingRecord, configuration);
						num = ((num > (int)configuration.QueryProperties["Timeout"]) ? num : ((int)configuration.QueryProperties["Timeout"]));
						if (num > num2)
						{
							num -= num2;
						}
						if (providerForQuery == null)
						{
							ULS.SendTraceTag(922587u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryRouterEvaluator: Cannot retrieve provider for SourceId {0}.", queryRoutingRecord.SourceId);
							continue;
						}
						ManualResetEventSlim manualResetEventSlim = new ManualResetEventSlim();
						List<Guid> triggeredRules = ((!flag) ? ((queryRoutingRecord is SubstrateRoutingRecord) ? new List<Guid>(collection) : null) : ((queryRoutingRecord is BestBetRoutingRecord) ? new List<Guid>(collection) : null));
						AsyncQueryState asyncQueryState = new AsyncQueryState();
						asyncQueryState.QueryId = queryRoutingRecord.QueryId;
						asyncQueryState.QueryProperties = (IReadOnlyPropertyCollection)(object)queryRoutingRecord.Properties;
						asyncQueryState.Failures = concurrentDictionary;
						asyncQueryState.QueryRoutingRecord = queryRoutingRecord;
						asyncQueryState.ResultField = resultField;
						asyncQueryState.SyncObject = syncObject;
						asyncQueryState.ResetEvent = manualResetEventSlim;
						asyncQueryState.TriggeredRules = triggeredRules;
						asyncQueryState.IsRemote = SearchProvider.RemoteProviders.Contains(providerForQuery.Id);
						asyncQueryState.NumResultsInfos = new List<NumResultsInfo>();
						AsyncQueryState asyncQueryState2 = asyncQueryState;
						list4.Add(asyncQueryState2);
						QueryProperties properties = queryRoutingRecord.Properties;
						KeywordQueryProperties val = (KeywordQueryProperties)(object)((properties is KeywordQueryProperties) ? properties : null);
						if (val == null)
						{
							ULS.SendTraceTag(922588u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryRouterEvaluator: Not able to convert QueryProperties to KeywordQueryProperties");
						}
						IEnumerable<KeyValuePair<string, object>> enumerable = queryRoutingRecord.AddFieldsToInput(configuration);
						foreach (KeyValuePair<string, object> item in enumerable)
						{
							((QueryProperties)val)._Properties.InternalSet(item.Key, item.Value);
						}
						asyncQueryState2.QueryFlowDelegateStartTick = Environment.TickCount;
						asyncResult = executeFlowDelegate.BeginInvoke(providerForQuery.FlowName, val, RetrieveResultsForQuery, asyncQueryState2);
						bool isSubstrate = (flag ? (queryRoutingRecord is BestBetRoutingRecord) : (queryRoutingRecord is SubstrateRoutingRecord));
						AsyncQueryWaitState asyncQueryWaitState = new AsyncQueryWaitState();
						asyncQueryWaitState.AsyncResult = asyncResult;
						asyncQueryWaitState.QueryId = queryRoutingRecord.QueryId;
						asyncQueryWaitState.SourceId = queryRoutingRecord.SourceId;
						asyncQueryWaitState.Provider = providerForQuery;
						asyncQueryWaitState.QueryProperties = (IReadOnlyPropertyCollection)(object)queryRoutingRecord.Properties;
						asyncQueryWaitState.IsSubstrate = isSubstrate;
						AsyncQueryWaitState asyncQueryWaitState2 = asyncQueryWaitState;
						list3.Add(asyncQueryWaitState2);
						if (asyncQueryWaitState2.IsSubstrate)
						{
							list.Add(manualResetEventSlim.WaitHandle);
						}
						else
						{
							list2.Add(manualResetEventSlim.WaitHandle);
						}
					}
				}
				else
				{
					QueryRoutingRecord queryRoutingRecord2 = new QueryRoutingRecord("Evaluation Results", QueryRoutingRecord.QueryType.Evaluation);
					AddExpectedResults(queryRoutingRecord2);
					EvaluateQueryRulesDelegate evaluateQueryRulesDelegate = EvaluateQueryRules;
					ManualResetEventSlim manualResetEventSlim2 = new ManualResetEventSlim();
					AsyncQueryState asyncQueryState3 = new AsyncQueryState();
					asyncQueryState3.QueryId = "Evaluation Results";
					asyncQueryState3.QueryProperties = null;
					asyncQueryState3.QueryRoutingRecord = queryRoutingRecord2;
					asyncQueryState3.Failures = concurrentDictionary;
					asyncQueryState3.ResultField = resultField;
					asyncQueryState3.SyncObject = syncObject;
					asyncQueryState3.ResetEvent = manualResetEventSlim2;
					AsyncQueryState asyncQueryState4 = asyncQueryState3;
					list4.Add(asyncQueryState4);
					asyncResult = evaluateQueryRulesDelegate.BeginInvoke(executionContext, RetrieveResultsForEvaluation, asyncQueryState4);
					list.Add(manualResetEventSlim2.WaitHandle);
				}
				DateTime utcNow = DateTime.UtcNow;
				TimeSpan timeout = TimeSpan.FromMilliseconds((num > 0) ? num : (-1));
				WaitHandle[] array3 = list.ToArray();
				if (array3.Length > 0)
				{
					WaitHandle.WaitAll(array3, timeout);
				}
				TimeSpan ts = DateTime.UtcNow - utcNow;
				TimeSpan timeout2 = new TimeSpan(Math.Max(timeout.Subtract(ts).Ticks, TimeSpan.Zero.Ticks));
				IReadOnlyPropertyCollection queryProperties = executionContext.Configuration.QueryProperties;
				QueryProperties val2 = (QueryProperties)(object)((queryProperties is QueryProperties) ? queryProperties : null);
				if (list.Any() && base.QueryPipelineService.SearchApplication.MinimumPartialQueryTimeout >= 0 && val2 != null && !val2.IsEDiscoveryTemplate((IReadOnlyPropertyCollection)(object)val2))
				{
					timeout2 = new TimeSpan(Math.Min(timeout2.Ticks, Math.Max(TimeSpan.FromMilliseconds(base.QueryPipelineService.SearchApplication.MinimumPartialQueryTimeout).Ticks - ts.Ticks, TimeSpan.Zero.Ticks)));
				}
				WaitHandle[] array4 = list2.ToArray();
				if (array4.Length > 0)
				{
					WaitHandle.WaitAll(array4, timeout2);
				}
				CalculateRemoteOverhead(list4, executionContext);
				HashSet<QueryRoutingRecord> rest = RemoveAllExpectedResults();
				foreach (QueryRoutingRecord item2 in rest)
				{
					if (item2.Type == QueryRoutingRecord.QueryType.Substrate)
					{
						ULS.SendTraceTag(1978507u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Query router timed out after waiting for substrate query for {0} ms", num);
						concurrentDictionary[item2.QueryId] = new System.ServiceProcess.TimeoutException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)1556), new object[1] { (int)timeout.TotalMilliseconds / 1000 }));
					}
					else
					{
						concurrentDictionary[item2.QueryId] = new System.ServiceProcess.TimeoutException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)1556), new object[1] { (int)timeout2.Add(ts).TotalSeconds }));
					}
				}
				foreach (AsyncQueryState item3 in list4.Where((AsyncQueryState result) => rest.Contains(result.QueryRoutingRecord)))
				{
					item3.ResetEvent.Set();
				}
				if (array3.Length > 0)
				{
					WaitHandle.WaitAll(array3, TimeSpan.FromMilliseconds((num > 0) ? num : (-1)));
				}
				if (array4.Length > 0)
				{
					WaitHandle.WaitAll(array4, TimeSpan.FromMilliseconds((num > 0) ? num : (-1)));
				}
				LogFlowResults(list4);
				if (concurrentDictionary.Count <= 0)
				{
					return;
				}
				array2 = array;
				foreach (QueryRoutingRecord queryRoutingRecord3 in array2)
				{
					if (queryRoutingRecord3 != null && concurrentDictionary.TryGetValue(queryRoutingRecord3.QueryId, out var value))
					{
						if (queryRoutingRecord3 is SubstrateRoutingRecord)
						{
							throw value;
						}
						executionContext.AddQueryError(queryRoutingRecord3.QueryId, value);
					}
				}
			}
			finally
			{
				foreach (WaitHandle item4 in list)
				{
					item4?.Dispose();
				}
				foreach (WaitHandle item5 in list2)
				{
					item5?.Dispose();
				}
			}
		}

		private void CalculateRemoteOverhead(List<AsyncQueryState> queryResults, QueryExecutionContext executionContext)
		{
			int num = 0;
			int num2 = 0;
			foreach (AsyncQueryState queryResult in queryResults)
			{
				if (queryResult != null)
				{
					int totalExecutionTimeMs = queryResult.TotalExecutionTimeMs;
					int flowExecutionTimeMs = queryResult.FlowExecutionTimeMs;
					int num3 = totalExecutionTimeMs;
					if (queryResult.IsRemote.HasValue && queryResult.IsRemote.Value)
					{
						num3 = ((totalExecutionTimeMs > flowExecutionTimeMs) ? (totalExecutionTimeMs - flowExecutionTimeMs) : 0);
					}
					if (totalExecutionTimeMs > num)
					{
						num = totalExecutionTimeMs;
					}
					if (num3 > num2)
					{
						num2 = num3;
					}
				}
			}
			executionContext.RemoteFlowOverheadMs = ((num > num2) ? (num - num2) : 0);
			ULS.SendTraceTag(2475933u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose, "Remote query execution overhead is {0} ms", executionContext.RemoteFlowOverheadMs);
		}

		private void LogFlowResults(IEnumerable<AsyncQueryState> queryResults)
		{
			StringBuilder stringBuilder = new StringBuilder("QueryRouterEvaluator: Flows done ");
			stringBuilder.AppendLine();
			foreach (AsyncQueryState queryResult in queryResults)
			{
				if (queryResult == null)
				{
					continue;
				}
				stringBuilder.Append($"[{queryResult.QueryId ?? string.Empty};{queryResult.TotalExecutionTimeMs};{queryResult.FlowExecutionTimeMs};{queryResult.SqlExecutionTimeMs};{((queryResult.Failures == null) ? (-1) : (queryResult.Failures.ContainsKey(queryResult.QueryId) ? 1 : 0))};{queryResult.IsRemote}]");
				foreach (NumResultsInfo numResultsInfo in queryResult.NumResultsInfos)
				{
					stringBuilder.Append($"({numResultsInfo.TableType}:{numResultsInfo.RowCount}:{numResultsInfo.TotalHits}:{numResultsInfo.TotalHitsIncludingDuplicates})");
				}
				stringBuilder.AppendLine();
			}
			ULS.SendTraceTag(4208025u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, stringBuilder.ToString());
		}

		private int PopulateQueryState(int endTick, AsyncQueryState queryState, ResultTableCollection results, string strCorrelationId, string strParentCorrelationId)
		{
			int num = 0;
			int num2 = 0;
			if (queryState.QueryFlowDelegateStartTick > 0)
			{
				num = endTick - queryState.QueryFlowDelegateStartTick;
				num2 = (results.Properties.ContainsKey("ExecuteFlowMs") ? ((int)results.Properties["ExecuteFlowMs"]) : (-1));
				if (num2 >= 0 && num - num2 > 300)
				{
					ULS.SendTraceTag(2230490u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryRouterEvaluator: Overhead to execute query in delegate was {0} ms. CorrelationId {1} ParentCorrelationId {2}", num - num2, strCorrelationId, strParentCorrelationId);
				}
			}
			queryState.TotalExecutionTimeMs = num;
			queryState.FlowExecutionTimeMs = num2;
			queryState.SqlExecutionTimeMs = (results.Properties.ContainsKey("SqlExecutionTimeMs") ? ((long)results.Properties["SqlExecutionTimeMs"]) : (-1));
			return num;
		}

		private void RetrieveResultsForEvaluation(IAsyncResult asyncResult)
		{
			int tickCount = Environment.TickCount;
			AsyncQueryState asyncQueryState = (AsyncQueryState)asyncResult.AsyncState;
			Guid guid = (Guid)((asyncQueryState.QueryRoutingRecord == null) ? ((object)Guid.Empty) : ((asyncQueryState.QueryRoutingRecord.Properties != null) ? asyncQueryState.QueryRoutingRecord.Properties["CorrelationId"] : ((object)Guid.Empty)));
			ResultTableCollection val = null;
			bool? flag = null;
			try
			{
				try
				{
					object asyncDelegate = ((AsyncResult)asyncResult).AsyncDelegate;
					val = ((EvaluateQueryRulesDelegate)asyncDelegate).EndInvoke(asyncResult);
					string strCorrelationId = guid.ToString();
					string strParentCorrelationId = ((asyncQueryState.QueryRoutingRecord == null) ? string.Empty : ((asyncQueryState.QueryRoutingRecord.Properties != null) ? asyncQueryState.QueryRoutingRecord.Properties["ParentCorrelationId"].ToString() : string.Empty));
					PopulateQueryState(tickCount, asyncQueryState, val, strCorrelationId, strParentCorrelationId);
					if (val == null)
					{
						return;
					}
					if (asyncQueryState.NumResultsInfos == null)
					{
						asyncQueryState.NumResultsInfos = new List<NumResultsInfo>();
					}
					foreach (ResultTable item in val)
					{
						asyncQueryState.NumResultsInfos.Add(new NumResultsInfo
						{
							TableType = item.TableType,
							RowCount = item.RowCount,
							TotalHits = item.TotalRows,
							TotalHitsIncludingDuplicates = item.TotalRowsIncludingDuplicates
						});
					}
					lock (asyncQueryState.SyncObject)
					{
						flag = !TryRemoveFromExpectedResults(asyncQueryState.QueryRoutingRecord);
						if (flag != true)
						{
							resultField.Add(asyncQueryState.QueryId, val);
						}
					}
				}
				catch (Exception value)
				{
					lock (asyncQueryState.SyncObject)
					{
						if (!flag.HasValue)
						{
							flag = !TryRemoveFromExpectedResults(asyncQueryState.QueryRoutingRecord);
						}
						if (flag != true)
						{
							asyncQueryState.Failures[asyncQueryState.QueryId] = value;
						}
					}
					ULS.SendTraceTag(1085793u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryRouterEvaluator: evaluation retrieve results failure for query {0}", (asyncQueryState.QueryRoutingRecord != null) ? (" against source " + asyncQueryState.QueryRoutingRecord.SourceId) : string.Empty);
				}
				finally
				{
					if (!flag.HasValue)
					{
						flag = !TryRemoveFromExpectedResults(asyncQueryState.QueryRoutingRecord);
					}
					if (flag != true)
					{
						asyncQueryState.ResetEvent.Set();
					}
				}
			}
			catch (ObjectDisposedException ex)
			{
				ULS.SendTraceTag(1106829u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryRouterEvaluator:RetrieveResultsForEvaluation Dispose {0}", Logs.ExceptionInfo((Exception)ex));
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(2200093u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryRouterEvaluator:RetrieveResultsForEvaluation Other {0}", Logs.ExceptionInfo(ex2));
			}
		}

		private void RetrieveResultsForQuery(IAsyncResult asyncResult)
		{
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Expected I4, but got Unknown
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Expected I4, but got Unknown
			//IL_0464: Unknown result type (might be due to invalid IL or missing references)
			//IL_046e: Expected I4, but got Unknown
			int tickCount = Environment.TickCount;
			AsyncQueryState asyncQueryState = (AsyncQueryState)asyncResult.AsyncState;
			Guid correlationIdToSet = (Guid)((asyncQueryState.QueryRoutingRecord != null) ? asyncQueryState.QueryRoutingRecord.Properties["CorrelationId"] : ((object)Guid.Empty));
			bool flag = LogCorrelationId(correlationIdToSet);
			bool? flag2 = null;
			try
			{
				try
				{
					object asyncDelegate = ((AsyncResult)asyncResult).AsyncDelegate;
					string text = correlationIdToSet.ToString();
					string text2 = ((asyncQueryState.QueryRoutingRecord != null) ? asyncQueryState.QueryRoutingRecord.Properties["ParentCorrelationId"].ToString() : string.Empty);
					ResultTableCollection val = ((ExecuteFlowDelegate)asyncDelegate).EndInvoke(asyncResult);
					if (val == null)
					{
						ULS.SendTraceTag(922589u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : QueryRouterEvaluator: Executed query. The output record of the provider flow is null. CorrelationId {0} ParentCorrelationId {1}", new object[2] { text, text2 });
						return;
					}
					int num = PopulateQueryState(tickCount, asyncQueryState, val, text, text2);
					ULS.SendTraceTag(2200094u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : QueryRouterEvaluator:RetrieveResultsForQuery  CorrelationId {0} ParentCorrelationId {1}", new object[2] { text, text2 });
					if (asyncQueryState.TriggeredRules != null)
					{
						val.TriggeredRules = asyncQueryState.TriggeredRules;
					}
					foreach (ResultTable item in val)
					{
						item.QueryId = asyncQueryState.QueryId;
						item.Properties["ExecutionTimeMs"] = num;
						if (asyncQueryState.QueryRoutingRecord != null)
						{
							item.Properties["QueryModification"] = asyncQueryState.QueryProperties["QueryText"];
							if (asyncQueryState.QueryRoutingRecord.Type == QueryRoutingRecord.QueryType.ResultBlock && asyncQueryState.QueryRoutingRecord is ResultBlockRoutingRecord resultBlockRoutingRecord)
							{
								item.Properties["QueryRuleId"] = resultBlockRoutingRecord.QueryAction.Parent.Id;
								QueryConditionEvaluationRecord queryConditionEvaluationRecord = null;
								if (resultBlockRoutingRecord.QueryRuleEvaluation.MatchedQueryConditions != null)
								{
									queryConditionEvaluationRecord = resultBlockRoutingRecord.QueryRuleEvaluation.MatchedQueryConditions.FirstOrDefault();
								}
								if (queryConditionEvaluationRecord != null)
								{
									item.Properties["ClassConfidence"] = (int)queryConditionEvaluationRecord.Confidence;
									item.Properties["QueryConditionType"] = (byte)(int)queryConditionEvaluationRecord.QueryCondition.Type;
								}
								item.Properties["ResultTitle"] = resultBlockRoutingRecord.ResultTitle;
								item.Properties["ResultTitleUrl"] = resultBlockRoutingRecord.ResultTitleUrl;
								item.Properties["GroupTemplateId"] = resultBlockRoutingRecord.GroupTemplateId;
								item.Properties["ItemTemplateId"] = resultBlockRoutingRecord.ItemTemplateId;
								Guid guid = (Guid)asyncQueryState.QueryProperties["SourceId"];
								Guid sourceId = resultBlockRoutingRecord.SourceId;
								item.Properties["IsExternalSource"] = sourceId != guid;
							}
						}
						if (asyncQueryState.NumResultsInfos == null)
						{
							asyncQueryState.NumResultsInfos = new List<NumResultsInfo>();
						}
						asyncQueryState.NumResultsInfos.Add(new NumResultsInfo
						{
							TableType = item.TableType,
							RowCount = item.RowCount,
							TotalHits = item.TotalRows,
							TotalHitsIncludingDuplicates = item.TotalRowsIncludingDuplicates
						});
						ULS.SendTraceTag(4208026u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QueryRouterEvaluator: Received {0} (Total: {1} Total Including Duplicates: {2}) {3} results for the query with CorrelationId {4} ParentCorrelationId {5}", new object[6] { item.RowCount, item.TotalRows, item.TotalRowsIncludingDuplicates, item.TableType, text, text2 });
					}
					if (asyncQueryState.QueryRoutingRecord.Type == QueryRoutingRecord.QueryType.ResultBlock && asyncQueryState.QueryRoutingRecord is ResultBlockRoutingRecord resultBlockRoutingRecord2)
					{
						val.Properties["QueryRuleId"] = resultBlockRoutingRecord2.QueryAction.Parent.Id;
						QueryConditionEvaluationRecord queryConditionEvaluationRecord2 = null;
						if (resultBlockRoutingRecord2.QueryRuleEvaluation.MatchedQueryConditions != null)
						{
							queryConditionEvaluationRecord2 = resultBlockRoutingRecord2.QueryRuleEvaluation.MatchedQueryConditions.FirstOrDefault();
						}
						if (queryConditionEvaluationRecord2 != null)
						{
							val.Properties["ClassConfidence"] = (int)queryConditionEvaluationRecord2.Confidence;
						}
						val.Properties["IsHighConfidenceMode"] = resultBlockRoutingRecord2.IsHighConfidenceQuery;
					}
					lock (asyncQueryState.SyncObject)
					{
						flag2 = !TryRemoveFromExpectedResults(asyncQueryState.QueryRoutingRecord);
						if (flag2 != true)
						{
							resultField.Add(asyncQueryState.QueryId, val);
						}
					}
					if (flag2 != true)
					{
						ULS.SendTraceTag(922590u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryRouterEvaluator: Received results for the query with query type {0}", asyncQueryState.QueryRoutingRecord.Type);
					}
					else
					{
						ULS.SendTraceTag(4208027u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryRouterEvaluator: Received results for already timed out query with query type {0}", asyncQueryState.QueryRoutingRecord.Type);
					}
				}
				catch (Exception ex)
				{
					if (ex is QueryEmptyException)
					{
						return;
					}
					lock (asyncQueryState.SyncObject)
					{
						if (!flag2.HasValue)
						{
							flag2 = !TryRemoveFromExpectedResults(asyncQueryState.QueryRoutingRecord);
						}
						if (flag2 != true)
						{
							asyncQueryState.Failures[asyncQueryState.QueryId] = ex;
						}
					}
					ULS.SendTraceTag(1455296u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryRouterEvaluator: evaluation failure for query {0}", (asyncQueryState.QueryRoutingRecord != null) ? (" against source " + asyncQueryState.QueryRoutingRecord.SourceId) : string.Empty);
				}
				finally
				{
					if (!flag2.HasValue)
					{
						flag2 = !TryRemoveFromExpectedResults(asyncQueryState.QueryRoutingRecord);
					}
					if (flag2 != true)
					{
						asyncQueryState.ResetEvent.Set();
					}
				}
			}
			catch (ObjectDisposedException ex2)
			{
				ULS.SendTraceTag(1455297u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryRouterEvaluator:RetrieveResultsForQuery Dispose {0}", Logs.ExceptionInfo((Exception)ex2));
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(2200096u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryRouterEvaluator:RetrieveResultsForQuery Other {0}", Logs.ExceptionInfo(ex3));
			}
			finally
			{
				if (flag)
				{
					ULS.CorrelationEnd();
				}
			}
		}

		private SearchProvider GetProviderForQuery(QueryRoutingRecord routingRecord, QueryConfiguration queryConfiguration)
		{
			ISource source = queryConfiguration.GetSource(routingRecord.SourceId);
			if (source != null)
			{
				if (!source.Active)
				{
					ULS.SendTraceTag(1644363u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryRouterEvaluator: Source with Id {0} is inactive, returnning NULL provider!.", routingRecord.SourceId);
					return null;
				}
				return queryConfiguration.GetSearchProvider(source.ProviderId);
			}
			return null;
		}

		private ResultTableCollection ExecuteQueryFlow(string flowName, KeywordQueryProperties input)
		{
			ResultTableCollection val = null;
			bool flag = flowName.Equals("Microsoft.BestBetProviderFlow");
			Stopwatch stopwatch = Stopwatch.StartNew();
			ULS.CorrelationStart(((QueryProperties)input).CorrelationId);
			try
			{
				val = base.QueryPipelineService.ExecuteFlow(flowName, input, ((QueryProperties)input).Timeout);
			}
			catch (SqlException ex)
			{
				if (!flag)
				{
					throw;
				}
				ULS.SendTraceTag(3773081u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ignoring exception when processing best bets flow as timeouts are expected. {0}", Logs.ExceptionInfo((Exception)ex));
			}
			finally
			{
				ULS.CorrelationEnd();
				stopwatch.Stop();
				if (val != null)
				{
					val.Properties["ExecuteFlowMs"] = (int)stopwatch.ElapsedMilliseconds;
				}
			}
			return val;
		}
	}

	private static string componentName = typeof(QueryRouterEvaluator).FullName;

	internal QueryRouterEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(QueryRouterOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new QueryRouterProducer(base.QueryPipelineService);
	}
}
