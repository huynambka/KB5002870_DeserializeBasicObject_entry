using System;
using System.Runtime.CompilerServices;
using GEL;
using Gfx;
using Ofc;

namespace Microsoft.Office.Graphics;

public class FigureShapeBuilder : ShapeBuilder
{
	public unsafe virtual FigureBevel Bevel
	{
		set
		{
			//IL_0020: Expected I, but got I8
			//IL_0020: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.FigureBevel figureBevel);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Gfx.FigureBevel*, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 496)))((nint)ppShapeBuilder, value.GetInternal(&figureBevel));
		}
	}

	public unsafe virtual FigureContour Contour
	{
		set
		{
			//IL_0020: Expected I, but got I8
			//IL_0020: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.FigureContour figureContour);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Gfx.FigureContour*, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 480)))((nint)ppShapeBuilder, value.GetInternal(&figureContour));
		}
	}

	public unsafe virtual FigureMaterial Material
	{
		set
		{
			//IL_0021: Expected I, but got I8
			//IL_0021: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.FigureMaterial figureMaterial);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Gfx.FigureMaterial*, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 464)))((nint)ppShapeBuilder, value.GetInternal(&figureMaterial));
		}
	}

	public unsafe virtual int FillSpaceLevel
	{
		set
		{
			//IL_0019: Expected I, but got I8
			//IL_0019: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 456)))((nint)ppShapeBuilder, value);
		}
	}

	public unsafe virtual Rect FillBoundsOverride
	{
		set
		{
			//IL_0021: Expected I, but got I8
			//IL_0021: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Rect*, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 448)))((nint)ppShapeBuilder, value.GetInternal(&rect));
		}
	}

	public unsafe virtual FigureStyle Style
	{
		set
		{
			//IL_001e: Expected I, but got I8
			//IL_001e: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IFigureStyle*, void>)(*(ulong*)(*(long*)ppShapeBuilder + 432)))((nint)ppShapeBuilder, value.GetInternal());
		}
	}

