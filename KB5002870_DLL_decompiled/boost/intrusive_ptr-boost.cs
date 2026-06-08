using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace boost;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 8)]
internal struct intrusive_ptr_003Cboost_003A_003Adetail_003A_003Athread_data_base_003E
{
	private long _003Calignment_0020member_003E;

	[SpecialName]
	public unsafe static void _003CMarshalCopy_003E(intrusive_ptr_003Cboost_003A_003Adetail_003A_003Athread_data_base_003E* A_0, intrusive_ptr_003Cboost_003A_003Adetail_003A_003Athread_data_base_003E* A_1)
	{
		global::_003CModule_003E.boost_002Eintrusive_ptr_003Cboost_003A_003Adetail_003A_003Athread_data_base_003E_002E_007Bctor_007D(A_0, A_1);
	}

	[SpecialName]
	public unsafe static void _003CMarshalDestroy_003E(intrusive_ptr_003Cboost_003A_003Adetail_003A_003Athread_data_base_003E* A_0)
	{
		global::_003CModule_003E.boost_002Eintrusive_ptr_003Cboost_003A_003Adetail_003A_003Athread_data_base_003E_002E_007Bdtor_007D(A_0);
	}
}
