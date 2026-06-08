using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Gfx;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 12)]
internal struct Vector3D
{
	private float _003Calignment_0020member_003E;

	[SpecialName]
	public unsafe static void _003CMarshalCopy_003E(Vector3D* A_0, Vector3D* A_1)
	{
		*(float*)A_0 = *(float*)A_1;
		*(float*)((ulong)(nint)A_0 + 4uL) = *(float*)((ulong)(nint)A_1 + 4uL);
		*(float*)((ulong)(nint)A_0 + 8uL) = *(float*)((ulong)(nint)A_1 + 8uL);
	}
}
