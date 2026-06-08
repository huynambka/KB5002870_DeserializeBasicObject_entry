using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

[ComImport]
[ComVisible(true)]
[Guid("87650EFB-3FD9-4E5F-8326-12B07E5868AB")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ISPFileStreamManager
{
	void SetUserAgent(string userAgent);
}
