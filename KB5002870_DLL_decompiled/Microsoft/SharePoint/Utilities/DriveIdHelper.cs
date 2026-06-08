using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class DriveIdHelper
{
	internal static string Encode(Guid siteId, Guid webId, Guid docLibId)
	{
		ULS.SendTraceTag(18650004u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Verbose, "EncodeDriveId: Will do a url-safe base64 encoding of siteId={0} , webId={1}, doclibId={2}", siteId, webId, docLibId);
		byte[] array = new byte[48];
		Buffer.BlockCopy(siteId.ToByteArray(), 0, array, 0, 16);
		Buffer.BlockCopy(webId.ToByteArray(), 0, array, 16, 16);
		Buffer.BlockCopy(docLibId.ToByteArray(), 0, array, 32, 16);
		string text = "b!" + SPHttpUtility.Base64UrlEncode(array);
		ULS.SendTraceTag(18650005u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Verbose, "EncodeDriveId: Url-safe base64 encoded drive id={0}", text);
		return text;
	}
}
