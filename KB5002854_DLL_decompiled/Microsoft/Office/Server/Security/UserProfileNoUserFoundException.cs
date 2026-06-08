using System;
using System.Runtime.Serialization;
using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.Office.Server.Security;

[Serializable]
internal class UserProfileNoUserFoundException : UserProfileException
{
	public UserProfileNoUserFoundException()
	{
	}

	public UserProfileNoUserFoundException(Exception innerException)
	{
	}

	protected UserProfileNoUserFoundException(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}
}
