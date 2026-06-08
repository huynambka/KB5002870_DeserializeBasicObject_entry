using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace GEL;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 8)]
internal static struct IImage
{
	[CLSCompliant(false)]
	[NativeCppClass]
	[StructLayout(LayoutKind.Sequential, Size = 40)]
	public struct ReadLock
	{
		private long _003Calignment_0020member_003E;
	}

	[CLSCompliant(false)]
	[NativeCppClass]
	[StructLayout(LayoutKind.Sequential, Size = 40)]
	public struct WriteLock
	{
		private long _003Calignment_0020member_003E;
	}

	[CLSCompliant(false)]
	[NativeCppClass]
	[StructLayout(LayoutKind.Sequential, Size = 40)]
	public struct ReadWriteLock
	{
		private long _003Calignment_0020member_003E;
	}

	[CLSCompliant(false)]
	[NativeCppClass]
	[StructLayout(LayoutKind.Sequential, Size = 32)]
	public struct GpImageLock
	{
		private long _003Calignment_0020member_003E;
	}

	private long _003Calignment_0020member_003E;
}
