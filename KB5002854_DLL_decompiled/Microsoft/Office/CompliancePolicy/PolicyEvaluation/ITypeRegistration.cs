namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public interface ITypeRegistration
{
	bool TryGetConditionFactory(string predicateName, out CreateConditionFn createFn);

	bool TryGetActionFactory(string actionName, out CreateActionFn createFn);

	bool TryGetTextExtractorFactory(string textExtractorName, out CreateTextExtractorFn createFn);

	bool TryGetNumericExtractorFactory(string numericExtractorName, out CreateNumericExtractorFn createFn);

	bool TryGetFunctionalProcessorFactory(string functionalProcessorName, out CreateFunctionalProcessorFn createFn);

	bool TryGetTextScanProcessorFactory(string textScanProcessorName, out CreateTextScanProcessorFn createFn);
}
