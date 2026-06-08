using System;
using System.Runtime.Serialization;

namespace Microsoft.BusinessData.Runtime;

[DataContract]
[Serializable]
public class ExceededLimitException : RuntimeException
{
	public ExceededLimitException()
	{
	}

	public ExceededLimitException(string message)
		: base(message)
	{
	}

	public ExceededLimitException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected ExceededLimitException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221273;
	}
}
