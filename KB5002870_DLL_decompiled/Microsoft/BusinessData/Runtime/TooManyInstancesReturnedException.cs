using System;
using System.Runtime.Serialization;

namespace Microsoft.BusinessData.Runtime;

[DataContract]
[Serializable]
public class TooManyInstancesReturnedException : RuntimeException
{
	public TooManyInstancesReturnedException()
	{
	}

	public TooManyInstancesReturnedException(string message)
		: base(message)
	{
	}

	public TooManyInstancesReturnedException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected TooManyInstancesReturnedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221271;
	}
}
