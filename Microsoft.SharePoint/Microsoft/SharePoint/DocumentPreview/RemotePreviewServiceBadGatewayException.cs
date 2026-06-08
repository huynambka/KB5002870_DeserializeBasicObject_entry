using System;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x02001A05 RID: 6661
	internal class RemotePreviewServiceBadGatewayException : Exception
	{
		// Token: 0x06010C48 RID: 68680 RVA: 0x0067CCC1 File Offset: 0x0067AEC1
		public RemotePreviewServiceBadGatewayException(Exception innerException)
			: base(innerException.Message, innerException)
		{
		}

		// Token: 0x06010C49 RID: 68681 RVA: 0x0067CCD0 File Offset: 0x0067AED0
		public RemotePreviewServiceBadGatewayException()
		{
		}
	}
}
