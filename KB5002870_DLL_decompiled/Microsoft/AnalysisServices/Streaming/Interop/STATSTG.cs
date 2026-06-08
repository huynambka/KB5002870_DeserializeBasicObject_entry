using System;
using System.CodeDom.Compiler;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Streaming.Interop;

[ComVisible(true)]
[GeneratedCode("Manually generated", "1.0.0.0")]
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct STATSTG
{
	public string pwcsName;

	public int type;

	public long cbSize;

	public FILETIME mtime;

	public FILETIME ctime;

	public FILETIME atime;

	public int grfMode;

	public int grfLocksSupported;

	public Guid clsid;

	public int grfStateBits;

	public int reserved;
}
