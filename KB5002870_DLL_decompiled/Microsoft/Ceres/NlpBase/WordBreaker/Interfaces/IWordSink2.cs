using System;
using System.Runtime.InteropServices;

namespace Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

[CLSCompliant(false)]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IWordSink2
{
	void PutWord([MarshalAs(UnmanagedType.U4)] int offset, IntPtr inputBuffer, [MarshalAs(UnmanagedType.U4)] int length, [MarshalAs(UnmanagedType.U4)] int position, [MarshalAs(UnmanagedType.U4)] int tokenType);

	void PutAltWord([MarshalAs(UnmanagedType.U4)] int offset, IntPtr inputBuffer, [MarshalAs(UnmanagedType.U4)] int length, [MarshalAs(UnmanagedType.U4)] int position, [MarshalAs(UnmanagedType.U4)] int tokenType);

	void StartAltPhrase();

	void EndAltPhrase();

	void PutBreak(BreakTypes breakType);
}
