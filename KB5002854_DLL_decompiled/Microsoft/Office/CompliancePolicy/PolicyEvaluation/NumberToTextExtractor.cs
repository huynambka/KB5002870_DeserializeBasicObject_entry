namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class NumberToTextExtractor : TextFeatureExtractor
{
	private const string TargetPropertyName = "target";

	private readonly NumericTargetProperty target;

	private NumberToTextExtractor(TextFeatureExtractorData data, CreationContext context, NumericTargetProperty target)
		: base(data, context)
	{
		this.target = target;
	}

	public static TextFeatureExtractor Create(TextFeatureExtractorData data, CreationContext context)
	{
		NumericTargetProperty numericTargetProperty = NumericTargetProperty.Create(LoaderUtilities.GetStringProperty(data.Properties, "target", data.Name), data.Name);
		return new NumberToTextExtractor(data, context, numericTargetProperty);
	}

	public override void Link(LinkingContext context)
	{
		target.Link(context);
	}

	protected override string OnEvaluate(PolicyEvaluationContext evaluationContext)
	{
		return target.Evaluate(evaluationContext).ToString();
	}
}
