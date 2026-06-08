using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 520)]
[UnsafeValueType]
internal struct VstackBuffer
{
	[NativeCppClass]
	[StructLayout(LayoutKind.Explicit, Size = 512)]
	[UnsafeValueType]
	internal struct _003Cunnamed_002Dtype_002Dm_u_003E
	{
		[FieldOffset(0)]
		private int _003Calignment_0020member_003E;
	}

	private long _003Calignment_0020member_003E;
}
