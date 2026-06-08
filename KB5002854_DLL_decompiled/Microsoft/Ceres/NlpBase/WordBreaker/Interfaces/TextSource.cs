using System;
using System.Runtime.InteropServices;

namespace Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

[CLSCompliant(false)]
public struct TextSource
{
	[MarshalAs(UnmanagedType.FunctionPtr)]
	public FillTextBufferFunction FillTextBufferFunction;

	[MarshalAs(UnmanagedType.LPWStr)]
	public string Buffer;

	[MarshalAs(UnmanagedType.U4)]
	public int End;

	[MarshalAs(UnmanagedType.U4)]
	public int Cur;
}
