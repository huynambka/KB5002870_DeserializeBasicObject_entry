using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 32)]
[UnsafeValueType]
internal struct tagDBID
{
	[CLSCompliant(false)]
	[NativeCppClass]
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	[UnsafeValueType]
	public struct _003Cunnamed_002Dtype_002DuGuid_003E
	{
		[FieldOffset(0)]
		private long _003Calignment_0020member_003E;
	}

	[CLSCompliant(false)]
	[NativeCppClass]
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	public struct _003Cunnamed_002Dtype_002DuName_003E
	{
		[FieldOffset(0)]
		private long _003Calignment_0020member_003E;
	}

	private long _003Calignment_0020member_003E;
}
