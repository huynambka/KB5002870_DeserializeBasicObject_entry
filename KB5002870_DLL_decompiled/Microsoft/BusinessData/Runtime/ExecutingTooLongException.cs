using System;
using System.Runtime.Serialization;

namespace Microsoft.BusinessData.Runtime;

[DataContract]
[Serializable]
public class ExecutingTooLongException : RuntimeException
{
	public ExecutingTooLongException()
	{
	}

	public ExecutingTooLongException(string message)
		: base(message)
	{
	}

	public ExecutingTooLongException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected ExecutingTooLongException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221272;
	}
}
