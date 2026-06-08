namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class TextScanTargetProperty
{
	public string Name { get; private set; }

	public TextScanProcessor TextScanProcessor { get; private set; }

	private TextScanTargetProperty(string name)
	{
		Name = name;
	}

	public static TextScanTargetProperty Create(string targetString, string container)
	{
		if (string.IsNullOrWhiteSpace(targetString))
		{
			throw new CompliancePolicyValidationException("{0} target '{1}' cannot be null or empty", container, targetString ?? "<null>");
		}
		return new TextScanTargetProperty(targetString);
	}

	public void Link(LinkingContext context)
	{
		TextScanProcessor = context.GetTextScanProcessor(Name);
	}

	public bool Evaluate(string scanText)
	{
		if (TextScanProcessor == null)
		{
			throw new PolicyEvaluationPermanentException("Link not called for Target Property");
		}
		return TextScanProcessor.Evaluate(scanText);
	}
}
