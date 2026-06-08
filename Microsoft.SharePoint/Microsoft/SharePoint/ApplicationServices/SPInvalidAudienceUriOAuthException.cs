using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x0200100F RID: 4111
	[Serializable]
	internal class SPInvalidAudienceUriOAuthException : SPOAuthException
	{
		// Token: 0x0600A6AE RID: 42670 RVA: 0x0043A350 File Offset: 0x00438550
		public SPInvalidAudienceUriOAuthException(Uri invalidAudienceUri)
			: this(invalidAudienceUri, null)
		{
		}

		// Token: 0x0600A6AF RID: 42671 RVA: 0x0043A35C File Offset: 0x0043855C
		public SPInvalidAudienceUriOAuthException(Uri invalidAudienceUri, AudienceUriValidationFailedException innerException)
			: base("invalid_client", SPOAuthErrorCode.InvalidAudienceUri, SPResource.GetString(CultureInfo.InvariantCulture, "InvalidAudienceUri", new object[] { invalidAudienceUri.ToString() }), 401, innerException)
		{
		}

		// Token: 0x0600A6B0 RID: 42672 RVA: 0x0043A39F File Offset: 0x0043859F
		protected SPInvalidAudienceUriOAuthException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
