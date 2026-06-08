namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class TextTargetProperty
{
	public string Name { get; private set; }

	public TextFeatureExtractor TextFeatureTargetExtractor { get; private set; }

	private TextTargetProperty(string name)
	{
		ArgumentValidator.ThrowIfNullOrEmpty("name", name);
		Name = name;
	}

	public static TextTargetProperty Create(string targetString, string container)
	{
		if (string.IsNullOrWhiteSpace(targetString))
		{
			throw new CompliancePolicyValidationException("{0} target '{1}' cannot be null or empty", container, targetString ?? "<null>");
		}
		return new TextTargetProperty(targetString);
	}

	public void Link(LinkingContext context)
	{
		TextFeatureTargetExtractor = context.GetTextExtractor(Name);
	}

	public string Evaluate(PolicyEvaluationContext evaluationContext)
	{
		if (TextFeatureTargetExtractor == null)
		{
			throw new PolicyEvaluationPermanentException("Link not called for Target Property");
		}
		return TextFeatureTargetExtractor.Evaluate(evaluationContext);
	}
}
