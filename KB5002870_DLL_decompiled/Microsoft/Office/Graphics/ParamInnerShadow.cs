using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GEL;

namespace Microsoft.Office.Graphics;

public class ParamInnerShadow(Color shadowColor, float blurRadius, float angleDegrees, float offsetDistance)
{
	public Color Color = shadowColor;

	public float Radius = blurRadius;

	public float Angle = angleDegrees;

	public float Distance = offsetDistance;

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(ParamInnerShadow a, ParamInnerShadow b)
	{
		Color color = b.shadowColor;
		Color color2 = a.shadowColor;
		if (!(color2 == color))
		{
			return false;
		}
		if ((double)a.blurRadius != (double)b.blurRadius)
		{
			return false;
		}
		if ((double)a.angleDegrees != (double)b.angleDegrees)
		{
			return false;
		}
		if ((double)a.offsetDistance != (double)b.offsetDistance)
		{
			return false;
		}
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(ParamInnerShadow a, ParamInnerShadow b)
	{
		return !(a == b);
	}

	internal unsafe static GEL.ParamInnerShadow* GetInternal(GEL.ParamInnerShadow* P_0, ParamInnerShadow innerShadow)
	{
		double num = innerShadow.offsetDistance;
		double num2 = innerShadow.angleDegrees;
		double num3 = innerShadow.blurRadius;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color);
		GEL.Color* ptr = innerShadow.shadowColor.GetInternal(&color);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(P_0, ptr, 16);
		*(double*)((ulong)(nint)P_0 + 16uL) = num3;
		*(double*)((ulong)(nint)P_0 + 24uL) = num2;
		*(double*)((ulong)(nint)P_0 + 32uL) = num;
		return P_0;
	}

	internal unsafe static ParamInnerShadow MakeExternal(GEL.ParamInnerShadow* innerShadow)
	{
		GEL.Color color = *(GEL.Color*)innerShadow;
		Color shadowColor = new Color(*(float*)(&color), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 4)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 8)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 12)));
		return new ParamInnerShadow(shadowColor, (float)(*(double*)((ulong)(nint)innerShadow + 16uL)), (float)(*(double*)((ulong)(nint)innerShadow + 24uL)), (float)(*(double*)((ulong)(nint)innerShadow + 32uL)));
	}
}
