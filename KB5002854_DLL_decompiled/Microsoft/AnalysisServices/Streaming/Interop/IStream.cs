using System.CodeDom.Compiler;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Streaming.Interop;

[ComVisible(true)]
[GeneratedCode("Manually generated", "1.0.0.0")]
[Guid("0000000c-0000-0000-c000-000000000046")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IStream
{
	void Read([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)][Out] byte[] pv, [In] int cb, out int pcbRead);

	void Write([In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] pv, [In] int cb, out int pcbWritten);

	void Seek([In] long dlibMove, [In] int dwOrigin, out long plibNewPosition);

	void SetSize([In] long libNewSize);

	void CopyTo([In] IStream pstm, [In] long cb, out long pcbRead, out long pcbWritten);

	void Commit([In] int grfCommitFlags);

	void Revert();

	void LockRegion([In] long libOffset, [In] long cb, [In] int dwLockType);

	void UnlockRegion([In] long libOffset, [In] long cb, [In] int dwLockType);

	void Stat(out STATSTG pstatstg, [In] int grfStatFlag);

	void Clone(out IStream ppStm);
}
