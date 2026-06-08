using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace std;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 16)]
internal struct exception_ptr
{
	private long _003Calignment_0020member_003E;

	[SpecialName]
	public unsafe static void _003CMarshalCopy_003E(exception_ptr* A_0, exception_ptr* A_1)
	{
		global::_003CModule_003E.__ExceptionPtrCopy(A_0, A_1);
	}

	[SpecialName]
	public unsafe static void _003CMarshalDestroy_003E(exception_ptr* A_0)
	{
		global::_003CModule_003E.__ExceptionPtrDestroy(A_0);
	}
}
