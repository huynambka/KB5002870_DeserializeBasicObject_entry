using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

internal sealed class LocalConnection : InternalObject, IDisposable
{
	private bool m_fReadingStream;

	private bool m_fWritingStream;

	private bool m_fJsonRequest;

	protected sealed override void Finalize()
	{
		try
		{
			base.Dispose(fDestruction: true);
		}
		catch
		{
			//try-fault
			base.Finalize();
			throw;
		}
		base.Dispose(fDestruction: true);
	}

	public sealed override void Dispose()
	{
		base.Dispose(fDestruction: false);
	}

	internal LocalConnection()
	{
		try
		{
			m_fReadingStream = false;
			m_fWritingStream = false;
			m_fJsonRequest = false;
			return;
		}
		catch
		{
			//try-fault
			base._007Bdtor_007D();
			throw;
		}
	}

	internal void SetJsonRequest([MarshalAs(UnmanagedType.U1)] bool in_fJsonRequest)
	{
		m_fJsonRequest = in_fJsonRequest;
	}

	internal void StreamClose()
	{
	}

	internal unsafe void StreamCloseBase()
	{
		//IL_0044: Expected I, but got I8
		//IL_0067: Expected I, but got I8
		//IL_0083: Expected I, but got I8
		//IL_0098: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCLocalRequest_003E pFComPtr_003CPCLocalRequest_003E);
		if (m_fReadingStream || m_fWritingStream)
		{
			global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bctor_007D(&pFComPtr_003CPCLocalRequest_003E);
			try
			{
				GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_0026((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E)));
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				_PFNoAddRefReleaseOnPFComPtr_003CPCLocalRequest_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002D_003E((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E));
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 464)))((nint)intPtr);
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				_PFNoAddRefReleaseOnPFComPtr_003CPCLocalRequest_003E* intPtr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002D_003E((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E));
				global::_003CModule_003E.PCExecutionContext_002ESetInternalTomRequest(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*>)(*(ulong*)(*(long*)intPtr2 + 480)))((nint)intPtr2), false);
				_PFNoAddRefReleaseOnPFComPtr_003CPCLocalRequest_003E* intPtr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002D_003E((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E));
				int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr3 + 424)))((nint)intPtr3);
				if (num2 < 0)
				{
					throw new AdomdException(num2, revertToErrorCount);
				}
				SetObjectPtr(null);
				m_fReadingStream = false;
				m_fWritingStream = false;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCLocalRequest_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bdtor_007D), &pFComPtr_003CPCLocalRequest_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bdtor_007D(&pFComPtr_003CPCLocalRequest_003E);
		}
		try
		{
			return;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCLocalRequest_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bdtor_007D), &pFComPtr_003CPCLocalRequest_003E);
			throw;
		}
	}

	internal unsafe int StreamRead(void* pDest, long offset, long size)
	{
		//Discarded unreachable code: IL_00d0
		//IL_0084: Expected I, but got I8
		//IL_0084: Expected I, but got I8
		if (m_fReadingStream && pDest != null && size != 0L)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCLocalRequest_003E pFComPtr_003CPCLocalRequest_003E);
			global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bctor_007D(&pFComPtr_003CPCLocalRequest_003E);
			int result;
			try
			{
				GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_0026((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E)));
				if (global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_0021((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E)))
				{
					throw new ArgumentException();
				}
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				int num = VerifyTransaction(global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002EPEAVPCLocalRequest_0040_0040((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				uint num2 = 0u;
				uint num3 = (uint)size;
				_PFNoAddRefReleaseOnPFComPtr_003CPCLocalRequest_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002D_003E((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E));
				int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void*, uint, uint*, int>)(*(ulong*)(*(long*)ptr + 472)))((nint)ptr, (void*)((nint)pDest + offset), num3, &num2);
				if (num4 < 0)
				{
					throw new AdomdException(num4, revertToErrorCount);
				}
				int num5 = VerifyTransaction(global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002EPEAVPCLocalRequest_0040_0040((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E)));
				if (num5 < 0)
				{
					throw new AdomdException(num5, revertToErrorCount);
				}
				result = (int)num2;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCLocalRequest_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bdtor_007D), &pFComPtr_003CPCLocalRequest_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bdtor_007D(&pFComPtr_003CPCLocalRequest_003E);
			return result;
		}
		throw new ArgumentException();
	}

	internal unsafe void StreamWrite(void* pSrc, long offset, long size)
	{
		//IL_003a: Expected I, but got I8
		//IL_0041: Expected I, but got I8
		//IL_0048: Expected I, but got I8
		//IL_01e8: Expected I, but got I8
		//IL_01e8: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		//IL_00a5: Expected I, but got I8
		//IL_00f8: Expected I, but got I8
		//IL_010d: Expected I, but got I8
		//IL_0129: Expected I, but got I8
		//IL_0142: Expected I, but got I8
		if (pSrc == null)
		{
			throw new ArgumentException();
		}
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		if (!m_fWritingStream)
		{
			MDManagedCallContext* ptr = global::_003CModule_003E.PFThreadContext_002EGetManagedCallContext(global::_003CModule_003E.PFThreadContext_002EGetThreadContextFast());
			if (ptr == null)
			{
				throw new AdomdException(-1053884415);
			}
			PCExecutionContext* ptr2 = (PCExecutionContext*)(*(ulong*)((ulong)(nint)ptr + 8uL));
			MDContext* ptr3 = (MDContext*)(*(ulong*)((ulong)(nint)ptr + 16uL));
			MDXUtils* ptr4 = (MDXUtils*)(*(ulong*)((ulong)(nint)ptr + 24uL));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonateBase mDAutoUnImpersonateBase);
			global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bctor_007D(&mDAutoUnImpersonateBase);
			try
			{
				if (ptr3 != null)
				{
					global::_003CModule_003E.MDAutoUnImpersonateBase_002EEnter(&mDAutoUnImpersonateBase, ptr3);
					ptr4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr3 + 496)))((nint)ptr3);
					ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr3);
				}
				else if (!m_fJsonRequest)
				{
					throw new ArgumentException();
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCLocalRequest_003E pFComPtr_003CPCLocalRequest_003E);
				global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bctor_007D(&pFComPtr_003CPCLocalRequest_003E);
				try
				{
					int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, PCLocalRequest**, int>)(*(ulong*)(*(long*)ptr4 + 136)))((nint)ptr4, ptr2, global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_0026((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E)));
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					global::_003CModule_003E.PCLocalRequest_002ESetJsonRequest((PCLocalRequest*)global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002D_003E((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E)), m_fJsonRequest);
					if (m_fJsonRequest)
					{
						global::_003CModule_003E.PCLocalRequest_002ESetClientIdentity((PCLocalRequest*)global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002D_003E((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E)), global::_003CModule_003E.PCExecutionContext_002EGetClientIdentity(ptr2));
					}
					_PFNoAddRefReleaseOnPFComPtr_003CPCLocalRequest_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002D_003E((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E));
					PCClientRequest* ptr5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCClientRequest*>)(*(ulong*)(*(long*)intPtr + 440)))((nint)intPtr);
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte, void>)(*(ulong*)(*(long*)ptr5 + 448)))((nint)ptr5, 1);
					_PFNoAddRefReleaseOnPFComPtr_003CPCLocalRequest_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002D_003E((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E));
					int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte, int>)(*(ulong*)(*(long*)ptr6 + 448)))((nint)ptr6, 0);
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount);
					}
					SetObjectPtr((global::IUnknown*)(*(ulong*)(&pFComPtr_003CPCLocalRequest_003E)));
					m_fWritingStream = true;
					m_fReadingStream = true;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCLocalRequest_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bdtor_007D), &pFComPtr_003CPCLocalRequest_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bdtor_007D(&pFComPtr_003CPCLocalRequest_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonateBase*, void>)(&global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D), &mDAutoUnImpersonateBase);
				throw;
			}
			global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D(&mDAutoUnImpersonateBase);
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCLocalRequest_003E pFComPtr_003CPCLocalRequest_003E2);
		global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bctor_007D(&pFComPtr_003CPCLocalRequest_003E2);
		try
		{
			GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_0026((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E2)));
			if (global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_0021((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E2)))
			{
				throw new ArgumentException();
			}
			int num3 = VerifyTransaction(global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002EPEAVPCLocalRequest_0040_0040((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E2)));
			if (num3 < 0)
			{
				throw new AdomdException(num3, revertToErrorCount);
			}
			uint num4 = 0u;
			uint num5 = (uint)size;
			_PFNoAddRefReleaseOnPFComPtr_003CPCLocalRequest_003E* ptr7 = global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002D_003E((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E2));
			int num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void*, uint, uint*, int>)(*(ulong*)(*(long*)ptr7 + 456)))((nint)ptr7, (void*)((nint)pSrc + offset), num5, &num4);
			if (num6 < 0)
			{
				throw new AdomdException(num6, revertToErrorCount);
			}
			int num7 = VerifyTransaction(global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002EPEAVPCLocalRequest_0040_0040((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E2)));
			if (num7 < 0)
			{
				throw new AdomdException(num7, revertToErrorCount);
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCLocalRequest_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bdtor_007D), &pFComPtr_003CPCLocalRequest_003E2);
			throw;
		}
		global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bdtor_007D(&pFComPtr_003CPCLocalRequest_003E2);
		try
		{
			return;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCLocalRequest_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bdtor_007D), &pFComPtr_003CPCLocalRequest_003E2);
			throw;
		}
	}

	internal unsafe void StreamWriteEndOfMessage()
	{
		//IL_0059: Expected I, but got I8
		//IL_009e: Expected I, but got I8
		//IL_00b3: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCLocalRequest_003E pFComPtr_003CPCLocalRequest_003E);
		if (m_fWritingStream)
		{
			global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bctor_007D(&pFComPtr_003CPCLocalRequest_003E);
			try
			{
				GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_0026((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E)));
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				int num = VerifyTransaction(global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002EPEAVPCLocalRequest_0040_0040((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				_PFNoAddRefReleaseOnPFComPtr_003CPCLocalRequest_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002D_003E((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E));
				int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 464)))((nint)intPtr);
				if (num2 < 0)
				{
					throw new AdomdException(num2, revertToErrorCount);
				}
				int num3 = VerifyTransaction(global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002EPEAVPCLocalRequest_0040_0040((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E)));
				if (num3 < 0)
				{
					throw new AdomdException(num3, revertToErrorCount);
				}
				if (!m_fReadingStream)
				{
					_PFNoAddRefReleaseOnPFComPtr_003CPCLocalRequest_003E* intPtr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002D_003E((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E));
					int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 424)))((nint)intPtr2);
					if (num4 < 0)
					{
						throw new AdomdException(num4, revertToErrorCount);
					}
					SetObjectPtr(null);
				}
				m_fWritingStream = false;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCLocalRequest_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bdtor_007D), &pFComPtr_003CPCLocalRequest_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bdtor_007D(&pFComPtr_003CPCLocalRequest_003E);
		}
		try
		{
			return;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCLocalRequest_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bdtor_007D), &pFComPtr_003CPCLocalRequest_003E);
			throw;
		}
	}

	internal void StreamWriteSoapActionHeder()
	{
	}

	internal unsafe void StreamSkip()
	{
		//IL_005e: Expected I, but got I8
		//IL_0073: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCLocalRequest_003E pFComPtr_003CPCLocalRequest_003E);
		if (m_fReadingStream)
		{
			global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bctor_007D(&pFComPtr_003CPCLocalRequest_003E);
			try
			{
				GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_0026((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E)));
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				int num = VerifyTransaction(global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002EPEAVPCLocalRequest_0040_0040((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				if (!m_fWritingStream)
				{
					_PFNoAddRefReleaseOnPFComPtr_003CPCLocalRequest_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCLocalRequest_003E_002E_002D_003E((PFComPtrWithParent_003CPCLocalRequest_003E*)(&pFComPtr_003CPCLocalRequest_003E));
					int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 424)))((nint)intPtr);
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount);
					}
					SetObjectPtr(null);
				}
				m_fReadingStream = false;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCLocalRequest_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bdtor_007D), &pFComPtr_003CPCLocalRequest_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bdtor_007D(&pFComPtr_003CPCLocalRequest_003E);
		}
		try
		{
			return;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCLocalRequest_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCLocalRequest_003E_002E_007Bdtor_007D), &pFComPtr_003CPCLocalRequest_003E);
			throw;
		}
	}

	internal void StreamFlush()
	{
	}

	internal unsafe int VerifyTransaction(PCLocalRequest* in_pLocalRequest)
	{
		//IL_0018: Expected I, but got I8
		//IL_0030: Expected I, but got I8
		//IL_0046: Expected I, but got I8
		//IL_0046: Expected I, but got I8
		if (!m_fJsonRequest)
		{
			PCSession* ptr = global::_003CModule_003E.PCExecutionContext_002EGetPCSession(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*>)(*(ulong*)(*(long*)in_pLocalRequest + 480)))((nint)in_pLocalRequest));
			if (0L == (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCTransaction*>)(*(ulong*)(*(long*)ptr + 928)))((nint)ptr))
			{
				return global::_003CModule_003E.PFRaiseError(global::_003CModule_003E.PFSetLastError(-1056309078, null, null, 268435471uL));
			}
		}
		return 0;
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
