using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.Dictionary.Compilation;

internal sealed class QueryCompletionAlternationProducerEvaluator : ProducerEvaluator<QueryCompletionAlternationProducerOperator>
{
	private sealed class QueryCompletionAlternationProducer : SingleOutputProducer<QueryCompletionAlternationProducerOperator>
	{
		private readonly QueryCompletionAlternationProducerOperator op;

		private readonly IRecordSetTypeDescriptor inputType;

		private readonly IEvaluationContext context;

		private IUpdateableRecord holder;

		private IUpdateableStringField rawSuggestionField;

		private IStringField languageField;

		public QueryCompletionAlternationProducer(QueryCompletionAlternationProducerOperator op, IRecordSetTypeDescriptor inputType, IEvaluationContext context)
		{
			this.op = op;
			this.inputType = inputType;
			this.context = context;
		}

		protected override void Initialize()
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Expected O, but got Unknown
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Expected O, but got Unknown
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Expected O, but got Unknown
			((RecordProducerBase<QueryCompletionAlternationProducerOperator>)(object)this).Initialize();
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<QueryCompletionAlternationProducerOperator>)(object)this).OutputType.RecordType);
			holder = val.CreateUpdatableRecord();
			((RecordProducerBase<QueryCompletionAlternationProducerOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<QueryCompletionAlternationProducerOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
			int num = inputType.RecordType.Position(op.InputField);
			int num2 = ((RecordProducerBase<QueryCompletionAlternationProducerOperator>)(object)this).OutputType.RecordType.Position(op.LanguageField);
			rawSuggestionField = (IUpdateableStringField)holder[num];
			languageField = (IStringField)holder[num2];
		}

		public override void ProcessRecord(IRecord record)
		{
			if (record != null)
			{
				holder.UpdateFrom(record, record.Descriptor.Count);
			}
			base.SetNextRecords(GetAlternations());
		}

		private IEnumerator<IRecord> GetAlternations()
		{
			string rawSuggestion = rawSuggestionField.StringValue;
			string[] parts = rawSuggestion.Split(' ');
			if (parts.Length == 1)
			{
				yield return (IRecord)(object)holder;
				yield break;
			}
			try
			{
				string[] array = parts;
				foreach (string part in array)
				{
					rawSuggestionField.StringValue = part + " " + rawSuggestion;
					yield return (IRecord)(object)holder;
				}
			}
			finally
			{
			}
		}
	}

	private static readonly string ComponentName = typeof(QuerySuggestionEvaluator).FullName;

	protected override IRecordProducer GetProducer(QueryCompletionAlternationProducerOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new QueryCompletionAlternationProducer(op, type, context);
	}
}
