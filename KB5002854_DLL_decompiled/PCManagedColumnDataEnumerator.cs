using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.AdomdServer;

internal sealed class PCManagedColumnDataEnumerator : IEnumerator<string>
{
	private unsafe MDContext* m_pCtx;

	private string m_strTableName;

	private string m_strColumnName;

	private string m_strCurrentValue;

	private long m_iPosition;

	private long m_cRecords;

	private long m_cMaxRecords;

	private unsafe PFIXMEnumerator* m_pEnumerator;

	private unsafe PFIXMValueLookup* m_pValueLookup;

	public sealed override string Current => m_strCurrentValue;

	public unsafe PCManagedColumnDataEnumerator(MDContext* in_rCtx, string in_strTableName, string in_strColumnName, long in_cMaxRecords)
	{
		//IL_0042: Expected I, but got I8
		//IL_004a: Expected I, but got I8
		m_pCtx = in_rCtx;
		m_strTableName = in_strTableName;
		m_strColumnName = in_strColumnName;
		m_strCurrentValue = null;
		m_iPosition = 0L;
		m_cRecords = 0L;
		m_cMaxRecords = in_cMaxRecords;
		m_pEnumerator = null;
		m_pValueLookup = null;
		PrepareNativeEnumerator();
	}

	protected sealed void Finalize()
	{
		Dispose(fDisposing: false);
	}

