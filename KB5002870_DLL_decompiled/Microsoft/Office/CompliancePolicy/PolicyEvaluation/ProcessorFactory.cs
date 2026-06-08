namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class ProcessorFactory
{
	public virtual bool TryGetFunctionalProcessor(string id, out FunctionalProcessor processor)
	{
		processor = null;
		return false;
	}

	public virtual bool TryGetTextScanProcessor(string id, out TextScanProcessor processor)
	{
		processor = null;
		return false;
	}

	public virtual bool TryGetTextExtractor(string id, out TextFeatureExtractor extractor)
	{
		extractor = null;
		return false;
	}

	public virtual bool TryGetNumericExtractor(string id, out NumericFeatureExtractor extractor)
	{
		extractor = null;
		return false;
	}
}
