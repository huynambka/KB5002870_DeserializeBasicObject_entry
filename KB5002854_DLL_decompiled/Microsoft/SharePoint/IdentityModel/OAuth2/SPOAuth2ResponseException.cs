using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.IdentityModel.OAuth2;

[Serializable]
internal class SPOAuth2ResponseException : Exception
{
	public string Error { get; private set; }

	public string ErrorDescription { get; private set; }

	public string Claims { get; private set; }

	public SPOAuth2ResponseException()
	{
	}

	public SPOAuth2ResponseException(string error, string errorDescription, string claims)
		: base(errorDescription)
	{
		Error = error;
		ErrorDescription = errorDescription;
		Claims = claims;
	}

	public SPOAuth2ResponseException(string error, string errorDescription, string claims, Exception innerException)
		: base(errorDescription, innerException)
	{
		Error = error;
		ErrorDescription = errorDescription;
		Claims = claims;
	}

	protected SPOAuth2ResponseException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}
}
