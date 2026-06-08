using System.Runtime.CompilerServices;
using GEL;

namespace Microsoft.Office.Graphics;

public struct PatternInfo
{
	public PatternType Type;

	public Color Foreground;

	public Color Background;

	internal unsafe GEL.PatternInfo* GetInternal(GEL.PatternInfo* P_0)
	{
		global::_003CModule_003E.GEL_002EPatternInfo_002E_007Bctor_007D(P_0);
		*(sbyte*)P_0 = (sbyte)Type;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color);
		GEL.Color* ptr = Foreground.GetInternal(&color);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned((long)(nint)P_0 + 4L, ptr, 16);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color2);
		GEL.Color* ptr2 = Background.GetInternal(&color2);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned((long)(nint)P_0 + 20L, ptr2, 16);
		return P_0;
	}

	internal unsafe static PatternInfo MakeExternal(GEL.PatternInfo* gelPatternInfo)
	{
		PatternInfo result = new PatternInfo
		{
			Type = (PatternType)(*(byte*)gelPatternInfo)
		};
		GEL.Color color = *(GEL.Color*)((ulong)(nint)gelPatternInfo + 4uL);
		Color color2 = new Color(*(float*)(&color), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 4)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 8)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color, 12)));
		Color foreground = color2;
		result.Foreground = foreground;
		GEL.Color color3 = *(GEL.Color*)((ulong)(nint)gelPatternInfo + 20uL);
		Color color4 = new Color(*(float*)(&color3), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color3, 4)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color3, 8)), System.Runtime.CompilerServices.Unsafe.As<GEL.Color, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref color3, 12)));
		Color background = color4;
		result.Background = background;
		return result;
	}
}
