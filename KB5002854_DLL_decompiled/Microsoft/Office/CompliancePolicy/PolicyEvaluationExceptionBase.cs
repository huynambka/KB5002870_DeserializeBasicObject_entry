using System;
using System.Runtime.Serialization;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy;

[Serializable]
public class PolicyEvaluationExceptionBase : CompliancePolicyException
{
	public PolicyEvaluationExceptionErrorCode ErrorCode { get; set; }

	public bool IsPerObjectException { get; private set; }

	public PolicyEvaluationExceptionBase(string message)
		: this(message, null, isPerObjectException: false)
	{
	}

	public PolicyEvaluationExceptionBase(string message, Exception innerException)
		: this(message, innerException, isPerObjectException: false)
	{
	}

	public PolicyEvaluationExceptionBase(SerializationInfo serializationInfo, StreamingContext context)
		: this(serializationInfo, context, isPerObjectException: false)
	{
	}

	public PolicyEvaluationExceptionBase(string message, Exception innerException, bool isPerObjectException)
		: base(message, innerException)
	{
		IsPerObjectException = isPerObjectException;
	}

	public PolicyEvaluationExceptionBase(SerializationInfo serializationInfo, StreamingContext context, bool isPerObjectException)
		: base(serializationInfo, context)
	{
		IsPerObjectException = isPerObjectException;
	}
}
