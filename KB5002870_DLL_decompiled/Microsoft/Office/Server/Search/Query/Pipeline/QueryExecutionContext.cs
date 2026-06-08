using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ServiceModel;
using Microsoft.Ceres.Evaluation.Processing.Utilities.Hashing;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

public sealed class QueryExecutionContext
{
	private ConcurrentDictionary<Guid, QueryRuleEvaluationRecord> _QueryRuleEvaluationRecords = new ConcurrentDictionary<Guid, QueryRuleEvaluationRecord>();

	private IList<KeywordLookup> _KeywordLookups;

	private ConcurrentDictionary<string, QueryRoutingRecord> _QueryRoutingRecords = new ConcurrentDictionary<string, QueryRoutingRecord>();

	private Dictionary<string, SearchServiceApplicationFault> _QueryErrors;

	public bool EvaluationOnly { get; internal set; }

	public QueryConfiguration Configuration { get; private set; }

	internal int StartTick { get; set; }

	internal int RemoteFlowOverheadMs { get; set; }

	internal TreeNode OriginalQueryTree { get; set; }

	internal ITextualField OriginalTextualQuery { get; set; }

	internal string OriginalQuery { get; set; }

	internal bool IsAnonymousAccess { get; private set; }

	internal bool DebugMode { get; set; }

	internal BloomFilter<int> TenantPopularQueryCRCs { get; private set; }

	internal IEnumerable<QueryRuleEvaluationRecord> QueryRuleEvaluationRecords => _QueryRuleEvaluationRecords.Values;

	internal IList<KeywordLookup> KeywordLookups => _KeywordLookups;

	internal Dictionary<string, SearchServiceApplicationFault> QueryErrors
	{
		get
		{
			if (_QueryErrors == null)
			{
				_QueryErrors = new Dictionary<string, SearchServiceApplicationFault>();
			}
			return _QueryErrors;
		}
	}

	internal QLogQueryStatistics QueryStatistics { get; set; }

	internal IEnumerable<QueryRoutingRecord> QueryRoutingRecords => _QueryRoutingRecords.Values;

	internal QueryExecutionContext(QueryConfiguration configuration, IEnumerable<QueryRuleEvaluationRecord> ruleEvaluationRecords, IList<KeywordLookup> keywordLookups, BloomFilter<int> tenantPopularQueryCRCs)
	{
		Configuration = configuration;
		_KeywordLookups = keywordLookups;
		TenantPopularQueryCRCs = tenantPopularQueryCRCs;
		foreach (QueryRuleEvaluationRecord ruleEvaluationRecord in ruleEvaluationRecords)
		{
			if (ruleEvaluationRecord.QueryRule != null)
			{
				_QueryRuleEvaluationRecords.TryAdd(ruleEvaluationRecord.QueryRule.Id, ruleEvaluationRecord);
			}
		}
		StartTick = Environment.TickCount;
		IsAnonymousAccess = SearchAdminUtils.IsImsAnonymousAccess();
		DebugMode = QueryProperties.IsDebugMode(configuration.QueryProperties);
	}

	internal QueryRuleEvaluationRecord GetQueryRuleEvaluation(Guid queryRuleId)
	{
		QueryRuleEvaluationRecord value = null;
		_QueryRuleEvaluationRecords.TryGetValue(queryRuleId, out value);
		return value;
	}

	internal void AddQueryRoutingRecord(string queryId, QueryRoutingRecord routingRecord)
	{
		if (routingRecord != null)
		{
			_QueryRoutingRecords.TryAdd(queryId, routingRecord);
		}
	}

	internal void RemoveQueryRoutingRecord(string queryId)
	{
		QueryRoutingRecord value = null;
		if (_QueryRoutingRecords.ContainsKey(queryId))
		{
			_QueryRoutingRecords.TryRemove(queryId, out value);
		}
	}

	internal QueryRoutingRecord GetQueryRoutingRecord(string queryId)
	{
		QueryRoutingRecord value = null;
		_QueryRoutingRecords.TryGetValue(queryId, out value);
		return value;
	}

	internal void AddQueryError(string queryId, Exception ex)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		SearchServiceApplicationFault val = null;
		val = ((!(ex is FaultException<SearchServiceApplicationFault>)) ? ExceptionUtilities.GetFaultFromException(ex) : ((FaultException<SearchServiceApplicationFault>)ex).Detail);
		if (val == null)
		{
			val = new SearchServiceApplicationFault((SearchServiceApplicationFaultType)19, "");
		}
		QueryErrors[queryId] = val;
	}
}
