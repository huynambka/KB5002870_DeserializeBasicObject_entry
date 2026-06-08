using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 368)]
internal static struct PFAllocator
{
	public enum DebugMemoryPattern : byte
	{
		ALLOC_MEMORY_PATTERN = 205,
		FREE_MEMORY_PATTERN = 221
	}

	private long _003Calignment_0020member_003E;
}
