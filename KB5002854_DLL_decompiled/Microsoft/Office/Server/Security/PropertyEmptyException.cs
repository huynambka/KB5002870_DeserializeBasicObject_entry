using System.Runtime.Serialization;
using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.Office.Server.Security;

internal class PropertyEmptyException : UserProfileException
{
	public string QueryPropertyName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public PropertyEmptyException(string queryPropertyName)
	{
	}

	protected PropertyEmptyException(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}
}
