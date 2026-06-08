using System;
using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Ceres.SearchCore.Utils;
using no.fast.cheetah;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal sealed class QueryTermStatisticsEvaluator : ProducerEvaluator<QueryTermStatisticsOperator>
{
	private sealed class QueryTermStatisticsProducer : TransformationBasedProducer<QueryTermStatisticsOperator>
	{
		private readonly LogContext log = QueryTermStatisticsOperator.LogContext;

		private int queryTreeFieldPos = -1;

		private int generationIdFieldPos = -1;

		private int timeoutFieldPos = -1;

		private int tenantIdFieldPos = -1;

		private int indexSystemFieldPos = -1;

		private int rankModelIdFieldPos = -1;

		private int correlationIdFieldPos = -1;

		private IUpdateableListField<byte[]> outputField;

		private readonly IMarsLookupService lookupService;

		public QueryTermStatisticsProducer(IMarsLookupService lookupService)
		{
			this.lookupService = lookupService;
		}

		protected override void Initialize(TransformationHandler handler)
		{
			outputField = handler.GetHolderFor(((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).Operator.StatisticsBlobsOutputField) as IUpdateableListField<byte[]>;
			IRecordTypeDescriptor recordType = ((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).InputProperties.RecordSetType.RecordType;
			queryTreeFieldPos = recordType.Position(((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).Operator.QueryTreeFieldName);
			if (Fields.IsFieldNameSet(((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).Operator.GenerationIdFieldName))
			{
				generationIdFieldPos = recordType.Position(((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).Operator.GenerationIdFieldName);
			}
			if (Fields.IsFieldNameSet(((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).Operator.TimeoutFieldName))
			{
				timeoutFieldPos = recordType.Position(((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).Operator.TimeoutFieldName);
			}
			if (Fields.IsFieldNameSet(((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).Operator.TenantIdFieldName))
			{
				tenantIdFieldPos = recordType.Position(((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).Operator.TenantIdFieldName);
			}
			if (Fields.IsFieldNameSet(((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).Operator.IndexSystemFieldName))
			{
				indexSystemFieldPos = recordType.Position(((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).Operator.IndexSystemFieldName);
			}
			if (Fields.IsFieldNameSet(((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).Operator.RankingModelIdFieldName))
			{
				rankModelIdFieldPos = recordType.Position(((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).Operator.RankingModelIdFieldName);
			}
			if (Fields.IsFieldNameSet(((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).Operator.CorrelationIdFieldName))
			{
				correlationIdFieldPos = recordType.Position(((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).Operator.CorrelationIdFieldName);
			}
		}

		public override void ProcessRecordCore(IRecord record)
		{
			IQuery val = QueryTreeSerializer.ToCheetah(GetQueryTree(record), null, GetCorrelationId(record), GetTenantId(record));
			IDictionary<string, object> dictionary = new Dictionary<string, object>();
			ExtendedPropertyBagHelpers.LogExtendedPropertyBagInfo(log, dictionary, val.TenantId);
			outputField.List = lookupService.GetTermStatisticsWithPropertyBag(Packer.Pack((ICheetahMessage)(object)val), val.TenantId, Guid.Empty, val.CorrelationId, ((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).Operator.QueryAllFragments, GetGenerationId(record), GetRankModelId(record), GetIndexSystemName(record), GetTimeout(record), dictionary);
			base.SetNextRecord();
		}

		private TreeNode GetQueryTree(IRecord input)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return ((ITreeNodeField)((IFieldTuple)input)[queryTreeFieldPos]).TreeNode;
		}

		private Guid GetTenantId(IRecord input)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			if (tenantIdFieldPos <= -1)
			{
				return Guid.Empty;
			}
			return ((IGuidField)((IFieldTuple)input)[tenantIdFieldPos]).GuidValue ?? Guid.Empty;
		}

		private Guid GetCorrelationId(IRecord input)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			if (correlationIdFieldPos <= -1)
			{
				return Guid.Empty;
			}
			return ((IGuidField)((IFieldTuple)input)[correlationIdFieldPos]).GuidValue ?? Guid.Empty;
		}

		private long? GetGenerationId(IRecord input)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if (generationIdFieldPos > -1)
			{
				return ((IInt64Field)((IFieldTuple)input)[generationIdFieldPos]).NullableInt64Value;
			}
			return null;
		}

		private TimeSpan GetTimeout(IRecord input)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if (timeoutFieldPos > -1)
			{
				long? nullableInt64Value = ((IInt64Field)((IFieldTuple)input)[timeoutFieldPos]).NullableInt64Value;
				if (!nullableInt64Value.HasValue || nullableInt64Value < 1 || nullableInt64Value > int.MaxValue)
				{
					return TimeSpan.MaxValue;
				}
				return TimeSpan.FromMilliseconds(nullableInt64Value.Value);
			}
			return TimeSpan.MaxValue;
		}

		private string GetRankModelId(IRecord input)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if (rankModelIdFieldPos > -1)
			{
				return ((IStringField)((IFieldTuple)input)[rankModelIdFieldPos]).StringValue;
			}
			return string.Empty;
		}

		private string GetIndexSystemName(IRecord input)
		{
			string text = ((RecordProducerBase<QueryTermStatisticsOperator>)(object)this).Operator.IndexSystemName;
			if (indexSystemFieldPos > -1)
			{
				IField obj = ((IFieldTuple)input)[indexSystemFieldPos];
				IStringField val = (IStringField)(object)((obj is IStringField) ? obj : null);
				if (val != null && !((IField)val).IsNull())
				{
					text = val.StringValue;
				}
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				ISchemaCatalogLookup schemaLookup = MarsLookupOperatorSource.GetSchemaLookup();
				int schemaId = schemaLookup.GetSchemaId(GetTenantId(input), (string)null);
				return schemaLookup.GetIndexSystem(schemaId);
			}
			return text;
		}
	}

	private readonly IMarsLookupService lookupService;

	public QueryTermStatisticsEvaluator(IMarsLookupService lookupService)
	{
		this.lookupService = lookupService;
	}

	protected override IRecordProducer GetProducer(QueryTermStatisticsOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new QueryTermStatisticsProducer(lookupService);
	}
}
