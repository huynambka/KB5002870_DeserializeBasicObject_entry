using System;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02001012 RID: 4114
	[Serializable]
	internal class SPActorNotTrustedForDelegationOAuthException : SPOAuthException
	{
		// Token: 0x0600A6B7 RID: 42679 RVA: 0x0043A47B File Offset: 0x0043867B
		public SPActorNotTrustedForDelegationOAuthException()
			: base("invalid_client", SPOAuthErrorCode.MissingTrustedForDelegationClaim, SPResource.GetString(CultureInfo.InvariantCulture, "ActorNotTrustedForDelegation", new object[0]), 403)
		{
		}

		// Token: 0x0600A6B8 RID: 42680 RVA: 0x0043A4A7 File Offset: 0x004386A7
		public SPActorNotTrustedForDelegationOAuthException(SecurityTokenException innerException)
			: base("invalid_client", SPOAuthErrorCode.MissingTrustedForDelegationClaim, SPResource.GetString(CultureInfo.InvariantCulture, "ActorNotTrustedForDelegation", new object[0]), 403, innerException)
		{
		}

		// Token: 0x0600A6B9 RID: 42681 RVA: 0x0043A4D4 File Offset: 0x004386D4
		protected SPActorNotTrustedForDelegationOAuthException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
