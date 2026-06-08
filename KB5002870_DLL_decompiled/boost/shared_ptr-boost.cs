using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace boost;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 16)]
internal struct shared_ptr_003Cboost_003A_003Adetail_003A_003Atss_cleanup_function_003E
{
	private long _003Calignment_0020member_003E;

	[SpecialName]
	public unsafe static void _003CMarshalCopy_003E(shared_ptr_003Cboost_003A_003Adetail_003A_003Atss_cleanup_function_003E* A_0, shared_ptr_003Cboost_003A_003Adetail_003A_003Atss_cleanup_function_003E* A_1)
	{
		global::_003CModule_003E.boost_002Eshared_ptr_003Cboost_003A_003Adetail_003A_003Atss_cleanup_function_003E_002E_007Bctor_007D(A_0, A_1);
	}

	[SpecialName]
	public unsafe static void _003CMarshalDestroy_003E(shared_ptr_003Cboost_003A_003Adetail_003A_003Atss_cleanup_function_003E* A_0)
	{
		global::_003CModule_003E.boost_002Eshared_ptr_003Cboost_003A_003Adetail_003A_003Atss_cleanup_function_003E_002E_007Bdtor_007D(A_0);
	}
}
