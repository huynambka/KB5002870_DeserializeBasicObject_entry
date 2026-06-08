using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace fs.dump;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 40)]
[UnsafeValueType]
internal struct mfs_dump_parameters
{
	private long _003Calignment_0020member_003E;
}
