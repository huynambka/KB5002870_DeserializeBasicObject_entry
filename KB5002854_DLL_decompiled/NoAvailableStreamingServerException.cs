using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

[Serializable]
public sealed class NoAvailableStreamingServerException : Exception, ISerializable
{
	public NoAvailableStreamingServerException()
	{
	}

	public NoAvailableStreamingServerException(string message)
		: base(message)
	{
	}

	public NoAvailableStreamingServerException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	private NoAvailableStreamingServerException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
