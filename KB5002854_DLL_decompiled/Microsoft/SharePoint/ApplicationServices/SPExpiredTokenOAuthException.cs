using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.SharePoint.ApplicationServices;

[Serializable]
internal class SPExpiredTokenOAuthException : SPOAuthException
{
	public SPExpiredTokenOAuthException(DateTime validFrom, DateTime validTo)
		: this(validFrom, validTo, null)
	{
	}

	public SPExpiredTokenOAuthException(DateTime validFrom, DateTime validTo, SecurityTokenExpiredException innerException)
		: base("invalid_client", SPOAuthErrorCode.ExpiredToken, SPResource.GetString(CultureInfo.InvariantCulture, "ExpiredAccessToken", validFrom.ToString(), validTo.ToString()), 401, (Exception)(object)innerException)
	{
	}

	protected SPExpiredTokenOAuthException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
