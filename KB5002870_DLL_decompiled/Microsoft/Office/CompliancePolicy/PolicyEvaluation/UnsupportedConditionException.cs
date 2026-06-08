using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

[Serializable]
public class UnsupportedConditionException : PolicyEvaluationPermanentException
{
	public UnsupportedConditionException(string message)
		: base(message, null, isPerObjectException: true)
	{
	}

	protected UnsupportedConditionException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context, isPerObjectException: true)
	{
	}
}
