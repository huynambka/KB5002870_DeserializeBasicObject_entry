using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace std;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 16)]
internal struct shared_ptr_003Cfs_003A_003Aiindexer_003E
{
	private long _003Calignment_0020member_003E;
}
[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 16)]
internal struct shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E
{
	private long _003Calignment_0020member_003E;
}
[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 16)]
internal struct shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E
{
	private long _003Calignment_0020member_003E;
}
[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 16)]
internal struct shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E
{
	private long _003Calignment_0020member_003E;
}
[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 16)]
internal struct shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E
{
	private long _003Calignment_0020member_003E;
}
[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 16)]
internal struct shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E
{
	private long _003Calignment_0020member_003E;
}
[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 16)]
internal struct shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E
{
	private long _003Calignment_0020member_003E;
}
[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 16)]
internal struct shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E
{
	private long _003Calignment_0020member_003E;
}
[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 16)]
internal struct shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E
{
	private long _003Calignment_0020member_003E;
}
[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 16)]
internal struct shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E
{
	private long _003Calignment_0020member_003E;

	[SpecialName]
	public unsafe static void _003CMarshalCopy_003E(shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E* A_0, shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E* A_1)
	{
		*(long*)A_0 = 0L;
		*(long*)((ulong)(nint)A_0 + 8uL) = 0L;
		ulong num = *(ulong*)((ulong)(nint)A_1 + 8uL);
		if (num != 0L)
		{
			Interlocked.Increment(ref *(int*)(num + 8));
		}
		*(long*)A_0 = *(long*)A_1;
		*(long*)((ulong)(nint)A_0 + 8uL) = *(long*)((ulong)(nint)A_1 + 8uL);
	}

	[SpecialName]
	public unsafe static void _003CMarshalDestroy_003E(shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E* A_0)
	{
		//IL_000f: Expected I, but got I8
		ulong num = *(ulong*)((ulong)(nint)A_0 + 8uL);
		if (num != 0L)
		{
			global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)num);
		}
	}
}
[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 16)]
internal struct shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E
{
	private long _003Calignment_0020member_003E;
}
