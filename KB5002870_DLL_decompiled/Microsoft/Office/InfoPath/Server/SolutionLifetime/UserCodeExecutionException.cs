using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal sealed class UserCodeExecutionException : InvalidOperationException
{
	public UserCodeExecutionException(string message)
		: base(message)
	{
	}

	public UserCodeExecutionException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public UserCodeExecutionException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
