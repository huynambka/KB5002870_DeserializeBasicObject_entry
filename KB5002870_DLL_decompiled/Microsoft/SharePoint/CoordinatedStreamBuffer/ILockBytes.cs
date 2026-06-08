using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

[ComImport]
[Guid("0000000A-0000-0000-C000-000000000046")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ILockBytes
{
	[PreserveSig]
	unsafe int ReadAt(long offset, byte* pv, uint cb, out uint pcbRead);

	[PreserveSig]
	unsafe int WriteAt(long offset, byte* pv, uint cb, out uint pcbWritten);

	void Flush();

	void SetSize(long cb);

	[PreserveSig]
	int LockRegion(long offset, ulong cb, LOCKTYPE lockType);

	[PreserveSig]
	int UnlockRegion(long offset, ulong cb, LOCKTYPE lockType);

	void Stat(out System.Runtime.InteropServices.ComTypes.STATSTG pstatstg, STATFLAG statFlag);
}
