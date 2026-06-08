using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class QueryClassifierEvaluator : QueryPipelineEvaluatorBase<QueryClassifierOperator>
{
	private sealed class Producer : QueryPipelineProducerBase<QueryClassifierOperator>
	{
		private int _correlationIdInputFieldPosition;

		private int _queryTextInputFieldPosition;

		private int _sourceIdInputFieldPosition;

		private int _partitionIdInputFieldPosition;

		private int _siteIdInputFieldPosition;

		private int _webIdInputFieldPosition;

		private int _languageInputFieldPosition;

		public Producer(IQueryPipelineService service)
			: base(service)
		{
		}

		protected override void Initialize(TransformationHandler handler)
		{
			_correlationIdInputFieldPosition = ((RecordProducerBase<QueryClassifierOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position("CorrelationId");
			_queryTextInputFieldPosition = ((RecordProducerBase<QueryClassifierOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryClassifierOperator>)(object)this).Operator.QueryTextFieldName);
			_sourceIdInputFieldPosition = ((RecordProducerBase<QueryClassifierOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryClassifierOperator>)(object)this).Operator.SourceIdFieldName);
			_partitionIdInputFieldPosition = ((RecordProducerBase<QueryClassifierOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryClassifierOperator>)(object)this).Operator.PartitionIdFieldName);
			_siteIdInputFieldPosition = ((RecordProducerBase<QueryClassifierOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryClassifierOperator>)(object)this).Operator.SiteIdFieldName);
			_webIdInputFieldPosition = ((RecordProducerBase<QueryClassifierOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryClassifierOperator>)(object)this).Operator.WebIdFieldName);
			_languageInputFieldPosition = ((RecordProducerBase<QueryClassifierOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryClassifierOperator>)(object)this).Operator.LanguageFieldName);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Expected O, but got Unknown
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Expected O, but got Unknown
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Expected O, but got Unknown
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Expected O, but got Unknown
			IStringField val = (IStringField)((IFieldTuple)record)[_languageInputFieldPosition];
			Guid guid = Guid.Empty;
			if ((int)(IGuidField)((IFieldTuple)record)[_correlationIdInputFieldPosition] != 0)
			{
				Guid? guidValue = ((IGuidField)((IFieldTuple)record)[_correlationIdInputFieldPosition]).GuidValue;
				guid = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
			}
			Guid currentSourceId = Guid.Empty;
			if ((int)(IGuidField)((IFieldTuple)record)[_sourceIdInputFieldPosition] != 0)
			{
				Guid? guidValue2 = ((IGuidField)((IFieldTuple)record)[_sourceIdInputFieldPosition]).GuidValue;
				currentSourceId = (guidValue2.HasValue ? guidValue2.Value : Guid.Empty);
			}
			if (guid != Guid.Empty)
			{
				base.QueryPipelineService.GetQueryConfiguration(guid);
				Guid tenantId = Guid.Empty;
				Guid currentSiteId = Guid.Empty;
				Guid currentWebId = Guid.Empty;
				IGuidField val2 = (IGuidField)((IFieldTuple)record)[_partitionIdInputFieldPosition];
				IGuidField val3 = (IGuidField)((IFieldTuple)record)[_siteIdInputFieldPosition];
				IGuidField val4 = (IGuidField)((IFieldTuple)record)[_webIdInputFieldPosition];
				if (!((IField)val2).IsNull())
				{
					tenantId = val2.GuidValue ?? Guid.Empty;
				}
				if (!((IField)val3).IsNull())
				{
					currentSiteId = val3.GuidValue ?? Guid.Empty;
				}
				if (!((IField)val4).IsNull())
				{
					currentWebId = val4.GuidValue ?? Guid.Empty;
				}
				ClassifierInput classifierInput = new ClassifierInput();
				classifierInput.CurrentSiteId = currentSiteId;
				classifierInput.CurrentWebId = currentWebId;
				classifierInput.TokenAnnotationName = ((RecordProducerBase<QueryClassifierOperator>)(object)this).Operator.TokenAnnotationName;
				classifierInput.CurrentSourceId = currentSourceId;
				classifierInput.EntityAnnotationName = ((RecordProducerBase<QueryClassifierOperator>)(object)this).Operator.EntityAnnotationName;
				classifierInput.Language = (((IField)val).IsNull() ? "en" : val.StringValue);
				classifierInput.QueryTextField = (ITextualField)((IFieldTuple)record)[_queryTextInputFieldPosition];
				ClassifierInput input = classifierInput;
				QueryExecutionContext queryExecutionContext = base.QueryPipelineService.GetQueryExecutionContext(guid);
				if (queryExecutionContext == null)
				{
					ULS.SendTraceTag(2200086u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "Query execution context is null for CorrelationId={0}. Pass the input record through.", new object[1] { guid }));
					((TransformationBasedProducer<QueryClassifierOperator>)this).SetNextRecord();
					return;
				}
				EvaluateQueryConditions(tenantId, queryExecutionContext, input);
			}
			((TransformationBasedProducer<QueryClassifierOperator>)this).SetNextRecord();
		}

		private void EvaluateQueryConditions(Guid tenantId, QueryExecutionContext queryExecutionContext, ClassifierInput input)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Invalid comparison between Unknown and I4
			ULSTraceLevel val = (ULSTraceLevel)(queryExecutionContext.DebugMode ? 20 : 100);
			ULS.SendTraceTag(2200087u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, val, componentName + " : Start EvaluateQueryConditions. CurrentSiteId={0}, CurrentWebId={1}, CurrentSourceId={2}, Language={3}", new object[4] { input.CurrentSiteId, input.CurrentWebId, input.CurrentSourceId, input.Language });
			QueryConditionAnalyzer queryConditionAnalyzer = new QueryConditionAnalyzer(tenantId, input, queryExecutionContext.KeywordLookups, queryExecutionContext.QueryStatistics);
			foreach (QueryRuleEvaluationRecord queryRuleEvaluationRecord in queryExecutionContext.QueryRuleEvaluationRecords)
			{
				if (!queryRuleEvaluationRecord.NeedQueryConditionEvaluation)
				{
					ULS.SendTraceTag(2200088u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, val, componentName + " : QueryClassifierEvaluator: Skip QueryRule {0} (NeedQueryConditionEvaluation==false)", new object[1] { queryRuleEvaluationRecord.QueryRule.Id });
					continue;
				}
				QueryConditionCollection queryConditions = queryRuleEvaluationRecord.QueryRule.QueryConditions;
				List<QueryConditionEvaluationRecord> list = null;
				foreach (QueryCondition item in (OrderedCollectionBase<QueryCondition>)(object)queryConditions)
				{
					item.Accept((IQueryConditionVisitor)(object)queryConditionAnalyzer);
					QueryConditionEvaluationRecord currentEvaluationResult = queryConditionAnalyzer.CurrentEvaluationResult;
					if (currentEvaluationResult == null)
					{
						continue;
					}
					if (list == null)
					{
						list = new List<QueryConditionEvaluationRecord>();
					}
					ULS.SendTraceTag(2200089u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : QueryRule {0} has matched query condition Type {1}, Id {2}, Confidence {3}", new object[4]
					{
						queryRuleEvaluationRecord.QueryRule.Id,
						currentEvaluationResult.QueryCondition.Type,
						currentEvaluationResult.QueryCondition.Id,
						currentEvaluationResult.Confidence
					});
					foreach (BoundVariable boundVariable in currentEvaluationResult.BoundVariables)
					{
						ULS.SendTraceTag(2200090u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : BoundVariable Name [{0}], StringValue [{1}], Type [{2}], Origin [{3}]", new object[4]
						{
							boundVariable.Definition.Name,
							boundVariable.StringValue,
							boundVariable.Definition.Type,
							boundVariable.Definition.Origin
						});
						if ((int)boundVariable.Definition.Type != 1)
						{
							continue;
						}
						foreach (Guid termIdValue in boundVariable.TermIdValues)
						{
							ULS.SendTraceTag(2200091u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : TermId [{0}]", new object[1] { termIdValue });
						}
					}
					list.Add(currentEvaluationResult);
				}
				if (list == null && ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, val))
				{
					ULS.SendTraceTag(2200092u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, val, componentName + " : QueryRule {0} has no query conditions matched", new object[1] { queryRuleEvaluationRecord.QueryRule.Id });
				}
				queryRuleEvaluationRecord.CompleteQueryConditionEvaluation(list == null, list);
			}
		}
	}

	private static string componentName = typeof(QueryClassifierEvaluator).Name;

	internal QueryClassifierEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(QueryClassifierOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new Producer(base.QueryPipelineService);
	}
}
