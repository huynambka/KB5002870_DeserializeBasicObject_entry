using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GEL;

namespace Microsoft.Office.Graphics;

public class ParamGlow(Color glowColor, float glowRadius)
{
	public Color Color = glowColor;

	public float Radius = glowRadius;

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(ParamGlow a, ParamGlow b)
	{
		Color color = b.glowColor;
		Color color2 = a.glowColor;
		if (!(color2 == color))
		{
			return false;
		}
		return global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(a.glowRadius, b.glowRadius) ? true : false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(ParamGlow a, ParamGlow b)
	{
		return !(a == b);
	}

	internal unsafe static GEL.ParamGlow* GetInternal(GEL.ParamGlow* P_0, ParamGlow glow)
	{
		double num = glow.glowRadius;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color);
		GEL.Color* ptr = glow.glowColor.GetInternal(&color);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(P_0, ptr, 16);
		*(double*)((ulong)(nint)P_0 + 16uL) = num;
		return P_0;
	}

	internal unsafe static ParamGlow MakeExternal(GEL.ParamGlow* glow)
	{
		GEL.Color color = *(GEL.Color*)glow;
		Color glowColor = new Color(*(float*)(&color), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 4)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 8)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 12)));
		return new ParamGlow(glowColor, (float)(*(double*)((ulong)(nint)glow + 16uL)));
	}
}
