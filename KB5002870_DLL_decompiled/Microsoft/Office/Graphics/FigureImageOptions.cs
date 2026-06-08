using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;

namespace Microsoft.Office.Graphics;

public struct FigureImageOptions
{
	public bool IsStretched;

	public Point2D Scale;

	public Alignment Alignment;

	public Point2D Offset;

	public WrapMode WrapMode;

	public float Opacity;

	public static FigureImageOptions GetDefault()
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D offsetValue);
		offsetValue.X = 0f;
		offsetValue.Y = 0f;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D scaleValue);
		scaleValue.X = 1f;
		scaleValue.Y = 1f;
		return new FigureImageOptions(isStretchedValue: true, scaleValue, Alignment.AlignTopLeft, offsetValue, WrapMode.WrapModeClamp, 1f);
	}

	public FigureImageOptions([MarshalAs(UnmanagedType.U1)] bool isStretchedValue, Point2D scaleValue, Alignment alignmentValue, Point2D offsetValue, WrapMode wrapModeValue, float opacityValue)
	{
		IsStretched = isStretchedValue;
		Scale = scaleValue;
		Alignment = alignmentValue;
		Offset = offsetValue;
		WrapMode = wrapModeValue;
		Opacity = opacityValue;
	}

	internal unsafe Gfx.FigureImageOptions* GetInternal(Gfx.FigureImageOptions* P_0)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num);
		try
		{
			num = 0u;
			global::_003CModule_003E.Gfx_002EFigureImageOptions_002E_007Bctor_007D(P_0);
			num = 1u;
			*(bool*)P_0 = IsStretched;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector vector);
			Vector* internalVector = Scale.GetInternalVector(&vector);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock((long)(nint)P_0 + 8L, internalVector, 16);
			*(sbyte*)((ulong)(nint)P_0 + 24uL) = (sbyte)Alignment;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point);
			Point* ptr = Offset.GetInternal(&point);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock((long)(nint)P_0 + 32L, ptr, 16);
			*(sbyte*)((ulong)(nint)P_0 + 48uL) = (sbyte)WrapMode;
			*(double*)((ulong)(nint)P_0 + 56uL) = Opacity;
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<Gfx.FigureImageOptions*, void>)(&global::_003CModule_003E.Gfx_002EFigureImageOptions_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}

	internal unsafe static FigureImageOptions MakeExternal(Gfx.FigureImageOptions* options)
	{
		FigureImageOptions result = new FigureImageOptions
		{
			IsStretched = *(bool*)options
		};
		Point2D scale = Point2D.MakeExternal(*(Vector*)((ulong)(nint)options + 8uL));
		result.Scale = scale;
		result.Alignment = (Alignment)(*(byte*)((ulong)(nint)options + 24uL));
		Point2D offset = Point2D.MakeExternal(*(Point*)((ulong)(nint)options + 32uL));
		result.Offset = offset;
		result.WrapMode = (WrapMode)(*(byte*)((ulong)(nint)options + 48uL));
		result.Opacity = (float)(*(double*)((ulong)(nint)options + 56uL));
		return result;
	}
}
