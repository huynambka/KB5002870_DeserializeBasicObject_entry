using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;
using Ofc;

namespace Microsoft.Office.Graphics;

public class TextPrimitive : FigurePrimitive
{
	public unsafe virtual float Height
	{
		get
		{
			//IL_001e: Expected I, but got I8
			//IL_001e: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out float result);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out float num);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out float num2);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, float*, float*, float*, byte>)(*(ulong*)(*(long*)ppPrimitive + 248)))((nint)ppPrimitive, &result, &num, &num2);
			return result;
		}
	}

	public unsafe virtual float Descent
	{
		get
		{
			//IL_001e: Expected I, but got I8
			//IL_001e: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out float num);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out float num2);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out float result);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, float*, float*, float*, byte>)(*(ulong*)(*(long*)ppPrimitive + 248)))((nint)ppPrimitive, &num, &num2, &result);
			return result;
		}
	}

	public unsafe virtual float Ascent
	{
		get
		{
			//IL_001e: Expected I, but got I8
			//IL_001e: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out float num);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out float result);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out float num2);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, float*, float*, float*, byte>)(*(ulong*)(*(long*)ppPrimitive + 248)))((nint)ppPrimitive, &num, &result, &num2);
			return result;
		}
	}

	public unsafe virtual Rect TextLayoutBounds
	{
		get
		{
			//IL_001a: Expected I, but got I8
			//IL_001a: Expected I, but got I8
			long ppPrimitive = *(long*)m_ppPrimitive;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			return Rect.MakeExternal(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Rect*, GEL.Rect*>)(*(ulong*)(*(long*)ppPrimitive + 240)))((nint)ppPrimitive, &rect));
		}
	}

	public unsafe TextPrimitive(string textString, float fontHeight, string fontFaceName, FontFlags fontFlags, IList<float> pCharWidths, ushort langId, float widthScale)
	{
		//IL_0019: Expected I, but got I8
		//IL_0033: Expected I8, but got I
		//IL_002f: Expected I, but got I8
		//IL_002f: Expected I, but got I8
		//IL_0071: Expected I, but got I8
		//IL_0071: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AITextPrimitive_003E tCntPtr_003CGfx_003A_003AITextPrimitive_003E);
			TCntPtr_003CGfx_003A_003AITextPrimitive_003E* ptr = global::_003CModule_003E.Gfx_002EITextPrimitive_002ECreate(&tCntPtr_003CGfx_003A_003AITextPrimitive_003E);
			try
			{
				TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E* ppPrimitive = m_ppPrimitive;
				ITextPrimitive* ptr2 = (ITextPrimitive*)(*(ulong*)ptr);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AITextPrimitive_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AITextPrimitive_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AITextPrimitive_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGfx_003A_003AITextPrimitive_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AITextPrimitive_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AITextPrimitive_003E)));
			}
			long ppPrimitive2 = *(long*)m_ppPrimitive;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte, void>)(*(ulong*)(*(long*)ppPrimitive2 + 264)))((nint)ppPrimitive2, 1);
			SetText(textString, fontHeight, fontFaceName, fontFlags, pCharWidths, langId, widthScale);
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(A_0: true);
			throw;
		}
	}

	public unsafe TextPrimitive(string textString, float fontHeight, string fontFaceName)
	{
		//IL_0019: Expected I, but got I8
		//IL_0033: Expected I8, but got I
		//IL_002f: Expected I, but got I8
		//IL_002f: Expected I, but got I8
		//IL_0071: Expected I, but got I8
		//IL_0071: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AITextPrimitive_003E tCntPtr_003CGfx_003A_003AITextPrimitive_003E);
			TCntPtr_003CGfx_003A_003AITextPrimitive_003E* ptr = global::_003CModule_003E.Gfx_002EITextPrimitive_002ECreate(&tCntPtr_003CGfx_003A_003AITextPrimitive_003E);
			try
			{
				TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E* ppPrimitive = m_ppPrimitive;
				ITextPrimitive* ptr2 = (ITextPrimitive*)(*(ulong*)ptr);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AITextPrimitive_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AITextPrimitive_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AITextPrimitive_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGfx_003A_003AITextPrimitive_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AITextPrimitive_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AITextPrimitive_003E)));
			}
			long ppPrimitive2 = *(long*)m_ppPrimitive;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte, void>)(*(ulong*)(*(long*)ppPrimitive2 + 264)))((nint)ppPrimitive2, 1);
			SetText(textString, fontHeight, fontFaceName, FontFlags.Regular, null, ushort.MaxValue, 1f);
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(A_0: true);
			throw;
		}
	}

	public unsafe TextPrimitive()
	{
		//IL_0019: Expected I, but got I8
		//IL_0033: Expected I8, but got I
		//IL_002f: Expected I, but got I8
		//IL_002f: Expected I, but got I8
		//IL_0071: Expected I, but got I8
		//IL_0071: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AITextPrimitive_003E tCntPtr_003CGfx_003A_003AITextPrimitive_003E);
			TCntPtr_003CGfx_003A_003AITextPrimitive_003E* ptr = global::_003CModule_003E.Gfx_002EITextPrimitive_002ECreate(&tCntPtr_003CGfx_003A_003AITextPrimitive_003E);
			try
			{
				TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E* ppPrimitive = m_ppPrimitive;
				ITextPrimitive* ptr2 = (ITextPrimitive*)(*(ulong*)ptr);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AITextPrimitive_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AITextPrimitive_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AITextPrimitive_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGfx_003A_003AITextPrimitive_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AITextPrimitive_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AITextPrimitive_003E)));
			}
			long ppPrimitive2 = *(long*)m_ppPrimitive;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte, void>)(*(ulong*)(*(long*)ppPrimitive2 + 264)))((nint)ppPrimitive2, 1);
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(A_0: true);
			throw;
		}
	}

	public unsafe void SetText(string textString, float fontHeight, string fontFaceName, FontFlags fontFlags, IList<float> pCharWidths, ushort langId, float widthScale)
	{
		//IL_0025: Expected I, but got I8
		//IL_0090: Expected I, but got I8
		//IL_009e: Expected I, but got I8
		//IL_00d2: Expected I, but got I8
		//IL_00d2: Expected I, but got I8
		//IL_00d2: Expected I, but got I8
		//IL_0121: Expected I, but got I8
		//IL_0121: Expected I, but got I8
		//IL_007a: Expected I, but got I8
		char* ptr = (char*)Marshal.StringToHGlobalUni(textString).ToPointer();
		char* ptr2 = (char*)Marshal.StringToHGlobalUni(fontFaceName).ToPointer();
		float* ptr3 = null;
		if (pCharWidths != null)
		{
			ulong num = (ulong)textString.Length;
			void* ptr4 = global::_003CModule_003E.Ofc_002EMalloc((num > 4611686018427387903L) ? ulong.MaxValue : (num * 4));
			ptr3 = (float*)ptr4;
			int num2 = 0;
			if (0 < textString.Length)
			{
				void* ptr5 = ptr4;
				do
				{
					*(float*)ptr5 = pCharWidths[num2];
					num2++;
					ptr5 = (void*)((ulong)(nint)ptr5 + 4uL);
				}
				while (num2 < textString.Length);
			}
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGEL_003A_003AITypeface_003E tCntPtr_003CGEL_003A_003AITypeface_003E);
		global::_003CModule_003E.GEL_002EITypeface_002ERetrieve(&tCntPtr_003CGEL_003A_003AITypeface_003E, ptr2, 1, 0, null);
		try
		{
			long ppPrimitive = *(long*)m_ppPrimitive;
			ITypeface* ptr6 = (ITypeface*)(*(ulong*)(&tCntPtr_003CGEL_003A_003AITypeface_003E));
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, char*, float, ITypeface*, FontStyle, float*, ushort, IEffectText.Flags, void*, float, float, float, float, byte>)(*(ulong*)(*(long*)ppPrimitive + 232)))((nint)ppPrimitive, textString.Length, ptr, fontHeight, ptr6, (FontStyle)fontFlags, ptr3, langId, (IEffectText.Flags)0, null, widthScale, 0f, 0f, 0f);
			if (ptr3 != null)
			{
				global::_003CModule_003E.delete_005B_005D(ptr3);
			}
			IntPtr hglobal = new IntPtr(ptr2);
			Marshal.FreeHGlobal(hglobal);
			IntPtr hglobal2 = new IntPtr(ptr);
			Marshal.FreeHGlobal(hglobal2);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGEL_003A_003AITypeface_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGEL_003A_003AITypeface_003E_002E_007Bdtor_007D), &tCntPtr_003CGEL_003A_003AITypeface_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CGEL_003A_003AITypeface_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGEL_003A_003AITypeface_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGEL_003A_003AITypeface_003E)));
		}
	}
}
