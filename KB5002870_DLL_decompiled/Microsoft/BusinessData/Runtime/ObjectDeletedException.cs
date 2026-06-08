using System;
using System.Runtime.Serialization;

namespace Microsoft.BusinessData.Runtime;

[Serializable]
public class ObjectDeletedException : ObjectNotFoundException
{
	internal override void SetHResultOfException()
	{
		base.HResult = -2147221250;
	}

	public ObjectDeletedException()
		: this(null)
	{
	}

	public ObjectDeletedException(string message)
		: this(message, null)
	{
	}

	public ObjectDeletedException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected ObjectDeletedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
