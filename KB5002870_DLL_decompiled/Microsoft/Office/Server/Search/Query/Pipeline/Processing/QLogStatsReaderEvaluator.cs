using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.Evaluation.Processing.Utilities.Hashing;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class QLogStatsReaderEvaluator : QueryPipelineEvaluatorBase<QLogStatsReaderOperator>
{
	private sealed class Producer : QueryPipelineProducerBase<QLogStatsReaderOperator>
	{
		private int _correlationIdInputFieldPosition;

		private int _queryTextInputFieldPosition;

		private int _languageInputFieldPosition;

		private int _sourceIdInputFieldPosition;

		private int _partitionIdInputFieldPosition;

		private int _siteIdInputFieldPosition;

		private int _webIdInputFieldPosition;

		private int? _maxQueryTextLength;

		private readonly CrcComputation crcComputation;

		public Producer(IQueryPipelineService service)
			: base(service)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			crcComputation = new CrcComputation();
			crcComputation.InitInternalTables();
		}

		protected override void Initialize(TransformationHandler handler)
		{
			_correlationIdInputFieldPosition = ((RecordProducerBase<QLogStatsReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position("CorrelationId");
			_queryTextInputFieldPosition = ((RecordProducerBase<QLogStatsReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QLogStatsReaderOperator>)(object)this).Operator.QueryTextFieldName);
			_languageInputFieldPosition = ((RecordProducerBase<QLogStatsReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QLogStatsReaderOperator>)(object)this).Operator.LanguageFieldName);
			_sourceIdInputFieldPosition = ((RecordProducerBase<QLogStatsReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QLogStatsReaderOperator>)(object)this).Operator.SorceIdFieldName);
			_partitionIdInputFieldPosition = ((RecordProducerBase<QLogStatsReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QLogStatsReaderOperator>)(object)this).Operator.PartitionIdFieldName);
			_siteIdInputFieldPosition = ((RecordProducerBase<QLogStatsReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QLogStatsReaderOperator>)(object)this).Operator.SiteIdFieldName);
			_webIdInputFieldPosition = ((RecordProducerBase<QLogStatsReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QLogStatsReaderOperator>)(object)this).Operator.WebIdFieldName);
			_maxQueryTextLength = (((RecordProducerBase<QLogStatsReaderOperator>)(object)this).Operator.MaxQueryTextLength.HasValue ? ((RecordProducerBase<QLogStatsReaderOperator>)(object)this).Operator.MaxQueryTextLength : new int?(1023));
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected O, but got Unknown
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Expected O, but got Unknown
			IGuidField val = (IGuidField)((IFieldTuple)record)[_sourceIdInputFieldPosition];
			ITextualField val2 = (ITextualField)((IFieldTuple)record)[_queryTextInputFieldPosition];
			IGuidField val3 = (IGuidField)((IFieldTuple)record)[_correlationIdInputFieldPosition];
			IGuidField val4 = (IGuidField)((IFieldTuple)record)[_partitionIdInputFieldPosition];
			IGuidField val5 = (IGuidField)((IFieldTuple)record)[_siteIdInputFieldPosition];
			IGuidField val6 = (IGuidField)((IFieldTuple)record)[_webIdInputFieldPosition];
			IStringField val7 = (IStringField)((IFieldTuple)record)[_languageInputFieldPosition];
			if (!((IField)val3).IsNull())
			{
				Guid guid = Guid.Empty;
				if (!((IField)val3).IsNull())
				{
					guid = val3.GuidValue ?? Guid.Empty;
				}
				QueryExecutionContext queryExecutionContext = base.QueryPipelineService.GetQueryExecutionContext(guid);
				if (queryExecutionContext == null)
				{
					ULS.SendTraceTag(2200082u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "Query execution context is null for CorrelationId={0}. Pass the input record through.", new object[1] { guid }));
					((TransformationBasedProducer<QLogStatsReaderOperator>)this).SetNextRecord();
					return;
				}
				Guid tenantId = Guid.Empty;
				Guid siteId = Guid.Empty;
				Guid webId = Guid.Empty;
				Guid sourceId = Guid.Empty;
				string text = null;
				if (!((IField)val4).IsNull())
				{
					tenantId = val4.GuidValue ?? Guid.Empty;
				}
				if (!((IField)val5).IsNull())
				{
					siteId = val5.GuidValue ?? Guid.Empty;
				}
				if (!((IField)val6).IsNull())
				{
					webId = val6.GuidValue ?? Guid.Empty;
				}
				if (!((IField)val).IsNull())
				{
					sourceId = val.GuidValue ?? Guid.Empty;
				}
				if (!((IField)val2).IsNull())
				{
					SeekableTextReader contentReader = ((IContentReaderCursorField)val2).ContentReader;
					try
					{
						text = ((TextReader)(object)contentReader).ReadToEnd();
					}
					finally
					{
						((IDisposable)contentReader)?.Dispose();
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(2200083u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Ignore empty query");
					((TransformationBasedProducer<QLogStatsReaderOperator>)this).SetNextRecord();
					return;
				}
				if (text.Length > _maxQueryTextLength)
				{
					ULS.SendTraceTag(2405013u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Query string is too long > " + _maxQueryTextLength);
					((TransformationBasedProducer<QLogStatsReaderOperator>)this).SetNextRecord();
					return;
				}
				QLogStatsQueryListBuilder qLogStatsQueryListBuilder = new QLogStatsQueryListBuilder(text, ((IField)val7).IsNull() ? null : val7.StringValue);
				foreach (QueryRuleEvaluationRecord queryRuleEvaluationRecord in queryExecutionContext.QueryRuleEvaluationRecords)
				{
					if (!queryRuleEvaluationRecord.NeedQueryConditionEvaluation)
					{
						continue;
					}
					QueryConditionCollection queryConditions = queryRuleEvaluationRecord.QueryRule.QueryConditions;
					foreach (QueryCondition item in (OrderedCollectionBase<QueryCondition>)(object)queryConditions)
					{
						item.Accept((IQueryConditionVisitor)(object)qLogStatsQueryListBuilder);
					}
				}
				if (qLogStatsQueryListBuilder.SeenConditionThatNeedsQueryStatistics)
				{
					string[] queries = qLogStatsQueryListBuilder.GetQueries();
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(2200084u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "Requesting statistics for queries."));
					}
					try
					{
						if (QueryStatisticsMayBeAvailableInDatabase(queries, qLogStatsQueryListBuilder.Culture, queryExecutionContext.TenantPopularQueryCRCs))
						{
							queryExecutionContext.QueryStatistics = QLogQueryStatistics.ReadQueryStatistics(queries, base.QueryPipelineService.GetQueryStatisticsReader(tenantId, siteId, webId, sourceId, queries, qLogStatsQueryListBuilder.Culture));
						}
						else
						{
							ULS.SendTraceTag(2487814u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "No query statistics are avalable in the database for query according to bloom filter."));
						}
					}
					catch (SqlException ex)
					{
						ULS.SendTraceTag(2394315u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "No query statistics are avalable for query due to the exception: {0}", new object[1] { Logs.ExceptionInfo((Exception)ex) }));
					}
				}
				else
				{
					ULS.SendTraceTag(2200085u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : There is no active query condition that requires query statistics. Skip reading statistics.");
				}
			}
			((TransformationBasedProducer<QLogStatsReaderOperator>)this).SetNextRecord();
		}

		private bool QueryStatisticsMayBeAvailableInDatabase(string[] queries, CultureInfo culture, BloomFilter<int> tenantPopularQueryCRCs)
		{
			if (tenantPopularQueryCRCs == null)
			{
				ULS.SendTraceTag(2487815u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Popular queries bloom filter is null.");
				return true;
			}
			for (int i = 0; i < queries.Length; i++)
			{
				int hash = QueryLogUtility.GetHash(crcComputation, queries[i], culture.LCID);
				if (tenantPopularQueryCRCs.Query(hash))
				{
					ULS.SendTraceTag(2487816u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "Popular queries bloom filter test is positive for query."));
					return true;
				}
			}
			return false;
		}
	}

	private static string componentName = typeof(QLogStatsReaderEvaluator).FullName;

	internal QLogStatsReaderEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(QLogStatsReaderOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new Producer(base.QueryPipelineService);
	}
}
