namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class BuiltInNumericFeatureExtractor : NumericFeatureExtractor
{
	private NumericExtractorEvalFn evaluateFn;

	public static BuiltInNumericFeatureExtractor Create(NumericExtractorEvalFn evaluatorFn)
	{
		ArgumentValidator.ThrowIfNull("evaluatorFn", evaluatorFn);
		BuiltInNumericFeatureExtractor builtInNumericFeatureExtractor = new BuiltInNumericFeatureExtractor();
		builtInNumericFeatureExtractor.evaluateFn = evaluatorFn;
		return builtInNumericFeatureExtractor;
	}

	protected override long OnEvaluate(PolicyEvaluationContext evaluationContext)
	{
		return evaluateFn(evaluationContext);
	}
}
