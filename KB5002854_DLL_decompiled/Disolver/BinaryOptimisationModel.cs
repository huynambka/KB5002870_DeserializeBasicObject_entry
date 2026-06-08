using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Disolver;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 184)]
internal struct BinaryOptimisationModel
{
	[CLSCompliant(false)]
	[NativeCppClass]
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct Inconsistency
	{
	}

	[NativeCppClass]
	internal enum OptimType
	{

	}

	private long _003Calignment_0020member_003E;
}
