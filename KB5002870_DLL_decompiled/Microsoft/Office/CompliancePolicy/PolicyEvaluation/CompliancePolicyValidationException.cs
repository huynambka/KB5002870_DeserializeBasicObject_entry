using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

[Serializable]
public class CompliancePolicyValidationException : PolicyEvaluationPermanentException
{
	public string Context { get; set; }

	public CompliancePolicyValidationException(string message)
		: base(message, null)
	{
	}

	public CompliancePolicyValidationException(string format, params object[] args)
		: base(string.Format(format, args), null)
	{
	}

	public CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode errorCode, string context, string message)
		: base(message, null)
	{
		base.ErrorCode = errorCode;
		Context = context;
	}

	public CompliancePolicyValidationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected CompliancePolicyValidationException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
	}
}
