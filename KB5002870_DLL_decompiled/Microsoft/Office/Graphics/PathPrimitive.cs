using System;
using System.Runtime.CompilerServices;
using GEL;
using Gfx;
using Ofc;

namespace Microsoft.Office.Graphics;

public class PathPrimitive : FigurePrimitive
{
	public unsafe virtual Path SourcePath
	{
		set
		{
			//IL_0026: Expected I, but got I8
			//IL_0026: Expected I, but got I8
			if (value.GetInternal() != null)
			{
				long ppPrimitive = *(long*)m_ppPrimitive;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPath*, byte>)(*(ulong*)(*(long*)ppPrimitive + 232)))((nint)ppPrimitive, value.GetInternal());
			}
		}
	}

	public unsafe PathPrimitive(Path path)
	{
		//IL_001e: Expected I, but got I8
		//IL_0037: Expected I8, but got I
		//IL_0034: Expected I, but got I8
		//IL_0034: Expected I, but got I8
		//IL_005e: Expected I, but got I8
		//IL_005e: Expected I, but got I8
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIPathPrimitive_003E tCntPtr_003CGfx_003A_003AIPathPrimitive_003E);
			TCntPtr_003CGfx_003A_003AIPathPrimitive_003E* ptr = global::_003CModule_003E.Gfx_002EIPathPrimitive_002ECreate(&tCntPtr_003CGfx_003A_003AIPathPrimitive_003E, path.GetInternal());
			try
			{
				TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E* ppPrimitive = m_ppPrimitive;
				IPathPrimitive* ptr2 = (IPathPrimitive*)(*(ulong*)ptr);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIPathPrimitive_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIPathPrimitive_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIPathPrimitive_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGfx_003A_003AIPathPrimitive_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIPathPrimitive_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIPathPrimitive_003E)));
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

	public unsafe PathPrimitive()
	{
		//IL_0018: Expected I, but got I8
		//IL_0031: Expected I8, but got I
		//IL_002e: Expected I, but got I8
		//IL_002e: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIPathPrimitive_003E tCntPtr_003CGfx_003A_003AIPathPrimitive_003E);
			TCntPtr_003CGfx_003A_003AIPathPrimitive_003E* ptr = global::_003CModule_003E.Gfx_002EIPathPrimitive_002ECreate(&tCntPtr_003CGfx_003A_003AIPathPrimitive_003E);
			try
			{
				TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E* ppPrimitive = m_ppPrimitive;
				IPathPrimitive* ptr2 = (IPathPrimitive*)(*(ulong*)ptr);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIPathPrimitive_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIPathPrimitive_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIPathPrimitive_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGfx_003A_003AIPathPrimitive_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIPathPrimitive_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIPathPrimitive_003E)));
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
}
