using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;
using Ofc;

namespace Microsoft.Office.Graphics;

public class GlyphsPrimitive : FigurePrimitive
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

	public unsafe GlyphsPrimitive(string textString, IList<ushort> glyphs, float fontHeight, string fontFaceName, FontFlags fontFlags, IList<float> widthsBeforeJust, IList<float> widthsAfterJust, IList<VectorUV> glyphOffsets, ValueType scriptAnalysis, ushort langId, EffectTextFlags effectFlags, float widthScale)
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
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E tCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E);
			TCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E* ptr = global::_003CModule_003E.Gfx_002EIGlyphsPrimitive_002ECreate(&tCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E);
			try
			{
				TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E* ppPrimitive = m_ppPrimitive;
				IGlyphsPrimitive* ptr2 = (IGlyphsPrimitive*)(*(ulong*)ptr);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E)));
			}
			long ppPrimitive2 = *(long*)m_ppPrimitive;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte, void>)(*(ulong*)(*(long*)ppPrimitive2 + 264)))((nint)ppPrimitive2, 1);
			SetGlyphs(textString, glyphs, fontHeight, fontFaceName, fontFlags, widthsBeforeJust, widthsAfterJust, glyphOffsets, scriptAnalysis, langId, effectFlags, widthScale);
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(A_0: true);
			throw;
		}
	}

	public unsafe GlyphsPrimitive()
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
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E tCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E);
			TCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E* ptr = global::_003CModule_003E.Gfx_002EIGlyphsPrimitive_002ECreate(&tCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E);
			try
			{
				TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E* ppPrimitive = m_ppPrimitive;
				IGlyphsPrimitive* ptr2 = (IGlyphsPrimitive*)(*(ulong*)ptr);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E)));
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

	public unsafe void SetGlyphs(string textString, IList<ushort> glyphs, float fontHeight, string fontFaceName, FontFlags fontFlags, IList<float> glyphWidthsBeforeJust, IList<float> glyphWidthsAfterJust, IList<VectorUV> glyphOffsets, ValueType scriptAnalysis, ushort langId, EffectTextFlags effectFlags, float widthScale)
	{
		//IL_0086: Expected I, but got I8
		//IL_00f5: Expected I, but got I8
		//IL_0078: Expected I, but got I8
		//IL_0164: Expected I, but got I8
		//IL_04ce: Expected I, but got I8
		//IL_04d5: Expected I, but got I8
		//IL_00e6: Expected I, but got I8
		//IL_054c: Expected I, but got I8
		//IL_054c: Expected I, but got I8
		//IL_054c: Expected I, but got I8
		//IL_054c: Expected I, but got I8
		//IL_04fa: Expected I, but got I8
		//IL_04fa: Expected I, but got I8
		//IL_01c9: Expected I, but got I8
		//IL_0155: Expected I, but got I8
		//IL_0216: Expected I, but got I8
		char* ptr = (char*)Marshal.StringToHGlobalUni(textString).ToPointer();
		char* ptr2 = (char*)Marshal.StringToHGlobalUni(fontFaceName).ToPointer();
		ulong num = (ulong)glyphs.Count;
		void* ptr3 = global::_003CModule_003E.Ofc_002EMalloc((num > long.MaxValue) ? ulong.MaxValue : (num * 2));
		int num2 = 0;
		if (0 < glyphs.Count)
		{
			void* ptr4 = ptr3;
			do
			{
				*(ushort*)ptr4 = glyphs[num2];
				num2++;
				ptr4 = (void*)((ulong)(nint)ptr4 + 2uL);
			}
			while (num2 < glyphs.Count);
		}
		float* ptr5 = null;
		if (glyphWidthsBeforeJust != null)
		{
			ulong num3 = (ulong)glyphWidthsBeforeJust.Count;
			void* ptr6 = global::_003CModule_003E.Ofc_002EMalloc((num3 > 4611686018427387903L) ? ulong.MaxValue : (num3 * 4));
			ptr5 = (float*)ptr6;
			int num4 = 0;
			if (0 < glyphWidthsBeforeJust.Count)
			{
				void* ptr7 = ptr6;
				do
				{
					*(float*)ptr7 = glyphWidthsBeforeJust[num4];
					num4++;
					ptr7 = (void*)((ulong)(nint)ptr7 + 4uL);
				}
				while (num4 < glyphWidthsBeforeJust.Count);
			}
		}
		float* ptr8 = null;
		if (glyphWidthsAfterJust != null)
		{
			ulong num5 = (ulong)glyphWidthsAfterJust.Count;
			void* ptr9 = global::_003CModule_003E.Ofc_002EMalloc((num5 > 4611686018427387903L) ? ulong.MaxValue : (num5 * 4));
			ptr8 = (float*)ptr9;
			int num6 = 0;
			if (0 < glyphWidthsAfterJust.Count)
			{
				void* ptr10 = ptr9;
				do
				{
					*(float*)ptr10 = glyphWidthsAfterJust[num6];
					num6++;
					ptr10 = (void*)((ulong)(nint)ptr10 + 4uL);
				}
				while (num6 < glyphWidthsAfterJust.Count);
			}
		}
		Vector* ptr11 = null;
		if (glyphOffsets != null)
		{
			ulong num7 = (ulong)glyphOffsets.Count;
			void* ptr12 = global::_003CModule_003E.Ofc_002EMalloc((num7 > 1152921504606846975L) ? ulong.MaxValue : (num7 * 16));
			ulong num8 = num7;
			void* ptr13 = ptr12;
			if (num8 != 0)
			{
				do
				{
					num8--;
					*(double*)ptr13 = 0.0;
					*(double*)((ulong)(nint)ptr13 + 8uL) = 0.0;
					ptr13 = (void*)((ulong)(nint)ptr13 + 16uL);
				}
				while (num8 != 0);
			}
			ptr11 = (Vector*)ptr12;
			int num9 = 0;
			if (0 < glyphOffsets.Count)
			{
				void* ptr14 = ptr12;
				do
				{
					*(double*)ptr14 = glyphOffsets[num9].U;
					*(double*)((ulong)(nint)ptr14 + 8uL) = glyphOffsets[num9].V;
					num9++;
					ptr14 = (void*)((ulong)(nint)ptr14 + 16uL);
				}
				while (num9 < glyphOffsets.Count);
			}
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out tag_SCRIPT_ANALYSIS tag_SCRIPT_ANALYSIS);
		*(short*)(&tag_SCRIPT_ANALYSIS) = (short)(((((ScriptAnalysis)scriptAnalysis).eScript ^ *(ushort*)(&tag_SCRIPT_ANALYSIS)) & 0x3FF) ^ *(ushort*)(&tag_SCRIPT_ANALYSIS));
		*(short*)(&tag_SCRIPT_ANALYSIS) = (short)(((byte)((((ScriptAnalysis)scriptAnalysis).RTL ? 1 : 0) & 1) << 10) | (ushort)(*(ushort*)(&tag_SCRIPT_ANALYSIS) & 0xFBFF));
		*(short*)(&tag_SCRIPT_ANALYSIS) = (short)(((byte)((((ScriptAnalysis)scriptAnalysis).layoutRTL ? 1 : 0) & 1) << 11) | (ushort)(*(ushort*)(&tag_SCRIPT_ANALYSIS) & 0xF7FF));
		*(short*)(&tag_SCRIPT_ANALYSIS) = (short)(((byte)((((ScriptAnalysis)scriptAnalysis).linkBefore ? 1 : 0) & 1) << 12) | (ushort)(*(ushort*)(&tag_SCRIPT_ANALYSIS) & 0xEFFF));
		*(short*)(&tag_SCRIPT_ANALYSIS) = (short)(((byte)((((ScriptAnalysis)scriptAnalysis).linkAfter ? 1 : 0) & 1) << 13) | (ushort)(*(ushort*)(&tag_SCRIPT_ANALYSIS) & 0xDFFF));
		*(short*)(&tag_SCRIPT_ANALYSIS) = (short)(((byte)((((ScriptAnalysis)scriptAnalysis).logicalOrder ? 1 : 0) & 1) << 14) | (ushort)(*(ushort*)(&tag_SCRIPT_ANALYSIS) & 0xBFFF));
		*(short*)(&tag_SCRIPT_ANALYSIS) = (short)((int)((((ScriptAnalysis)scriptAnalysis).noGlyphIndex ? 1u : 0u) << 15) | (*(ushort*)(&tag_SCRIPT_ANALYSIS) & 0x7FFF));
		System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) = (short)((byte)(((ScriptAnalysis)scriptAnalysis).s.uBidiLevel & 0x1F) | (ushort)(System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, ushort>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) & 0xFFE0));
		System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) = (short)(((byte)((((ScriptAnalysis)scriptAnalysis).s.overrideDirection ? 1 : 0) & 1) << 5) | (ushort)(System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, ushort>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) & 0xFFDF));
		System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) = (short)(((byte)((((ScriptAnalysis)scriptAnalysis).s.inhibitSymSwap ? 1 : 0) & 1) << 6) | (ushort)(System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, ushort>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) & 0xFFBF));
		System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) = (short)(((byte)((((ScriptAnalysis)scriptAnalysis).s.charShape ? 1 : 0) & 1) << 7) | (ushort)(System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, ushort>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) & 0xFF7F));
		System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) = (short)(((byte)((((ScriptAnalysis)scriptAnalysis).s.digitSubstitute ? 1 : 0) & 1) << 8) | (ushort)(System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, ushort>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) & 0xFEFF));
		System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) = (short)(((byte)((((ScriptAnalysis)scriptAnalysis).s.inhibitLigate ? 1 : 0) & 1) << 9) | (ushort)(System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, ushort>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) & 0xFDFF));
		System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) = (short)(((byte)((((ScriptAnalysis)scriptAnalysis).s.displayZWG ? 1 : 0) & 1) << 10) | (ushort)(System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, ushort>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) & 0xFBFF));
		System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) = (short)(((byte)((((ScriptAnalysis)scriptAnalysis).s.arabicNumContext ? 1 : 0) & 1) << 11) | (ushort)(System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, ushort>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) & 0xF7FF));
		System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) = (short)(((byte)((((ScriptAnalysis)scriptAnalysis).s.gcpClusters ? 1 : 0) & 1) << 12) | (ushort)(System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, ushort>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) & 0xEFFF));
		System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) = (short)(((byte)((((ScriptAnalysis)scriptAnalysis).s.reserved ? 1 : 0) & 1) << 13) | (ushort)(System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, ushort>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) & 0xDFFF));
		System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) = (short)((((ScriptAnalysis)scriptAnalysis).s.engineReserved << 14) | (System.Runtime.CompilerServices.Unsafe.As<tag_SCRIPT_ANALYSIS, ushort>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tag_SCRIPT_ANALYSIS, 2)) & 0x3FFF));
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGEL_003A_003AITypeface_003E tCntPtr_003CGEL_003A_003AITypeface_003E);
		TCntPtr_003CGEL_003A_003AITypeface_003E* ptr15 = global::_003CModule_003E.GEL_002EITypeface_002ERetrieve(&tCntPtr_003CGEL_003A_003AITypeface_003E, ptr2, 1, 0, null);
		ITypeface* ptr16;
		try
		{
			ptr16 = (ITypeface*)(*(ulong*)ptr15);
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
		long ppPrimitive = *(long*)m_ppPrimitive;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, char*, int, ushort*, float, ITypeface*, FontStyle, float*, float*, Vector*, tag_SCRIPT_ANALYSIS*, ushort*, ushort, IEffectText.Flags, void*, float, float, float, float, byte, byte>)(*(ulong*)(*(long*)ppPrimitive + 232)))((nint)ppPrimitive, textString.Length, ptr, glyphs.Count, (ushort*)ptr3, fontHeight, ptr16, (FontStyle)fontFlags, ptr5, ptr8, ptr11, &tag_SCRIPT_ANALYSIS, null, langId, (IEffectText.Flags)effectFlags, null, widthScale, 0f, 0f, 0f, 1);
		global::_003CModule_003E.delete_005B_005D(ptr3);
		if (ptr5 != null)
		{
			global::_003CModule_003E.delete_005B_005D(ptr5);
		}
		if (ptr8 != null)
		{
			global::_003CModule_003E.delete_005B_005D(ptr8);
		}
		if (ptr11 != null)
		{
			global::_003CModule_003E.delete_005B_005D(ptr11);
		}
		IntPtr hglobal = new IntPtr(ptr2);
		Marshal.FreeHGlobal(hglobal);
		IntPtr hglobal2 = new IntPtr(ptr);
		Marshal.FreeHGlobal(hglobal2);
	}
}
