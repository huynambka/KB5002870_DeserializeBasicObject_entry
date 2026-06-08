using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;
using GEL;
using Ofc;

namespace Microsoft.Office.Graphics;

public struct Rect
{
	public static Rect RectZero;

	public float Left;

	public float Top;

	public float Right;

	public float Bottom;

	public bool IsEmpty
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			int num = ((global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(Width, 0f) && global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(Height, 0f)) ? 1 : 0);
			return (byte)num != 0;
		}
	}

	public Point2D Center
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D result);
			result.X = (float)(((double)Right + (double)Left) * 0.5);
			result.Y = (float)(((double)Bottom + (double)Top) * 0.5);
			return result;
		}
	}

	public Point2D Size
	{
		get
		{
			float height = Height;
			float width = Width;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D result);
			result.X = width;
			result.Y = height;
			return result;
		}
	}

	public float Height => (float)((double)Bottom - (double)Top);

	public float Width => (float)((double)Right - (double)Left);

	public Rect(Point2D tl, Point2D br)
	{
		Top = (Left = tl.Y);
		Right = br.X;
		Bottom = br.Y;
	}

	public Rect(float left, float top, float right, float bottom)
	{
		Left = left;
		Top = top;
		Right = right;
		Bottom = bottom;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(Rect a, Rect b)
	{
		int num = ((global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(a.Left, b.Left) && global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(a.Top, b.Top) && global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(a.Right, b.Right) && global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(a.Bottom, b.Bottom)) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(Rect a, Rect b)
	{
		return !(a == b);
	}

	public static Rect operator +(Rect rect, Point2D offset)
	{
		float x = offset.X;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Rect result);
		result.Left = (float)((double)rect.Left + (double)x);
		float y = offset.Y;
		result.Top = (float)((double)rect.Top + (double)y);
		result.Right = (float)((double)rect.Right + (double)x);
		result.Bottom = (float)((double)rect.Bottom + (double)y);
		return result;
	}

	public static Rect operator -(Rect rect, Point2D offset)
	{
		float x = offset.X;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Rect result);
		result.Left = (float)((double)rect.Left - (double)x);
		float y = offset.Y;
		result.Top = (float)((double)rect.Top - (double)y);
		result.Right = (float)((double)rect.Right - (double)x);
		result.Bottom = (float)((double)rect.Bottom - (double)y);
		return result;
	}

	public static Rect operator *(Rect rect, float scale)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Rect result);
		result.Left = (float)((double)rect.Left * (double)scale);
		result.Top = (float)((double)rect.Top * (double)scale);
		result.Right = (float)((double)rect.Right * (double)scale);
		result.Bottom = (float)((double)rect.Bottom * (double)scale);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsContaining(Rect rect)
	{
		int num = (((double)Left <= (double)rect.Left && (double)Right >= (double)rect.Right && (double)Top <= (double)rect.Top && (double)Bottom >= (double)rect.Bottom) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsContaining(Point2D point)
	{
		float x = point.X;
		int num;
		if ((double)x >= (double)Left && (double)x <= (double)Right)
		{
			float y = point.Y;
			if ((double)y >= (double)Top && (double)y <= (double)Bottom)
			{
				num = 1;
				goto IL_0042;
			}
		}
		num = 0;
		goto IL_0042;
		IL_0042:
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsIntersecting(Rect rect)
	{
		int num = (((double)Left <= (double)rect.Right && (double)Right >= (double)rect.Left && (double)Top <= (double)rect.Bottom && (double)Bottom >= (double)rect.Top) ? 1 : 0);
		return (byte)num != 0;
	}

	public void SetUnionIfNotEmpty(Rect r)
	{
		if (!r.IsEmpty)
		{
			if (IsEmpty)
			{
				Left = r.Left;
				Right = r.Right;
				Top = r.Top;
				Bottom = r.Bottom;
			}
			else
			{
				SetUnion(r);
			}
		}
	}

	public void SetUnion(Rect r)
	{
		float left = Left;
		float left2 = r.Left;
		float left3 = ((!((double)left < (double)left2)) ? left2 : left);
		Left = left3;
		float right = Right;
		float right2 = r.Right;
		float right3 = ((!((double)right > (double)right2)) ? right2 : right);
		Right = right3;
		float top = Top;
		float top2 = r.Top;
		float top3 = ((!((double)top < (double)top2)) ? top2 : top);
		Top = top3;
		float bottom = Bottom;
		float bottom2 = r.Bottom;
		float bottom3 = ((!((double)bottom > (double)bottom2)) ? bottom2 : bottom);
		Bottom = bottom3;
	}

	public void SetIntersection(Rect r)
	{
		if (IsIntersecting(r))
		{
			float left = Left;
			float left2 = r.Left;
			float left3 = ((!((double)left > (double)left2)) ? left2 : left);
			Left = left3;
			float right = Right;
			float right2 = r.Right;
			float right3 = ((!((double)right < (double)right2)) ? right2 : right);
			Right = right3;
			float top = Top;
			float top2 = r.Top;
			float top3 = ((!((double)top > (double)top2)) ? top2 : top);
			Top = top3;
			float bottom = Bottom;
			float bottom2 = r.Bottom;
			float bottom3 = ((!((double)bottom < (double)bottom2)) ? bottom2 : bottom);
			Bottom = bottom3;
		}
		else
		{
			Left = RectZero.Left;
			Right = RectZero.Right;
			Top = RectZero.Top;
			Bottom = RectZero.Bottom;
		}
	}

	public void Outset(Point2D v)
	{
		float x = v.X;
		Left = (float)((double)Left - (double)x);
		Right = (float)((double)Right + (double)x);
		float y = v.Y;
		Top = (float)((double)Top - (double)y);
		Bottom = (float)((double)Bottom + (double)y);
	}

	public void Outset(float outset)
	{
		Left = (float)((double)Left - (double)outset);
		Right = (float)((double)Right + (double)outset);
		Top = (float)((double)Top - (double)outset);
		Bottom = (float)((double)Bottom + (double)outset);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool GetTransformedRect(GEL.Matrix9A* matrix, Point* pVertices, int cVertices)
	{
		if (pVertices != null && cVertices >= 4)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point);
			*(double*)(&point) = Left;
			System.Runtime.CompilerServices.Unsafe.As<Point, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point, 8)) = Top;
			Point point2 = point;
			Point* ptr = global::_003CModule_003E.GEL_002EPoint_002E_002A_003D(&point2, matrix);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point3);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock(ref point3, ptr, 16);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock(pVertices, ref point3, 16);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point4);
			*(double*)(&point4) = Left;
			System.Runtime.CompilerServices.Unsafe.As<Point, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point4, 8)) = Bottom;
			Point point5 = point4;
			Point* ptr2 = global::_003CModule_003E.GEL_002EPoint_002E_002A_003D(&point5, matrix);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point6);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock(ref point6, ptr2, 16);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock((long)(nint)pVertices + 16L, ref point6, 16);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point7);
			*(double*)(&point7) = Right;
			System.Runtime.CompilerServices.Unsafe.As<Point, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point7, 8)) = Bottom;
			Point point8 = point7;
			Point* ptr3 = global::_003CModule_003E.GEL_002EPoint_002E_002A_003D(&point8, matrix);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point9);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock(ref point9, ptr3, 16);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock((long)(nint)pVertices + 32L, ref point9, 16);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point10);
			*(double*)(&point10) = Right;
			System.Runtime.CompilerServices.Unsafe.As<Point, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point10, 8)) = Top;
			Point point11 = point10;
			Point* ptr4 = global::_003CModule_003E.GEL_002EPoint_002E_002A_003D(&point11, matrix);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point12);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock(ref point12, ptr4, 16);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock((long)(nint)pVertices + 48L, ref point12, 16);
			return true;
		}
		return false;
	}

	public unsafe Rect GetTransformedBounds(Matrix9A matrix)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Matrix9A matrix9A);
		GetTransformedBounds(&rect, matrix.GetInternal(&matrix9A));
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Rect result);
		result.Left = (float)(*(double*)(&rect));
		result.Top = (float)System.Runtime.CompilerServices.Unsafe.As<GEL.Rect, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref rect, 8));
		result.Right = (float)System.Runtime.CompilerServices.Unsafe.As<GEL.Rect, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref rect, 16));
		result.Bottom = (float)System.Runtime.CompilerServices.Unsafe.As<GEL.Rect, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref rect, 24));
		return result;
	}

	public unsafe GEL.Rect* GetTransformedBounds(GEL.Rect* P_0, GEL.Matrix9A* matrix)
	{
		*(double*)P_0 = 0.0;
		*(double*)((ulong)(nint)P_0 + 8uL) = 0.0;
		*(double*)((ulong)(nint)P_0 + 16uL) = 0.0;
		*(double*)((ulong)(nint)P_0 + 24uL) = 0.0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040 _0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040);
		*(double*)(&_0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040) = 0.0;
		System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040, 8)) = 0.0;
		System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040, 16)) = 0.0;
		System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040, 24)) = 0.0;
		System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040, 32)) = 0.0;
		System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040, 40)) = 0.0;
		System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040, 48)) = 0.0;
		System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040, 56)) = 0.0;
		GetTransformedRect(matrix, (Point*)(&_0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040), 4);
		if (!global::_003CModule_003E.GEL_002EGetBoundsOfVertices((Point*)(&_0024ArrayType_0024_0024_0024BY03UPoint_0040GEL_0040_0040), 4, P_0))
		{
			*(double*)P_0 = Left;
			*(double*)((ulong)(nint)P_0 + 8uL) = Top;
			*(double*)((ulong)(nint)P_0 + 16uL) = Right;
			*(double*)((ulong)(nint)P_0 + 24uL) = Bottom;
		}
		return P_0;
	}

	internal unsafe GEL.Rect* GetInternal(GEL.Rect* P_0)
	{
		*(double*)P_0 = Left;
		*(double*)((ulong)(nint)P_0 + 8uL) = Top;
		*(double*)((ulong)(nint)P_0 + 16uL) = Right;
		*(double*)((ulong)(nint)P_0 + 24uL) = Bottom;
		return P_0;
	}

	internal unsafe CRect* GetInternalAsCRect(CRect* P_0)
	{
		*(int*)P_0 = (int)(double)Left;
		*(int*)((ulong)(nint)P_0 + 4uL) = (int)(double)Top;
		*(int*)((ulong)(nint)P_0 + 8uL) = (int)(double)Right;
		*(int*)((ulong)(nint)P_0 + 12uL) = (int)(double)Bottom;
		return P_0;
	}

	internal unsafe static Rect MakeExternal(GEL.Rect* r)
	{
		double num = *(double*)r;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Rect result);
		result.Left = (float)num;
		double num2 = *(double*)((ulong)(nint)r + 8uL);
		result.Top = (float)num2;
		result.Right = (float)(*(double*)((ulong)(nint)r + 16uL) - num + num);
		result.Bottom = (float)(*(double*)((ulong)(nint)r + 24uL) - num2 + num2);
		return result;
	}

	static Rect()
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Rect rectZero);
		rectZero.Left = 0f;
		rectZero.Top = 0f;
		rectZero.Right = 0f;
		rectZero.Bottom = 0f;
		RectZero = rectZero;
	}
}
