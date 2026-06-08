using System;
using System.Runtime.CompilerServices;
using GEL;
using Gfx;
using Ofc;

namespace Microsoft.Office.Graphics;

public class ImagePrimitive : FigurePrimitive
{
	public unsafe ImagePrimitive(Image image, Rect bounds)
	{
		//IL_0027: Expected I, but got I8
		//IL_0040: Expected I8, but got I
		//IL_003d: Expected I, but got I8
		//IL_003d: Expected I, but got I8
		//IL_0067: Expected I, but got I8
		//IL_0067: Expected I, but got I8
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIImagePrimitive_003E tCntPtr_003CGfx_003A_003AIImagePrimitive_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			TCntPtr_003CGfx_003A_003AIImagePrimitive_003E* ptr = global::_003CModule_003E.Gfx_002EIImagePrimitive_002ECreate(&tCntPtr_003CGfx_003A_003AIImagePrimitive_003E, image.GetInternal(), bounds.GetInternal(&rect));
			try
			{
				TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E* ppPrimitive = m_ppPrimitive;
				IImagePrimitive* ptr2 = (IImagePrimitive*)(*(ulong*)ptr);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIImagePrimitive_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIImagePrimitive_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIImagePrimitive_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGfx_003A_003AIImagePrimitive_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIImagePrimitive_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIImagePrimitive_003E)));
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

	public unsafe ImagePrimitive()
	{
		//IL_0018: Expected I, but got I8
		//IL_0031: Expected I8, but got I
		//IL_002e: Expected I, but got I8
		//IL_002e: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIImagePrimitive_003E tCntPtr_003CGfx_003A_003AIImagePrimitive_003E);
			TCntPtr_003CGfx_003A_003AIImagePrimitive_003E* ptr = global::_003CModule_003E.Gfx_002EIImagePrimitive_002ECreate(&tCntPtr_003CGfx_003A_003AIImagePrimitive_003E);
			try
			{
				TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E* ppPrimitive = m_ppPrimitive;
				IImagePrimitive* ptr2 = (IImagePrimitive*)(*(ulong*)ptr);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIImagePrimitive_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIImagePrimitive_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIImagePrimitive_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGfx_003A_003AIImagePrimitive_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIImagePrimitive_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIImagePrimitive_003E)));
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

	public unsafe void SetImage(Image image, Rect bounds)
	{
		//IL_0027: Expected I, but got I8
		//IL_0027: Expected I, but got I8
		long ppPrimitive = *(long*)m_ppPrimitive;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IImage*, GEL.Rect*, void>)(*(ulong*)(*(long*)ppPrimitive + 232)))((nint)ppPrimitive, image.GetInternal(), bounds.GetInternal(&rect));
	}
}
