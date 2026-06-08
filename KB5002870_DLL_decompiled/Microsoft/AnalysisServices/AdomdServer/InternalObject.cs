using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

internal class InternalObject
{
	private protected unsafe MDObjectProxy* m_pProxy;

	internal unsafe InternalObject(global::IUnknown* in_pObj)
	{
		//IL_000e: Expected I, but got I8
		m_pProxy = null;
		SetObjectPtr(in_pObj);
	}

	internal unsafe InternalObject()
	{
		//IL_000e: Expected I, but got I8
		m_pProxy = null;
	}

	protected virtual void Finalize()
	{
		Dispose(fDestruction: true);
	}

	internal unsafe virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		//IL_001a: Expected I, but got I8
		//IL_0030: Expected I, but got I8
		//IL_0045: Expected I, but got I8
		//IL_004e: Expected I, but got I8
		MDObjectProxy* pProxy = m_pProxy;
		if (pProxy != null)
		{
			MDObjectProxy* intPtr = pProxy;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 424)))((nint)intPtr);
			MDObjectProxy* pProxy2 = m_pProxy;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)pProxy2 + 432)))((nint)pProxy2);
			pProxy = m_pProxy;
			MDObjectProxy* intPtr2 = pProxy;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)intPtr2 + 16)))((nint)intPtr2);
			m_pProxy = null;
		}
		GC.SuppressFinalize(this);
	}

	internal void Dispose()
	{
		Dispose(fDestruction: false);
	}

	internal unsafe void GetObjectPtr(global::IUnknown** out_ppObj)
	{
		//IL_0026: Expected I, but got I8
		if (m_pProxy != null)
		{
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			MDObjectProxy* pProxy = m_pProxy;
			int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, global::IUnknown**, int>)(*(ulong*)(*(long*)pProxy + 440)))((nint)pProxy, out_ppObj);
			if (num < 0)
			{
				throw new AdomdException(num, revertToErrorCount);
			}
		}
	}

	internal unsafe void SetObjectPtr(global::IUnknown* in_pObj)
	{
		//IL_0111: Expected I, but got I8
		//IL_0038: Expected I, but got I8
		//IL_003f: Expected I, but got I8
		//IL_0062: Expected I, but got I8
		//IL_0082: Expected I, but got I8
		//IL_00b5: Expected I, but got I8
		//IL_00b5: Expected I, but got I8
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonateBase mDAutoUnImpersonateBase);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDObjectProxy_003E pFComPtr_003CMDObjectProxy_003E);
		if (m_pProxy == null)
		{
			if (in_pObj == null)
			{
				goto IL_0123;
			}
			MDManagedCallContext* ptr = global::_003CModule_003E.PFThreadContext_002EGetManagedCallContext(global::_003CModule_003E.PFThreadContext_002EGetThreadContextFast());
			if (ptr == null)
			{
				throw new AdomdException(-1053884415);
			}
			MDContext* ptr2 = (MDContext*)(*(ulong*)((ulong)(nint)ptr + 16uL));
			MDXUtils* ptr3 = (MDXUtils*)(*(ulong*)((ulong)(nint)ptr + 24uL));
			global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bctor_007D(&mDAutoUnImpersonateBase);
			try
			{
				if (ptr2 != null)
				{
					global::_003CModule_003E.MDAutoUnImpersonateBase_002EEnter(&mDAutoUnImpersonateBase, ptr2);
					ptr3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr2 + 496)))((nint)ptr2);
				}
				global::_003CModule_003E.PFComPtr_003CMDObjectProxy_003E_002E_007Bctor_007D(&pFComPtr_003CMDObjectProxy_003E);
				try
				{
					int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDObjectProxy**, int>)(*(ulong*)(*(long*)ptr3 + 264)))((nint)ptr3, global::_003CModule_003E.PFComPtrWithParent_003CMDObjectProxy_003E_002E_0026((PFComPtrWithParent_003CMDObjectProxy_003E*)(&pFComPtr_003CMDObjectProxy_003E)));
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					MDObjectProxy* ptr4 = (m_pProxy = global::_003CModule_003E.PFComPtrWithParent_003CMDObjectProxy_003E_002EDetach((PFComPtrWithParent_003CMDObjectProxy_003E*)(&pFComPtr_003CMDObjectProxy_003E)));
					int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, global::IUnknown*, int>)(*(ulong*)(*(long*)ptr4 + 416)))((nint)ptr4, ptr2, null);
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount);
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDObjectProxy_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDObjectProxy_003E_002E_007Bdtor_007D), &pFComPtr_003CMDObjectProxy_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDObjectProxy_003E_002E_007Bdtor_007D(&pFComPtr_003CMDObjectProxy_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonateBase*, void>)(&global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D), &mDAutoUnImpersonateBase);
				throw;
			}
			global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D(&mDAutoUnImpersonateBase);
		}
		MDObjectProxy* pProxy = m_pProxy;
		int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, global::IUnknown*, int>)(*(ulong*)(*(long*)pProxy + 448)))((nint)pProxy, in_pObj);
		if (num3 < 0)
		{
			throw new AdomdException(num3, revertToErrorCount);
		}
		goto IL_0123;
		IL_0123:
		try
		{
			try
			{
				return;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDObjectProxy_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDObjectProxy_003E_002E_007Bdtor_007D), &pFComPtr_003CMDObjectProxy_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonateBase*, void>)(&global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D), &mDAutoUnImpersonateBase);
			throw;
		}
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
