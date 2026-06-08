using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using GEL;
using Math;
using Ofc;

namespace Microsoft.Office.Graphics;

public class Path : IDisposable
{
	private unsafe TCntPtr_003CGEL_003A_003AIPath_003E* m_ppGelPath;

	public unsafe virtual PathFillMode FillMode
	{
		get
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppGelPath = *(long*)m_ppGelPath;
			return (PathFillMode)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.PathFillMode>)(*(ulong*)(*(long*)ppGelPath + 272)))((nint)ppGelPath);
		}
		set
		{
			//IL_001a: Expected I, but got I8
			//IL_001a: Expected I, but got I8
			long ppGelPath = *(long*)m_ppGelPath;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.PathFillMode, void>)(*(ulong*)(*(long*)ppGelPath + 280)))((nint)ppGelPath, (GEL.PathFillMode)value);
		}
	}

	public unsafe virtual Rect Bounds
	{
		get
		{
			//IL_0052: Expected I, but got I8
			//IL_0052: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			*(double*)(&rect) = 0.0;
			System.Runtime.CompilerServices.Unsafe.As<GEL.Rect, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref rect, 8)) = 0.0;
			System.Runtime.CompilerServices.Unsafe.As<GEL.Rect, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref rect, 16)) = 0.0;
			System.Runtime.CompilerServices.Unsafe.As<GEL.Rect, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref rect, 24)) = 0.0;
			long ppGelPath = *(long*)m_ppGelPath;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TRect_003Cdouble_003E*, void>)(*(ulong*)(*(long*)ppGelPath + 192)))((nint)ppGelPath, (TRect_003Cdouble_003E*)(&rect));
			return Rect.MakeExternal(&rect);
		}
	}

	public unsafe virtual bool IsEmpty
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppGelPath = *(long*)m_ppGelPath;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppGelPath + 96)))((nint)ppGelPath) != 0;
		}
	}

	public unsafe Path(Rect rect)
	{
		//IL_002a: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		TCntPtr_003CGEL_003A_003AIPath_003E* p = (TCntPtr_003CGEL_003A_003AIPath_003E*)ptr;
		TCntPtr_003CGEL_003A_003AIPath_003E* ppGelPath;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect2);
			ppGelPath = global::_003CModule_003E.GEL_002EIPath_002ECreate((TCntPtr_003CGEL_003A_003AIPath_003E*)ptr, (TRect_003Cdouble_003E*)rect.GetInternal(&rect2));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(p, null);
			throw;
		}
		m_ppGelPath = ppGelPath;
	}

	public unsafe Path(Figure figure)
	{
		//IL_0021: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		TCntPtr_003CGEL_003A_003AIPath_003E* p = (TCntPtr_003CGEL_003A_003AIPath_003E*)ptr;
		TCntPtr_003CGEL_003A_003AIPath_003E* ppGelPath;
		try
		{
			ppGelPath = global::_003CModule_003E.GEL_002EIPath_002ECreate((TCntPtr_003CGEL_003A_003AIPath_003E*)ptr);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(p, null);
			throw;
		}
		m_ppGelPath = ppGelPath;
		AddFigure(figure);
	}

	public unsafe Path()
	{
		//IL_0021: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		TCntPtr_003CGEL_003A_003AIPath_003E* p = (TCntPtr_003CGEL_003A_003AIPath_003E*)ptr;
		TCntPtr_003CGEL_003A_003AIPath_003E* ppGelPath;
		try
		{
			ppGelPath = global::_003CModule_003E.GEL_002EIPath_002ECreate((TCntPtr_003CGEL_003A_003AIPath_003E*)ptr);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(p, null);
			throw;
		}
		m_ppGelPath = ppGelPath;
	}

	private void _007EPath()
	{
		_0021Path();
	}

	private unsafe void _0021Path()
	{
		//IL_002c: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		TCntPtr_003CGEL_003A_003AIPath_003E* ppGelPath = m_ppGelPath;
		if (ppGelPath != null)
		{
			TCntPtr_003CGEL_003A_003AIPath_003E* ptr = ppGelPath;
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			global::_003CModule_003E.delete(ptr);
			m_ppGelPath = null;
		}
	}

	public unsafe Path Clone()
	{
		//IL_0017: Expected I, but got I8
		//IL_0017: Expected I, but got I8
		//IL_0018: Expected I8, but got I
		//IL_001f: Expected I, but got I8
		//IL_0045: Expected I, but got I8
		//IL_0045: Expected I, but got I8
		long ppGelPath = *(long*)m_ppGelPath;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGEL_003A_003AIPath_003E tCntPtr_003CGEL_003A_003AIPath_003E);
		long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TCntPtr_003CGEL_003A_003AIPath_003E*, TCntPtr_003CGEL_003A_003AIPath_003E*>)(*(ulong*)(*(long*)ppGelPath + 72)))((nint)ppGelPath, &tCntPtr_003CGEL_003A_003AIPath_003E);
		Path result;
		try
		{
			result = Path.MakeExternal((IPath*)(*(ulong*)num));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGEL_003A_003AIPath_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGEL_003A_003AIPath_003E_002E_007Bdtor_007D), &tCntPtr_003CGEL_003A_003AIPath_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CGEL_003A_003AIPath_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGEL_003A_003AIPath_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGEL_003A_003AIPath_003E)));
		}
		return result;
	}

	public unsafe void Empty()
	{
		//IL_0013: Expected I, but got I8
		//IL_0013: Expected I, but got I8
		long ppGelPath = *(long*)m_ppGelPath;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)ppGelPath + 88)))((nint)ppGelPath);
	}

	public unsafe void AddRectangle(Rect rect)
	{
		//IL_0021: Expected I, but got I8
		//IL_0021: Expected I, but got I8
		long ppGelPath = *(long*)m_ppGelPath;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect2);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TRect_003Cdouble_003E*, void>)(*(ulong*)(*(long*)ppGelPath + 128)))((nint)ppGelPath, (TRect_003Cdouble_003E*)rect.GetInternal(&rect2));
	}

	public unsafe void AddRoundedRectangle(Rect rect, Point2D radii)
	{
		//IL_003b: Expected I, but got I8
		//IL_003b: Expected I, but got I8
		long ppGelPath = *(long*)m_ppGelPath;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector vector);
		*(double*)(&vector) = radii.X;
		System.Runtime.CompilerServices.Unsafe.As<Vector, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector, 8)) = radii.Y;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect2);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TRect_003Cdouble_003E*, Vector*, void>)(*(ulong*)(*(long*)ppGelPath + 136)))((nint)ppGelPath, (TRect_003Cdouble_003E*)rect.GetInternal(&rect2), &vector);
	}

	public unsafe void AddEllipse(Rect rect)
	{
		//IL_0021: Expected I, but got I8
		//IL_0021: Expected I, but got I8
		long ppGelPath = *(long*)m_ppGelPath;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect2);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TRect_003Cdouble_003E*, void>)(*(ulong*)(*(long*)ppGelPath + 144)))((nint)ppGelPath, (TRect_003Cdouble_003E*)rect.GetInternal(&rect2));
	}

	public unsafe void AddFigure(Figure figure)
	{
		//IL_001f: Expected I, but got I8
		//IL_001f: Expected I, but got I8
		long ppGelPath = *(long*)m_ppGelPath;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IFigure*, byte, void>)(*(ulong*)(*(long*)ppGelPath + 152)))((nint)ppGelPath, figure.GetInternal(), 0);
	}

	public unsafe void AddFigureAndConnect(Figure figure)
	{
		//IL_001f: Expected I, but got I8
		//IL_001f: Expected I, but got I8
		long ppGelPath = *(long*)m_ppGelPath;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IFigure*, byte, void>)(*(ulong*)(*(long*)ppGelPath + 152)))((nint)ppGelPath, figure.GetInternal(), 1);
	}

	public unsafe void AddPath(Path path)
	{
		//IL_0024: Expected I, but got I8
		//IL_0024: Expected I, but got I8
		//IL_0024: Expected I, but got I8
		long ppGelPath = *(long*)path.m_ppGelPath;
		if (ppGelPath != 0L)
		{
			long ppGelPath2 = *(long*)m_ppGelPath;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPath*, void>)(*(ulong*)(*(long*)ppGelPath2 + 160)))((nint)ppGelPath2, (IPath*)ppGelPath);
		}
	}

	public unsafe void Flatten(float error)
	{
		//IL_001a: Expected I, but got I8
		//IL_001a: Expected I, but got I8
		long ppGelPath = *(long*)m_ppGelPath;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, double, void>)(*(ulong*)(*(long*)ppGelPath + 216)))((nint)ppGelPath, error);
	}

	public unsafe void GetFigureStats(int* numFigures, int* numClosed)
	{
		//IL_001a: Expected I, but got I8
		//IL_001a: Expected I, but got I8
		long ppGelPath = *(long*)m_ppGelPath;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int*, int*, void>)(*(ulong*)(*(long*)ppGelPath + 256)))((nint)ppGelPath, numFigures, numClosed);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool IsClosed(int figureIndex)
	{
		//IL_0019: Expected I, but got I8
		//IL_0019: Expected I, but got I8
		long ppGelPath = *(long*)m_ppGelPath;
		return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, byte>)(*(ulong*)(*(long*)ppGelPath + 264)))((nint)ppGelPath, figureIndex) != 0;
	}

	public unsafe void Union(Path path, [MarshalAs(UnmanagedType.U1)] bool fFlatten, float tol)
	{
		//IL_0027: Expected I, but got I8
		//IL_0027: Expected I, but got I8
		//IL_0027: Expected I, but got I8
		long ppGelPath = *(long*)path.m_ppGelPath;
		if (ppGelPath != 0L)
		{
			long ppGelPath2 = *(long*)m_ppGelPath;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPath*, byte, double, void>)(*(ulong*)(*(long*)ppGelPath2 + 288)))((nint)ppGelPath2, (IPath*)ppGelPath, fFlatten ? ((byte)1) : ((byte)0), tol);
		}
	}

	public unsafe void Intersect(Path path, [MarshalAs(UnmanagedType.U1)] bool fFlatten, float tol)
	{
		//IL_0027: Expected I, but got I8
		//IL_0027: Expected I, but got I8
		//IL_0027: Expected I, but got I8
		long ppGelPath = *(long*)path.m_ppGelPath;
		if (ppGelPath != 0L)
		{
			long ppGelPath2 = *(long*)m_ppGelPath;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPath*, byte, double, void>)(*(ulong*)(*(long*)ppGelPath2 + 296)))((nint)ppGelPath2, (IPath*)ppGelPath, fFlatten ? ((byte)1) : ((byte)0), tol);
		}
	}

	public unsafe void Exclude(Path path, [MarshalAs(UnmanagedType.U1)] bool fFlatten, float tol)
	{
		//IL_0027: Expected I, but got I8
		//IL_0027: Expected I, but got I8
		//IL_0027: Expected I, but got I8
		long ppGelPath = *(long*)path.m_ppGelPath;
		if (ppGelPath != 0L)
		{
			long ppGelPath2 = *(long*)m_ppGelPath;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPath*, byte, double, void>)(*(ulong*)(*(long*)ppGelPath2 + 304)))((nint)ppGelPath2, (IPath*)ppGelPath, fFlatten ? ((byte)1) : ((byte)0), tol);
		}
	}

	public unsafe void XOr(Path path, [MarshalAs(UnmanagedType.U1)] bool fFlatten, float tol)
	{
		//IL_0027: Expected I, but got I8
		//IL_0027: Expected I, but got I8
		//IL_0027: Expected I, but got I8
		long ppGelPath = *(long*)path.m_ppGelPath;
		if (ppGelPath != 0L)
		{
			long ppGelPath2 = *(long*)m_ppGelPath;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPath*, byte, double, void>)(*(ulong*)(*(long*)ppGelPath2 + 312)))((nint)ppGelPath2, (IPath*)ppGelPath, fFlatten ? ((byte)1) : ((byte)0), tol);
		}
	}

	public unsafe void Simplify([MarshalAs(UnmanagedType.U1)] bool fFlatten, float tol)
	{
		//IL_001b: Expected I, but got I8
		//IL_001b: Expected I, but got I8
		long ppGelPath = *(long*)m_ppGelPath;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte, double, void>)(*(ulong*)(*(long*)ppGelPath + 320)))((nint)ppGelPath, fFlatten ? ((byte)1) : ((byte)0), tol);
	}

	internal unsafe IPath* GetInternal()
	{
		//IL_0008: Expected I, but got I8
		return (IPath*)(*(ulong*)m_ppGelPath);
	}

	internal unsafe static Path MakeExternal(IPath* gelPath)
	{
		if (gelPath == null)
		{
			return null;
		}
		return Path.MakeExternal(gelPath);
	}

	internal unsafe static Path MakeExternal(IPath* gelPath)
	{
		Path path = new Path();
		global::_003CModule_003E.Ofc_002ETCntPtr_003CGEL_003A_003AIPath_003E_002E_003D(path.m_ppGelPath, gelPath);
		return path;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021Path();
			return;
		}
		try
		{
			_0021Path();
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

	~Path()
	{
		Dispose(A_0: false);
	}
}
