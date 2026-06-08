using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 64)]
internal struct VParseAnomaly
{
	[CLSCompliant(false)]
	[NativeCppClass]
	public enum EAnomaly
	{

	}

	private long _003Calignment_0020member_003E;

	[SpecialName]
	public unsafe static void _003CMarshalCopy_003E(VParseAnomaly* A_0, VParseAnomaly* A_1)
	{
		//IL_0011: Expected I, but got I8
		//IL_0011: Expected I, but got I8
		*(int*)A_0 = *(int*)A_1;
		global::_003CModule_003E.VElementSubstring_002E_007Bctor_007D((VElementSubstring*)((ulong)(nint)A_0 + 8uL), (VElementSubstring*)((ulong)(nint)A_1 + 8uL));
	}

	[SpecialName]
	public unsafe static void _003CMarshalDestroy_003E(VParseAnomaly* A_0)
	{
		global::_003CModule_003E.VParseAnomaly_002E_007Bdtor_007D(A_0);
	}
}
