using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Gfx;

namespace Microsoft.Office.Graphics;

public struct Point3D
{
	public float X;

	public float Y;

	public float Z;

	public Point3D Normalized
	{
		get
		{
			float z = Z;
			float y = Y;
			float x = X;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point3D point3D);
			point3D.X = x;
			point3D.Y = y;
			point3D.Z = z;
			Point3D result = point3D;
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
			double num3 = Z;
			return global::_003CModule_003E.sqrtf((float)(num2 * num2 + num * num + num3 * num3));
		}
	}

	public Point3D(Point2D xy, float z)
	{
		X = xy.X;
		Y = xy.Y;
		Z = z;
	}

	public Point3D(float x, float y, float z)
	{
		X = x;
		Y = y;
		Z = z;
	}

	public static Point3D operator +(Point3D a, Point3D b)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point3D result);
		result.X = (float)((double)a.X + (double)b.X);
		result.Y = (float)((double)a.Y + (double)b.Y);
		result.Z = (float)((double)a.Z + (double)b.Z);
		return result;
	}

	public static Point3D operator -(Point3D a)
	{
		float z = 0f - a.Z;
		float y = 0f - a.Y;
		float x = 0f - a.X;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point3D result);
		result.X = x;
		result.Y = y;
		result.Z = z;
		return result;
	}

	public static Point3D operator -(Point3D a, Point3D b)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point3D result);
		result.X = (float)((double)a.X - (double)b.X);
		result.Y = (float)((double)a.Y - (double)b.Y);
		result.Z = (float)((double)a.Z - (double)b.Z);
		return result;
	}

	public static Point3D operator *(Point3D a, float scale)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point3D result);
		result.X = (float)((double)a.X * (double)scale);
		result.Y = (float)((double)a.Y * (double)scale);
		result.Z = (float)((double)a.Z * (double)scale);
		return result;
	}

	public static Point3D operator *(Point3D a, Point3D b)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point3D result);
		result.X = (float)((double)a.X * (double)b.X);
		result.Y = (float)((double)a.Y * (double)b.Y);
		result.Z = (float)((double)a.Z * (double)b.Z);
		return result;
	}

	public static Point3D operator /(Point3D a, float scale)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point3D result);
		result.X = (float)((double)a.X / (double)scale);
		result.Y = (float)((double)a.Y / (double)scale);
		result.Z = (float)((double)a.Z / (double)scale);
		return result;
	}

	public static Point3D operator /(Point3D a, Point3D b)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point3D result);
		result.X = (float)((double)a.X / (double)b.X);
		result.Y = (float)((double)a.Y / (double)b.Y);
		result.Z = (float)((double)a.Z / (double)b.Z);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(Point3D a, Point3D b)
	{
		int num = ((global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(a.X, b.X) && global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(a.Y, b.Y) && global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(a.Z, b.Z)) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(Point3D a, Point3D b)
	{
		return !(a == b);
	}

	public void Normalize()
	{
		double num = X;
		X = (float)(num / (double)Length);
		double num2 = Y;
		Y = (float)(num2 / (double)Length);
		double num3 = Z;
		Z = (float)(num3 / (double)Length);
	}

	public float DotProduct(Point3D v)
	{
		return (float)((double)Y * (double)v.Y + (double)X * (double)v.X + (double)Z * (double)v.Z);
	}

	public Point3D CrossProduct(Point3D v)
	{
		float y = Y;
		float z = v.Z;
		float z2 = Z;
		double num = (double)v.Y * (double)z2;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point3D result);
		result.X = (float)((double)z * (double)y - num);
		float x = v.X;
		result.Y = (float)((double)x * (double)z2 - (double)X * (double)z);
		result.Z = (float)(num - (double)x * (double)y);
		return result;
	}

	internal unsafe Gfx.Point3D* GetInternal(Gfx.Point3D* P_0)
	{
		float z = Z;
		float y = Y;
		*(float*)P_0 = X;
		*(float*)((ulong)(nint)P_0 + 4uL) = y;
		*(float*)((ulong)(nint)P_0 + 8uL) = z;
		return P_0;
	}

	internal unsafe Vector3D* GetInternalVector(Vector3D* P_0)
	{
		float z = Z;
		float y = Y;
		*(float*)P_0 = X;
		*(float*)((ulong)(nint)P_0 + 4uL) = y;
		*(float*)((ulong)(nint)P_0 + 8uL) = z;
		return P_0;
	}

	internal unsafe static Point3D MakeExternal(Vector3D* v)
	{
		float z = *(float*)((ulong)(nint)v + 8uL);
		float y = *(float*)((ulong)(nint)v + 4uL);
		float x = *(float*)v;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point3D result);
		result.X = x;
		result.Y = y;
		result.Z = z;
		return result;
	}

	internal unsafe static Point3D MakeExternal(Gfx.Point3D* p)
	{
		float z = *(float*)((ulong)(nint)p + 8uL);
		float y = *(float*)((ulong)(nint)p + 4uL);
		float x = *(float*)p;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point3D result);
		result.X = x;
		result.Y = y;
		result.Z = z;
		return result;
	}
}
