using System;
using System.CodeDom.Compiler;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Streaming.Interop;

[ComVisible(true)]
[GeneratedCode("Manually generated", "1.0.0.0")]
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct SSPM_CALLBACKS
{
	public IntPtr pThis;

	[MarshalAs(UnmanagedType.FunctionPtr)]
	public SSPM_LoadCallback pfnLoad;

	[MarshalAs(UnmanagedType.FunctionPtr)]
	public SSPM_CloneCallback pfnClone;
}
