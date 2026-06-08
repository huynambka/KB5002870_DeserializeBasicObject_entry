using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 8)]
internal struct XL_ColumnOrdinal
{
	private long _003Calignment_0020member_003E;

	[SpecialName]
	public unsafe static void _003CMarshalCopy_003E(XL_ColumnOrdinal* A_0, XL_ColumnOrdinal* A_1)
	{
		global::_003CModule_003E.XL_ColumnOrdinal_002E_007Bctor_007D(A_0, A_1);
	}
}
