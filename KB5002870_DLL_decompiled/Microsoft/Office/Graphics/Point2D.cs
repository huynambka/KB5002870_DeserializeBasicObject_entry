using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;
using Math;

namespace Microsoft.Office.Graphics;

public struct Point2D
{
	public float X;

	public float Y;

	public Point2D Normalized
	{
		get
		{
			float y = Y;
			float x = X;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D point2D);
			point2D.X = x;
			point2D.Y = y;
			Point2D result = point2D;
			result.Normalize();
			return result;
		}
	}

	public float Length
	{
		get
		{
			double num = Y;
			double num2 = X;
			return global::_003CModule_003E.sqrtf((float)(num2 * num2 + num * num));
		}
	}

	public Point2D(float x, float y)
	{
		X = x;
		Y = y;
	}

	public static Point2D operator +(Point2D a, Point2D b)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D result);
		result.X = (float)((double)a.X + (double)b.X);
		result.Y = (float)((double)a.Y + (double)b.Y);
		return result;
	}

	public static Point2D operator -(Point2D a)
	{
		float y = 0f - a.Y;
		float x = 0f - a.X;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D result);
		result.X = x;
		result.Y = y;
		return result;
	}

	public static Point2D operator -(Point2D a, Point2D b)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D result);
		result.X = (float)((double)a.X - (double)b.X);
		result.Y = (float)((double)a.Y - (double)b.Y);
		return result;
	}

	public static Point2D operator *(Point2D a, float scale)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D result);
		result.X = (float)((double)a.X * (double)scale);
		result.Y = (float)((double)a.Y * (double)scale);
		return result;
	}

	public static Point2D operator *(Point2D a, Point2D b)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D result);
		result.X = (float)((double)a.X * (double)b.X);
		result.Y = (float)((double)a.Y * (double)b.Y);
		return result;
	}

	public static Point2D operator /(Point2D a, float scale)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D result);
		result.X = (float)((double)a.X / (double)scale);
		result.Y = (float)((double)a.Y / (double)scale);
		return result;
	}

	public static Point2D operator /(Point2D a, Point2D b)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D result);
		result.X = (float)((double)a.X / (double)b.X);
		result.Y = (float)((double)a.Y / (double)b.Y);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(Point2D a, Point2D b)
	{
		int num = ((global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(a.X, b.X) && global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(a.Y, b.Y)) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(Point2D a, Point2D b)
	{
		return !(a == b);
	}

	public void Normalize()
	{
		double num = X;
		X = (float)(num / (double)Length);
		double num2 = Y;
		Y = (float)(num2 / (double)Length);
	}

	public float DotProduct(Point2D v)
	{
		return (float)((double)Y * (double)v.Y + (double)X * (double)v.X);
	}

	internal unsafe Point* GetInternal(Point* P_0)
	{
		*(double*)P_0 = X;
		*(double*)((ulong)(nint)P_0 + 8uL) = Y;
		return P_0;
	}

	internal unsafe Vector* GetInternalVector(Vector* P_0)
	{
		*(double*)P_0 = X;
		*(double*)((ulong)(nint)P_0 + 8uL) = Y;
		return P_0;
	}

	internal unsafe TVector2_003CMath_003A_003ATUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E_0020_003E* GetInternalPixelsPerInch2F(TVector2_003CMath_003A_003ATUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E_0020_003E* P_0)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E obj);
		*(float*)(&obj) = Y;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E obj2);
		*(float*)(&obj2) = X;
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(P_0, ref obj2, 4);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned((long)(nint)P_0 + 4L, ref obj, 4);
		return P_0;
	}

	internal unsafe static Point2D MakeExternal(TConvertibleDPI2_003Cfloat_003E dpi)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D result);
		result.X = *(float*)(&dpi);
		result.Y = (float)(double)System.Runtime.CompilerServices.Unsafe.As<TConvertibleDPI2_003Cfloat_003E, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref dpi, 4));
		return result;
	}

	internal unsafe static Point2D MakeExternal(TScaling2_003Cdouble_003E s)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D result);
		result.X = (float)(*(double*)(&s));
		result.Y = (float)System.Runtime.CompilerServices.Unsafe.As<TScaling2_003Cdouble_003E, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref s, 8));
		return result;
	}

	internal unsafe static Point2D MakeExternal(Vector v)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D result);
		result.X = (float)(*(double*)(&v));
		result.Y = (float)System.Runtime.CompilerServices.Unsafe.As<Vector, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref v, 8));
		return result;
	}

	internal unsafe static Point2D MakeExternal(Point p)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D result);
		result.X = (float)(*(double*)(&p));
		result.Y = (float)System.Runtime.CompilerServices.Unsafe.As<Point, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref p, 8));
		return result;
	}
}
