using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.BusinessData.Infrastructure.SecureStore;

[Serializable]
public class SecureStoreException : Exception, ISerializable
{
	public SecureStoreException()
	{
	}

	public SecureStoreException(string message)
		: base(message)
	{
	}

	public SecureStoreException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SecureStoreException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
