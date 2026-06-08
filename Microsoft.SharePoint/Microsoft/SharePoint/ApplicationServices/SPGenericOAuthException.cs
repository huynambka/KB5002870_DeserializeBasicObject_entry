using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02001014 RID: 4116
	[Serializable]
	internal class SPGenericOAuthException : SPOAuthException
	{
		// Token: 0x0600A6BD RID: 42685 RVA: 0x0043A541 File Offset: 0x00438741
		public SPGenericOAuthException()
			: base("invalid_client", SPOAuthErrorCode.GenericException, SPResource.GetString(CultureInfo.InvariantCulture, "GenericOAuthErrorOccured", new object[0]), 403)
		{
		}

		// Token: 0x0600A6BE RID: 42686 RVA: 0x0043A56D File Offset: 0x0043876D
		public SPGenericOAuthException(Exception innerException)
			: base("invalid_client", SPOAuthErrorCode.GenericException, SPResource.GetString(CultureInfo.InvariantCulture, "GenericOAuthErrorOccured", new object[0]), 403, innerException)
		{
		}

		// Token: 0x0600A6BF RID: 42687 RVA: 0x0043A59A File Offset: 0x0043879A
		protected SPGenericOAuthException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
