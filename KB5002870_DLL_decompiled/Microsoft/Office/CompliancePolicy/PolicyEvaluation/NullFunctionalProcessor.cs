namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class NullFunctionalProcessor : FunctionalProcessor
{
	public NullFunctionalProcessor(FunctionalProcessorData processorData, CreationContext creationContext)
		: base(processorData, creationContext)
	{
	}

	public override bool Evaluate(PolicyEvaluationContext evaluationContext)
	{
		return OnEvaluate(evaluationContext);
	}

	protected override bool OnEvaluate(PolicyEvaluationContext evaluationContext)
	{
		throw new UnsupportedProcessorException($"Rule creator resulted in invalid processor '{base.Id}' creation");
	}
}
