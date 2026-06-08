using System;
using System.Runtime.Serialization;

namespace Microsoft.BusinessData.Infrastructure.SecureStore;

[Serializable]
public class SecureStoreConnectionSettingsNotFoundException : SecureStoreException
{
	public SecureStoreConnectionSettingsNotFoundException()
	{
	}

	public SecureStoreConnectionSettingsNotFoundException(string message)
		: base(message)
	{
	}

	public SecureStoreConnectionSettingsNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SecureStoreConnectionSettingsNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
