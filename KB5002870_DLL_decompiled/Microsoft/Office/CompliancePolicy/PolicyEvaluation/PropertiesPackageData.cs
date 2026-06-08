using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class PropertiesPackageData
{
	public List<NumericFeatureExtractorData> NumericPropertiesData { get; set; }

	public List<TextFeatureExtractorData> TextPropertiesData { get; set; }

	public List<FunctionalProcessorData> FunctionalPropertiesData { get; set; }

	public List<TextScanProcessorData> TextScanPropertiesData { get; set; }

	public PropertiesPackageData()
	{
		NumericPropertiesData = new List<NumericFeatureExtractorData>(0);
		TextPropertiesData = new List<TextFeatureExtractorData>(0);
		FunctionalPropertiesData = new List<FunctionalProcessorData>(0);
		TextScanPropertiesData = new List<TextScanProcessorData>(0);
	}
}
