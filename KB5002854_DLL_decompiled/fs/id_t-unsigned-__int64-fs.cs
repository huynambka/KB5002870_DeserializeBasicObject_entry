using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace fs;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 8)]
internal struct id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E
{
	private long _003Calignment_0020member_003E;

	[SpecialName]
	public unsafe static void _003CMarshalCopy_003E(id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E* A_0, id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E* A_1)
	{
		*(long*)A_0 = *(long*)A_1;
	}

	[SpecialName]
	public unsafe static void _003CMarshalDestroy_003E(id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E* A_0)
	{
	}
}
[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 8)]
internal struct id_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E
{
	private long _003Calignment_0020member_003E;

	[SpecialName]
	public unsafe static void _003CMarshalCopy_003E(id_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E* A_0, id_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E* A_1)
	{
		*(long*)A_0 = *(long*)A_1;
	}

	[SpecialName]
	public unsafe static void _003CMarshalDestroy_003E(id_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E* A_0)
	{
	}
}
