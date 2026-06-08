using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Gfx;

namespace Microsoft.Office.Graphics;

public struct FigureBevelCap
{
	public BevelStyle BevelStyle;

	public float Width;

	public float Height;

	public bool HasBevel
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			int num = ((BevelStyle != BevelStyle.BevelStyleNone && Width != 0f && Height != 0f) ? 1 : 0);
			return (byte)num != 0;
		}
	}

	public FigureBevelCap(BevelStyle style, float bevelWidth, float bevelHeight)
	{
		BevelStyle = style;
		Width = bevelWidth;
		Height = bevelHeight;
	}

	internal unsafe Gfx.FigureBevelCap* GetInternal(Gfx.FigureBevelCap* P_0)
	{
		float height = Height;
		float width = Width;
		*(sbyte*)P_0 = (sbyte)BevelStyle;
		*(float*)((ulong)(nint)P_0 + 4uL) = width;
		*(float*)((ulong)(nint)P_0 + 8uL) = height;
		return P_0;
	}

	internal unsafe static FigureBevelCap MakeExternal(Gfx.FigureBevelCap* figureBevelCap)
	{
		float height = *(float*)((ulong)(nint)figureBevelCap + 8uL);
		float width = *(float*)((ulong)(nint)figureBevelCap + 4uL);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out FigureBevelCap result);
		result.BevelStyle = (BevelStyle)(*(byte*)figureBevelCap);
		result.Width = width;
		result.Height = height;
		return result;
	}
}
