using System;
using System.Runtime.InteropServices;

namespace Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

[ComImport]
[Guid("fe77c330-7f42-11ce-be57-00aa0051fe20")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IWordFormSink
{
	void PutAltWord(IntPtr inputBuffer, [MarshalAs(UnmanagedType.U4)] int bufferLength);

	void PutWord(IntPtr inputBuffer, [MarshalAs(UnmanagedType.U4)] int bufferLength);
}
