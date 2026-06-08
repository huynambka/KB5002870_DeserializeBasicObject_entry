using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices.Streaming;

[Serializable]
public sealed class ServerNotFoundException : BaseStreamingException, ISerializable
{
	protected override int StreamingHResultCode => 3;

	internal ServerNotFoundException()
	{
	}

	internal ServerNotFoundException(string message)
		: base(message)
	{
	}

	internal ServerNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	private ServerNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
