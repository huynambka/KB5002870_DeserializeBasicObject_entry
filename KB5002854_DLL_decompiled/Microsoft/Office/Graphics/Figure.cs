using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using GEL;
using Ofc;

namespace Microsoft.Office.Graphics;

public class Figure : IDisposable
{
	private unsafe TCntPtr_003CGEL_003A_003AIFigure_003E* m_ppFigure;

	public unsafe virtual bool IsEmpty
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppFigure = *(long*)m_ppFigure;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppFigure + 32)))((nint)ppFigure) != 0;
		}
	}

	public unsafe Figure()
	{
		//IL_0021: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		TCntPtr_003CGEL_003A_003AIFigure_003E* p = (TCntPtr_003CGEL_003A_003AIFigure_003E*)ptr;
		TCntPtr_003CGEL_003A_003AIFigure_003E* ppFigure;
		try
		{
			ppFigure = global::_003CModule_003E.GEL_002EIFigure_002ECreate((TCntPtr_003CGEL_003A_003AIFigure_003E*)ptr);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(p, null);
			throw;
		}
		m_ppFigure = ppFigure;
	}

	private void _007EFigure()
	{
		_0021Figure();
	}

	private unsafe void _0021Figure()
	{
		//IL_002c: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		TCntPtr_003CGEL_003A_003AIFigure_003E* ppFigure = m_ppFigure;
		if (ppFigure != null)
		{
			TCntPtr_003CGEL_003A_003AIFigure_003E* ptr = ppFigure;
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			global::_003CModule_003E.delete(ptr);
			m_ppFigure = null;
		}
	}

	public unsafe void Empty()
	{
		//IL_0013: Expected I, but got I8
		//IL_0013: Expected I, but got I8
		long ppFigure = *(long*)m_ppFigure;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)ppFigure + 24)))((nint)ppFigure);
	}

	public unsafe void Close()
	{
		//IL_0013: Expected I, but got I8
		//IL_0013: Expected I, but got I8
		long ppFigure = *(long*)m_ppFigure;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)ppFigure + 56)))((nint)ppFigure);
	}

	public unsafe void MoveTo(Point2D point)
	{
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		long ppFigure = *(long*)m_ppFigure;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point2);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Point*, void>)(*(ulong*)(*(long*)ppFigure + 64)))((nint)ppFigure, point.GetInternal(&point2));
	}

	public unsafe void LineTo(Point2D point)
	{
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		long ppFigure = *(long*)m_ppFigure;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point2);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Point*, void>)(*(ulong*)(*(long*)ppFigure + 72)))((nint)ppFigure, point.GetInternal(&point2));
	}

	public unsafe void LineVector(Point2D vector)
	{
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		long ppFigure = *(long*)m_ppFigure;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector vector2);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Vector*, void>)(*(ulong*)(*(long*)ppFigure + 80)))((nint)ppFigure, vector.GetInternalVector(&vector2));
	}

	public unsafe void BezierTo(Point2D p1, Point2D p2, Point2D p3)
	{
		//IL_0030: Expected I, but got I8
		//IL_0030: Expected I, but got I8
		long ppFigure = *(long*)m_ppFigure;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point3);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Point*, Point*, Point*, void>)(*(ulong*)(*(long*)ppFigure + 88)))((nint)ppFigure, p1.GetInternal(&point), p2.GetInternal(&point2), p3.GetInternal(&point3));
	}

	public unsafe void QuadraticBezierTo(Point2D p1, Point2D p2)
	{
		//IL_0027: Expected I, but got I8
		//IL_0027: Expected I, but got I8
		long ppFigure = *(long*)m_ppFigure;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point2);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Point*, Point*, void>)(*(ulong*)(*(long*)ppFigure + 96)))((nint)ppFigure, p1.GetInternal(&point), p2.GetInternal(&point2));
	}

	public unsafe void Arc(Point2D size, float angleStart, float sweepAngle, [MarshalAs(UnmanagedType.U1)] bool isEllipseAngle, float rotation)
	{
		//IL_0027: Expected I, but got I8
		//IL_0027: Expected I, but got I8
		long ppFigure = *(long*)m_ppFigure;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector vector);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Vector*, double, double, byte, double, void>)(*(ulong*)(*(long*)ppFigure + 104)))((nint)ppFigure, size.GetInternalVector(&vector), angleStart, sweepAngle, isEllipseAngle ? ((byte)1) : ((byte)0), rotation);
	}

	public unsafe void Transform(Matrix9A matrix)
	{
		//IL_001d: Expected I, but got I8
		//IL_001d: Expected I, but got I8
		long ppFigure = *(long*)m_ppFigure;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Matrix9A matrix9A);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Matrix9A*, void>)(*(ulong*)(*(long*)ppFigure + 112)))((nint)ppFigure, matrix.GetInternal(&matrix9A));
	}

	public unsafe void Flatten(float error)
	{
		//IL_0017: Expected I, but got I8
		//IL_0017: Expected I, but got I8
		long ppFigure = *(long*)m_ppFigure;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, double, void>)(*(ulong*)(*(long*)ppFigure + 120)))((nint)ppFigure, error);
	}

	internal unsafe IFigure* GetInternal()
	{
		//IL_0008: Expected I, but got I8
		return (IFigure*)(*(ulong*)m_ppFigure);
	}

	internal unsafe static Figure MakeExternal(IFigure* gelFigure)
	{
		Figure figure = new Figure();
		global::_003CModule_003E.Ofc_002ETCntPtr_003CGEL_003A_003AIFigure_003E_002E_003D(figure.m_ppFigure, gelFigure);
		return figure;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021Figure();
			return;
		}
		try
		{
			_0021Figure();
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

	~Figure()
	{
		Dispose(A_0: false);
	}
}
