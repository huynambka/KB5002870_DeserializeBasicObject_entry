using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.Query.Pipeline.Executors;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal sealed class LinguisticQueryProcessingEvaluator : QueryPipelineEvaluatorBase<LinguisticQueryProcessingOperator>
{
	private sealed class LinguisticQueryProcessingProducer : ExecutorProducer<LinguisticQueryProcessingOperator>
	{
		private readonly LinguisticQueryProcessingOperator op;

		public LinguisticQueryProcessingProducer(IQueryPipelineService queryPipelineService, LinguisticQueryProcessingOperator op, IEvaluationContext context)
			: base("LinguisticQueryProcessingExecutor", queryPipelineService, context)
		{
			this.op = op;
		}

		protected override FlowExecutorDescriptor GetExecutorDescriptor()
		{
			LinguisticQueryProcessingExecutorDescriptor linguisticQueryProcessingExecutorDescriptor = new LinguisticQueryProcessingExecutorDescriptor(((RecordProducerBase<LinguisticQueryProcessingOperator>)(object)this).InputProperties.RecordSetType);
			linguisticQueryProcessingExecutorDescriptor.QuerySpellingCorrectionSuggestionThreshold = op.QuerySpellingCorrectionSuggestionThreshold ?? 0;
			linguisticQueryProcessingExecutorDescriptor.QuerySpellingCorrectionTokenLimit = op.QuerySpellingCorrectionTokenLimit ?? 0;
			linguisticQueryProcessingExecutorDescriptor.QuerySpellingCorrectionDictionaryCoefficient = op.QuerySpellingCorrectionDictionaryCoefficient ?? 0.0;
			linguisticQueryProcessingExecutorDescriptor.StemWeight = op.StemWeight ?? 0.0;
			linguisticQueryProcessingExecutorDescriptor.SynonymWeight = op.SynonymWeight ?? 0.0;
			linguisticQueryProcessingExecutorDescriptor.LanguageField = op.LanguageField;
			return (FlowExecutorDescriptor)(object)linguisticQueryProcessingExecutorDescriptor;
		}
	}

	public LinguisticQueryProcessingEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(LinguisticQueryProcessingOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new LinguisticQueryProcessingProducer(base.QueryPipelineService, op, context);
	}
}
