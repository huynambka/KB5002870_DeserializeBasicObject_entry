using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using GEL;
using Ofc;

namespace Microsoft.Office.Graphics;

public class LineStyle : IDisposable
{
	private unsafe TCntPtr_003CGEL_003A_003AIPen_003E* m_ppPen;

	public unsafe virtual float Weight
	{
		get
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppPen = *(long*)m_ppPen;
			return (float)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, double>)(*(ulong*)(*(long*)ppPen + 200)))((nint)ppPen);
		}
		set
		{
			//IL_001a: Expected I, but got I8
			//IL_001a: Expected I, but got I8
			long ppPen = *(long*)m_ppPen;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, double, void>)(*(ulong*)(*(long*)ppPen + 192)))((nint)ppPen, value);
		}
	}

	public unsafe virtual PenLineCap LineCap
	{
		set
		{
			//IL_001a: Expected I, but got I8
			//IL_001a: Expected I, but got I8
			long ppPen = *(long*)m_ppPen;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.PenLineCap, void>)(*(ulong*)(*(long*)ppPen + 152)))((nint)ppPen, (GEL.PenLineCap)value);
		}
	}

	public unsafe virtual IList<float> CompoundCustom
	{
		set
		{
			//IL_004b: Expected I, but got I8
			//IL_004b: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003Cdouble_003E tArray_003Cdouble_003E);
			global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&tArray_003Cdouble_003E));
			try
			{
				int num = 0;
				if (0 < value.Count)
				{
					do
					{
						float num2 = value[num];
						global::_003CModule_003E.Ofc_002ETArray_003Cdouble_003E_002EAdd_003Cfloat_003E(&tArray_003Cdouble_003E, &num2);
						num++;
					}
					while (num < value.Count);
				}
				long ppPen = *(long*)m_ppPen;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TArray_003Cdouble_003E*, void>)(*(ulong*)(*(long*)ppPen + 128)))((nint)ppPen, &tArray_003Cdouble_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003Cdouble_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003Cdouble_003E_002E_007Bdtor_007D), &tArray_003Cdouble_003E);
				throw;
			}
			global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&tArray_003Cdouble_003E));
		}
	}

	public unsafe virtual PenCompound Compound
	{
		set
		{
			//IL_0017: Expected I, but got I8
			//IL_0017: Expected I, but got I8
			long ppPen = *(long*)m_ppPen;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.PenCompound, void>)(*(ulong*)(*(long*)ppPen + 120)))((nint)ppPen, (GEL.PenCompound)value);
		}
	}

	public unsafe virtual PenDashCap DashCap
	{
		set
		{
			//IL_0017: Expected I, but got I8
			//IL_0017: Expected I, but got I8
			long ppPen = *(long*)m_ppPen;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.PenDashCap, void>)(*(ulong*)(*(long*)ppPen + 104)))((nint)ppPen, (GEL.PenDashCap)value);
		}
	}

	public unsafe virtual IList<float> DashCustom
	{
		set
		{
			//IL_0048: Expected I, but got I8
			//IL_0048: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TArray_003Cdouble_003E tArray_003Cdouble_003E);
			global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bctor_007D((CArrayImpl*)(&tArray_003Cdouble_003E));
			try
			{
				int num = 0;
				if (0 < value.Count)
				{
					do
					{
						float num2 = value[num];
						global::_003CModule_003E.Ofc_002ETArray_003Cdouble_003E_002EAdd_003Cfloat_003E(&tArray_003Cdouble_003E, &num2);
						num++;
					}
					while (num < value.Count);
				}
				long ppPen = *(long*)m_ppPen;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TArray_003Cdouble_003E*, void>)(*(ulong*)(*(long*)ppPen + 88)))((nint)ppPen, &tArray_003Cdouble_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArray_003Cdouble_003E*, void>)(&global::_003CModule_003E.Ofc_002ETArray_003Cdouble_003E_002E_007Bdtor_007D), &tArray_003Cdouble_003E);
				throw;
			}
			global::_003CModule_003E.Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)(&tArray_003Cdouble_003E));
		}
	}

	public unsafe virtual PenDash Dash
	{
		set
		{
			//IL_0017: Expected I, but got I8
			//IL_0017: Expected I, but got I8
			long ppPen = *(long*)m_ppPen;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.PenDash, void>)(*(ulong*)(*(long*)ppPen + 72)))((nint)ppPen, (GEL.PenDash)value);
		}
	}

	public unsafe virtual PenAlignment Alignment
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppPen = *(long*)m_ppPen;
			return (PenAlignment)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.PenAlignment>)(*(ulong*)(*(long*)ppPen + 64)))((nint)ppPen);
		}
		set
		{
			//IL_0017: Expected I, but got I8
			//IL_0017: Expected I, but got I8
			long ppPen = *(long*)m_ppPen;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.PenAlignment, void>)(*(ulong*)(*(long*)ppPen + 56)))((nint)ppPen, (GEL.PenAlignment)value);
		}
	}

	public unsafe virtual float MiterLimit
	{
		set
		{
			//IL_0017: Expected I, but got I8
			//IL_0017: Expected I, but got I8
			long ppPen = *(long*)m_ppPen;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, double, void>)(*(ulong*)(*(long*)ppPen + 48)))((nint)ppPen, value);
		}
	}

	public unsafe virtual PenLineJoin LineJoin
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppPen = *(long*)m_ppPen;
			return (PenLineJoin)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.PenLineJoin>)(*(ulong*)(*(long*)ppPen + 40)))((nint)ppPen);
		}
		set
		{
			//IL_0017: Expected I, but got I8
			//IL_0017: Expected I, but got I8
			long ppPen = *(long*)m_ppPen;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.PenLineJoin, void>)(*(ulong*)(*(long*)ppPen + 32)))((nint)ppPen, (GEL.PenLineJoin)value);
		}
	}

	public unsafe LineStyle(float weight)
	{
		//IL_0023: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		TCntPtr_003CGEL_003A_003AIPen_003E* p = (TCntPtr_003CGEL_003A_003AIPen_003E*)ptr;
		TCntPtr_003CGEL_003A_003AIPen_003E* ppPen;
		try
		{
			ppPen = global::_003CModule_003E.GEL_002EIPen_002ECreate((TCntPtr_003CGEL_003A_003AIPen_003E*)ptr, weight);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(p, null);
			throw;
		}
		m_ppPen = ppPen;
	}

	public unsafe LineStyle()
	{
		//IL_002a: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		TCntPtr_003CGEL_003A_003AIPen_003E* p = (TCntPtr_003CGEL_003A_003AIPen_003E*)ptr;
		TCntPtr_003CGEL_003A_003AIPen_003E* ppPen;
		try
		{
			ppPen = global::_003CModule_003E.GEL_002EIPen_002ECreate((TCntPtr_003CGEL_003A_003AIPen_003E*)ptr, 0.0);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(p, null);
			throw;
		}
		m_ppPen = ppPen;
	}

	private void _007ELineStyle()
	{
		_0021LineStyle();
	}

	private unsafe void _0021LineStyle()
	{
		//IL_002c: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		TCntPtr_003CGEL_003A_003AIPen_003E* ppPen = m_ppPen;
		if (ppPen != null)
		{
			TCntPtr_003CGEL_003A_003AIPen_003E* ptr = ppPen;
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			global::_003CModule_003E.delete(ptr);
			m_ppPen = null;
		}
	}

	internal unsafe IPen* GetInternal()
	{
		//IL_0008: Expected I, but got I8
		return (IPen*)(*(ulong*)m_ppPen);
	}

	internal unsafe static LineStyle MakeExternal(TCntPtr_003CGEL_003A_003AIPen_003E* gelPen)
	{
		//IL_0013: Expected I, but got I8
		LineStyle lineStyle = new LineStyle();
		global::_003CModule_003E.Ofc_002ETCntPtr_003CGEL_003A_003AIPen_003E_002E_003D(lineStyle.m_ppPen, (IPen*)(*(ulong*)gelPen));
		return lineStyle;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021LineStyle();
			return;
		}
		try
		{
			_0021LineStyle();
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

	~LineStyle()
	{
		Dispose(A_0: false);
	}
}
