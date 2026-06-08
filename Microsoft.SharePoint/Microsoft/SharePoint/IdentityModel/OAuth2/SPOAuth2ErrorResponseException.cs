using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.IdentityModel.S2S.Protocols.OAuth2;

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D4B RID: 7499
	[Serializable]
	public sealed class SPOAuth2ErrorResponseException : SPException
	{
		// Token: 0x060128F3 RID: 76019 RVA: 0x0071E799 File Offset: 0x0071C999
		public SPOAuth2ErrorResponseException()
		{
		}

		// Token: 0x060128F4 RID: 76020 RVA: 0x0071E7A1 File Offset: 0x0071C9A1
		public SPOAuth2ErrorResponseException(string encodedResponse)
			: base(SPOAuth2ErrorResponseException.GetErrorMessage(encodedResponse, null))
		{
		}

		// Token: 0x060128F5 RID: 76021 RVA: 0x0071E7B0 File Offset: 0x0071C9B0
		public SPOAuth2ErrorResponseException(string encodedResponse, Exception innerException)
			: base(SPOAuth2ErrorResponseException.GetErrorMessage(encodedResponse, innerException))
		{
		}

		// Token: 0x060128F6 RID: 76022 RVA: 0x0071E7BF File Offset: 0x0071C9BF
		private SPOAuth2ErrorResponseException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x060128F7 RID: 76023 RVA: 0x0071E7CC File Offset: 0x0071C9CC
		private static string GetErrorMessage(string encodedResponse, Exception innerException)
		{
			string text = null;
			if (!string.IsNullOrWhiteSpace(encodedResponse))
			{
				try
				{
					OAuth2ErrorResponse oauth2ErrorResponse = OAuth2ErrorResponse.CreateFromEncodedResponse(encodedResponse);
					if (oauth2ErrorResponse != null)
					{
						text = string.Format(CultureInfo.InvariantCulture, "[{0}] {1}", new object[] { oauth2ErrorResponse.Error, oauth2ErrorResponse.ErrorDescription });
					}
				}
				catch
				{
				}
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				if (innerException != null)
				{
					text = innerException.Message;
				}
				else
				{
					text = "Unknown error";
				}
			}
			return text;
		}
	}
}
