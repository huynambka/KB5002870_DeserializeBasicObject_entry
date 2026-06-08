using System;
using System.Runtime.Serialization;

namespace Microsoft.BusinessData.Runtime;

[Serializable]
public class ConflictDetectedException : RuntimeException
{
	public ConflictDetectedException()
	{
	}

	public ConflictDetectedException(string message)
		: base(message)
	{
	}

	public ConflictDetectedException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected ConflictDetectedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221270;
	}
}
