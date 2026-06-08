using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GEL;

namespace Microsoft.Office.Graphics;

public class ParamShadow(Color shadowColor, float blurRadius, float angleDegrees, float offsetDistance, Point2D transformScale, Point2D transformSkew, Alignment align, ShadowType shadowType)
{
	public enum ShadowType
	{
		SingleShadow,
		DoubleShadow,
		EmbossShadow,
		TextEmbossShadow
	}

	public Color Color = shadowColor;

	public float Radius = blurRadius;

	public float Angle = angleDegrees;

	public float Distance = offsetDistance;

	public Point2D Scale = transformScale;

	public Point2D Skew = transformSkew;

	public Alignment Alignment = align;

	public ShadowType Type;

	public ParamShadow(Color shadowColor, float blurRadius, float angleDegrees, float offsetDistance, Point2D transformScale, Point2D transformSkew, Alignment align, ShadowType shadowType)
	{
		Type = shadowType;
		base._002Ector();
	}

	public ParamShadow(Color shadowColor, float blurRadius, float angleDegrees, float offsetDistance, Point2D transformScale, Point2D transformSkew, Alignment align)
	{
		Type = ShadowType.SingleShadow;
		base._002Ector();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(ParamShadow a, ParamShadow b)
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
		Point2D scale = b.transformScale;
		Point2D scale2 = a.transformScale;
		if (!(scale2 == scale))
		{
			return false;
		}
		Point2D skew = b.transformSkew;
		Point2D skew2 = a.transformSkew;
		if (!(skew2 == skew))
		{
			return false;
		}
		if (a.align != b.align)
		{
			return false;
		}
		return (a.shadowType == b.shadowType) ? true : false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(ParamShadow a, ParamShadow b)
	{
		return !(a == b);
	}

	internal unsafe static GEL.ParamShadow* GetInternal(GEL.ParamShadow* P_0, ParamShadow shadow)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector vector);
		*(double*)(&vector) = shadow.transformSkew.X;
		System.Runtime.CompilerServices.Unsafe.As<Vector, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector, 8)) = shadow.transformSkew.Y;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector vector2);
		*(double*)(&vector2) = shadow.transformScale.X;
		System.Runtime.CompilerServices.Unsafe.As<Vector, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector2, 8)) = shadow.transformScale.Y;
		GEL.ParamShadow.ShadowType type = (GEL.ParamShadow.ShadowType)shadow.shadowType;
		GEL.Alignment alignment = (GEL.Alignment)shadow.align;
		double num = shadow.offsetDistance;
		double num2 = shadow.angleDegrees;
		double num3 = shadow.blurRadius;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color);
		GEL.Color* ptr = shadow.shadowColor.GetInternal(&color);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(P_0, ptr, 16);
		*(double*)((ulong)(nint)P_0 + 16uL) = num3;
		*(double*)((ulong)(nint)P_0 + 24uL) = num2;
		*(double*)((ulong)(nint)P_0 + 32uL) = num;
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlock((long)(nint)P_0 + 40L, ref vector2, 16);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlock((long)(nint)P_0 + 56L, ref vector, 16);
		*(GEL.Alignment*)((ulong)(nint)P_0 + 72uL) = alignment;
		*(GEL.ParamShadow.ShadowType*)((ulong)(nint)P_0 + 76uL) = type;
		return P_0;
	}

	internal unsafe static ParamShadow MakeExternal(GEL.ParamShadow* shadow)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D transformSkew);
		transformSkew.X = (float)(*(double*)((ulong)(nint)shadow + 56uL));
		transformSkew.Y = (float)(*(double*)((ulong)(nint)shadow + 64uL));
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D transformScale);
		transformScale.X = (float)(*(double*)((ulong)(nint)shadow + 40uL));
		transformScale.Y = (float)(*(double*)((ulong)(nint)shadow + 48uL));
		GEL.Color color = *(GEL.Color*)shadow;
		Color shadowColor = new Color(*(float*)(&color), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 4)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 8)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 12)));
		return new ParamShadow(shadowColor, (float)(*(double*)((ulong)(nint)shadow + 16uL)), (float)(*(double*)((ulong)(nint)shadow + 24uL)), (float)(*(double*)((ulong)(nint)shadow + 32uL)), transformScale, transformSkew, (Alignment)(*(byte*)((ulong)(nint)shadow + 72uL)), *(ShadowType*)((ulong)(nint)shadow + 76uL));
	}
}
