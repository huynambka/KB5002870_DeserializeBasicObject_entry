namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class NullTextScanProcessor : TextScanProcessor
{
	public NullTextScanProcessor(TextScanProcessorData processorData, CreationContext creationContext)
		: base(processorData, creationContext)
	{
	}

	protected override bool OnEvaluate(string scanText)
	{
		throw new UnsupportedProcessorException($"Rule creator resulted in invalid processor '{base.Id}' creation");
	}
}
