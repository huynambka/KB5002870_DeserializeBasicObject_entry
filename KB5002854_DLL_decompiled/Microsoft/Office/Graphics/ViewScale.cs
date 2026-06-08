using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;
using Math;
using Ofc;

namespace Microsoft.Office.Graphics;

public class ViewScale : IDisposable
{
	private static ViewScale s_defaultInchViewScale;

	private unsafe TCntPtr_003CGfx_003A_003AIViewScale_003E* m_ppViewScale;

	public unsafe virtual Point2D TargetDPI
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppViewScale = *(long*)m_ppViewScale;
			return Point2D.MakeExternal(*((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TConvertibleDPI2_003Cfloat_003E*>)(*(ulong*)(*(long*)ppViewScale + 32)))((nint)ppViewScale));
		}
	}

	public unsafe virtual Point2D ZoomFactor
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppViewScale = *(long*)m_ppViewScale;
			return Point2D.MakeExternal(*((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TScaling2_003Cdouble_003E*>)(*(ulong*)(*(long*)ppViewScale + 24)))((nint)ppViewScale));
		}
	}

	public unsafe virtual float ViewToDocumentInch
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppViewScale = *(long*)m_ppViewScale;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, float>)(*(ulong*)(*(long*)ppViewScale + 16)))((nint)ppViewScale);
		}
	}

	public unsafe ViewScale(float viewToDocumentInch, Point2D documentZoom, Point2D targetDPI)
	{
		//IL_0077: Expected I, but got I8
		//IL_0091: Expected I8, but got I
		//IL_008d: Expected I, but got I8
		//IL_008d: Expected I, but got I8
		//IL_00c5: Expected I, but got I8
		//IL_00c5: Expected I, but got I8
		uint num = 0u;
		base._002Ector();
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppViewScale = (TCntPtr_003CGfx_003A_003AIViewScale_003E*)ptr;
		double num2 = documentZoom.Y;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector vector);
		*(double*)(&vector) = documentZoom.X;
		System.Runtime.CompilerServices.Unsafe.As<Vector, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector, 8)) = num2;
		double num3 = targetDPI.Y;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector vector2);
		*(double*)(&vector2) = targetDPI.X;
		System.Runtime.CompilerServices.Unsafe.As<Vector, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector2, 8)) = num3;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIViewScale_003E tCntPtr_003CGfx_003A_003AIViewScale_003E);
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TConvertibleDPI2_003Cfloat_003E tConvertibleDPI2_003Cfloat_003E);
			TCntPtr_003CGfx_003A_003AIViewScale_003E* ptr2 = global::_003CModule_003E.Gfx_002EIViewScale_002ECreate(&tCntPtr_003CGfx_003A_003AIViewScale_003E, viewToDocumentInch, (TScaling2_003Cdouble_003E*)(&vector), global::_003CModule_003E.Gfx_002EToConvertibleDPI2F(&tConvertibleDPI2_003Cfloat_003E, &vector2));
			num = 1u;
			TCntPtr_003CGfx_003A_003AIViewScale_003E* ppViewScale = m_ppViewScale;
			IViewScale* ptr3 = (IViewScale*)(*(ulong*)ptr2);
			*(long*)ptr2 = 0L;
			ulong num4 = *(ulong*)ppViewScale;
			if (num4 != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num4 + 8)))((nint)num4);
			}
			*(long*)ppViewScale = (nint)ptr3;
			num = 0u;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIViewScale_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIViewScale_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIViewScale_003E);
			}
			throw;
		}
		if (*(long*)(&tCntPtr_003CGfx_003A_003AIViewScale_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIViewScale_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIViewScale_003E)));
		}
	}

	private unsafe ViewScale()
	{
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppViewScale = (TCntPtr_003CGfx_003A_003AIViewScale_003E*)ptr;
	}

	private void _007EViewScale()
	{
		_0021ViewScale();
	}

	private unsafe void _0021ViewScale()
	{
		//IL_002c: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		TCntPtr_003CGfx_003A_003AIViewScale_003E* ppViewScale = m_ppViewScale;
		if (ppViewScale != null)
		{
			TCntPtr_003CGfx_003A_003AIViewScale_003E* ptr = ppViewScale;
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			global::_003CModule_003E.delete(ptr);
			m_ppViewScale = null;
		}
	}

	internal unsafe static IViewScale* GetDefaultInchViewScale()
	{
		//IL_000c: Expected I, but got I8
		return (IViewScale*)(*(ulong*)s_defaultInchViewScale.m_ppViewScale);
	}

	internal unsafe static IViewScale* GetInternal(ViewScale viewScale)
	{
		//IL_0008: Expected I, but got I8
		return (IViewScale*)(*(ulong*)viewScale.m_ppViewScale);
	}

	internal unsafe static ViewScale MakeExternal(IViewScale* gfxViewScale)
	{
		ViewScale viewScale = new ViewScale();
		global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIViewScale_003E_002E_003D(viewScale.m_ppViewScale, gfxViewScale);
		return viewScale;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021ViewScale();
			return;
		}
		try
		{
			_0021ViewScale();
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

	~ViewScale()
	{
		Dispose(A_0: false);
	}

	static ViewScale()
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D targetDPI);
		targetDPI.X = 96f;
		targetDPI.Y = 96f;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D documentZoom);
		documentZoom.X = 1f;
		documentZoom.Y = 1f;
		s_defaultInchViewScale = new ViewScale(1f, documentZoom, targetDPI);
	}
}
