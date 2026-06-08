using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy;

[Serializable]
public class SyncAgentPermanentException : SyncAgentExceptionBase
{
	public SyncAgentPermanentException(string message)
		: this(message, null, isPerObjectException: false)
	{
	}

	public SyncAgentPermanentException(string message, Exception innerException)
		: this(message, innerException, isPerObjectException: false)
	{
	}

	public SyncAgentPermanentException(SerializationInfo serializationInfo, StreamingContext context)
		: this(serializationInfo, context, isPerObjectException: false)
	{
	}

	public SyncAgentPermanentException(string message, bool isPerObjectException)
		: this(message, null, isPerObjectException)
	{
	}

	public SyncAgentPermanentException(string message, Exception innerException, bool isPerObjectException)
		: base(message, innerException, isPerObjectException, SyncAgentErrorCode.Generic)
	{
	}

	public SyncAgentPermanentException(SerializationInfo serializationInfo, StreamingContext context, bool isPerObjectException)
		: base(serializationInfo, context, isPerObjectException, SyncAgentErrorCode.Generic)
	{
	}
}