	protected unsafe void Dispose([MarshalAs(UnmanagedType.U1)] bool fDisposing)
	{
		//IL_0008: Expected I, but got I8
		//IL_001f: Expected I, but got I8
		//IL_0028: Expected I, but got I8
		//IL_003f: Expected I, but got I8
		//IL_0048: Expected I, but got I8
		m_pCtx = null;
		PFIXMEnumerator* pEnumerator = m_pEnumerator;
		if (pEnumerator != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)pEnumerator + 16)))((nint)pEnumerator);
			m_pEnumerator = null;
		}
		PFIXMValueLookup* pValueLookup = m_pValueLookup;
		if (pValueLookup != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)pValueLookup + 16)))((nint)pValueLookup);
			m_pValueLookup = null;
		}
	}

	public sealed void Dispose()
	{
		Dispose(fDisposing: true);
		GC.SuppressFinalize(this);
	}

	[SpecialName]
	object IEnumerator.get_Current()
	{
		return Current;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe sealed bool MoveNext()
	{
		//IL_0037: Expected I, but got I8
		//IL_0066: Expected I, but got I8
		if (m_iPosition < m_cRecords)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFValueBase* ptr);
			while (m_iPosition < m_cMaxRecords)
			{
				PFIXMEnumerator* pEnumerator = m_pEnumerator;
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)pEnumerator + 424)))((nint)pEnumerator);
				m_iPosition++;
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				PFIXMValueLookup* pValueLookup = m_pValueLookup;
				int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, PFValueBase**, int>)(*(ulong*)(*(long*)pValueLookup + 24)))((nint)pValueLookup, num, &ptr);
				if (num2 >= 0)
				{
					if (global::_003CModule_003E._003FGetType_0040PFValueBase_0040_0040_0024_0024FQEBA_003FAW4PF_ValueType_0040_0040XZ(ptr) != 1)
					{
						if (m_iPosition >= m_cRecords)
						{
							break;
						}
						continue;
					}
					m_strCurrentValue = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)global::_003CModule_003E.PFValueBase_002EGetString(ptr)));
					return true;
				}
				throw new AdomdException(num2, revertToErrorCount);
			}
		}
		m_strCurrentValue = null;
		return false;
	}

	public unsafe sealed void Reset()
	{
		//IL_0015: Expected I, but got I8
		//IL_003c: Expected I, but got I8
		PFIXMEnumerator* pEnumerator = m_pEnumerator;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)pEnumerator + 416)))((nint)pEnumerator);
		m_strCurrentValue = null;
		m_iPosition = 0L;
		PFIXMEnumerator* pEnumerator2 = m_pEnumerator;
		m_cRecords = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long>)(*(ulong*)(*(long*)pEnumerator2 + 440)))((nint)pEnumerator2);
	}

	private unsafe void PrepareNativeEnumerator()
	{
		//IL_0023: Expected I, but got I8
		//IL_0068: Expected I, but got I8
		//IL_0068: Expected I, but got I8
		//IL_00a6: Expected I, but got I8
		//IL_00eb: Expected I, but got I8
		//IL_00eb: Expected I, but got I8
		//IL_0132: Expected I, but got I8
		//IL_0134: Expected I8, but got I
		//IL_015e: Expected I, but got I8
		//IL_015e: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
		global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPFIXMEnumerator_003E pFComPtr_003CPFIXMEnumerator_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPFIXMValueLookup_003E pFComPtr_003CPFIXMValueLookup_003E);
		try
		{
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.MDContext_002EGetStringAlloc(m_pCtx), null);
			if (num < 0)
			{
				throw new AdomdException(num, revertToErrorCount);
			}
			ref byte reference = ref *(byte*)m_strTableName;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
			{
				reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
			}
			fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
			{
				try
				{
					long revertToErrorCount2 = global::_003CModule_003E.PFGetErrorsCount();
					int num2 = global::_003CModule_003E.PFString_002ESet(&pFString, (ushort*)ptr, m_strTableName.Length, null, null);
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount2);
					}
				}
				catch
				{
					//try-fault
					ptr = null;
					throw;
				}
			}
			global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString2);
			try
			{
				long revertToErrorCount3 = global::_003CModule_003E.PFGetErrorsCount();
				int num3 = global::_003CModule_003E.PFString_002EInit(&pFString2, global::_003CModule_003E.MDContext_002EGetStringAlloc(m_pCtx), null);
				if (num3 < 0)
				{
					throw new AdomdException(num3, revertToErrorCount3);
				}
				ref byte reference2 = ref *(byte*)m_strColumnName;
				if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) != null)
				{
					reference2 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference2)));
				}
				fixed (char* ptr2 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference2))
				{
					try
					{
						long revertToErrorCount4 = global::_003CModule_003E.PFGetErrorsCount();
						int num4 = global::_003CModule_003E.PFString_002ESet(&pFString2, (ushort*)ptr2, m_strColumnName.Length, null, null);
						if (num4 < 0)
						{
							throw new AdomdException(num4, revertToErrorCount4);
						}
					}
					catch
					{
						//try-fault
						ptr2 = null;
						throw;
					}
				}
				global::_003CModule_003E.PFComPtr_003CPFIXMEnumerator_003E_002E_007Bctor_007D(&pFComPtr_003CPFIXMEnumerator_003E);
				try
				{
					global::_003CModule_003E.PFComPtr_003CPFIXMValueLookup_003E_002E_007Bctor_007D(&pFComPtr_003CPFIXMValueLookup_003E);
					try
					{
						long revertToErrorCount5 = global::_003CModule_003E.PFGetErrorsCount();
						MDContext* pCtx = m_pCtx;
						long num5 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)pCtx + 496)))((nint)pCtx);
						int num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PFString*, PFString*, PFIXMEnumerator**, PFIXMValueLookup**, int>)(*(ulong*)(*(long*)num5 + 496)))((nint)num5, m_pCtx, &pFString, &pFString2, global::_003CModule_003E.PFComPtrWithParent_003CPFIXMEnumerator_003E_002E_0026((PFComPtrWithParent_003CPFIXMEnumerator_003E*)(&pFComPtr_003CPFIXMEnumerator_003E)), global::_003CModule_003E.PFComPtrWithParent_003CPFIXMValueLookup_003E_002E_0026((PFComPtrWithParent_003CPFIXMValueLookup_003E*)(&pFComPtr_003CPFIXMValueLookup_003E)));
						if (num6 < 0)
						{
							throw new AdomdException(num6, revertToErrorCount5);
						}
						m_pEnumerator = global::_003CModule_003E.PFComPtrWithParent_003CPFIXMEnumerator_003E_002EDetach((PFComPtrWithParent_003CPFIXMEnumerator_003E*)(&pFComPtr_003CPFIXMEnumerator_003E));
						m_pValueLookup = global::_003CModule_003E.PFComPtrWithParent_003CPFIXMValueLookup_003E_002EDetach((PFComPtrWithParent_003CPFIXMValueLookup_003E*)(&pFComPtr_003CPFIXMValueLookup_003E));
						Reset();
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPFIXMValueLookup_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPFIXMValueLookup_003E_002E_007Bdtor_007D), &pFComPtr_003CPFIXMValueLookup_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CPFIXMValueLookup_003E_002E_007Bdtor_007D(&pFComPtr_003CPFIXMValueLookup_003E);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPFIXMEnumerator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPFIXMEnumerator_003E_002E_007Bdtor_007D), &pFComPtr_003CPFIXMEnumerator_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPFIXMEnumerator_003E_002E_007Bdtor_007D(&pFComPtr_003CPFIXMEnumerator_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString2);
				throw;
			}
			global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString2);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
			throw;
		}
		global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
		try
		{
			try
			{
				try
				{
					try
					{
						return;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPFIXMValueLookup_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPFIXMValueLookup_003E_002E_007Bdtor_007D), &pFComPtr_003CPFIXMValueLookup_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPFIXMEnumerator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPFIXMEnumerator_003E_002E_007Bdtor_007D), &pFComPtr_003CPFIXMEnumerator_003E);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString2);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
			throw;
		}
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
