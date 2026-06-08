using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;
using Ofc;

namespace Microsoft.Office.Graphics;

public class FigureStyle : IDisposable
{
	public unsafe TCntPtr_003CGfx_003A_003AIFigureStyle_003E* m_ppFigureStyle;

	public unsafe virtual bool OutlineWidthAbsolute
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppFigureStyle = *(long*)m_ppFigureStyle;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppFigureStyle + 232)))((nint)ppFigureStyle) != 0;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			//IL_0019: Expected I, but got I8
			//IL_0019: Expected I, but got I8
			long ppFigureStyle = *(long*)m_ppFigureStyle;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte, void>)(*(ulong*)(*(long*)ppFigureStyle + 224)))((nint)ppFigureStyle, value ? ((byte)1) : ((byte)0));
		}
	}

	public unsafe virtual ShapeBuilder TextureLayer
	{
		get
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppFigureStyle = *(long*)m_ppFigureStyle;
			IShapeBuilder* ptr = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IShapeBuilder*>)(*(ulong*)(*(long*)ppFigureStyle + 216)))((nint)ppFigureStyle);
			if (ptr != null)
			{
				return ShapeBuilder.MakeExternal(ptr);
			}
			return null;
		}
		set
		{
			//IL_003d: Expected I, but got I8
			//IL_003d: Expected I, but got I8
			//IL_003d: Expected I, but got I8
			//IL_0021: Expected I, but got I8
			//IL_0021: Expected I, but got I8
			if (value != null)
			{
				long ppFigureStyle = *(long*)m_ppFigureStyle;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IShapeBuilder*, void>)(*(ulong*)(*(long*)ppFigureStyle + 208)))((nint)ppFigureStyle, value.GetInternal());
			}
			else
			{
				long ppFigureStyle2 = *(long*)m_ppFigureStyle;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IShapeBuilder*, void>)(*(ulong*)(*(long*)ppFigureStyle2 + 208)))((nint)ppFigureStyle2, null);
			}
		}
	}

	public unsafe virtual double OpacityModulator
	{
		set
		{
			//IL_0019: Expected I, but got I8
			//IL_0019: Expected I, but got I8
			long ppFigureStyle = *(long*)m_ppFigureStyle;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, double, void>)(*(ulong*)(*(long*)ppFigureStyle + 200)))((nint)ppFigureStyle, value);
		}
	}

	public unsafe virtual bool HasOutline
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppFigureStyle = *(long*)m_ppFigureStyle;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppFigureStyle + 168)))((nint)ppFigureStyle) != 0;
		}
	}

	public unsafe virtual bool HasFill
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppFigureStyle = *(long*)m_ppFigureStyle;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppFigureStyle + 88)))((nint)ppFigureStyle) != 0;
		}
	}

	public unsafe FigureStyle(FigureStyle figure)
	{
		//IL_0033: Expected I, but got I8
		//IL_0033: Expected I, but got I8
		//IL_0034: Expected I8, but got I
		//IL_003f: Expected I, but got I8
		//IL_0059: Expected I8, but got I
		//IL_0055: Expected I, but got I8
		//IL_0055: Expected I, but got I8
		//IL_007e: Expected I, but got I8
		//IL_007e: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppFigureStyle = (TCntPtr_003CGfx_003A_003AIFigureStyle_003E*)ptr;
		long ppFigureStyle = *(long*)figure.m_ppFigureStyle;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIFigureStyle_003E tCntPtr_003CGfx_003A_003AIFigureStyle_003E);
		long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TCntPtr_003CGfx_003A_003AIFigureStyle_003E*, TCntPtr_003CGfx_003A_003AIFigureStyle_003E*>)(*(ulong*)(*(long*)ppFigureStyle + 16)))((nint)ppFigureStyle, &tCntPtr_003CGfx_003A_003AIFigureStyle_003E);
		try
		{
			TCntPtr_003CGfx_003A_003AIFigureStyle_003E* ppFigureStyle2 = m_ppFigureStyle;
			IFigureStyle* ptr2 = (IFigureStyle*)(*(ulong*)num);
			*(long*)num = 0L;
			ulong num2 = *(ulong*)ppFigureStyle2;
			if (num2 != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num2 + 8)))((nint)num2);
			}
			*(long*)ppFigureStyle2 = (nint)ptr2;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIFigureStyle_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIFigureStyle_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIFigureStyle_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CGfx_003A_003AIFigureStyle_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIFigureStyle_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIFigureStyle_003E)));
		}
	}

	public unsafe FigureStyle(float width, Color color)
	{
		//IL_0036: Expected I, but got I8
		//IL_0050: Expected I8, but got I
		//IL_004c: Expected I, but got I8
		//IL_004c: Expected I, but got I8
		//IL_0075: Expected I, but got I8
		//IL_0075: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppFigureStyle = (TCntPtr_003CGfx_003A_003AIFigureStyle_003E*)ptr;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIFigureStyle_003E tCntPtr_003CGfx_003A_003AIFigureStyle_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color2);
		TCntPtr_003CGfx_003A_003AIFigureStyle_003E* ptr2 = global::_003CModule_003E.Gfx_002EIFigureStyle_002ECreate(&tCntPtr_003CGfx_003A_003AIFigureStyle_003E, width, color.GetInternal(&color2));
		try
		{
			TCntPtr_003CGfx_003A_003AIFigureStyle_003E* ppFigureStyle = m_ppFigureStyle;
			IFigureStyle* ptr3 = (IFigureStyle*)(*(ulong*)ptr2);
			*(long*)ptr2 = 0L;
			ulong num = *(ulong*)ppFigureStyle;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			*(long*)ppFigureStyle = (nint)ptr3;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIFigureStyle_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIFigureStyle_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIFigureStyle_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CGfx_003A_003AIFigureStyle_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIFigureStyle_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIFigureStyle_003E)));
		}
	}

	public unsafe FigureStyle(Color color)
	{
		//IL_0035: Expected I, but got I8
		//IL_004f: Expected I8, but got I
		//IL_004b: Expected I, but got I8
		//IL_004b: Expected I, but got I8
		//IL_0074: Expected I, but got I8
		//IL_0074: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppFigureStyle = (TCntPtr_003CGfx_003A_003AIFigureStyle_003E*)ptr;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIFigureStyle_003E tCntPtr_003CGfx_003A_003AIFigureStyle_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color2);
		TCntPtr_003CGfx_003A_003AIFigureStyle_003E* ptr2 = global::_003CModule_003E.Gfx_002EIFigureStyle_002ECreate(&tCntPtr_003CGfx_003A_003AIFigureStyle_003E, color.GetInternal(&color2));
		try
		{
			TCntPtr_003CGfx_003A_003AIFigureStyle_003E* ppFigureStyle = m_ppFigureStyle;
			IFigureStyle* ptr3 = (IFigureStyle*)(*(ulong*)ptr2);
			*(long*)ptr2 = 0L;
			ulong num = *(ulong*)ppFigureStyle;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			*(long*)ppFigureStyle = (nint)ptr3;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIFigureStyle_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIFigureStyle_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIFigureStyle_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CGfx_003A_003AIFigureStyle_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIFigureStyle_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIFigureStyle_003E)));
		}
	}

	public unsafe FigureStyle()
	{
		//IL_002c: Expected I, but got I8
		//IL_0046: Expected I8, but got I
		//IL_0042: Expected I, but got I8
		//IL_0042: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppFigureStyle = (TCntPtr_003CGfx_003A_003AIFigureStyle_003E*)ptr;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIFigureStyle_003E tCntPtr_003CGfx_003A_003AIFigureStyle_003E);
		TCntPtr_003CGfx_003A_003AIFigureStyle_003E* ptr2 = global::_003CModule_003E.Gfx_002EIFigureStyle_002ECreate(&tCntPtr_003CGfx_003A_003AIFigureStyle_003E);
		try
		{
			TCntPtr_003CGfx_003A_003AIFigureStyle_003E* ppFigureStyle = m_ppFigureStyle;
			IFigureStyle* ptr3 = (IFigureStyle*)(*(ulong*)ptr2);
			*(long*)ptr2 = 0L;
			ulong num = *(ulong*)ppFigureStyle;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			*(long*)ppFigureStyle = (nint)ptr3;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIFigureStyle_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIFigureStyle_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIFigureStyle_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CGfx_003A_003AIFigureStyle_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIFigureStyle_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIFigureStyle_003E)));
		}
	}

	private void _007EFigureStyle()
	{
		_0021FigureStyle();
	}

	private unsafe void _0021FigureStyle()
	{
		//IL_002c: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		TCntPtr_003CGfx_003A_003AIFigureStyle_003E* ppFigureStyle = m_ppFigureStyle;
		if (ppFigureStyle != null)
		{
			TCntPtr_003CGfx_003A_003AIFigureStyle_003E* ptr = ppFigureStyle;
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			global::_003CModule_003E.delete(ptr);
		}
		m_ppFigureStyle = null;
	}

	public unsafe void SetSolidFill(Color color)
	{
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		long ppFigureStyle = *(long*)m_ppFigureStyle;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color2);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Color*, byte>)(*(ulong*)(*(long*)ppFigureStyle + 24)))((nint)ppFigureStyle, color.GetInternal(&color2));
	}

	public unsafe void SetLinearGradientFill(IList<Color> colors, IList<float> positions, float angle, [MarshalAs(UnmanagedType.U1)] bool isStretched)
	{
		//IL_002c: Expected I, but got I8
		//IL_002c: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003CGEL_003A_003AGradientStop_003E tArray_003CGEL_003A_003AGradientStop_003E);
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003AGradientStop_003E));
		try
		{
			ConvStopList(&tArray_003CGEL_003A_003AGradientStop_003E, colors, positions);
			long ppFigureStyle = *(long*)m_ppFigureStyle;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TArray_003CGEL_003A_003AGradientStop_003E*, double, byte, byte>)(*(ulong*)(*(long*)ppFigureStyle + 32)))((nint)ppFigureStyle, &tArray_003CGEL_003A_003AGradientStop_003E, angle, isStretched ? ((byte)1) : ((byte)0));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003CGEL_003A_003AGradientStop_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003CGEL_003A_003AGradientStop_003E_002E_007Bdtor_007D), &tArray_003CGEL_003A_003AGradientStop_003E);
			throw;
		}
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003AGradientStop_003E));
	}

	public unsafe void SetRadialGradientFill(IList<Color> colors, IList<float> positions, Rect fillToRect, [MarshalAs(UnmanagedType.U1)] bool isStretched)
	{
		//IL_0033: Expected I, but got I8
		//IL_0033: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003CGEL_003A_003AGradientStop_003E tArray_003CGEL_003A_003AGradientStop_003E);
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003AGradientStop_003E));
		try
		{
			ConvStopList(&tArray_003CGEL_003A_003AGradientStop_003E, colors, positions);
			long ppFigureStyle = *(long*)m_ppFigureStyle;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TArray_003CGEL_003A_003AGradientStop_003E*, GEL.Rect*, byte, byte>)(*(ulong*)(*(long*)ppFigureStyle + 40)))((nint)ppFigureStyle, &tArray_003CGEL_003A_003AGradientStop_003E, fillToRect.GetInternal(&rect), isStretched ? ((byte)1) : ((byte)0));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003CGEL_003A_003AGradientStop_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003CGEL_003A_003AGradientStop_003E_002E_007Bdtor_007D), &tArray_003CGEL_003A_003AGradientStop_003E);
			throw;
		}
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003AGradientStop_003E));
	}

	public unsafe void SetRectangularGradientFill(IList<Color> colors, IList<float> positions, Rect fillToRect)
	{
		//IL_0031: Expected I, but got I8
		//IL_0031: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003CGEL_003A_003AGradientStop_003E tArray_003CGEL_003A_003AGradientStop_003E);
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003AGradientStop_003E));
		try
		{
			ConvStopList(&tArray_003CGEL_003A_003AGradientStop_003E, colors, positions);
			long ppFigureStyle = *(long*)m_ppFigureStyle;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TArray_003CGEL_003A_003AGradientStop_003E*, GEL.Rect*, byte>)(*(ulong*)(*(long*)ppFigureStyle + 48)))((nint)ppFigureStyle, &tArray_003CGEL_003A_003AGradientStop_003E, fillToRect.GetInternal(&rect));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003CGEL_003A_003AGradientStop_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003CGEL_003A_003AGradientStop_003E_002E_007Bdtor_007D), &tArray_003CGEL_003A_003AGradientStop_003E);
			throw;
		}
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003AGradientStop_003E));
	}

	public unsafe void SetPathGradientFill(IList<Color> colors, IList<float> positions, Rect fillToRect)
	{
		//IL_0031: Expected I, but got I8
		//IL_0031: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003CGEL_003A_003AGradientStop_003E tArray_003CGEL_003A_003AGradientStop_003E);
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003AGradientStop_003E));
		try
		{
			ConvStopList(&tArray_003CGEL_003A_003AGradientStop_003E, colors, positions);
			long ppFigureStyle = *(long*)m_ppFigureStyle;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TArray_003CGEL_003A_003AGradientStop_003E*, GEL.Rect*, byte>)(*(ulong*)(*(long*)ppFigureStyle + 56)))((nint)ppFigureStyle, &tArray_003CGEL_003A_003AGradientStop_003E, fillToRect.GetInternal(&rect));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003CGEL_003A_003AGradientStop_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003CGEL_003A_003AGradientStop_003E_002E_007Bdtor_007D), &tArray_003CGEL_003A_003AGradientStop_003E);
			throw;
		}
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003AGradientStop_003E));
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool SetImageFill(Image image, FigureImageOptions options)
	{
		//IL_0029: Expected I, but got I8
		//IL_0029: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		uint num = 0u;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.FigureImageOptions figureImageOptions);
		Gfx.FigureImageOptions* ptr = options.GetInternal(&figureImageOptions);
		bool result;
		try
		{
			long ppFigureStyle = *(long*)m_ppFigureStyle;
			result = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IImage*, Gfx.FigureImageOptions*, byte>)(*(ulong*)(*(long*)ppFigureStyle + 64)))((nint)ppFigureStyle, image.GetInternal(), ptr) != 0;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<Gfx.FigureImageOptions*, void>)(&global::_003CModule_003E.Gfx_002EFigureImageOptions_002E_007Bdtor_007D), &figureImageOptions);
			throw;
		}
		if (System.Runtime.CompilerServices.Unsafe.As<Gfx.FigureImageOptions, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref figureImageOptions, 64)) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)System.Runtime.CompilerServices.Unsafe.As<Gfx.FigureImageOptions, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref figureImageOptions, 64)) + 8)))((nint)System.Runtime.CompilerServices.Unsafe.As<Gfx.FigureImageOptions, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref figureImageOptions, 64)));
		}
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool SetPatternFill(PatternInfo patternInfo)
	{
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		long ppFigureStyle = *(long*)m_ppFigureStyle;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.PatternInfo patternInfo2);
		return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.PatternInfo*, byte>)(*(ulong*)(*(long*)ppFigureStyle + 72)))((nint)ppFigureStyle, patternInfo.GetInternal(&patternInfo2)) != 0;
	}

	public unsafe void SetNoFill()
	{
		//IL_0013: Expected I, but got I8
		//IL_0013: Expected I, but got I8
		long ppFigureStyle = *(long*)m_ppFigureStyle;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppFigureStyle + 80)))((nint)ppFigureStyle);
	}

	public unsafe void SetSolidOutline(LineStyle lineStyle, Color color)
	{
		//IL_0024: Expected I, but got I8
		//IL_0024: Expected I, but got I8
		long ppFigureStyle = *(long*)m_ppFigureStyle;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color2);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPen*, GEL.Color*, byte>)(*(ulong*)(*(long*)ppFigureStyle + 104)))((nint)ppFigureStyle, lineStyle.GetInternal(), color.GetInternal(&color2));
	}

	public unsafe void SetLinearGradientOutline(LineStyle lineStyle, IList<Color> colors, IList<float> positions, float angle, [MarshalAs(UnmanagedType.U1)] bool isStretched)
	{
		//IL_0033: Expected I, but got I8
		//IL_0033: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003CGEL_003A_003AGradientStop_003E tArray_003CGEL_003A_003AGradientStop_003E);
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003AGradientStop_003E));
		try
		{
			ConvStopList(&tArray_003CGEL_003A_003AGradientStop_003E, colors, positions);
			long ppFigureStyle = *(long*)m_ppFigureStyle;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPen*, TArray_003CGEL_003A_003AGradientStop_003E*, double, byte, byte>)(*(ulong*)(*(long*)ppFigureStyle + 112)))((nint)ppFigureStyle, lineStyle.GetInternal(), &tArray_003CGEL_003A_003AGradientStop_003E, angle, isStretched ? ((byte)1) : ((byte)0));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003CGEL_003A_003AGradientStop_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003CGEL_003A_003AGradientStop_003E_002E_007Bdtor_007D), &tArray_003CGEL_003A_003AGradientStop_003E);
			throw;
		}
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003AGradientStop_003E));
	}

	public unsafe void SetRadialGradientOutline(LineStyle lineStyle, IList<Color> colors, IList<float> positions, Rect fillToRect, [MarshalAs(UnmanagedType.U1)] bool isStretched)
	{
		//IL_0039: Expected I, but got I8
		//IL_0039: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003CGEL_003A_003AGradientStop_003E tArray_003CGEL_003A_003AGradientStop_003E);
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003AGradientStop_003E));
		try
		{
			ConvStopList(&tArray_003CGEL_003A_003AGradientStop_003E, colors, positions);
			long ppFigureStyle = *(long*)m_ppFigureStyle;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPen*, TArray_003CGEL_003A_003AGradientStop_003E*, GEL.Rect*, byte, byte>)(*(ulong*)(*(long*)ppFigureStyle + 120)))((nint)ppFigureStyle, lineStyle.GetInternal(), &tArray_003CGEL_003A_003AGradientStop_003E, fillToRect.GetInternal(&rect), isStretched ? ((byte)1) : ((byte)0));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003CGEL_003A_003AGradientStop_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003CGEL_003A_003AGradientStop_003E_002E_007Bdtor_007D), &tArray_003CGEL_003A_003AGradientStop_003E);
			throw;
		}
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003AGradientStop_003E));
	}

	public unsafe void SetRectangularGradientOutline(LineStyle lineStyle, IList<Color> colors, IList<float> positions, Rect fillToRect)
	{
		//IL_003a: Expected I, but got I8
		//IL_003a: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003CGEL_003A_003AGradientStop_003E tArray_003CGEL_003A_003AGradientStop_003E);
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003AGradientStop_003E));
		try
		{
			ConvStopList(&tArray_003CGEL_003A_003AGradientStop_003E, colors, positions);
			long ppFigureStyle = *(long*)m_ppFigureStyle;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPen*, TArray_003CGEL_003A_003AGradientStop_003E*, GEL.Rect*, byte>)(*(ulong*)(*(long*)ppFigureStyle + 128)))((nint)ppFigureStyle, lineStyle.GetInternal(), &tArray_003CGEL_003A_003AGradientStop_003E, fillToRect.GetInternal(&rect));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003CGEL_003A_003AGradientStop_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003CGEL_003A_003AGradientStop_003E_002E_007Bdtor_007D), &tArray_003CGEL_003A_003AGradientStop_003E);
			throw;
		}
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003AGradientStop_003E));
	}

	public unsafe void SetPathGradientOutline(LineStyle lineStyle, IList<Color> colors, IList<float> positions, Rect fillToRect)
	{
		//IL_003a: Expected I, but got I8
		//IL_003a: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003CGEL_003A_003AGradientStop_003E tArray_003CGEL_003A_003AGradientStop_003E);
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003AGradientStop_003E));
		try
		{
			ConvStopList(&tArray_003CGEL_003A_003AGradientStop_003E, colors, positions);
			long ppFigureStyle = *(long*)m_ppFigureStyle;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPen*, TArray_003CGEL_003A_003AGradientStop_003E*, GEL.Rect*, byte>)(*(ulong*)(*(long*)ppFigureStyle + 136)))((nint)ppFigureStyle, lineStyle.GetInternal(), &tArray_003CGEL_003A_003AGradientStop_003E, fillToRect.GetInternal(&rect));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003CGEL_003A_003AGradientStop_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003CGEL_003A_003AGradientStop_003E_002E_007Bdtor_007D), &tArray_003CGEL_003A_003AGradientStop_003E);
			throw;
		}
		global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&tArray_003CGEL_003A_003AGradientStop_003E));
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool SetImageOutline(LineStyle lineStyle, Image image, FigureImageOptions options)
	{
		//IL_0032: Expected I, but got I8
		//IL_0032: Expected I, but got I8
		//IL_0061: Expected I, but got I8
		//IL_0061: Expected I, but got I8
		uint num = 0u;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.FigureImageOptions figureImageOptions);
		Gfx.FigureImageOptions* ptr = options.GetInternal(&figureImageOptions);
		bool result;
		try
		{
			long ppFigureStyle = *(long*)m_ppFigureStyle;
			result = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPen*, IImage*, Gfx.FigureImageOptions*, byte>)(*(ulong*)(*(long*)ppFigureStyle + 144)))((nint)ppFigureStyle, lineStyle.GetInternal(), image.GetInternal(), ptr) != 0;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<Gfx.FigureImageOptions*, void>)(&global::_003CModule_003E.Gfx_002EFigureImageOptions_002E_007Bdtor_007D), &figureImageOptions);
			throw;
		}
		if (System.Runtime.CompilerServices.Unsafe.As<Gfx.FigureImageOptions, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref figureImageOptions, 64)) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)System.Runtime.CompilerServices.Unsafe.As<Gfx.FigureImageOptions, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref figureImageOptions, 64)) + 8)))((nint)System.Runtime.CompilerServices.Unsafe.As<Gfx.FigureImageOptions, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref figureImageOptions, 64)));
		}
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool SetPatternOutline(LineStyle lineStyle, PatternInfo patternInfo)
	{
		//IL_0027: Expected I, but got I8
		//IL_0027: Expected I, but got I8
		long ppFigureStyle = *(long*)m_ppFigureStyle;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.PatternInfo patternInfo2);
		return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPen*, GEL.PatternInfo*, byte>)(*(ulong*)(*(long*)ppFigureStyle + 152)))((nint)ppFigureStyle, lineStyle.GetInternal(), patternInfo.GetInternal(&patternInfo2)) != 0;
	}

	public unsafe void SetNoOutline()
	{
		//IL_0016: Expected I, but got I8
		//IL_0016: Expected I, but got I8
		long ppFigureStyle = *(long*)m_ppFigureStyle;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppFigureStyle + 160)))((nint)ppFigureStyle);
	}

	public unsafe void SetFillColorTransform(ColorTransform colorTransform)
	{
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		long ppFigureStyle = *(long*)m_ppFigureStyle;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IColorTransform*, void>)(*(ulong*)(*(long*)ppFigureStyle + 184)))((nint)ppFigureStyle, colorTransform.GetInternal());
	}

	public unsafe void SetOutlineColorTransform(ColorTransform colorTransform)
	{
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		long ppFigureStyle = *(long*)m_ppFigureStyle;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IColorTransform*, void>)(*(ulong*)(*(long*)ppFigureStyle + 192)))((nint)ppFigureStyle, colorTransform.GetInternal());
	}

	internal unsafe IFigureStyle* GetInternal()
	{
		//IL_0008: Expected I, but got I8
		return (IFigureStyle*)(*(ulong*)m_ppFigureStyle);
	}

	internal unsafe static FigureStyle MakeExternal(IFigureStyle* gfxFigureStyle)
	{
		FigureStyle figureStyle = new FigureStyle();
		global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIFigureStyle_003E_002E_003D(figureStyle.m_ppFigureStyle, gfxFigureStyle);
		return figureStyle;
	}

	private unsafe static void ConvStopList(TArray_003CGEL_003A_003AGradientStop_003E* outStopList, IList<Color> colors, IList<float> positions)
	{
		if (colors.Count != positions.Count)
		{
			return;
		}
		int num = 0;
		if (0 < colors.Count)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GradientStop gradientStop);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color);
			do
			{
				global::_003CModule_003E.GEL_002EColor_002E_007Bctor_007D((GEL.Color*)(&gradientStop), 0u);
				System.Runtime.CompilerServices.Unsafe.As<GradientStop, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref gradientStop, 16)) = 0f;
				GEL.Color* ptr = colors[num].GetInternal(&color);
				// IL cpblk instruction
				System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref gradientStop, ptr, 16);
				System.Runtime.CompilerServices.Unsafe.As<GradientStop, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref gradientStop, 16)) = positions[num];
				global::_003CModule_003E.Ofc_002ETArray_003CGEL_003A_003AGradientStop_003E_002EAdd_003Cstruct_0020GEL_003A_003AGradientStop_003E(outStopList, &gradientStop);
				num++;
			}
			while (num < colors.Count);
		}
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021FigureStyle();
			return;
		}
		try
		{
			_0021FigureStyle();
		}
		finally
		{
			base.Finalize();
		}
	}

	public virtual sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}

	~FigureStyle()
	{
		Dispose(A_0: false);
	}
}
