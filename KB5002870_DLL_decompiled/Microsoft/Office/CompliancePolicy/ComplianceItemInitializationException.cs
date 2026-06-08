using System;

namespace Microsoft.Office.CompliancePolicy;

[Serializable]
public class ComplianceItemInitializationException : PolicyEvaluationPermanentException
{
	public ComplianceItemInitializationException(string message)
		: this(message, null)
	{
	}

	public ComplianceItemInitializationException(string message, Exception innerException)
		: base(message, innerException, isPerObjectException: true)
	{
	}
}
