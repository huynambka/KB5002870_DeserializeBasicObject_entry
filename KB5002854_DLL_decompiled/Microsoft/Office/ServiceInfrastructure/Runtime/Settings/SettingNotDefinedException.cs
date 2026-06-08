using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.Settings;

[Serializable]
public class SettingNotDefinedException : Exception
{
	public SettingNotDefinedException()
	{
	}

	public SettingNotDefinedException(string exceptionMessage)
		: base(exceptionMessage)
	{
	}

	public SettingNotDefinedException(string exceptionMessage, Exception innerException)
		: base(exceptionMessage, innerException)
	{
	}

	protected SettingNotDefinedException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
