using System;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ApplicationServices;

[Serializable]
internal class SPInvalidTokenSignatureOAuthException : SPOAuthException
{
	public SPInvalidTokenSignatureOAuthException()
		: base("invalid_client", SPOAuthErrorCode.InvalidSignature, SPResource.GetString(CultureInfo.InvariantCulture, "InvalidTokenSignature"), 401)
	{
	}

	public SPInvalidTokenSignatureOAuthException(SecurityTokenException innerException)
		: base("invalid_client", SPOAuthErrorCode.InvalidSignature, SPResource.GetString(CultureInfo.InvariantCulture, "InvalidTokenSignature"), 401, innerException)
	{
	}

	protected SPInvalidTokenSignatureOAuthException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
