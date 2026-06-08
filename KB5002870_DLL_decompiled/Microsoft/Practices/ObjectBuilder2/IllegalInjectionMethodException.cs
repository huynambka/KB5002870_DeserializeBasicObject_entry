using System;
using System.Runtime.Serialization;

namespace Microsoft.Practices.ObjectBuilder2;

[Serializable]
public class IllegalInjectionMethodException : Exception
{
	public IllegalInjectionMethodException()
	{
	}

	public IllegalInjectionMethodException(string message)
		: base(message)
	{
	}

	public IllegalInjectionMethodException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected IllegalInjectionMethodException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
