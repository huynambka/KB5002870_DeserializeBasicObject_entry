using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

[Serializable]
public class PolicyConfigProviderTransientException : SyncAgentTransientException
{
	public PolicyConfigProviderTransientException(string message)
		: this(message, null, isPerObjectException: false, SyncAgentErrorCode.Generic)
	{
	}

	public PolicyConfigProviderTransientException(string message, Exception innerException)
		: this(message, innerException, isPerObjectException: false, SyncAgentErrorCode.Generic)
	{
	}

	public PolicyConfigProviderTransientException(string message, bool isPerObjectException)
		: this(message, null, isPerObjectException, SyncAgentErrorCode.Generic)
	{
	}

	public PolicyConfigProviderTransientException(string message, bool isPerObjectException, SyncAgentErrorCode errorCode)
		: this(message, null, isPerObjectException, errorCode)
	{
	}

	public PolicyConfigProviderTransientException(string message, Exception innerException, bool isPerObjectException)
		: base(message, innerException, isPerObjectException, SyncAgentErrorCode.Generic)
	{
	}

	public PolicyConfigProviderTransientException(string message, Exception innerException, bool isPerObjectException, SyncAgentErrorCode errorCode)
		: base(message, innerException, isPerObjectException, errorCode)
	{
	}

	protected PolicyConfigProviderTransientException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
	}
}
