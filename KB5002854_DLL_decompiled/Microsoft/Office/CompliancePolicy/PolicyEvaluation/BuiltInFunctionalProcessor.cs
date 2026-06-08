namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class BuiltInFunctionalProcessor : FunctionalProcessor
{
	private FunctionalExtractorEvalFn evaluateFn;

	public static BuiltInFunctionalProcessor Create(FunctionalExtractorEvalFn evaluatorFn)
	{
		ArgumentValidator.ThrowIfNull("evaluatorFn", evaluatorFn);
		BuiltInFunctionalProcessor builtInFunctionalProcessor = new BuiltInFunctionalProcessor();
		builtInFunctionalProcessor.evaluateFn = evaluatorFn;
		return builtInFunctionalProcessor;
	}

	protected override bool OnEvaluate(PolicyEvaluationContext evaluationContext)
	{
		return evaluateFn(evaluationContext);
	}
}
