using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.SharePoint.ApplicationServices;

[Serializable]
internal class SPInvalidAudienceUriOAuthException : SPOAuthException
{
	public SPInvalidAudienceUriOAuthException(Uri invalidAudienceUri)
		: this(invalidAudienceUri, null)
	{
	}

	public SPInvalidAudienceUriOAuthException(Uri invalidAudienceUri, AudienceUriValidationFailedException innerException)
		: base("invalid_client", SPOAuthErrorCode.InvalidAudienceUri, SPResource.GetString(CultureInfo.InvariantCulture, "InvalidAudienceUri", invalidAudienceUri.ToString()), 401, (Exception)(object)innerException)
	{
	}

	protected SPInvalidAudienceUriOAuthException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
