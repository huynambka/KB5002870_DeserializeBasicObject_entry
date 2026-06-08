namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class NullNumericExtractor : NumericFeatureExtractor
{
	public NullNumericExtractor(NumericFeatureExtractorData numericFeatureData, CreationContext creationContext)
		: base(numericFeatureData, creationContext)
	{
	}

	public override long Evaluate(PolicyEvaluationContext evaluationContext)
	{
		return OnEvaluate(evaluationContext);
	}

	protected override long OnEvaluate(PolicyEvaluationContext evaluationContext)
	{
		throw new UnsupportedExtractorException($"Rule creator resulted in invalid extractor '{base.Id}' creation");
	}
}
