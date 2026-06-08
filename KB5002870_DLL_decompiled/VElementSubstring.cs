using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 56)]
internal struct VElementSubstring
{
	private long _003Calignment_0020member_003E;

	[SpecialName]
	public unsafe static void _003CMarshalCopy_003E(VElementSubstring* A_0, VElementSubstring* A_1)
	{
		global::_003CModule_003E.VElementSubstring_002E_007Bctor_007D(A_0, A_1);
	}

	[SpecialName]
	public unsafe static void _003CMarshalDestroy_003E(VElementSubstring* A_0)
	{
		//IL_000a: Expected I, but got I8
		try
		{
			global::_003CModule_003E.VNamespaceTable_002E_007Bdtor_007D((VNamespaceTable*)((ulong)(nint)A_0 + 40uL));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<VFileTextSubstring*, void>)(&global::_003CModule_003E.VFileTextSubstring_002E_007Bdtor_007D), A_0);
			throw;
		}
		global::_003CModule_003E.VFileTextSubstring_002E_007Bdtor_007D((VFileTextSubstring*)A_0);
	}
}
