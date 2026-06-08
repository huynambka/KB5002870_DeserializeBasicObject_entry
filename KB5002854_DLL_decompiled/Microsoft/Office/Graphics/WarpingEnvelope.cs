using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;
using Ofc;

namespace Microsoft.Office.Graphics;

public class WarpingEnvelope : IDisposable
{
	private unsafe TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E* m_ppWarpingEnvelope;

	public unsafe virtual Rect SourceRect
	{
		get
		{
			//IL_0017: Expected I, but got I8
			//IL_0017: Expected I, but got I8
			long ppWarpingEnvelope = *(long*)m_ppWarpingEnvelope;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			return Rect.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Rect*, GEL.Rect*>)(*(ulong*)(*(long*)ppWarpingEnvelope + 16)))((nint)ppWarpingEnvelope, &rect));
		}
	}

	public unsafe WarpingEnvelope(Rect rcFrom, Path top, Path bottom, [MarshalAs(UnmanagedType.U1)] bool fVerticalLayout, [MarshalAs(UnmanagedType.U1)] bool fUniformVelocity)
	{
		//IL_0055: Expected I, but got I8
		//IL_006f: Expected I8, but got I
		//IL_006b: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		//IL_0094: Expected I, but got I8
		//IL_0094: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppWarpingEnvelope = (TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E*)ptr;
		IPath* ptr2 = top.GetInternal();
		IPath* ptr3 = bottom.GetInternal();
		if (ptr2 == null || ptr3 == null)
		{
			return;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
		TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E* ptr4 = global::_003CModule_003E.Gfx_002EIWarpingEnvelope_002ECreate(&tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E, rcFrom.GetInternal(&rect), ptr2, ptr3, fVerticalLayout, fUniformVelocity);
		try
		{
			TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E* ppWarpingEnvelope = m_ppWarpingEnvelope;
			IWarpingEnvelope* ptr5 = (IWarpingEnvelope*)(*(ulong*)ptr4);
			*(long*)ptr4 = 0L;
			ulong num = *(ulong*)ppWarpingEnvelope;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			*(long*)ppWarpingEnvelope = (nint)ptr5;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E)));
		}
	}

	public unsafe WarpingEnvelope(Rect rcFrom, Path top, Path bottom, [MarshalAs(UnmanagedType.U1)] bool fVerticalLayout)
	{
		//IL_0054: Expected I, but got I8
		//IL_006e: Expected I8, but got I
		//IL_006a: Expected I, but got I8
		//IL_006a: Expected I, but got I8
		//IL_0093: Expected I, but got I8
		//IL_0093: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppWarpingEnvelope = (TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E*)ptr;
		IPath* ptr2 = top.GetInternal();
		IPath* ptr3 = bottom.GetInternal();
		if (ptr2 == null || ptr3 == null)
		{
			return;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
		TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E* ptr4 = global::_003CModule_003E.Gfx_002EIWarpingEnvelope_002ECreate(&tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E, rcFrom.GetInternal(&rect), ptr2, ptr3, fVerticalLayout, true);
		try
		{
			TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E* ppWarpingEnvelope = m_ppWarpingEnvelope;
			IWarpingEnvelope* ptr5 = (IWarpingEnvelope*)(*(ulong*)ptr4);
			*(long*)ptr4 = 0L;
			ulong num = *(ulong*)ppWarpingEnvelope;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			*(long*)ppWarpingEnvelope = (nint)ptr5;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E)));
		}
	}

	public unsafe WarpingEnvelope(Rect rcFrom, Path top, Path bottom)
	{
		//IL_0053: Expected I, but got I8
		//IL_006d: Expected I8, but got I
		//IL_0069: Expected I, but got I8
		//IL_0069: Expected I, but got I8
		//IL_0092: Expected I, but got I8
		//IL_0092: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppWarpingEnvelope = (TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E*)ptr;
		IPath* ptr2 = top.GetInternal();
		IPath* ptr3 = bottom.GetInternal();
		if (ptr2 == null || ptr3 == null)
		{
			return;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
		TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E* ptr4 = global::_003CModule_003E.Gfx_002EIWarpingEnvelope_002ECreate(&tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E, rcFrom.GetInternal(&rect), ptr2, ptr3, false, true);
		try
		{
			TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E* ppWarpingEnvelope = m_ppWarpingEnvelope;
			IWarpingEnvelope* ptr5 = (IWarpingEnvelope*)(*(ulong*)ptr4);
			*(long*)ptr4 = 0L;
			ulong num = *(ulong*)ppWarpingEnvelope;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			*(long*)ppWarpingEnvelope = (nint)ptr5;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E)));
		}
	}

	private unsafe WarpingEnvelope()
	{
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppWarpingEnvelope = (TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E*)ptr;
	}

	private void _007EWarpingEnvelope()
	{
		_0021WarpingEnvelope();
	}

	private unsafe void _0021WarpingEnvelope()
	{
		//IL_002c: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E* ppWarpingEnvelope = m_ppWarpingEnvelope;
		if (ppWarpingEnvelope != null)
		{
			TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E* ptr = ppWarpingEnvelope;
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			global::_003CModule_003E.delete(ptr);
			m_ppWarpingEnvelope = null;
		}
	}

	public unsafe Point2D Warp(Point2D pt)
	{
		//IL_0020: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		long ppWarpingEnvelope = *(long*)m_ppWarpingEnvelope;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point2);
		return Point2D.MakeExternal(*((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Point*, Point*, Point*>)(*(ulong*)(*(long*)ppWarpingEnvelope + 24)))((nint)ppWarpingEnvelope, &point, pt.GetInternal(&point2)));
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool Warp(Path path)
	{
		//IL_0023: Expected I, but got I8
		//IL_0023: Expected I, but got I8
		if (path.GetInternal() != null)
		{
			long ppWarpingEnvelope = *(long*)m_ppWarpingEnvelope;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPath*, byte>)(*(ulong*)(*(long*)ppWarpingEnvelope + 32)))((nint)ppWarpingEnvelope, path.GetInternal()) != 0;
		}
		return false;
	}

	public unsafe Point2D UnWarp(Point2D pt)
	{
		//IL_0020: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		long ppWarpingEnvelope = *(long*)m_ppWarpingEnvelope;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point2);
		return Point2D.MakeExternal(*((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Point*, Point*, Point*>)(*(ulong*)(*(long*)ppWarpingEnvelope + 40)))((nint)ppWarpingEnvelope, &point, pt.GetInternal(&point2)));
	}

	internal unsafe IWarpingEnvelope* GetInternal()
	{
		//IL_0008: Expected I, but got I8
		return (IWarpingEnvelope*)(*(ulong*)m_ppWarpingEnvelope);
	}

	internal unsafe static WarpingEnvelope MakeExternal(IWarpingEnvelope* gfxWarpingEnvelope)
	{
		WarpingEnvelope warpingEnvelope = new WarpingEnvelope();
		global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E_002E_003D(warpingEnvelope.m_ppWarpingEnvelope, gfxWarpingEnvelope);
		return warpingEnvelope;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021WarpingEnvelope();
			return;
		}
		try
		{
			_0021WarpingEnvelope();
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

	~WarpingEnvelope()
	{
		Dispose(A_0: false);
	}
}
