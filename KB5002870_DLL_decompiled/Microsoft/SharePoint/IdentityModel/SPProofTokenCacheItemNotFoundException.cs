using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.IdentityModel;

[Serializable]
public sealed class SPProofTokenCacheItemNotFoundException : Exception
{
	public SPProofTokenCacheItemNotFoundException()
	{
	}

	public SPProofTokenCacheItemNotFoundException(string message)
		: base(message)
	{
	}

	public SPProofTokenCacheItemNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private SPProofTokenCacheItemNotFoundException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
	}
}
