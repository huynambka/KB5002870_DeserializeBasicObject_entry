using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy;

[Serializable]
public class ClassificationRuleStoreExceptionBase : CompliancePolicyException
{
	public bool IsPerObjectException { get; private set; }

	public ClassificationRuleStoreExceptionBase(string message)
		: this(message, null, isPerObjectException: false)
	{
	}

	public ClassificationRuleStoreExceptionBase(string message, Exception innerException)
		: this(message, innerException, isPerObjectException: false)
	{
	}

	public ClassificationRuleStoreExceptionBase(SerializationInfo serializationInfo, StreamingContext context)
		: this(serializationInfo, context, isPerObjectException: false)
	{
	}

	public ClassificationRuleStoreExceptionBase(string message, Exception innerException, bool isPerObjectException)
		: base(message, innerException)
	{
		IsPerObjectException = isPerObjectException;
	}

	public ClassificationRuleStoreExceptionBase(SerializationInfo serializationInfo, StreamingContext context, bool isPerObjectException)
		: base(serializationInfo, context)
	{
		IsPerObjectException = isPerObjectException;
	}
}
