using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[Guid("0000000a-0000-0000-c000-000000000046")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ILockBytes
{
	uint ReadAt(ulong ulOffset, IntPtr pv, uint cb, out uint cbRead);

	uint WriteAt(ulong ulOffset, IntPtr pv, uint cb, out uint cbWritten);

	uint Flush();

	uint SetSize(ulong cb);

	uint LockRegion(ulong libOffset, ulong cb, uint dwLockType);

	uint UnlockRegion(ulong libOffset, ulong cb, uint dwLockType);
}
