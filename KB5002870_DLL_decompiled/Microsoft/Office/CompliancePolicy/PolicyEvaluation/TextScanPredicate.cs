namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class TextScanPredicate : PredicateConditionCommon
{
	private const string TargetPropertyName = "target";

	private const string ProcessorIdPropertyName = "processorId";

	private TextTargetProperty scanText;

	private TextScanTargetProperty textScanTargetProperty;

	public override string Name => "TextScan";

	private TextScanPredicate()
	{
	}

	public override void Link(LinkingContext context)
	{
		textScanTargetProperty.Link(context);
		scanText.Link(context);
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		return textScanTargetProperty.Evaluate(scanText.Evaluate(context));
	}

	internal static TextScanPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		string stringProperty = LoaderUtilities.GetStringProperty(conditionData.Properties, "target", conditionData.Name);
		string stringProperty2 = LoaderUtilities.GetStringProperty(conditionData.Properties, "processorId", conditionData.Name);
		TextScanPredicate textScanPredicate = new TextScanPredicate();
		textScanPredicate.scanText = TextTargetProperty.Create(stringProperty, conditionData.Name);
		textScanPredicate.textScanTargetProperty = TextScanTargetProperty.Create(stringProperty2, conditionData.Name);
		return textScanPredicate;
	}
}
