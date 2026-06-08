using System;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ApplicationServices;

[Serializable]
internal class SPActorNotTrustedForDelegationOAuthException : SPOAuthException
{
	public SPActorNotTrustedForDelegationOAuthException()
		: base("invalid_client", SPOAuthErrorCode.MissingTrustedForDelegationClaim, SPResource.GetString(CultureInfo.InvariantCulture, "ActorNotTrustedForDelegation"), 403)
	{
	}

	public SPActorNotTrustedForDelegationOAuthException(SecurityTokenException innerException)
		: base("invalid_client", SPOAuthErrorCode.MissingTrustedForDelegationClaim, SPResource.GetString(CultureInfo.InvariantCulture, "ActorNotTrustedForDelegation"), 403, innerException)
	{
	}

	protected SPActorNotTrustedForDelegationOAuthException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
