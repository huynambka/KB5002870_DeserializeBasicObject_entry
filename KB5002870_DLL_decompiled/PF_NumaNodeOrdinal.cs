using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 4)]
internal struct PF_NumaNodeOrdinal
{
	private int _003Calignment_0020member_003E;

	[SpecialName]
	public unsafe static void _003CMarshalCopy_003E(PF_NumaNodeOrdinal* A_0, PF_NumaNodeOrdinal* A_1)
	{
		global::_003CModule_003E.PF_NumaNodeOrdinal_002E_007Bctor_007D(A_0, A_1);
	}
}