	public unsafe virtual FigurePrimitive FigurePrimitive
	{
		get
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppShapeBuilder = *(long*)m_ppShapeBuilder;
			return FigurePrimitive.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IFigurePrimitive*>)(*(ulong*)(*(long*)ppShapeBuilder + 416)))((nint)ppShapeBuilder));
		}
	}

	public unsafe FigureShapeBuilder(Path path, FigureStyle style, EffectParams @params)
	{
		//IL_000f: Expected I, but got I8
		//IL_0030: Expected I, but got I8
		//IL_004a: Expected I8, but got I
		//IL_0046: Expected I, but got I8
		//IL_0046: Expected I, but got I8
		//IL_008c: Expected I, but got I8
		//IL_008c: Expected I, but got I8
		//IL_006f: Expected I, but got I8
		//IL_006f: Expected I, but got I8
		try
		{
			IFigureStyle* ptr = (IFigureStyle*)(*(ulong*)style.m_ppFigureStyle);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E);
			TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E* ptr2 = global::_003CModule_003E.Gfx_002EIFigureShapeBuilder_002ECreate(&tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E, path.GetInternal(), ptr, EffectParams.GetInternal(@params));
			try
			{
				TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* ppShapeBuilder = m_ppShapeBuilder;
				IFigureShapeBuilder* ptr3 = (IFigureShapeBuilder*)(*(ulong*)ptr2);
				*(long*)ptr2 = 0L;
				ulong num = *(ulong*)ppShapeBuilder;
				if (num != 0L)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
				}
				*(long*)ppShapeBuilder = (nint)ptr3;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E)));
			}
			long ppShapeBuilder2 = *(long*)m_ppShapeBuilder;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IViewScale*, void>)(*(ulong*)(*(long*)ppShapeBuilder2 + 216)))((nint)ppShapeBuilder2, ViewScale.GetDefaultInchViewScale());
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(A_0: true);
			throw;
		}
	}

	public unsafe FigureShapeBuilder(Path path, FigureStyle style)
	{
		//IL_000f: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		//IL_002c: Expected I, but got I8
		//IL_0046: Expected I8, but got I
		//IL_0042: Expected I, but got I8
		//IL_0042: Expected I, but got I8
		//IL_0088: Expected I, but got I8
		//IL_0088: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		try
		{
			IFigureStyle* ptr = (IFigureStyle*)(*(ulong*)style.m_ppFigureStyle);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E);
			TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E* ptr2 = global::_003CModule_003E.Gfx_002EIFigureShapeBuilder_002ECreate(&tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E, path.GetInternal(), ptr, null);
			try
			{
				TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* ppShapeBuilder = m_ppShapeBuilder;
				IFigureShapeBuilder* ptr3 = (IFigureShapeBuilder*)(*(ulong*)ptr2);
				*(long*)ptr2 = 0L;
				ulong num = *(ulong*)ppShapeBuilder;
				if (num != 0L)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
				}
				*(long*)ppShapeBuilder = (nint)ptr3;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E)));
			}
			long ppShapeBuilder2 = *(long*)m_ppShapeBuilder;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IViewScale*, void>)(*(ulong*)(*(long*)ppShapeBuilder2 + 216)))((nint)ppShapeBuilder2, ViewScale.GetDefaultInchViewScale());
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(A_0: true);
			throw;
		}
	}

	public unsafe FigureShapeBuilder(FigurePrimitive figurePrimitive, FigureStyle style, EffectParams @params)
	{
		//IL_000f: Expected I, but got I8
		//IL_0030: Expected I, but got I8
		//IL_004a: Expected I8, but got I
		//IL_0046: Expected I, but got I8
		//IL_0046: Expected I, but got I8
		//IL_008c: Expected I, but got I8
		//IL_008c: Expected I, but got I8
		//IL_006f: Expected I, but got I8
		//IL_006f: Expected I, but got I8
		try
		{
			IFigureStyle* ptr = (IFigureStyle*)(*(ulong*)style.m_ppFigureStyle);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E);
			TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E* ptr2 = global::_003CModule_003E.Gfx_002EIFigureShapeBuilder_002ECreate(&tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E, figurePrimitive.GetInternal(), ptr, EffectParams.GetInternal(@params));
			try
			{
				TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* ppShapeBuilder = m_ppShapeBuilder;
				IFigureShapeBuilder* ptr3 = (IFigureShapeBuilder*)(*(ulong*)ptr2);
				*(long*)ptr2 = 0L;
				ulong num = *(ulong*)ppShapeBuilder;
				if (num != 0L)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
				}
				*(long*)ppShapeBuilder = (nint)ptr3;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E)));
			}
			long ppShapeBuilder2 = *(long*)m_ppShapeBuilder;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IViewScale*, void>)(*(ulong*)(*(long*)ppShapeBuilder2 + 216)))((nint)ppShapeBuilder2, ViewScale.GetDefaultInchViewScale());
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(A_0: true);
			throw;
		}
	}

	public unsafe FigureShapeBuilder(FigurePrimitive figurePrimitive, FigureStyle style)
	{
		//IL_000f: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		//IL_002c: Expected I, but got I8
		//IL_0046: Expected I8, but got I
		//IL_0042: Expected I, but got I8
		//IL_0042: Expected I, but got I8
		//IL_0088: Expected I, but got I8
		//IL_0088: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		try
		{
			IFigureStyle* ptr = (IFigureStyle*)(*(ulong*)style.m_ppFigureStyle);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E);
			TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E* ptr2 = global::_003CModule_003E.Gfx_002EIFigureShapeBuilder_002ECreate(&tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E, figurePrimitive.GetInternal(), ptr, null);
			try
			{
				TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* ppShapeBuilder = m_ppShapeBuilder;
				IFigureShapeBuilder* ptr3 = (IFigureShapeBuilder*)(*(ulong*)ptr2);
				*(long*)ptr2 = 0L;
				ulong num = *(ulong*)ppShapeBuilder;
				if (num != 0L)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
				}
				*(long*)ppShapeBuilder = (nint)ptr3;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E)));
			}
			long ppShapeBuilder2 = *(long*)m_ppShapeBuilder;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IViewScale*, void>)(*(ulong*)(*(long*)ppShapeBuilder2 + 216)))((nint)ppShapeBuilder2, ViewScale.GetDefaultInchViewScale());
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(A_0: true);
			throw;
		}
	}

	private FigureShapeBuilder()
	{
	}

	public unsafe void Remove3DParams()
	{
		//IL_0016: Expected I, but got I8
		//IL_0016: Expected I, but got I8
		long ppShapeBuilder = *(long*)m_ppShapeBuilder;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppShapeBuilder + 512)))((nint)ppShapeBuilder);
	}

	internal static FigureShapeBuilder CreateEmptyPtr()
	{
		return new FigureShapeBuilder();
	}

	internal unsafe IFigureShapeBuilder* GetInternalAsFigure()
	{
		//IL_0008: Expected I, but got I8
		return (IFigureShapeBuilder*)(*(ulong*)m_ppShapeBuilder);
	}
}
