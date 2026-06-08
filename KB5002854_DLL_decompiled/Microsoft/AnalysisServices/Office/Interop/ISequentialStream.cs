using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Office.Interop;

[ComVisible(true)]
[Guid("0c733a30-2a1c-11ce-ade5-00aa0044773d")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface ISequentialStream
{
	void Read([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)][Out] byte[] pv, [In] int cb, [Out] IntPtr pcbRead);

	void Write([In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] pv, [In] int cb, [Out] IntPtr pcbWritten);
}
