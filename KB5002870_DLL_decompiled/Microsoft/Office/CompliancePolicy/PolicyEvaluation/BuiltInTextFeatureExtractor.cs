namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class BuiltInTextFeatureExtractor : TextFeatureExtractor
{
	private TextFeatureExtractorEvalFn evaluateFn;

	internal static BuiltInTextFeatureExtractor Create(TextFeatureExtractorEvalFn evaluatorFn)
	{
		ArgumentValidator.ThrowIfNull("evaluatorFn", evaluatorFn);
		BuiltInTextFeatureExtractor builtInTextFeatureExtractor = new BuiltInTextFeatureExtractor();
		builtInTextFeatureExtractor.evaluateFn = evaluatorFn;
		return builtInTextFeatureExtractor;
	}

	protected override string OnEvaluate(PolicyEvaluationContext evaluationContext)
	{
		return evaluateFn(evaluationContext);
	}
}
