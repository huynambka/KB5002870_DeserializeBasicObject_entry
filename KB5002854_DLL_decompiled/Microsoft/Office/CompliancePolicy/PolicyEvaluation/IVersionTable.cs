using System;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public interface IVersionTable
{
	bool TryGetPredicateVersion(string name, out Version version);

	bool TryGetActionVersion(string name, out Version version);

	bool TryGetTextExtractorVersion(string name, out Version version);

	bool TryGetNumericExtractorVersion(string name, out Version version);

	bool TryGetFunctionalProcessorVersion(string name, out Version version);

	bool TryGetTextProcessorVersion(string name, out Version version);

	bool TryGetPropertyVersion(string name, out Version version);
}
