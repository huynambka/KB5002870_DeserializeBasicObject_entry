using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

[ComImport]
[ComVisible(true)]
[Guid("00ae266b-6af5-44ea-83c2-99b0a3b7e23d")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ISPCoordinatedStreamBuffer
{
	[PreserveSig]
	unsafe int FillAtOffsetFromIntPtr(long offset, byte* pb, uint cb);

	void WaitForFullFile();

	void SetFullFileFilled();

	ILockBytes GetLockBytes();
}
