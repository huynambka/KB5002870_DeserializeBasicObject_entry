namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class ConstantTextExtractor : TextFeatureExtractor
{
	private const string ConstantPropertyName = "value";

	private readonly string value;

	private ConstantTextExtractor(TextFeatureExtractorData data, CreationContext context, string value)
		: base(data, context)
	{
		this.value = value;
	}

	public static TextFeatureExtractor Create(TextFeatureExtractorData data, CreationContext context)
	{
		string stringProperty = LoaderUtilities.GetStringProperty(data.Properties, "value", data.Name);
		return new ConstantTextExtractor(data, context, stringProperty);
	}

	protected override string OnEvaluate(PolicyEvaluationContext evaluationContext)
	{
		return value;
	}
}
