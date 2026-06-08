using System;
using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal sealed class TermFrequencyEvaluator : ProducerEvaluator<TermFrequencyOperator>
{
	private sealed class TermFrequencyProducer : BasicTermFrequencyProducer<TermFrequencyOperator>
	{
		private readonly LogContext log = TermFrequencyOperator.LogContext;

		private readonly IList<string> terms = new List<string>(1000);

		private Guid? currentTenant;

		private string currentIndexSystem;

		private int termFieldPosition;

		public TermFrequencyProducer(IMarsLookupService lookupService)
			: base(lookupService)
		{
		}

		protected override void Initialize()
		{
			base.Initialize();
			IRecordTypeDescriptor recordType = ((RecordProducerBase<TermFrequencyOperator>)(object)this).InputProperties.RecordSetType.RecordType;
			termFieldPosition = recordType.Position(((RecordProducerBase<TermFrequencyOperator>)(object)this).Operator.TermFieldName);
		}

		private string GetTerm(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return ((IStringField)((IFieldTuple)record)[termFieldPosition]).StringValue;
		}

		public override void ProcessRecord(IRecord record)
		{
			Guid? guid = currentTenant;
			Guid? guid2 = RequestTenantId(record);
			if (guid.HasValue != guid2.HasValue || (guid.HasValue && guid.GetValueOrDefault() != guid2.GetValueOrDefault()) || currentIndexSystem != RequestIndexSystem(record))
			{
				if (terms.Count > 0)
				{
					((SingleOutputProducer<TermFrequencyOperator>)this).SetNextRecords(FetchTermFrequencies());
				}
				currentTenant = RequestTenantId(record);
				currentIndexSystem = RequestIndexSystem(record);
				terms.Add(GetTerm(record));
			}
			else
			{
				terms.Add(GetTerm(record));
				if (terms.Count >= 1000)
				{
					((SingleOutputProducer<TermFrequencyOperator>)this).SetNextRecords(FetchTermFrequencies());
				}
			}
		}

		public override void Flush()
		{
			if (terms.Count > 0)
			{
				((SingleOutputProducer<TermFrequencyOperator>)this).SetNextRecords(FetchTermFrequencies());
			}
		}

		private IEnumerator<IRecord> FetchTermFrequencies()
		{
			Guid guid = currentTenant ?? Guid.Empty;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			ExtendedPropertyBagHelpers.LogExtendedPropertyBagInfo(log, (IDictionary<string, object>)dictionary, guid);
			TermFrequencies termFrequenciesWithPropertyBag = base.LookupService.GetTermFrequenciesWithPropertyBag(currentTenant ?? Guid.Empty, ((RecordProducerBase<TermFrequencyOperator>)(object)this).Operator.FullTextIndexName, terms, ((RecordProducerBase<TermFrequencyOperator>)(object)this).Operator.ReturnOccurrences, currentIndexSystem, TimeSpan.MaxValue, (IDictionary<string, object>)dictionary);
			terms.Clear();
			SetOutputRequestFields(currentTenant, currentIndexSystem);
			return EnumerateFrequencies(termFrequenciesWithPropertyBag);
		}

		private IEnumerator<IRecord> EnumerateFrequencies(TermFrequencies frequencies)
		{
			for (int i = 0; i < frequencies.Terms.Count; i++)
			{
				base.TermField.StringValue = frequencies.Terms[i];
				base.FrequencyField.Int64Value = frequencies.Frequencies[i];
				yield return (IRecord)(object)base.Holder;
			}
		}
	}

	private readonly IMarsLookupService lookupService;

	public TermFrequencyEvaluator(IMarsLookupService lookupService)
	{
		this.lookupService = lookupService;
	}

	protected override IRecordProducer GetProducer(TermFrequencyOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new TermFrequencyProducer(lookupService);
	}
}
