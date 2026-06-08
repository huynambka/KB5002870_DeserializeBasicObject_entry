using System;
using System.Runtime.InteropServices;
using GEL;

namespace Microsoft.Office.Graphics;

public class Matrix9A
{
	private static Matrix9A identity = new Matrix9A(1f, 0f, 0f, 1f, 0f, 0f);

	public float[,] m;

	public float M21
	{
		get
		{
			return m[2, 1];
		}
		set
		{
			m[2, 1] = value;
		}
	}

	public float M20
	{
		get
		{
			return m[2, 0];
		}
		set
		{
			m[2, 0] = value;
		}
	}

	public float M11
	{
		get
		{
			return m[1, 1];
		}
		set
		{
			m[1, 1] = value;
		}
	}

	public float M10
	{
		get
		{
			return m[1, 0];
		}
		set
		{
			m[1, 0] = value;
		}
	}

	public float M01
	{
		get
		{
			return m[0, 1];
		}
		set
		{
			m[0, 1] = value;
		}
	}

	public float M00
	{
		get
		{
			return m[0, 0];
		}
		set
		{
			m[0, 0] = value;
		}
	}

	public Matrix9A Inverse
	{
		get
		{
			float determinant = Determinant;
			if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(determinant, 0f))
			{
				return identity;
			}
			float num = m[0, 0];
			float num2 = m[2, 1];
			float num3 = m[0, 1];
			float num4 = m[2, 0];
			float num5 = m[1, 0];
			float num6 = m[2, 1];
			float num7 = m[1, 1];
			float num8 = m[2, 0];
			float num9 = m[0, 0];
			float num10 = m[1, 0];
			float num11 = m[0, 1];
			float num12 = m[1, 1];
			return new Matrix9A((float)((double)num12 / (double)determinant), (float)((double)(0f - num11) / (double)determinant), (float)((double)(0f - num10) / (double)determinant), (float)((double)num9 / (double)determinant), (float)(((double)num6 * (double)num5 - (double)num8 * (double)num7) / (double)determinant), (float)(0.0 - ((double)num * (double)num2 - (double)num3 * (double)num4) / (double)determinant));
		}
	}

	public float Determinant
	{
		get
		{
			float num = m[0, 0];
			float num2 = m[1, 1];
			float num3 = m[1, 0];
			return (float)((double)num2 * (double)num - (double)m[0, 1] * (double)num3);
		}
	}

	public static Matrix9A Identity()
	{
		return identity;
	}

	public static Matrix9A Scaling(float all)
	{
		return new Matrix9A(all, 0f, 0f, all, 0f, 0f);
	}

	public static Matrix9A Scaling(float x, float y)
	{
		return new Matrix9A(x, 0f, 0f, y, 0f, 0f);
	}

	public static Matrix9A Translation(Point2D pt)
	{
		float y = pt.Y;
		float x = pt.X;
		return new Matrix9A(1f, 0f, 0f, 1f, x, y);
	}

	public static Matrix9A Translation(float x, float y)
	{
		return new Matrix9A(1f, 0f, 0f, 1f, x, y);
	}

	public static Matrix9A Skew(float xs, float ys)
	{
		return new Matrix9A(1f, ys, xs, 1f, 0f, 0f);
	}

	public static Matrix9A Rotation(float angle)
	{
		float num = global::_003CModule_003E.cosf(angle);
		float num2 = global::_003CModule_003E.sinf(angle);
		return new Matrix9A(num, num2, 0f - num2, num, 0f, 0f);
	}

	public static Matrix9A RotationAboutPoint(float angle, Point2D pt)
	{
		return Translation(-pt) * Rotation(angle) * Translation(pt);
	}

	public static Matrix9A ReflectAboutPoint([MarshalAs(UnmanagedType.U1)] bool fReflectX, [MarshalAs(UnmanagedType.U1)] bool fReflectY, Point2D pt)
	{
		float _ = ((!fReflectY) ? 1f : (-1f));
		float _2 = ((!fReflectX) ? 1f : (-1f));
		Point2D pt2 = -pt;
		Matrix9A matrix9A = new Matrix9A(_2, 0f, 0f, _, 0f, 0f);
		return Translation(pt2) * matrix9A * Translation(pt);
	}

	public Matrix9A(Matrix9A a)
	{
		m = new float[3, 2];
		float num = a.m[0, 0];
		m[0, 0] = num;
		float num2 = a.m[0, 1];
		m[0, 1] = num2;
		float num3 = a.m[1, 0];
		m[1, 0] = num3;
		float num4 = a.m[1, 1];
		m[1, 1] = num4;
		float num5 = a.m[2, 0];
		m[2, 0] = num5;
		float num6 = a.m[2, 1];
		m[2, 1] = num6;
	}

	public Matrix9A(float __00, float __01, float __10, float __11, float __20, float __21)
	{
		(m = new float[3, 2])[0, 0] = __00;
		m[0, 1] = __01;
		m[1, 0] = __10;
		m[1, 1] = __11;
		m[2, 0] = __20;
		m[2, 1] = __21;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(Matrix9A a, Matrix9A b)
	{
		float right = b.m[0, 0];
		float left = a.m[0, 0];
		int num;
		if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left, right))
		{
			float right2 = b.m[0, 1];
			float left2 = a.m[0, 1];
			if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left2, right2))
			{
				float right3 = b.m[1, 0];
				float left3 = a.m[1, 0];
				if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left3, right3))
				{
					float right4 = b.m[1, 1];
					float left4 = a.m[1, 1];
					if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left4, right4))
					{
						float right5 = b.m[2, 0];
						float left5 = a.m[2, 0];
						if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left5, right5))
						{
							float right6 = b.m[2, 1];
							float left6 = a.m[2, 1];
							if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left6, right6))
							{
								num = 1;
								goto IL_00ff;
							}
						}
					}
				}
			}
		}
		num = 0;
		goto IL_00ff;
		IL_00ff:
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(Matrix9A a, Matrix9A b)
	{
		return !(a == b);
	}

	public static Matrix9A operator *(Matrix9A a, Matrix9A b)
	{
		float num = a.m[2, 0];
		float num2 = b.m[0, 1];
		float num3 = a.m[2, 1];
		float num4 = b.m[1, 1];
		float num5 = b.m[2, 1];
		float num6 = a.m[2, 0];
		float num7 = b.m[0, 0];
		float num8 = a.m[2, 1];
		float num9 = b.m[1, 0];
		float num10 = b.m[2, 0];
		float num11 = a.m[1, 0];
		float num12 = b.m[0, 1];
		float num13 = a.m[1, 1];
		float num14 = b.m[1, 1];
		float num15 = a.m[1, 0];
		float num16 = b.m[0, 0];
		float num17 = a.m[1, 1];
		float num18 = b.m[1, 0];
		float num19 = a.m[0, 0];
		float num20 = b.m[0, 1];
		float num21 = a.m[0, 1];
		float num22 = b.m[1, 1];
		float num23 = a.m[0, 0];
		float num24 = b.m[0, 0];
		float num25 = a.m[0, 1];
		float num26 = b.m[1, 0];
		return new Matrix9A((float)((double)num26 * (double)num25 + (double)num24 * (double)num23), (float)((double)num22 * (double)num21 + (double)num20 * (double)num19), (float)((double)num18 * (double)num17 + (double)num16 * (double)num15), (float)((double)num14 * (double)num13 + (double)num12 * (double)num11), (float)((double)num9 * (double)num8 + (double)num7 * (double)num6 + (double)num10), (float)((double)num4 * (double)num3 + (double)num2 * (double)num + (double)num5));
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool HasAffineOffset()
	{
		float left = m[2, 0];
		int num;
		if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left, 0f))
		{
			float left2 = m[2, 1];
			if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left2, 0f))
			{
				num = 0;
				goto IL_003c;
			}
		}
		num = 1;
		goto IL_003c;
		IL_003c:
		return (byte)num != 0;
	}

	public ValueType GetAffineOffset()
	{
		ValueType valueType = default(Point2D);
		float y = m[2, 1];
		float x = m[2, 0];
		ref Point2D reference = ref (Point2D)valueType;
		reference.X = x;
		reference.Y = y;
		return valueType;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool HasLinearTransform()
	{
		float left = m[0, 0];
		int num;
		if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left, 1f))
		{
			float left2 = m[1, 1];
			if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left2, 1f))
			{
				float left3 = m[1, 0];
				if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left3, 0f))
				{
					float left4 = m[0, 1];
					if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left4, 0f))
					{
						num = 0;
						goto IL_0074;
					}
				}
			}
		}
		num = 1;
		goto IL_0074;
		IL_0074:
		return (byte)num != 0;
	}

	public Matrix9A GetLinearTransform()
	{
		float _ = m[1, 1];
		float _2 = m[1, 0];
		float _3 = m[0, 1];
		float _4 = m[0, 0];
		return new Matrix9A(_4, _3, _2, _, 0f, 0f);
	}

	internal unsafe GEL.Matrix9A* GetInternal(GEL.Matrix9A* P_0)
	{
		float num = m[2, 1];
		float num2 = m[2, 0];
		float num3 = m[1, 1];
		float num4 = m[1, 0];
		float num5 = m[0, 1];
		*(double*)P_0 = m[0, 0];
		*(double*)((ulong)(nint)P_0 + 8uL) = num5;
		*(double*)((ulong)(nint)P_0 + 16uL) = num4;
		*(double*)((ulong)(nint)P_0 + 24uL) = num3;
		*(double*)((ulong)(nint)P_0 + 32uL) = num2;
		*(double*)((ulong)(nint)P_0 + 40uL) = num;
		return P_0;
	}

	internal unsafe static Matrix9A MakeExternal(GEL.Matrix9A* gelMatix)
	{
		return new Matrix9A((float)(*(double*)gelMatix), (float)(*(double*)((ulong)(nint)gelMatix + 8uL)), (float)(*(double*)((ulong)(nint)gelMatix + 16uL)), (float)(*(double*)((ulong)(nint)gelMatix + 24uL)), (float)(*(double*)((ulong)(nint)gelMatix + 32uL)), (float)(*(double*)((ulong)(nint)gelMatix + 40uL)));
	}
}
