using System;
using System.Runtime.Serialization;

namespace Microsoft.BusinessData.Runtime;

[DataContract]
[Serializable]
public class BackendNullReturnException : RuntimeException
{
	public BackendNullReturnException()
	{
	}

	public BackendNullReturnException(string message)
		: base(message)
	{
	}

	public BackendNullReturnException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected BackendNullReturnException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221267;
	}
}
