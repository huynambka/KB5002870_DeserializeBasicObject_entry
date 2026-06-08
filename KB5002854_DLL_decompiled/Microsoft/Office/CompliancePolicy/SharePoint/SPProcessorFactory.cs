using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

internal class SPProcessorFactory : ProcessorFactory
{
	private static readonly SPProcessorFactory instance = new SPProcessorFactory();

	public static SPProcessorFactory Instance => instance;

	public override bool TryGetTextExtractor(string id, out TextFeatureExtractor extractor)
	{
		extractor = null;
		return false;
	}

	public override bool TryGetNumericExtractor(string id, out NumericFeatureExtractor extractor)
	{
		extractor = null;
		return false;
	}
}
