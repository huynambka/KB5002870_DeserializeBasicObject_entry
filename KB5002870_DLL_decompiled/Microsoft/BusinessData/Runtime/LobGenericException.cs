using System;
using System.Runtime.Serialization;

namespace Microsoft.BusinessData.Runtime;

[DataContract]
[Serializable]
public class LobGenericException : RuntimeException
{
	public LobGenericException()
	{
	}

	public LobGenericException(string message)
		: base(message)
	{
	}

	public LobGenericException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected LobGenericException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221263;
	}
}
