using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02001010 RID: 4112
	[Serializable]
	internal class SPExpiredTokenOAuthException : SPOAuthException
	{
		// Token: 0x0600A6B1 RID: 42673 RVA: 0x0043A3A9 File Offset: 0x004385A9
		public SPExpiredTokenOAuthException(DateTime validFrom, DateTime validTo)
			: this(validFrom, validTo, null)
		{
		}

		// Token: 0x0600A6B2 RID: 42674 RVA: 0x0043A3B4 File Offset: 0x004385B4
		public SPExpiredTokenOAuthException(DateTime validFrom, DateTime validTo, SecurityTokenExpiredException innerException)
			: base("invalid_client", SPOAuthErrorCode.ExpiredToken, SPResource.GetString(CultureInfo.InvariantCulture, "ExpiredAccessToken", new object[]
			{
				validFrom.ToString(),
				validTo.ToString()
			}), 401, innerException)
		{
		}

		// Token: 0x0600A6B3 RID: 42675 RVA: 0x0043A40E File Offset: 0x0043860E
		protected SPExpiredTokenOAuthException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
