using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 1)]
internal struct MDContextPolicy
{
	[CLSCompliant(false)]
	[NativeCppClass]
	[StructLayout(LayoutKind.Sequential, Size = 8)]
	public struct MDContextAccessible
	{
		private long _003Calignment_0020member_003E;
	}

	[CLSCompliant(false)]
	[NativeCppClass]
	[StructLayout(LayoutKind.Sequential, Size = 8)]
	public struct SessionAccessible
	{
		private long _003Calignment_0020member_003E;
	}

	[CLSCompliant(false)]
	[NativeCppClass]
	[StructLayout(LayoutKind.Sequential, Size = 8)]
	public struct ServerAlwaysAccessible
	{
		private long _003Calignment_0020member_003E;
	}
}
