using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal abstract class ValidationException : InvalidOperationException
{
	public ValidationException(string message)
		: base(message)
	{
	}

	public ValidationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public ValidationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
