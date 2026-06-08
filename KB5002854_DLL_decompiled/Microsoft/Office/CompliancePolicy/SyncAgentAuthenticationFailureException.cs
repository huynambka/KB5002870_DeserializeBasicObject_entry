using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy;

[Serializable]
public class SyncAgentAuthenticationFailureException : SyncAgentTransientException
{
	public SyncAgentAuthenticationFailureException(string message)
		: base(message)
	{
	}

	public SyncAgentAuthenticationFailureException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SyncAgentAuthenticationFailureException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
	}
}
