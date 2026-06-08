using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GEL;

namespace Microsoft.Office.Graphics;

public struct Color
{
	public byte R;

	public byte G;

	public byte B;

	public byte A;

	public Color(float r, float g, float b, float a)
	{
		R = (byte)((uint)((double)r * 255.0) & 0xFF);
		G = (byte)((uint)((double)g * 255.0) & 0xFF);
		B = (byte)((uint)((double)b * 255.0) & 0xFF);
		A = (byte)((uint)((double)a * 255.0) & 0xFF);
	}

	public Color(int r, int g, int b, int a)
	{
		R = (byte)r;
		G = (byte)g;
		B = (byte)b;
		A = (byte)a;
	}

	public Color(byte r, byte g, byte b, float a)
	{
		R = r;
		G = g;
		B = b;
		A = (byte)((uint)((double)a * 255.0) & 0xFF);
	}

	public Color(byte r, byte g, byte b, byte a)
	{
		R = r;
		G = g;
		B = b;
		A = a;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(Color a, Color b)
	{
		int num = ((global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo((int)a.R, (int)b.R) && global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo((int)a.G, (int)b.G) && global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo((int)a.B, (int)b.B) && global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo((int)a.A, (int)b.A)) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(Color a, Color b)
	{
		return !(a == b);
	}

	internal unsafe GEL.Color* GetInternal(GEL.Color* P_0)
	{
		*(float*)P_0 = (float)((double)R / 255.0);
		*(float*)((ulong)(nint)P_0 + 4uL) = (float)((double)G / 255.0);
		*(float*)((ulong)(nint)P_0 + 8uL) = (float)((double)B / 255.0);
		*(float*)((ulong)(nint)P_0 + 12uL) = (float)((double)A / 255.0);
		return P_0;
	}

	internal unsafe static Color MakeExternal(GEL.Color c)
	{
		return new Color(*(float*)(&c), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref c, 4)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref c, 8)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref c, 12)));
	}
}
