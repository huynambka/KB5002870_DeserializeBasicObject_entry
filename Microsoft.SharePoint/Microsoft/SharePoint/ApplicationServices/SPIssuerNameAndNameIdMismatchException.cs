using System;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02001013 RID: 4115
	[Serializable]
	internal class SPIssuerNameAndNameIdMismatchException : SPOAuthException
	{
		// Token: 0x0600A6BA RID: 42682 RVA: 0x0043A4DE File Offset: 0x004386DE
		public SPIssuerNameAndNameIdMismatchException()
			: base("invalid_client", SPOAuthErrorCode.IssuerNameAndNameIdMismatch, SPResource.GetString(CultureInfo.InvariantCulture, "UnknownNameId", new object[0]), 401)
		{
		}

		// Token: 0x0600A6BB RID: 42683 RVA: 0x0043A50A File Offset: 0x0043870A
		public SPIssuerNameAndNameIdMismatchException(SecurityTokenException innerException)
			: base("invalid_client", SPOAuthErrorCode.IssuerNameAndNameIdMismatch, SPResource.GetString(CultureInfo.InvariantCulture, "UnknownNameId", new object[0]), 401, innerException)
		{
		}

		// Token: 0x0600A6BC RID: 42684 RVA: 0x0043A537 File Offset: 0x00438737
		protected SPIssuerNameAndNameIdMismatchException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
