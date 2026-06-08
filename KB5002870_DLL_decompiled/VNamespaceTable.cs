using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 8)]
internal struct VNamespaceTable
{
	[CLSCompliant(false)]
	[NativeCppClass]
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	public struct NSFlags
	{
		[NativeCppClass]
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		internal struct _0024UnnamedClass_00240x20efd0e0_0024501_0024
		{
		}
	}

	private long _003Calignment_0020member_003E;

	[SpecialName]
	public unsafe static void _003CMarshalCopy_003E(VNamespaceTable* A_0, VNamespaceTable* A_1)
	{
		global::_003CModule_003E.VNamespaceTable_002E_007Bctor_007D(A_0, A_1);
	}

	[SpecialName]
	public unsafe static void _003CMarshalDestroy_003E(VNamespaceTable* A_0)
	{
		global::_003CModule_003E.VNamespaceTable_002E_007Bdtor_007D(A_0);
	}
}
