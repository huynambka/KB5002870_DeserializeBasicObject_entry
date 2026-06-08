using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Security;

[Serializable]
internal class UserProfileIdentityClaimsMappedToMultipleUsersException : Exception
{
	public UserProfileIdentityClaimsMappedToMultipleUsersException()
	{
	}

	public UserProfileIdentityClaimsMappedToMultipleUsersException(Exception innerException)
	{
	}

	protected UserProfileIdentityClaimsMappedToMultipleUsersException(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}
}
