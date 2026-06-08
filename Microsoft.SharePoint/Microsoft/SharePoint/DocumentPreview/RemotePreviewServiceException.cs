using System;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x02001A04 RID: 6660
	internal class RemotePreviewServiceException : Exception
	{
		// Token: 0x06010C46 RID: 68678 RVA: 0x0067CCAA File Offset: 0x0067AEAA
		public RemotePreviewServiceException(Exception innerException)
			: base(innerException.Message, innerException)
		{
		}

		// Token: 0x06010C47 RID: 68679 RVA: 0x0067CCB9 File Offset: 0x0067AEB9
		public RemotePreviewServiceException()
		{
		}
	}
}
