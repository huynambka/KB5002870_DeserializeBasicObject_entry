using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Search.Query.LanguageResources;

public class WordBreaker : IDisposable
{
	private unsafe IGatherLanguageResourcePool2* m_pLanguageResources = null;

	private unsafe IWordBreaker* m_pWordBreaker = null;

	private unsafe IStemmer* m_pStemmer = null;

	private uint m_Locale;

	private ArrayList m_Tokens;

	private ArrayList m_CurrentTokenStems;

	private bool m_fNoStemming;

	private uint m_dwWordBreakerPoolInstanceId;

	private uint m_dwStemmerPoolInstanceId;

	private uint m_wbLocale;

	private uint m_stemmerLocale;

	private string m_strApplication;

	private bool m_fDisposed;

	private unsafe TextSource* m_pTextSource;

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public unsafe WordBreaker(IGatherLanguageResourcePool2* pLanguageResources, string strApplication, uint locale, [MarshalAs(UnmanagedType.U1)] bool fNoStemming)
	{
		//IL_0008: Expected I, but got I8
		//IL_0010: Expected I, but got I8
		//IL_0018: Expected I, but got I8
		//IL_003d: Expected I, but got I8
		//IL_005d: Expected I, but got I8
		//IL_008a: Expected I, but got I8
		//IL_00a4: Expected I, but got I8
		//IL_00a4: Expected I, but got I8
		//IL_00a4: Expected I, but got I8
		//IL_00d3: Expected I, but got I8
		//IL_00ed: Expected I, but got I8
		//IL_00ed: Expected I, but got I8
		//IL_00ed: Expected I, but got I8
		m_Locale = locale;
		m_CurrentTokenStems = null;
		m_fNoStemming = fNoStemming;
		m_fDisposed = false;
		m_pTextSource = null;
		base._002Ector();
		m_Tokens = null;
		m_pLanguageResources = pLanguageResources;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)pLanguageResources + 8)))((nint)pLanguageResources);
		m_dwWordBreakerPoolInstanceId = 0u;
		m_dwStemmerPoolInstanceId = 0u;
		m_strApplication = strApplication;
		ref byte reference = ref *(byte*)strApplication;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
		{
			uint num = 0u;
			IWordBreaker* pWordBreaker = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num3);
			int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, tagFULLPROPSPEC*, char*, uint*, uint*, char*, IWordBreaker**, int>)(*(ulong*)(*(long*)pLanguageResources + 24)))((nint)pLanguageResources, locale, null, null, &num3, &num, ptr, &pWordBreaker);
			if (num2 >= 0)
			{
				m_pWordBreaker = pWordBreaker;
				m_dwWordBreakerPoolInstanceId = num;
				m_wbLocale = num3;
			}
			else
			{
				Marshal.ThrowExceptionForHR(num2);
			}
			if (!m_fNoStemming)
			{
				IStemmer* pStemmer = null;
				num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, tagFULLPROPSPEC*, char*, uint*, uint*, char*, IStemmer**, int>)(*(ulong*)(*(long*)pLanguageResources + 40)))((nint)pLanguageResources, locale, null, null, &num3, &num, ptr, &pStemmer);
				if (num2 >= 0)
				{
					m_dwStemmerPoolInstanceId = num;
					m_stemmerLocale = num3;
					m_pStemmer = pStemmer;
				}
			}
		}
	}

	private void _007EWordBreaker()
	{
		DisposeObject(A_0: true);
	}

	private void _0021WordBreaker()
	{
		DisposeObject(A_0: false);
	}

	public ArrayList GetTokens()
	{
		return m_Tokens;
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public unsafe void BreakText(string strQuery)
	{
		//IL_002d: Expected I8, but got I
		//IL_0033: Expected I8, but got I
		//IL_0073: Expected I, but got I8
		//IL_0073: Expected I, but got I8
		//IL_007b: Expected I, but got I8
		ref byte reference = ref *(byte*)strQuery;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
		{
			m_Tokens = new ArrayList();
			uint num = (uint)global::_003CModule_003E.lstrlenW(ptr);
			char* ptr2 = ptr;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TextSource textSource);
			*(long*)(&textSource) = (nint)global::_003CModule_003E.__unep_0040_003FFillBuffer_0040TextSource_0040LanguageResources_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040_0024_0024FSAJPEAUtagTEXT_SOURCE_0040_0040_0040Z;
			System.Runtime.CompilerServices.Unsafe.As<TextSource, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref textSource, 8)) = (nint)ptr2;
			System.Runtime.CompilerServices.Unsafe.As<TextSource, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref textSource, 16)) = num;
			System.Runtime.CompilerServices.Unsafe.As<TextSource, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref textSource, 20)) = 0;
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out WordSink wordSink);
				global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ELanguageResources_002EWordSink_002E_007Bctor_007D(&wordSink, this, m_pStemmer);
				try
				{
					m_pTextSource = &textSource;
					IWordBreaker* pWordBreaker = m_pWordBreaker;
					int errorCode = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagTEXT_SOURCE*, IWordSink*, IPhraseSink*, int>)(*(ulong*)(*(long*)pWordBreaker + 32)))((nint)pWordBreaker, (tagTEXT_SOURCE*)(&textSource), (IWordSink*)(&wordSink), null);
					m_pTextSource = null;
					Marshal.ThrowExceptionForHR(errorCode);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<WordSink*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ELanguageResources_002EWordSink_002E_007Bdtor_007D), &wordSink);
					throw;
				}
				global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ELanguageResources_002EWordSink_002E_007Bdtor_007D(&wordSink);
				return;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TextSource*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ELanguageResources_002ETextSource_002E_007Bdtor_007D), &textSource);
				throw;
			}
		}
	}

	public unsafe void AddToken(uint cwc, char* pwcInBuf, uint cwcSrcLen, uint cwcSrcPos)
	{
		AddAltWordToCurrentToken(cwc, pwcInBuf, cwcSrcLen, cwcSrcPos, fStem: false);
		m_Tokens.Add(m_CurrentTokenStems);
		m_CurrentTokenStems = null;
	}

	public unsafe void AddAltWordToCurrentToken(uint cwc, char* pwcInBuf, uint cwcSrcLen, uint cwcSrcPos, [MarshalAs(UnmanagedType.U1)] bool fStem)
	{
		TokenTypes tokenType = (fStem ? ((TokenTypes)1) : ((TokenTypes)0));
		Token token = new Token(cwc, pwcInBuf, cwcSrcLen, cwcSrcPos, tokenType);
		if (m_CurrentTokenStems == null)
		{
			m_CurrentTokenStems = new ArrayList();
		}
		if (m_CurrentTokenStems.Contains(token))
		{
			if (fStem)
			{
				return;
			}
			m_CurrentTokenStems.Remove(token);
		}
		if (fStem)
		{
			m_CurrentTokenStems.Add(token);
		}
		else if (IsWordFromOriginalBuffer(cwc, pwcInBuf, cwcSrcLen, cwcSrcPos))
		{
			token.IsOriginalBuffer = true;
			m_CurrentTokenStems.Insert(0, token);
		}
		else
		{
			m_CurrentTokenStems.Add(token);
		}
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool IsNoiseWord(string strWord)
	{
		//IL_004a: Expected I, but got I8
		//IL_004a: Expected I, but got I8
		ref byte reference = ref *(byte*)m_strApplication;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
		{
			ref byte reference2 = ref *(byte*)strWord;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) != null)
			{
				reference2 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference2)));
			}
			fixed (char* ptr2 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference2))
			{
				IGatherLanguageResourcePool2* pLanguageResources = m_pLanguageResources;
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, char*, char*, char*, int>)(*(ulong*)(*(long*)pLanguageResources + 192)))((nint)pLanguageResources, m_wbLocale, null, ptr, ptr2);
				Marshal.ThrowExceptionForHR(num);
				return num == 0;
			}
		}
	}

	private unsafe void DisposeObject([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		//IL_006e: Expected I, but got I8
		//IL_0059: Expected I, but got I8
		//IL_00d4: Expected I, but got I8
		//IL_00bc: Expected I, but got I8
		//IL_00a7: Expected I, but got I8
		if (m_fDisposed)
		{
			return;
		}
		ref byte reference = ref *(byte*)m_strApplication;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
		{
			IWordBreaker* pWordBreaker = m_pWordBreaker;
			if (pWordBreaker != null)
			{
				if (m_pLanguageResources != null)
				{
					IGatherLanguageResourcePool2* pLanguageResources = m_pLanguageResources;
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, uint, char*, IWordBreaker*, int>)(*(ulong*)(*(long*)pLanguageResources + 32)))((nint)pLanguageResources, m_wbLocale, m_dwWordBreakerPoolInstanceId, ptr, pWordBreaker);
				}
				pWordBreaker = m_pWordBreaker;
				IWordBreaker* intPtr = pWordBreaker;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)intPtr + 16)))((nint)intPtr);
			}
			IStemmer* pStemmer = m_pStemmer;
			if (pStemmer != null)
			{
				if (m_pLanguageResources != null)
				{
					IGatherLanguageResourcePool2* pLanguageResources2 = m_pLanguageResources;
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, uint, char*, IStemmer*, int>)(*(ulong*)(*(long*)pLanguageResources2 + 48)))((nint)pLanguageResources2, m_stemmerLocale, m_dwStemmerPoolInstanceId, ptr, pStemmer);
				}
				pStemmer = m_pStemmer;
				IStemmer* intPtr2 = pStemmer;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)intPtr2 + 16)))((nint)intPtr2);
			}
			IGatherLanguageResourcePool2* pLanguageResources3 = m_pLanguageResources;
			if (pLanguageResources3 != null)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)pLanguageResources3 + 16)))((nint)pLanguageResources3);
			}
			m_fDisposed = true;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private unsafe bool IsWordFromOriginalBuffer(uint cwc, char* pwcInBuf, uint cwcSrcLen, uint cwcSrcPos)
	{
		//IL_004e: Expected I, but got I8
		//IL_0060: Expected I, but got I8
		//IL_0065: Expected I, but got I8
		if (cwcSrcLen != cwc)
		{
			return false;
		}
		TextSource* pTextSource = m_pTextSource;
		uint num = *(uint*)((ulong)(nint)pTextSource + 16uL);
		int num5;
		if (cwc <= num && cwcSrcPos <= num - cwc)
		{
			ulong num2 = *(ulong*)((ulong)(nint)pTextSource + 8uL);
			if ((ulong)(nint)pwcInBuf >= num2 && (ulong)((long)cwc * 2L + (nint)pwcInBuf) <= (ulong)((long)num * 2L + (long)num2))
			{
				return true;
			}
			ulong num3 = cwc;
			char* ptr = (char*)((ulong)((long)cwcSrcPos * 2L) + num2);
			char* ptr2 = pwcInBuf;
			if (0 >= num3)
			{
				goto IL_007d;
			}
			while (*ptr2 == *ptr)
			{
				ptr2 = (char*)((ulong)(nint)ptr2 + 2uL);
				ptr = (char*)((ulong)(nint)ptr + 2uL);
				num3--;
				if (0 < num3)
				{
					continue;
				}
				goto IL_007d;
			}
			int num4 = -1;
			if ((uint)(*ptr2) >= (uint)(*ptr))
			{
				num4 = -num4;
			}
			num5 = num4;
			goto IL_0080;
		}
		return false;
		IL_0080:
		return num5 == 0;
		IL_007d:
		num5 = 0;
		goto IL_0080;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			DisposeObject(A_0: true);
			return;
		}
		try
		{
			DisposeObject(A_0: false);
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

	~WordBreaker()
	{
		Dispose(A_0: false);
	}
}
