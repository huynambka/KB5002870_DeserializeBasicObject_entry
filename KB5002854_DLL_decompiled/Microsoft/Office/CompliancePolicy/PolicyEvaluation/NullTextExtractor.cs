namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class NullTextExtractor : TextFeatureExtractor
{
	public NullTextExtractor(TextFeatureExtractorData textFeatureData, CreationContext creationContext)
		: base(textFeatureData, creationContext)
	{
	}

	public override string Evaluate(PolicyEvaluationContext evaluationContext)
	{
		return OnEvaluate(evaluationContext);
	}

	protected override string OnEvaluate(PolicyEvaluationContext evaluationContext)
	{
		throw new UnsupportedExtractorException($"Rule creator resulted in invalid extractor '{base.Id}' creation");
	}
}
