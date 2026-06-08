using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Web;

namespace Microsoft.Office.TranslationServices.Parsing;

internal sealed class HtmlElementParser : IDisposable
{
	public enum ElementType
	{
		Text,
		HtmlOpenTag,
		HtmlCloseTag,
		Other
	}

	public enum AttributeName
	{
		Title,
		Alt,
		Label,
		Lang,
		XmlLang,
		Dir,
		Charset,
		Id
	}

	public struct Attribute
	{
		public AttributeName Name;

		public string Value;

		public int StartPosition;

		public int EndPosition;

		public int ValueStartPosition;
	}

	public ElementType Type;

	public int StartPosition;

	public int EndPosition;

	public int Tag;

	public string Text;

	public string Lang;

	private static bool sm_initializedThreadContext = false;

	private unsafe VSimpleTextBuffer* m_pbuffer;

	private unsafe VElementParser* m_pparser;

	private Attribute[] m_rgattr;

	private int m_cattr;

	public unsafe HtmlElementParser(string content)
	{
		//IL_0015: Expected I, but got I8
		//IL_009f: Expected I, but got I8
		if (!sm_initializedThreadContext)
		{
			global::_003CModule_003E.VthreadContext_002EattachToThread(global::_003CModule_003E.VthreadContext_002EcreateThreadContext(null, 0));
			sm_initializedThreadContext = true;
		}
		m_pbuffer = (VSimpleTextBuffer*)global::_003CModule_003E.malloc(88uL);
		void* ptr = (m_pparser = (VElementParser*)global::_003CModule_003E.malloc(1120uL));
		VSimpleTextBuffer* pbuffer = m_pbuffer;
		if (pbuffer != null && ptr != null)
		{
			void* ptr2 = pbuffer;
			VSimpleTextBuffer* a_ = (VSimpleTextBuffer*)ptr2;
			try
			{
				global::_003CModule_003E.VSimpleTextBuffer_002E_007Bctor_007D((VSimpleTextBuffer*)ptr2, 1);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.delete(a_, m_pbuffer);
				throw;
			}
			ref byte reference = ref *(byte*)content;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
			{
				reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
			}
			fixed (char* ptr3 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
			{
				pbuffer = m_pbuffer;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, uint, sbyte>)(*(ulong*)(*(long*)pbuffer + 32)))((nint)pbuffer, ptr3, uint.MaxValue);
				void* pparser = m_pparser;
				VElementParser* a_2 = (VElementParser*)pparser;
				try
				{
					global::_003CModule_003E.VElementParser_002E_007Bctor_007D((VElementParser*)pparser, (VFileTextBuffer*)m_pbuffer);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.delete(a_2, m_pparser);
					throw;
				}
				m_rgattr = new Attribute[8];
				return;
			}
		}
		if (pbuffer != null)
		{
			global::_003CModule_003E.free(pbuffer);
		}
		VElementParser* pparser2 = m_pparser;
		if (pparser2 != null)
		{
			global::_003CModule_003E.free(pparser2);
		}
		throw new OutOfMemoryException();
	}

	private unsafe void _007EHtmlElementParser()
	{
		//IL_0011: Expected I, but got I8
		//IL_002e: Expected I, but got I8
		VElementParser* pparser = m_pparser;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, void*>)(*(ulong*)(*(ulong*)pparser)))((nint)pparser, 0u);
		global::_003CModule_003E.free(m_pparser);
		VSimpleTextBuffer* pbuffer = m_pbuffer;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, void*>)(*(ulong*)(*(ulong*)pbuffer)))((nint)pbuffer, 0u);
		global::_003CModule_003E.free(m_pbuffer);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool Parse()
	{
		//IL_001c: Expected I, but got I8
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		global::_003CModule_003E.VElementParser_002EParseHtml(m_pparser);
		VElementParser* pparser = m_pparser;
		if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)pparser + 8)))((nint)pparser) != 0)
		{
			Log.TraceTag(33650072u, Log.Level.Error, "HtmlElementParser::Parse: Error occurred parsing Html element");
			return false;
		}
		Log.TraceTag(33650073u, Log.Level.Info, "HtmlElementParser::Parse: Successfull");
		return true;
	}

	public unsafe int GetElementCount()
	{
		//IL_0014: Expected I, but got I8
		VElementParser* pparser = m_pparser;
		return global::_003CModule_003E.VElmtGapBuf_002EGetSize((VElmtGapBuf*)((ulong)(nint)pparser + 256uL)) - *(int*)((ulong)(nint)pparser + 308uL) - *(int*)((ulong)(nint)pparser + 304uL);
	}

	public unsafe void GetElement(int iElement, [MarshalAs(UnmanagedType.U1)] bool parseAttributes)
	{
		//IL_0049: Expected I, but got I8
		//IL_0049: Expected I, but got I8
		VElementSubstring* ptr = global::_003CModule_003E.VElementParser_002EGetElement(m_pparser, iElement);
		Text = null;
		switch (*(int*)((ulong)(nint)ptr + 32uL))
		{
		case 1:
			Text = " ";
			break;
		case 2:
		{
			long num = *(long*)ptr;
			IntPtr ptr2 = new IntPtr(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, char*>)(*(ulong*)(*(long*)num + 8)))((nint)num, *(uint*)((ulong)(nint)ptr + 8uL)));
			uint len = *(uint*)((ulong)(nint)ptr + 12uL);
			Text = Marshal.PtrToStringUni(ptr2, (int)len);
			break;
		}
		case 3:
		{
			int utf = *(int*)((ulong)(nint)ptr + 24uL);
			Text = char.ConvertFromUtf32(utf);
			break;
		}
		}
		if (Text != null)
		{
			Type = ElementType.Text;
		}
		else if (*(int*)((ulong)(nint)ptr + 28uL) == 0)
		{
			ElementType elementType;
			if ((Tag = *(int*)((ulong)(nint)ptr + 24uL)) == 0)
			{
				elementType = ElementType.Other;
			}
			else
			{
				ElementType elementType2 = ((global::_003CModule_003E.VElementSubstring_002EIsStartTag(ptr, global::_003CModule_003E.VxmlTag_002EGetNull()) != 0) ? ElementType.HtmlOpenTag : ElementType.HtmlCloseTag);
				elementType = elementType2;
			}
			Type = elementType;
			if (elementType == ElementType.HtmlOpenTag)
			{
				uint num2 = *(uint*)((ulong)(nint)ptr + 8uL);
				if ((uint)(*(int*)((ulong)(nint)ptr + 12uL) + (int)num2) > num2 && parseAttributes)
				{
					ParseAttributes(ptr);
				}
			}
		}
		else
		{
			Type = ElementType.Other;
		}
		StartPosition = *(int*)((ulong)(nint)ptr + 8uL);
		EndPosition = *(int*)((ulong)(nint)ptr + 12uL) + *(int*)((ulong)(nint)ptr + 8uL);
	}

	public int GetAttributeCount()
	{
		return m_cattr;
	}

	public Attribute GetAttribute(int iattr)
	{
		return m_rgattr[iattr];
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsDocumentLevelTag(int tag)
	{
		int num = ((tag == 86 || tag == 18) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsIgnoredTag(int tag)
	{
		return tag == 225;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsTextLevelTag(int tag)
	{
		switch (tag)
		{
		default:
			return false;
		case 1:
		case 2:
		case 10:
		case 13:
		case 15:
		case 28:
		case 29:
		case 47:
		case 50:
		case 58:
		case 67:
		case 88:
		case 98:
		case 103:
		case 163:
		case 168:
		case 169:
		case 171:
		case 172:
		case 173:
		case 182:
		case 184:
		case 186:
		case 187:
		case 190:
		case 192:
		case 207:
		case 209:
		case 215:
			return true;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsHybridTag(int tag)
	{
		if (tag != 1 && tag != 47 && tag != 98 && tag != 184)
		{
			return false;
		}
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsRemovedTextLevelTag(int tag)
	{
		return tag == 13;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsSpanTag(int tag)
	{
		return tag == 184;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsTranslatableAttribute(AttributeName name)
	{
		return (uint)name <= 2u;
	}

	private unsafe void ParseAttributes(VElementSubstring* pelement)
	{
		//IL_001c: Expected I, but got I8
		//IL_007e: Expected I, but got I8
		//IL_007e: Expected I, but got I8
		//IL_00b5: Expected I, but got I8
		//IL_00b5: Expected I, but got I8
		//IL_00ec: Expected I, but got I8
		//IL_00ec: Expected I, but got I8
		//IL_0128: Expected I, but got I8
		//IL_0128: Expected I, but got I8
		//IL_0164: Expected I, but got I8
		//IL_0164: Expected I, but got I8
		//IL_01a0: Expected I, but got I8
		//IL_01a0: Expected I, but got I8
		//IL_01dc: Expected I, but got I8
		//IL_01dc: Expected I, but got I8
		//IL_0219: Expected I, but got I8
		//IL_0219: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out VSubstringTextBuffer vSubstringTextBuffer);
		global::_003CModule_003E.VSubstringTextBuffer_002E_007Bctor_007D(&vSubstringTextBuffer, 1);
		try
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, VFileTextSubstring*, sbyte>)(*(ulong*)(*(long*)(&vSubstringTextBuffer) + 176)))((nint)(&vSubstringTextBuffer), (VFileTextSubstring*)pelement);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out VDictionaryLexer vDictionaryLexer);
			global::_003CModule_003E.VDictionaryLexer_002E_007Bctor_007D(&vDictionaryLexer, (VFileTextBuffer*)(&vSubstringTextBuffer));
			try
			{
				global::_003CModule_003E.VDictionaryLexer_002ESetElmt(&vDictionaryLexer, pelement);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out VFileTextSubstring vFileTextSubstring);
				global::_003CModule_003E.VFileTextSubstring_002E_007Bctor_007D(&vFileTextSubstring);
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out VFileTextSubstring vFileTextSubstring2);
					global::_003CModule_003E.VFileTextSubstring_002E_007Bctor_007D(&vFileTextSubstring2);
					try
					{
						m_cattr = 0;
						Lang = null;
						if (global::_003CModule_003E.VDictionaryLexer_002EGetNameValuePair(&vDictionaryLexer, &vFileTextSubstring, &vFileTextSubstring2, 1) != 0)
						{
							do
							{
								if (System.Runtime.CompilerServices.Unsafe.As<VFileTextSubstring, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vFileTextSubstring, 12)) == 5 && global::_003CModule_003E._wcsnicmp(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, char*>)(*(ulong*)(*(long*)(*(ulong*)(&vFileTextSubstring)) + 8)))((nint)(*(long*)(&vFileTextSubstring)), System.Runtime.CompilerServices.Unsafe.As<VFileTextSubstring, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vFileTextSubstring, 8))), (char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1M_0040NFEAPLNL_0040_003F_0024AAt_003F_0024AAi_003F_0024AAt_003F_0024AAl_003F_0024AAe_003F_0024AA_003F_0024AA_0040), 5uL) == 0)
								{
									ParseAttribute(&vFileTextSubstring, &vFileTextSubstring2, AttributeName.Title);
								}
								if (System.Runtime.CompilerServices.Unsafe.As<VFileTextSubstring, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vFileTextSubstring, 12)) == 3 && global::_003CModule_003E._wcsnicmp(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, char*>)(*(ulong*)(*(long*)(*(ulong*)(&vFileTextSubstring)) + 8)))((nint)(*(long*)(&vFileTextSubstring)), System.Runtime.CompilerServices.Unsafe.As<VFileTextSubstring, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vFileTextSubstring, 8))), (char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_17BNPHHIFJ_0040_003F_0024AAa_003F_0024AAl_003F_0024AAt_003F_0024AA_003F_0024AA_0040), 3uL) == 0)
								{
									ParseAttribute(&vFileTextSubstring, &vFileTextSubstring2, AttributeName.Alt);
								}
								if (System.Runtime.CompilerServices.Unsafe.As<VFileTextSubstring, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vFileTextSubstring, 12)) == 5 && global::_003CModule_003E._wcsnicmp(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, char*>)(*(ulong*)(*(long*)(*(ulong*)(&vFileTextSubstring)) + 8)))((nint)(*(long*)(&vFileTextSubstring)), System.Runtime.CompilerServices.Unsafe.As<VFileTextSubstring, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vFileTextSubstring, 8))), (char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1M_0040CMFAAGMD_0040_003F_0024AAl_003F_0024AAa_003F_0024AAb_003F_0024AAe_003F_0024AAl_003F_0024AA_003F_0024AA_0040), 5uL) == 0)
								{
									ParseAttribute(&vFileTextSubstring, &vFileTextSubstring2, AttributeName.Label);
								}
								else if (System.Runtime.CompilerServices.Unsafe.As<VFileTextSubstring, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vFileTextSubstring, 12)) == 4 && global::_003CModule_003E._wcsnicmp(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, char*>)(*(ulong*)(*(long*)(*(ulong*)(&vFileTextSubstring)) + 8)))((nint)(*(long*)(&vFileTextSubstring)), System.Runtime.CompilerServices.Unsafe.As<VFileTextSubstring, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vFileTextSubstring, 8))), (char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_19FPOAHCMC_0040_003F_0024AAl_003F_0024AAa_003F_0024AAn_003F_0024AAg_003F_0024AA_003F_0024AA_0040), 4uL) == 0)
								{
									ParseAttribute(&vFileTextSubstring, &vFileTextSubstring2, AttributeName.Lang);
								}
								else if (System.Runtime.CompilerServices.Unsafe.As<VFileTextSubstring, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vFileTextSubstring, 12)) == 8 && global::_003CModule_003E._wcsnicmp(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, char*>)(*(ulong*)(*(long*)(*(ulong*)(&vFileTextSubstring)) + 8)))((nint)(*(long*)(&vFileTextSubstring)), System.Runtime.CompilerServices.Unsafe.As<VFileTextSubstring, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vFileTextSubstring, 8))), (char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BC_0040GNHFOAAC_0040_003F_0024AAx_003F_0024AAm_003F_0024AAl_003F_0024AA_003F3_003F_0024AAl_003F_0024AAa_003F_0024AAn_003F_0024AAg_003F_0024AA_003F_0024AA_0040), 8uL) == 0)
								{
									ParseAttribute(&vFileTextSubstring, &vFileTextSubstring2, AttributeName.XmlLang);
								}
								else if (System.Runtime.CompilerServices.Unsafe.As<VFileTextSubstring, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vFileTextSubstring, 12)) == 3 && global::_003CModule_003E._wcsnicmp(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, char*>)(*(ulong*)(*(long*)(*(ulong*)(&vFileTextSubstring)) + 8)))((nint)(*(long*)(&vFileTextSubstring)), System.Runtime.CompilerServices.Unsafe.As<VFileTextSubstring, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vFileTextSubstring, 8))), (char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_17CALBLIFC_0040_003F_0024AAd_003F_0024AAi_003F_0024AAr_003F_0024AA_003F_0024AA_0040), 3uL) == 0)
								{
									ParseAttribute(&vFileTextSubstring, &vFileTextSubstring2, AttributeName.Dir);
								}
								else if (System.Runtime.CompilerServices.Unsafe.As<VFileTextSubstring, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vFileTextSubstring, 12)) == 7 && global::_003CModule_003E._wcsnicmp(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, char*>)(*(ulong*)(*(long*)(*(ulong*)(&vFileTextSubstring)) + 8)))((nint)(*(long*)(&vFileTextSubstring)), System.Runtime.CompilerServices.Unsafe.As<VFileTextSubstring, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vFileTextSubstring, 8))), (char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BA_0040GDLJFGFD_0040_003F_0024AAc_003F_0024AAh_003F_0024AAa_003F_0024AAr_003F_0024AAs_003F_0024AAe_003F_0024AAt_003F_0024AA_003F_0024AA_0040), 7uL) == 0)
								{
									ParseAttribute(&vFileTextSubstring, &vFileTextSubstring2, AttributeName.Charset);
								}
								else if (*(int*)((ulong)(nint)pelement + 24uL) == 184 && global::_003CModule_003E._wcsnicmp(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, char*>)(*(ulong*)(*(long*)(*(ulong*)(&vFileTextSubstring)) + 8)))((nint)(*(long*)(&vFileTextSubstring)), System.Runtime.CompilerServices.Unsafe.As<VFileTextSubstring, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vFileTextSubstring, 8))), (char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_15NFICGAJK_0040_003F_0024AAi_003F_0024AAd_003F_0024AA_003F_0024AA_0040), 2uL) == 0)
								{
									ParseAttribute(&vFileTextSubstring, &vFileTextSubstring2, AttributeName.Id);
								}
							}
							while (global::_003CModule_003E.VDictionaryLexer_002EGetNameValuePair(&vDictionaryLexer, &vFileTextSubstring, &vFileTextSubstring2, 0) != 0);
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<VFileTextSubstring*, void>)(&global::_003CModule_003E.VFileTextSubstring_002E_007Bdtor_007D), &vFileTextSubstring2);
						throw;
					}
					global::_003CModule_003E.VFileTextSubstring_002E_007Bdtor_007D(&vFileTextSubstring2);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<VFileTextSubstring*, void>)(&global::_003CModule_003E.VFileTextSubstring_002E_007Bdtor_007D), &vFileTextSubstring);
					throw;
				}
				global::_003CModule_003E.VFileTextSubstring_002E_007Bdtor_007D(&vFileTextSubstring);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<VDictionaryLexer*, void>)(&global::_003CModule_003E.VDictionaryLexer_002E_007Bdtor_007D), &vDictionaryLexer);
				throw;
			}
			global::_003CModule_003E.VDictionaryLexer_002E_007Bdtor_007D(&vDictionaryLexer);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<VSubstringTextBuffer*, void>)(&global::_003CModule_003E.VSubstringTextBuffer_002E_007Bdtor_007D), &vSubstringTextBuffer);
			throw;
		}
		global::_003CModule_003E.VSubstringTextBuffer_002E_007Bdtor_007D(&vSubstringTextBuffer);
	}

	private unsafe void ParseAttribute(VFileTextSubstring* ftsName, VFileTextSubstring* ftsValue, AttributeName name)
	{
		//IL_00cd: Expected I, but got I8
		//IL_00cd: Expected I, but got I8
		//IL_016a: Expected I, but got I8
		//IL_016a: Expected I, but got I8
		int num = 0;
		int cattr = m_cattr;
		if (0 < cattr)
		{
			Attribute[] rgattr = m_rgattr;
			do
			{
				if (rgattr[num].Name != name)
				{
					num++;
					continue;
				}
				return;
			}
			while (num < cattr);
		}
		uint num2 = *(uint*)((ulong)(nint)ftsValue + 8uL);
		if (num2 == 0)
		{
			m_rgattr[cattr].Value = "";
			m_rgattr[m_cattr].StartPosition = *(int*)((ulong)(nint)ftsName + 8uL);
			m_rgattr[m_cattr].EndPosition = *(int*)((ulong)(nint)ftsName + 12uL) + *(int*)((ulong)(nint)ftsName + 8uL);
			cattr = m_cattr;
			Attribute[] rgattr = m_rgattr;
			rgattr[cattr].ValueStartPosition = rgattr[cattr].EndPosition;
		}
		else
		{
			long num3 = *(long*)ftsValue;
			IntPtr ptr = new IntPtr(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, char*>)(*(ulong*)(*(long*)num3 + 8)))((nint)num3, num2));
			uint len = *(uint*)((ulong)(nint)ftsValue + 12uL);
			m_rgattr[m_cattr].Value = HttpUtility.HtmlDecode(Marshal.PtrToStringUni(ptr, (int)len));
			m_rgattr[m_cattr].StartPosition = *(int*)((ulong)(nint)ftsName + 8uL);
			m_rgattr[m_cattr].EndPosition = *(int*)((ulong)(nint)ftsValue + 12uL) + *(int*)((ulong)(nint)ftsValue + 8uL);
			m_rgattr[m_cattr].ValueStartPosition = *(int*)((ulong)(nint)ftsValue + 8uL);
			num3 = *(long*)ftsValue;
			char c = *(char*)((ulong)(nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, char*>)(*(ulong*)(*(long*)num3 + 8)))((nint)num3, *(uint*)((ulong)(nint)ftsValue + 8uL)) - 2uL);
			if (c == '\'' || c == '"')
			{
				int cattr2 = m_cattr;
				Attribute[] rgattr = m_rgattr;
				rgattr[cattr2].EndPosition = rgattr[cattr2].EndPosition + 1;
				cattr = m_cattr;
				rgattr = m_rgattr;
				rgattr[cattr].ValueStartPosition = rgattr[cattr].ValueStartPosition - 1;
			}
			if (m_rgattr[m_cattr].Value.Contains("<%"))
			{
				m_rgattr[m_cattr].Value = "";
			}
		}
		if (name == AttributeName.Lang || name == AttributeName.XmlLang)
		{
			Lang = m_rgattr[m_cattr].Value;
		}
		m_rgattr[m_cattr].Name = name;
		m_cattr++;
	}

	protected void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007EHtmlElementParser();
		}
		else
		{
			base.Finalize();
		}
	}

	public sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}
}
