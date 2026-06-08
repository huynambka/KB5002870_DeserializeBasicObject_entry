using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

[ComImport]
[ComVisible(true)]
[Guid("E2A42B0E-1130-4a6e-A161-EA58932CA578")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IClose
{
	void Close();
}
