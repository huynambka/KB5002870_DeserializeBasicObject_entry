using System;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02001011 RID: 4113
	[Serializable]
	internal class SPInvalidTokenSignatureOAuthException : SPOAuthException
	{
		// Token: 0x0600A6B4 RID: 42676 RVA: 0x0043A418 File Offset: 0x00438618
		public SPInvalidTokenSignatureOAuthException()
			: base("invalid_client", SPOAuthErrorCode.InvalidSignature, SPResource.GetString(CultureInfo.InvariantCulture, "InvalidTokenSignature", new object[0]), 401)
		{
		}

		// Token: 0x0600A6B5 RID: 42677 RVA: 0x0043A444 File Offset: 0x00438644
		public SPInvalidTokenSignatureOAuthException(SecurityTokenException innerException)
			: base("invalid_client", SPOAuthErrorCode.InvalidSignature, SPResource.GetString(CultureInfo.InvariantCulture, "InvalidTokenSignature", new object[0]), 401, innerException)
		{
		}

		// Token: 0x0600A6B6 RID: 42678 RVA: 0x0043A471 File Offset: 0x00438671
		protected SPInvalidTokenSignatureOAuthException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
