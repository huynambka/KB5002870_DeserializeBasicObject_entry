using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FC0 RID: 8128
	internal static class DriveIdHelper
	{
		// Token: 0x060140DE RID: 82142 RVA: 0x007C4830 File Offset: 0x007C2A30
		internal static string Encode(Guid siteId, Guid webId, Guid docLibId)
		{
			ULS.SendTraceTag(18650004U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Verbose, "EncodeDriveId: Will do a url-safe base64 encoding of siteId={0} , webId={1}, doclibId={2}", new object[] { siteId, webId, docLibId });
			byte[] array = new byte[48];
			Buffer.BlockCopy(siteId.ToByteArray(), 0, array, 0, 16);
			Buffer.BlockCopy(webId.ToByteArray(), 0, array, 16, 16);
			Buffer.BlockCopy(docLibId.ToByteArray(), 0, array, 32, 16);
			string text = "b!" + SPHttpUtility.Base64UrlEncode(array);
			ULS.SendTraceTag(18650005U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Verbose, "EncodeDriveId: Url-safe base64 encoded drive id={0}", new object[] { text });
			return text;
		}
	}
}
