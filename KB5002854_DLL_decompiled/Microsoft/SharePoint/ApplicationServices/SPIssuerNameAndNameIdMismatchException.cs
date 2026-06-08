using System;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ApplicationServices;

[Serializable]
internal class SPIssuerNameAndNameIdMismatchException : SPOAuthException
{
	public SPIssuerNameAndNameIdMismatchException()
		: base("invalid_client", SPOAuthErrorCode.IssuerNameAndNameIdMismatch, SPResource.GetString(CultureInfo.InvariantCulture, "UnknownNameId"), 401)
	{
	}

	public SPIssuerNameAndNameIdMismatchException(SecurityTokenException innerException)
		: base("invalid_client", SPOAuthErrorCode.IssuerNameAndNameIdMismatch, SPResource.GetString(CultureInfo.InvariantCulture, "UnknownNameId"), 401, innerException)
	{
	}

	protected SPIssuerNameAndNameIdMismatchException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
