using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;

namespace Microsoft.Office.Graphics;

public class FigureContour(float radius, Color color)
{
	public float Radius;

	public Color Color;

	public virtual bool IsVisible
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			int num = ((Radius > 1E-06f && Color.A != 0) ? 1 : 0);
			return (byte)num != 0;
		}
	}

	public FigureContour()
	{
		Radius = 0f;
		ref Color color = ref Color;
		color = new Color(0, 0, 0, 255);
		base._002Ector();
	}

	public FigureContour(float radius, Color color)
	{
		Radius = radius;
		Color = color;
		base._002Ector();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(FigureContour a, FigureContour b)
	{
		int num = ((global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(a.Radius, b.Radius) && a.Color == b.Color) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(FigureContour a, FigureContour b)
	{
		return !(a == b);
	}

	internal unsafe Gfx.FigureContour* GetInternal(Gfx.FigureContour* P_0)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color);
		GEL.Color* ptr = Color.GetInternal(&color);
		*(float*)P_0 = Radius;
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned((long)(nint)P_0 + 4L, ptr, 16);
		return P_0;
	}

	internal unsafe static FigureContour MakeExternal(Gfx.FigureContour* figureContour)
	{
		GEL.Color color = *(GEL.Color*)((ulong)(nint)figureContour + 4uL);
		return new FigureContour(color: new Color(*(float*)(&color), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 4)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 8)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 12))), radius: *(float*)figureContour);
	}
}
