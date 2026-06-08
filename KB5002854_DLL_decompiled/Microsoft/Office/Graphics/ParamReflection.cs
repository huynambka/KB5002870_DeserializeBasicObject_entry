using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GEL;

namespace Microsoft.Office.Graphics;

public class ParamReflection(float blurRadius, float reflectionAngleDegrees, float reflectionDistance, Point2D transformScale, Point2D transformSkew, Alignment align, float startPos, float startOpacity, float endPos, float endOpacity, float fadeAngleDegrees)
{
	public float Radius = blurRadius;

	public float Angle = reflectionAngleDegrees;

	public float Distance = reflectionDistance;

	public Point2D Scale = transformScale;

	public Point2D Skew = transformSkew;

	public Alignment Alignment = align;

	public float StartPosition = startPos;

	public float StartAlpha = startOpacity;

	public float EndPosition = endPos;

	public float EndAlpha = endOpacity;

	public float FadeAngle = fadeAngleDegrees;

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(ParamReflection a, ParamReflection b)
	{
		if ((double)a.blurRadius != (double)b.blurRadius)
		{
			return false;
		}
		if ((double)a.reflectionAngleDegrees != (double)b.reflectionAngleDegrees)
		{
			return false;
		}
		if ((double)a.reflectionDistance != (double)b.reflectionDistance)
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
		if ((double)a.startPos != (double)b.startPos)
		{
			return false;
		}
		if ((double)a.startOpacity != (double)b.startOpacity)
		{
			return false;
		}
		if ((double)a.endPos != (double)b.endPos)
		{
			return false;
		}
		if ((double)a.endOpacity != (double)b.endOpacity)
		{
			return false;
		}
		if ((double)a.fadeAngleDegrees != (double)b.fadeAngleDegrees)
		{
			return false;
		}
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(ParamReflection a, ParamReflection b)
	{
		return !(a == b);
	}

	internal unsafe static GEL.ParamReflection* GetInternal(GEL.ParamReflection* P_0, ParamReflection paramReflection)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector vector);
		*(double*)(&vector) = paramReflection.transformSkew.X;
		System.Runtime.CompilerServices.Unsafe.As<Vector, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector, 8)) = paramReflection.transformSkew.Y;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector vector2);
		*(double*)(&vector2) = paramReflection.transformScale.X;
		System.Runtime.CompilerServices.Unsafe.As<Vector, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector2, 8)) = paramReflection.transformScale.Y;
		*(double*)P_0 = paramReflection.blurRadius;
		*(double*)((ulong)(nint)P_0 + 8uL) = paramReflection.reflectionAngleDegrees;
		*(double*)((ulong)(nint)P_0 + 16uL) = paramReflection.reflectionDistance;
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlock((long)(nint)P_0 + 24L, ref vector2, 16);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlock((long)(nint)P_0 + 40L, ref vector, 16);
		*(sbyte*)((ulong)(nint)P_0 + 56uL) = (sbyte)paramReflection.align;
		*(double*)((ulong)(nint)P_0 + 64uL) = paramReflection.startPos;
		*(double*)((ulong)(nint)P_0 + 72uL) = paramReflection.startOpacity;
		*(double*)((ulong)(nint)P_0 + 80uL) = paramReflection.endPos;
		*(double*)((ulong)(nint)P_0 + 88uL) = paramReflection.endOpacity;
		*(double*)((ulong)(nint)P_0 + 96uL) = paramReflection.fadeAngleDegrees;
		*(sbyte*)((ulong)(nint)P_0 + 104uL) = 1;
		return P_0;
	}

	internal unsafe static ParamReflection MakeExternal(GEL.ParamReflection* paramReflection)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D transformSkew);
		transformSkew.X = (float)(*(double*)((ulong)(nint)paramReflection + 40uL));
		transformSkew.Y = (float)(*(double*)((ulong)(nint)paramReflection + 48uL));
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D transformScale);
		transformScale.X = (float)(*(double*)((ulong)(nint)paramReflection + 24uL));
		transformScale.Y = (float)(*(double*)((ulong)(nint)paramReflection + 32uL));
		return new ParamReflection((float)(*(double*)paramReflection), (float)(*(double*)((ulong)(nint)paramReflection + 8uL)), (float)(*(double*)((ulong)(nint)paramReflection + 16uL)), transformScale, transformSkew, (Alignment)(*(byte*)((ulong)(nint)paramReflection + 56uL)), (float)(*(double*)((ulong)(nint)paramReflection + 64uL)), (float)(*(double*)((ulong)(nint)paramReflection + 72uL)), (float)(*(double*)((ulong)(nint)paramReflection + 80uL)), (float)(*(double*)((ulong)(nint)paramReflection + 88uL)), (float)(*(double*)((ulong)(nint)paramReflection + 96uL)));
	}
}
