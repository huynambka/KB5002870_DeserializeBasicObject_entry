using System;
using System.Runtime.Serialization;

namespace Microsoft.BusinessData.Runtime;

[DataContract]
[Serializable]
public class ObjectNotFoundException : RuntimeException
{
	internal override void SetHResultOfException()
	{
		base.HResult = -2147221249;
	}

	public ObjectNotFoundException()
		: this(null)
	{
	}

	public ObjectNotFoundException(string message)
		: this(message, null)
	{
	}

	public ObjectNotFoundException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected ObjectNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
