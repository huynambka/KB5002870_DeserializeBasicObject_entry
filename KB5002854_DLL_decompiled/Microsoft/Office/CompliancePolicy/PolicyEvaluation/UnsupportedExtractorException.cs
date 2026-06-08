using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

[Serializable]
public class UnsupportedExtractorException : PolicyEvaluationPermanentException
{
	public UnsupportedExtractorException(string message)
		: base(message, null, isPerObjectException: true)
	{
	}

	protected UnsupportedExtractorException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context, isPerObjectException: true)
	{
	}
}
