using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;
using Ofc;

namespace Microsoft.Office.Graphics;

public class MultiFigurePrimitive : FigurePrimitive
{
	public unsafe virtual int Count
	{
		get
		{
			//IL_0016: Expected I, but got I8
			//IL_0016: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)ppPrimitive + 256)))((nint)ppPrimitive);
		}
	}

	public unsafe MultiFigurePrimitive([MarshalAs(UnmanagedType.U1)] bool fShouldExpandBevelWithOutline, [MarshalAs(UnmanagedType.U1)] bool fBooleanUnion)
	{
		//IL_001a: Expected I, but got I8
		//IL_0033: Expected I8, but got I
		//IL_0030: Expected I, but got I8
		//IL_0030: Expected I, but got I8
		//IL_005a: Expected I, but got I8
		//IL_005a: Expected I, but got I8
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E tCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E);
			TCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E* ptr = global::_003CModule_003E.Gfx_002EIMultiFigurePrimitive_002ECreate(&tCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E, fShouldExpandBevelWithOutline, fBooleanUnion);
			try
			{
				TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E* ppPrimitive = m_ppPrimitive;
				IMultiFigurePrimitive* ptr2 = (IMultiFigurePrimitive*)(*(ulong*)ptr);
				*(long*)ptr = 0L;
				ulong num = *(ulong*)ppPrimitive;
				if (num != 0L)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
				}
				*(long*)ppPrimitive = (nint)ptr2;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E)));
			}
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(A_0: true);
			throw;
		}
	}

	public unsafe MultiFigurePrimitive()
	{
		//IL_001a: Expected I, but got I8
		//IL_0033: Expected I8, but got I
		//IL_0030: Expected I, but got I8
		//IL_0030: Expected I, but got I8
		//IL_005a: Expected I, but got I8
		//IL_005a: Expected I, but got I8
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E tCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E);
			TCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E* ptr = global::_003CModule_003E.Gfx_002EIMultiFigurePrimitive_002ECreate(&tCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E, true, false);
			try
			{
				TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E* ppPrimitive = m_ppPrimitive;
				IMultiFigurePrimitive* ptr2 = (IMultiFigurePrimitive*)(*(ulong*)ptr);
				*(long*)ptr = 0L;
				ulong num = *(ulong*)ppPrimitive;
				if (num != 0L)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
				}
				*(long*)ppPrimitive = (nint)ptr2;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E)));
			}
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(A_0: true);
			throw;
		}
	}

	public unsafe void Clear()
	{
		//IL_0016: Expected I, but got I8
		//IL_0016: Expected I, but got I8
		long ppPrimitive = *(long*)m_ppPrimitive;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)ppPrimitive + 232)))((nint)ppPrimitive);
	}

	public unsafe void Add(FigurePrimitive primitive)
	{
		//IL_0008: Expected I, but got I8
		//IL_0024: Expected I, but got I8
		//IL_0024: Expected I, but got I8
		IFigurePrimitive* ptr = (IFigurePrimitive*)(*(ulong*)primitive.m_ppPrimitive);
		if (ptr != null)
		{
			long ppPrimitive = *(long*)m_ppPrimitive;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IFigurePrimitive*, byte>)(*(ulong*)(*(long*)ppPrimitive + 248)))((nint)ppPrimitive, ptr);
		}
	}

	public unsafe void Add(Path path)
	{
		//IL_0026: Expected I, but got I8
		//IL_0026: Expected I, but got I8
		if (path.GetInternal() != null)
		{
			long ppPrimitive = *(long*)m_ppPrimitive;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPath*, byte>)(*(ulong*)(*(long*)ppPrimitive + 240)))((nint)ppPrimitive, path.GetInternal());
		}
	}

	public unsafe FigurePrimitive getFigure(int index)
	{
		//IL_0019: Expected I, but got I8
		//IL_0019: Expected I, but got I8
		long ppPrimitive = *(long*)m_ppPrimitive;
		return FigurePrimitive.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, IFigurePrimitive*>)(*(ulong*)(*(long*)ppPrimitive + 272)))((nint)ppPrimitive, index));
	}
}
