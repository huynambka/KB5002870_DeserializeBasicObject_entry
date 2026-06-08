using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Processing;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

internal class LinguisticPSFlowQueryProcessingExecutorFactory : LinguisticQueryProcessingExecutorFactory
{
	internal LinguisticPSFlowQueryProcessingExecutorFactory(IEvaluatorBinder[] evaluatorBinders, IQueryPipelineService queryPipelineService)
		: base(evaluatorBinders, queryPipelineService)
	{
	}

	protected override FlowExecutorDescriptor CreateDefaultDescriptor()
	{
		LinguisticQueryProcessingExecutorDescriptor linguisticQueryProcessingExecutorDescriptor = new LinguisticQueryProcessingExecutorDescriptor(InputRecordDescriptors.CreateRecordDescriptorForProductivitySearchFlow());
		linguisticQueryProcessingExecutorDescriptor.QuerySpellingCorrectionSuggestionThreshold = 180;
		linguisticQueryProcessingExecutorDescriptor.QuerySpellingCorrectionTokenLimit = 10;
		linguisticQueryProcessingExecutorDescriptor.QuerySpellingCorrectionDictionaryCoefficient = 4.0;
		linguisticQueryProcessingExecutorDescriptor.StemWeight = 0.2;
		linguisticQueryProcessingExecutorDescriptor.SynonymWeight = 0.2;
		linguisticQueryProcessingExecutorDescriptor.LanguageField = "language";
		linguisticQueryProcessingExecutorDescriptor.DisableQuerySuggestion = true;
		return (FlowExecutorDescriptor)(object)linguisticQueryProcessingExecutorDescriptor;
	}
}
