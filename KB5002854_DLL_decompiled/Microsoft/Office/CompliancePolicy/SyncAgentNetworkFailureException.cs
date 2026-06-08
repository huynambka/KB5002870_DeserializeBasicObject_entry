using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy;

[Serializable]
public class SyncAgentNetworkFailureException : SyncAgentTransientException
{
	public SyncAgentNetworkFailureException(string message)
		: base(message)
	{
	}

	public SyncAgentNetworkFailureException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SyncAgentNetworkFailureException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
	}
}
