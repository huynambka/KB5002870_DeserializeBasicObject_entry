using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.CoordinatedStreamBuffer;

namespace Microsoft.SharePoint;

[ComImport]
[ComVisible(true)]
[Guid("D8BFF139-ADCE-44C1-8444-39A4CC9311C5")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ISPFileStreamReaderInterop
{
	ILockBytes GetStreamDataForRead();

	void GenerateStreamHashFromInput(IntPtr pbStreamHash, out int cbStreamHash);
}
