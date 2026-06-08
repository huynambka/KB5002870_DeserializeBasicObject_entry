namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public abstract class TextScanProcessor : PropertyBase
{
	internal TextScanProcessor()
	{
	}

	protected TextScanProcessor(TextScanProcessorData processorData, CreationContext creationContext)
		: base(processorData, creationContext)
	{
	}

	public virtual bool Evaluate(string scanText)
	{
		return OnEvaluate(scanText);
	}

	protected abstract bool OnEvaluate(string scanText);
}
