using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Indexes.FastServerIndex;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Ceres.SearchCore.Utils;
using no.fast.cheetah;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal sealed class RefinementRetrievalEvaluator : BasicMarsLookupEvaluator<RefinementRetrievalOperator>
{
	private sealed class RefinementRetrievalProducer : BasicMarsLookupProducer<RefinementRetrievalOperator>
	{
		private int refinerOutputIndex;

		private readonly RefinerProducer producer = new RefinerProducer();

		private IList<FieldSpec> emptyFields = new List<FieldSpec>();

		public RefinementRetrievalProducer(IMarsLookupService lookupService, Func<ISchemaCatalog> schemaCatalog)
			: base(lookupService, schemaCatalog)
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected O, but got Unknown
			producer = new RefinerProducer();
			log = new LogContext(typeof(RefinementRetrievalProducer));
		}

		protected override void Initialize()
		{
			base.Initialize();
			refinerOutputIndex = MarsLookupUtils.GetOutput(((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.RefinersOutputLabel, out var found, ((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.Outputs);
			if (!found)
			{
				throw new ArgumentException("Will not output refiners due to operator initialization.");
			}
			IRecordSetTypeDescriptor recordSetType = ((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.Outputs[refinerOutputIndex].RecordSetType;
			producer.Initialize(recordSetType);
			((MultiOutputProducer<RefinementRetrievalOperator>)this).SetOutputProperties(refinerOutputIndex, producer.OutputProperties);
		}

		public override void ProcessRecord(IRecord record)
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			Guid correlationId = GetCorrelationId(record);
			bool flag = LogCorrelationId(correlationId);
			try
			{
				base.ProcessRecord(record);
				CheckSchemaServiceStatus();
				ISchemaCatalogLookup schemaLookup = MarsLookupOperatorSource.GetSchemaLookup();
				string indexSystemName;
				Guid tenantId;
				int schemaId = ((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.GetSchemaId(schemaLookup, record, out indexSystemName, out tenantId);
				IList<string> list = ((IListField<string>)(object)record[((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.RefinersFieldName]).List;
				IEnumerable<RefinerSpec> source = list.Select((string refiner) => schemaLookup.NormalizeRefiner(schemaId, refiner));
				List<RefinerSpec> list2 = source.Where((RefinerSpec rs) => rs != null).ToList();
				IField obj = record[((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.QueryTreeFieldName];
				ITreeNodeField val = (ITreeNodeField)(object)((obj is ITreeNodeField) ? obj : null);
				long? num = ((((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.GenerationIdFieldName == null) ? ((long?)null) : ((IInt64Field)record[((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.GenerationIdFieldName]).NullableInt64Value);
				long num2 = 0L;
				if (Fields.IsFieldNameSet(((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.TimeoutFieldName))
				{
					int num3 = record.Descriptor.Type.Position(((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.TimeoutFieldName);
					if (num3 > -1)
					{
						num2 = ((IInt32Field)((IFieldTuple)record)[num3]).Int32Value;
					}
				}
				TimeSpan timeSpan = ((num2 < 1) ? TimeSpan.MaxValue : TimeSpan.FromMilliseconds(num2));
				if (val.TreeNode == null)
				{
					ULS.SendTraceTag(6117145u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("The query tree was null. Not processing any query.", new object[0]));
					if (QueryOutputProducer.MetadataHolder != null)
					{
						QueryOutputProducer.MetadataHolder.Clear();
					}
					ProduceQueryOutput();
					return;
				}
				TreeNode treeNode = val.TreeNode;
				bool expectSecurityTrimming = ((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.ClaimSetFieldName != null;
				if (!SecurityTrimmingHelper.VerifySecurityTree(expectSecurityTrimming, treeNode, ((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.ClaimSetFieldName ?? "docacl"))
				{
					throw new InvalidOperationException("Security query tree validation failed.");
				}
				TreeNode val2 = treeNode.DeepCopy();
				SecurityTrimmingHelper.DetachPlaceholderFilterFromQueryTree(ref val2, expectSecurityTrimming, ((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.ClaimSetFieldName ?? "docacl");
				if (val2 == null)
				{
					throw new InvalidOperationException("No query tree is returned from DetachPlaceholderFilterFromQueryTree.");
				}
				IQuery val3 = MarsLookupProducer.CreateCheetahQuery(val2, null, correlationId, tenantId);
				Stopwatch stopwatch = new Stopwatch();
				IDictionary<string, object> dictionary = new Dictionary<string, object>();
				ExtendedPropertyBagHelpers.AddPerQueryFlights(dictionary, (IDictionary<string, string>)FastServerFlightAdapter.GetPerQueryFlights(tenantId));
				bool flag2 = VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1654287269);
				bool flag3 = VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)453138747);
				if (flag2 || flag3)
				{
					ExtendedPropertyBagHelpers.AddStringFieldFromRecordToPropertyBag(record, dictionary, ((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.ClaimSetFieldName, ExtendedPropertyDefinitions.ClaimSet, true, (Predicate<string>)((string x) => SecurityTrimmingHelper.ClaimSetValidator(x, expectSecurityTrimming)));
					dictionary.Add(ExtendedPropertyDefinitions.ExpectSecurityTrimming, expectSecurityTrimming);
				}
				if (VariantConfiguration.IsFeatureEnabled((ExpFeatureId)453138747, tenantId.ToString()))
				{
					byte[] claimSetHash = GetClaimSetHash(record);
					if (claimSetHash != null)
					{
						dictionary[ExtendedPropertyDefinitions.ClaimSetHash] = claimSetHash;
					}
				}
				ExtendedPropertyBagHelpers.LogExtendedPropertyBagInfo(log, dictionary, tenantId);
				QueryResult newResults = LookupService.ExecuteQueryWithPropertyBag(Packer.Pack((ICheetahMessage)(object)val3), num, tenantId, Guid.Empty, correlationId, string.Empty, 1, 0, string.Empty, emptyFields, (string)null, list2.Select((RefinerSpec spec) => spec.NormalizedSpec), indexSystemName, string.Empty, 0, timeSpan, MarsLookupUtils.DefaultIndexScope, (QueryHints)0, dictionary, false);
				stopwatch.Stop();
				ULS.SendTraceTag(6117146u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "RefinementRetrieval used {0} ms retrieving results from MLS.", new object[1] { stopwatch.ElapsedMilliseconds });
				producer.InitRefinerResult(newResults, list2);
				while (producer.ProduceNextResult())
				{
					((MultiOutputProducer<RefinementRetrievalOperator>)this).SetNextRecord(refinerOutputIndex, producer.OutputProperties.Holder);
					((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.QueueListenerEvent();
				}
				ProduceQueryOutput();
			}
			finally
			{
				if (flag)
				{
					ULS.CorrelationEnd();
				}
			}
		}

		private string GetClaimSet(IRecord record)
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			if (Fields.IsFieldNameSet(((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.ClaimSetFieldName))
			{
				return ((IStringField)record[((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.ClaimSetFieldName]).StringValue;
			}
			return null;
		}

		private byte[] GetClaimSetHash(IRecord record)
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			if (Fields.IsFieldNameSet(((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.ClaimSetHashFieldName))
			{
				return ((IBlobField)record[((RecordProducerBase<RefinementRetrievalOperator>)(object)this).Operator.ClaimSetHashFieldName]).BlobValue;
			}
			return null;
		}
	}

	private readonly IMarsLookupService lookup;

	private readonly Func<ISchemaCatalog> schema;

	internal RefinementRetrievalEvaluator(IMarsLookupService lookup, Func<ISchemaCatalog> schema)
	{
		this.lookup = lookup;
		this.schema = schema;
	}

	protected override IRecordProducer GetProducer(RefinementRetrievalOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new RefinementRetrievalProducer(lookup, schema);
	}
}
