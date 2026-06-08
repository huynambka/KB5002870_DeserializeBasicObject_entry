using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 4)]
internal struct in_addr
{
	[CLSCompliant(false)]
	[NativeCppClass]
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	public struct _003Cunnamed_002Dtype_002DS_un_003E
	{
		[CLSCompliant(false)]
		[NativeCppClass]
		[StructLayout(LayoutKind.Sequential, Size = 4)]
		public struct _003Cunnamed_002Dtype_002DS_un_b_003E
		{
		}

		[CLSCompliant(false)]
		[NativeCppClass]
		[StructLayout(LayoutKind.Sequential, Size = 4)]
		public struct _003Cunnamed_002Dtype_002DS_un_w_003E
		{
			private short _003Calignment_0020member_003E;
		}

		[FieldOffset(0)]
		private int _003Calignment_0020member_003E;
	}

	private int _003Calignment_0020member_003E;
}
