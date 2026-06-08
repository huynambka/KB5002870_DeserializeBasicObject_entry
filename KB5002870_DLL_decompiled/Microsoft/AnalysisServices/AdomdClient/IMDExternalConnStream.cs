using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdClient;

[ComImport]
[Guid("6F7BA4C2-72EC-4588-988B-D1CF8E6A267B")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IMDExternalConnStream
{
	void Read([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)][Out] byte[] pv, [In] int cb, [Out] IntPtr pcbRead);

	void Write([In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] pv, [In] int cb, [Out] IntPtr pcbWritten);

	void Close();
}
