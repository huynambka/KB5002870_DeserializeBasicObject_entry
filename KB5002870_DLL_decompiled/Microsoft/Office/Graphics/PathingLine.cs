using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;
using Ofc;

namespace Microsoft.Office.Graphics;

public class PathingLine : IDisposable
{
	private unsafe TCntPtr_003CGfx_003A_003AIPathingLine_003E* m_ppPathingLine;

	public static float DefaultPivot = 0.65f;

	public unsafe virtual Path Path
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppPathingLine = *(long*)m_ppPathingLine;
			return Path.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPath*>)(*(ulong*)(*(long*)ppPathingLine + 16)))((nint)ppPathingLine));
		}
	}

	public unsafe PathingLine(Rect rcFrom, Path path, [MarshalAs(UnmanagedType.U1)] bool fVerticalLayout, float alignment, float scale, float pivot)
	{
		//IL_004d: Expected I, but got I8
		//IL_0067: Expected I8, but got I
		//IL_0063: Expected I, but got I8
		//IL_0063: Expected I, but got I8
		//IL_008c: Expected I, but got I8
		//IL_008c: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppPathingLine = (TCntPtr_003CGfx_003A_003AIPathingLine_003E*)ptr;
		if (path.GetInternal() == null)
		{
			return;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIPathingLine_003E tCntPtr_003CGfx_003A_003AIPathingLine_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
		TCntPtr_003CGfx_003A_003AIPathingLine_003E* ptr2 = global::_003CModule_003E.Gfx_002EIPathingLine_002ECreate(&tCntPtr_003CGfx_003A_003AIPathingLine_003E, rcFrom.GetInternal(&rect), path.GetInternal(), fVerticalLayout, alignment, scale, pivot);
		try
		{
			TCntPtr_003CGfx_003A_003AIPathingLine_003E* ppPathingLine = m_ppPathingLine;
			IPathingLine* ptr3 = (IPathingLine*)(*(ulong*)ptr2);
			*(long*)ptr2 = 0L;
			ulong num = *(ulong*)ppPathingLine;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			*(long*)ppPathingLine = (nint)ptr3;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIPathingLine_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIPathingLine_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIPathingLine_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CGfx_003A_003AIPathingLine_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIPathingLine_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIPathingLine_003E)));
		}
	}

	private unsafe PathingLine()
	{
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppPathingLine = (TCntPtr_003CGfx_003A_003AIPathingLine_003E*)ptr;
	}

	private void _007EPathingLine()
	{
		_0021PathingLine();
	}

	private unsafe void _0021PathingLine()
	{
		//IL_002c: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		TCntPtr_003CGfx_003A_003AIPathingLine_003E* ppPathingLine = m_ppPathingLine;
		if (ppPathingLine != null)
		{
			TCntPtr_003CGfx_003A_003AIPathingLine_003E* ptr = ppPathingLine;
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			global::_003CModule_003E.delete(ptr);
			m_ppPathingLine = null;
		}
	}

	public unsafe float GetPathPosition(Rect chunkBounds)
	{
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		long ppPathingLine = *(long*)m_ppPathingLine;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
		return (float)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Rect*, double>)(*(ulong*)(*(long*)ppPathingLine + 24)))((nint)ppPathingLine, chunkBounds.GetInternal(&rect));
	}

	public unsafe Matrix9A GetTransform(Rect chunkBounds)
	{
		//IL_0020: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		long ppPathingLine = *(long*)m_ppPathingLine;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Matrix9A matrix9A);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
		return Matrix9A.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Matrix9A*, GEL.Rect*, GEL.Matrix9A*>)(*(ulong*)(*(long*)ppPathingLine + 32)))((nint)ppPathingLine, &matrix9A, chunkBounds.GetInternal(&rect)));
	}

	public unsafe WarpingEnvelope GetEquivalentWarpingEnvelope()
	{
		//IL_0017: Expected I, but got I8
		//IL_0017: Expected I, but got I8
		//IL_0018: Expected I8, but got I
		//IL_001f: Expected I, but got I8
		//IL_0045: Expected I, but got I8
		//IL_0045: Expected I, but got I8
		long ppPathingLine = *(long*)m_ppPathingLine;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E);
		long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E*, TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E*>)(*(ulong*)(*(long*)ppPathingLine + 40)))((nint)ppPathingLine, &tCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E);
		WarpingEnvelope result;
		try
		{
			result = WarpingEnvelope.MakeExternal((IWarpingEnvelope*)(*(ulong*)num));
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
		return result;
	}

	internal unsafe IPathingLine* GetInternal()
	{
		//IL_0008: Expected I, but got I8
		return (IPathingLine*)(*(ulong*)m_ppPathingLine);
	}

	internal unsafe static PathingLine MakeExternal(IPathingLine* gfxPathingLine)
	{
		PathingLine pathingLine = new PathingLine();
		global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIPathingLine_003E_002E_003D(pathingLine.m_ppPathingLine, gfxPathingLine);
		return pathingLine;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021PathingLine();
			return;
		}
		try
		{
			_0021PathingLine();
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

	~PathingLine()
	{
		Dispose(A_0: false);
	}
}
