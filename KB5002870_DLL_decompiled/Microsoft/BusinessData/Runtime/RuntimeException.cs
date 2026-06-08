using System;
using System.Runtime.Serialization;
using Microsoft.BusinessData.Infrastructure;

namespace Microsoft.BusinessData.Runtime;

[DataContract]
[Serializable]
public class RuntimeException : BdcException
{
	public RuntimeException()
	{
	}

	public RuntimeException(string message)
		: base(message)
	{
	}

	public RuntimeException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected RuntimeException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221260;
	}
}
