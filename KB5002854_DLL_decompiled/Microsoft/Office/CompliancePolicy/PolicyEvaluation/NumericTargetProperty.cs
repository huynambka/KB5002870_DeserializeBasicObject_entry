namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class NumericTargetProperty
{
	public string Name { get; private set; }

	public NumericFeatureExtractor NumericFeatureTargetExtractor { get; private set; }

	private NumericTargetProperty(string name)
	{
		ArgumentValidator.ThrowIfNullOrEmpty("name", name);
		Name = name;
	}

	public static NumericTargetProperty Create(string targetString, string container)
	{
		if (string.IsNullOrWhiteSpace(targetString))
		{
			throw new CompliancePolicyValidationException("{0} target '{1}' cannot be null or empty", container, targetString ?? "<null>");
		}
		return new NumericTargetProperty(targetString);
	}

	public void Link(LinkingContext context)
	{
		NumericFeatureTargetExtractor = context.GetNumericExtractor(Name);
	}

	public long Evaluate(PolicyEvaluationContext evaluationContext)
	{
		if (NumericFeatureTargetExtractor == null)
		{
			throw new PolicyEvaluationPermanentException("Link not called for Target Property");
		}
		return NumericFeatureTargetExtractor.Evaluate(evaluationContext);
	}
}
