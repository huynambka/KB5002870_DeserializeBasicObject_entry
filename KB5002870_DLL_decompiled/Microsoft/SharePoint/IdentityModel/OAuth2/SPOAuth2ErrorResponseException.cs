using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.IdentityModel.S2S.Protocols.OAuth2;

namespace Microsoft.SharePoint.IdentityModel.OAuth2;

[Serializable]
public sealed class SPOAuth2ErrorResponseException : SPException
{
	public SPOAuth2ErrorResponseException()
	{
	}

	public SPOAuth2ErrorResponseException(string encodedResponse)
		: base(GetErrorMessage(encodedResponse, null))
	{
	}

	public SPOAuth2ErrorResponseException(string encodedResponse, Exception innerException)
		: base(GetErrorMessage(encodedResponse, innerException))
	{
	}

	private SPOAuth2ErrorResponseException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	private static string GetErrorMessage(string encodedResponse, Exception innerException)
	{
		string text = null;
		OAuth2ErrorResponse val = null;
		if (!string.IsNullOrWhiteSpace(encodedResponse))
		{
			try
			{
				val = OAuth2ErrorResponse.CreateFromEncodedResponse(encodedResponse);
				if (val != null)
				{
					text = string.Format(CultureInfo.InvariantCulture, "[{0}] {1}", new object[2] { val.Error, val.ErrorDescription });
				}
			}
			catch
			{
			}
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = ((innerException == null) ? "Unknown error" : innerException.Message);
		}
		return text;
	}
}
