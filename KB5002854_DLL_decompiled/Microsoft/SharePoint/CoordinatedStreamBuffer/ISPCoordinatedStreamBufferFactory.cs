using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

[ComImport]
[ComVisible(true)]
[Guid("f2ccce70-7310-4797-9893-7d0ae507f33f")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ISPCoordinatedStreamBufferFactory
{
	unsafe ISPCoordinatedStreamBuffer CreateFromStatic(byte* pb, uint cb);

	ISPCoordinatedStreamBuffer CreateEmpty(long cbHint);
}
