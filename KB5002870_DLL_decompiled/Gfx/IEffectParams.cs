using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Gfx;

[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 8)]
internal static struct IEffectParams
{
	[CLSCompliant(false)]
	[NativeCppClass]
	public enum EffectFlags
	{

	}

	private long _003Calignment_0020member_003E;
}
