using System;
using System.Runtime.Serialization;

namespace Microsoft.BusinessData.Runtime;

[DataContract]
[Serializable]
public class LobBusinessErrorException : LobGenericException
{
	public LobBusinessErrorException()
	{
	}

	public LobBusinessErrorException(string message)
		: base(message)
	{
	}

	public LobBusinessErrorException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected LobBusinessErrorException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221264;
	}
}
