using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy;

[Serializable]
public class SyncAgentTransientException : SyncAgentExceptionBase
{
	public SyncAgentTransientException(string message)
		: this(message, null, isPerObjectException: false, SyncAgentErrorCode.Generic)
	{
	}

	public SyncAgentTransientException(string message, Exception innerException)
		: this(message, innerException, isPerObjectException: false, SyncAgentErrorCode.Generic)
	{
	}

	public SyncAgentTransientException(string message, bool isPerObjectException)
		: this(message, null, isPerObjectException, SyncAgentErrorCode.Generic)
	{
	}

	public SyncAgentTransientException(SerializationInfo serializationInfo, StreamingContext context)
		: this(serializationInfo, context, isPerObjectException: false, SyncAgentErrorCode.Generic)
	{
	}

	public SyncAgentTransientException(string message, Exception innerException, bool isPerObjectException)
		: this(message, innerException, isPerObjectException, SyncAgentErrorCode.Generic)
	{
	}

	public SyncAgentTransientException(string message, bool isPerObjectException, SyncAgentErrorCode errorCode)
		: this(message, null, isPerObjectException, errorCode)
	{
	}

	public SyncAgentTransientException(string message, Exception innerException, bool isPerObjectException, SyncAgentErrorCode errorCode)
		: base(message, innerException, isPerObjectException, errorCode)
	{
	}

	public SyncAgentTransientException(SerializationInfo serializationInfo, StreamingContext context, bool isPerObjectException, SyncAgentErrorCode errorCode)
		: base(serializationInfo, context, isPerObjectException, errorCode)
	{
	}
}
