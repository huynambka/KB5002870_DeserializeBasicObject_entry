using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

[Serializable]
public class UnsupportedProcessorException : PolicyEvaluationPermanentException
{
	public UnsupportedProcessorException(string message)
		: base(message, null, isPerObjectException: true)
	{
	}

	protected UnsupportedProcessorException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context, isPerObjectException: true)
	{
	}
}
