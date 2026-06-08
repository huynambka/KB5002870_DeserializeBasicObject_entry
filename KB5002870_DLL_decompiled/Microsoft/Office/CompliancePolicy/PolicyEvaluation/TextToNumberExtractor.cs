namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class TextToNumberExtractor : NumericFeatureExtractor
{
	private const string TargetPropertyName = "target";

	private readonly TextTargetProperty target;

	private TextToNumberExtractor(NumericFeatureExtractorData data, CreationContext context, TextTargetProperty target)
		: base(data, context)
	{
		this.target = target;
	}

	public static NumericFeatureExtractor Create(NumericFeatureExtractorData data, CreationContext context)
	{
		TextTargetProperty textTargetProperty = TextTargetProperty.Create(LoaderUtilities.GetStringProperty(data.Properties, "target", data.Name), data.Name);
		return new TextToNumberExtractor(data, context, textTargetProperty);
	}

	public override void Link(LinkingContext context)
	{
		target.Link(context);
	}

	protected override long OnEvaluate(PolicyEvaluationContext evaluationContext)
	{
		string text = target.Evaluate(evaluationContext);
		if (string.IsNullOrEmpty(text))
		{
			return 0L;
		}
		if (!long.TryParse(text, out var result))
		{
			throw new PolicyEvaluationPermanentException($"{text} retrieved from {target.Name} cannot be parsed as a long");
		}
		return result;
	}
}
