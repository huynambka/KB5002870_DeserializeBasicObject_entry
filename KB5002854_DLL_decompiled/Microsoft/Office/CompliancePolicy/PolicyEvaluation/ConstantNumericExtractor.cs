namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class ConstantNumericExtractor : NumericFeatureExtractor
{
	private const string ConstantPropertyName = "value";

	private readonly long value;

	private ConstantNumericExtractor(NumericFeatureExtractorData data, CreationContext context, long value)
		: base(data, context)
	{
		this.value = value;
	}

	public static NumericFeatureExtractor Create(NumericFeatureExtractorData data, CreationContext context)
	{
		long longProperty = LoaderUtilities.GetLongProperty(data.Properties, "value", data.Name);
		return new ConstantNumericExtractor(data, context, longProperty);
	}

	protected override long OnEvaluate(PolicyEvaluationContext evaluationContext)
	{
		return value;
	}
}
