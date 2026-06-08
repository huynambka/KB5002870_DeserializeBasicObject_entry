using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Gfx;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 16)]
internal static struct ITarget
{
	[CLSCompliant(false)]
	[NativeCppClass]
	[StructLayout(LayoutKind.Sequential, Size = 72)]
	public struct Transaction
	{
		private long _003Calignment_0020member_003E;
	}

	[CLSCompliant(false)]
	[NativeCppClass]
	[StructLayout(LayoutKind.Sequential, Size = 168)]
	public struct Frame
	{
		private long _003Calignment_0020member_003E;
	}

	[CLSCompliant(false)]
	[NativeCppClass]
	[StructLayout(LayoutKind.Sequential, Size = 144)]
	public struct Clip
	{
		private long _003Calignment_0020member_003E;
	}

	private long _003Calignment_0020member_003E;
}
