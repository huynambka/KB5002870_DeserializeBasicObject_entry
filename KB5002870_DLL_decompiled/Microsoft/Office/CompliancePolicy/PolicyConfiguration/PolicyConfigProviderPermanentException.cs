using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

[Serializable]
public class PolicyConfigProviderPermanentException : SyncAgentPermanentException
{
	public PolicyConfigProviderPermanentException(string message)
		: this(message, null, isPerObjectException: false)
	{
	}

	public PolicyConfigProviderPermanentException(string message, Exception innerException)
		: this(message, innerException, isPerObjectException: false)
	{
	}

	public PolicyConfigProviderPermanentException(string message, bool isPerObjectException)
		: this(message, null, isPerObjectException)
	{
	}

	public PolicyConfigProviderPermanentException(string message, Exception innerException, bool isPerObjectException)
		: base(message, innerException, isPerObjectException)
	{
	}

	protected PolicyConfigProviderPermanentException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
	}
}
