using System;
using System.Runtime.Serialization;

namespace Microsoft.BusinessData.Infrastructure.SecureStore;

[Serializable]
public class SecureStoreConnectionSettingsAlreadyExistException : SecureStoreException
{
	public SecureStoreConnectionSettingsAlreadyExistException()
	{
	}

	public SecureStoreConnectionSettingsAlreadyExistException(string message)
		: base(message)
	{
	}

	public SecureStoreConnectionSettingsAlreadyExistException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SecureStoreConnectionSettingsAlreadyExistException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
