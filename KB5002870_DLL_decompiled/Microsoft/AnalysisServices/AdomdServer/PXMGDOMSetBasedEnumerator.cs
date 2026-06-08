using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

internal class PXMGDOMSetBasedEnumerator : InternalObject
{
	internal bool m_fEndOfSet;

	internal PXMGDOMSetBasedCollection m_mpParentCollection;

	internal InternalObject m_mpStaticTuple;

	internal InternalObject m_mpTupleInfo;

	internal InternalObject m_mpSet;

	protected override void Finalize()
	{
		try
		{
			Dispose(fDestruction: true);
		}
		catch
		{
			//try-fault
			base.Finalize();
			throw;
		}
		base.Dispose(fDestruction: true);
	}

	internal unsafe void Reset()
	{
		//IL_0058: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDITupleIterator_003E pFComPtr_003CMDITupleIterator_003E);
		global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bctor_007D(&pFComPtr_003CMDITupleIterator_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDITuple_003E pFComPtr_003CMDITuple_003E);
		try
		{
			GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDITupleIterator_003E_002E_0026((PFComPtrWithParent_003CMDITupleIterator_003E*)(&pFComPtr_003CMDITupleIterator_003E)));
			global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bctor_007D(&pFComPtr_003CMDITuple_003E);
			try
			{
				m_mpStaticTuple.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDITuple_003E_002E_0026((PFComPtrWithParent_003CMDITuple_003E*)(&pFComPtr_003CMDITuple_003E)));
				m_fEndOfSet = false;
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				_PFNoAddRefReleaseOnPFComPtr_003CMDITupleIterator_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CMDITupleIterator_003E_002E_002D_003E((PFComPtrWithParent_003CMDITupleIterator_003E*)(&pFComPtr_003CMDITupleIterator_003E));
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDITuple*, int>)(*(ulong*)(*(long*)ptr + 40)))((nint)ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDITuple_003E_002E_002EPEAVMDITuple_0040_0040((PFComPtrWithParent_003CMDITuple_003E*)(&pFComPtr_003CMDITuple_003E)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITuple_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bdtor_007D(&pFComPtr_003CMDITuple_003E);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITupleIterator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITupleIterator_003E);
			throw;
		}
		global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bdtor_007D(&pFComPtr_003CMDITupleIterator_003E);
		try
		{
			try
			{
				return;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITuple_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITupleIterator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITupleIterator_003E);
			throw;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe bool MoveNext()
	{
		//Discarded unreachable code: IL_00a8
		//IL_0052: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDITupleIterator_003E pFComPtr_003CMDITupleIterator_003E);
		global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bctor_007D(&pFComPtr_003CMDITupleIterator_003E);
		byte result;
		try
		{
			GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDITupleIterator_003E_002E_0026((PFComPtrWithParent_003CMDITupleIterator_003E*)(&pFComPtr_003CMDITupleIterator_003E)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDITuple_003E pFComPtr_003CMDITuple_003E);
			global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bctor_007D(&pFComPtr_003CMDITuple_003E);
			try
			{
				m_mpStaticTuple.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDITuple_003E_002E_0026((PFComPtrWithParent_003CMDITuple_003E*)(&pFComPtr_003CMDITuple_003E)));
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				_PFNoAddRefReleaseOnPFComPtr_003CMDITupleIterator_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CMDITupleIterator_003E_002E_002D_003E((PFComPtrWithParent_003CMDITupleIterator_003E*)(&pFComPtr_003CMDITupleIterator_003E));
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDITuple*, int>)(*(ulong*)(*(long*)ptr + 48)))((nint)ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDITuple_003E_002E_002EPEAVMDITuple_0040_0040((PFComPtrWithParent_003CMDITuple_003E*)(&pFComPtr_003CMDITuple_003E)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result = ((!(m_fEndOfSet = ((0 != num) ? true : false))) ? ((byte)1) : ((byte)0));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITuple_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bdtor_007D(&pFComPtr_003CMDITuple_003E);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITupleIterator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITupleIterator_003E);
			throw;
		}
		global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bdtor_007D(&pFComPtr_003CMDITupleIterator_003E);
		return result != 0;
	}

	internal unsafe object GetCurrent()
	{
		//Discarded unreachable code: IL_0178
		//IL_009f: Expected I, but got I8
		//IL_00a0: Expected I8, but got I
		//IL_00c3: Expected I, but got I8
		//IL_00c3: Expected I, but got I8
		//IL_00d9: Expected I, but got I8
		if (m_fEndOfSet)
		{
			throw new IndexOutOfRangeException();
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDITupleIterator_003E pFComPtr_003CMDITupleIterator_003E);
		global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bctor_007D(&pFComPtr_003CMDITupleIterator_003E);
		Tuple tuple;
		try
		{
			GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDITupleIterator_003E_002E_0026((PFComPtrWithParent_003CMDITupleIterator_003E*)(&pFComPtr_003CMDITupleIterator_003E)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDITuple_003E pFComPtr_003CMDITuple_003E);
			global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bctor_007D(&pFComPtr_003CMDITuple_003E);
			try
			{
				m_mpStaticTuple.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDITuple_003E_002E_0026((PFComPtrWithParent_003CMDITuple_003E*)(&pFComPtr_003CMDITuple_003E)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSonarRegistrySet_003E pFComPtr_003CMDSonarRegistrySet_003E);
				global::_003CModule_003E.PFComPtr_003CMDSonarRegistrySet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSonarRegistrySet_003E);
				try
				{
					m_mpSet.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDSonarRegistrySet_003E_002E_0026((PFComPtrWithParent_003CMDSonarRegistrySet_003E*)(&pFComPtr_003CMDSonarRegistrySet_003E)));
					MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
					try
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDITupleInfo_003E pFComPtr_003CMDITupleInfo_003E);
						global::_003CModule_003E.PFComPtr_003CMDITupleInfo_003E_002E_007Bctor_007D(&pFComPtr_003CMDITupleInfo_003E);
						try
						{
							m_mpTupleInfo.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDITupleInfo_003E_002E_0026((PFComPtrWithParent_003CMDITupleInfo_003E*)(&pFComPtr_003CMDITupleInfo_003E)));
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFTuple_003E pFComPtr_003CMDFTuple_003E);
							global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bctor_007D(&pFComPtr_003CMDFTuple_003E);
							try
							{
								long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
								long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
								int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDITuple*, MDITupleInfo*, MDFTuple**, int>)(*(ulong*)(*(long*)num + 88)))((nint)num, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDITuple_003E_002E_002EPEAVMDITuple_0040_0040((PFComPtrWithParent_003CMDITuple_003E*)(&pFComPtr_003CMDITuple_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDITupleInfo_003E_002E_002EPEAVMDITupleInfo_0040_0040((PFComPtrWithParent_003CMDITupleInfo_003E*)(&pFComPtr_003CMDITupleInfo_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002E_0026((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E)));
								if (num2 < 0)
								{
									throw new AdomdException(num2, revertToErrorCount);
								}
								tuple = new Tuple((MDFTuple*)(*(ulong*)(&pFComPtr_003CMDFTuple_003E)));
								tuple.m_set = new InternalObject((global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CMDSonarRegistrySet_003E_002E_002EPEAVMDSonarRegistrySet_0040_0040((PFComPtrWithParent_003CMDSonarRegistrySet_003E*)(&pFComPtr_003CMDSonarRegistrySet_003E)));
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFTuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFTuple_003E);
								throw;
							}
							global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFTuple_003E);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITupleInfo_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITupleInfo_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITupleInfo_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDITupleInfo_003E_002E_007Bdtor_007D(&pFComPtr_003CMDITupleInfo_003E);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
						throw;
					}
					global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSonarRegistrySet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSonarRegistrySet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSonarRegistrySet_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDSonarRegistrySet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSonarRegistrySet_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITuple_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bdtor_007D(&pFComPtr_003CMDITuple_003E);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITupleIterator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITupleIterator_003E);
			throw;
		}
		global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bdtor_007D(&pFComPtr_003CMDITupleIterator_003E);
		return tuple;
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
	internal unsafe PXMGDOMSetBasedEnumerator(PXMGDOMSetBasedCollection parentCollection)
	{
		//IL_005b: Expected I, but got I8
		//IL_005d: Expected I8, but got I
		//IL_007e: Expected I, but got I8
		//IL_007e: Expected I, but got I8
		//IL_00b8: Expected I, but got I8
		//IL_00ba: Expected I8, but got I
		//IL_00d8: Expected I, but got I8
		//IL_00d8: Expected I, but got I8
		//IL_0120: Expected I, but got I8
		//IL_016a: Expected I, but got I8
		//IL_01af: Expected I, but got I8
		try
		{
			m_fEndOfSet = true;
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			m_mpParentCollection = parentCollection;
			MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSonarRegistrySet_003E pFComPtr_003CMDSonarRegistrySet_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDITupleIterator_003E pFComPtr_003CMDITupleIterator_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDITupleInfo_003E pFComPtr_003CMDITupleInfo_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDITuple_003E pFComPtr_003CMDITuple_003E);
			try
			{
				global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E);
				try
				{
					m_mpParentCollection.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
					global::_003CModule_003E.PFComPtr_003CMDSonarRegistrySet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSonarRegistrySet_003E);
					try
					{
						long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDSet*, MDSonarRegistrySet**, int>)(*(ulong*)(*(long*)num + 176)))((nint)num, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDSonarRegistrySet_003E_002E_0026((PFComPtrWithParent_003CMDSonarRegistrySet_003E*)(&pFComPtr_003CMDSonarRegistrySet_003E)));
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount);
						}
						m_mpSet = new InternalObject((global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CMDSonarRegistrySet_003E_002E_002EPEAVMDSonarRegistrySet_0040_0040((PFComPtrWithParent_003CMDSonarRegistrySet_003E*)(&pFComPtr_003CMDSonarRegistrySet_003E)));
						global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bctor_007D(&pFComPtr_003CMDITupleIterator_003E);
						try
						{
							long num3 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
							int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDSet*, MDITupleIterator**, int>)(*(ulong*)(*(long*)num3 + 16)))((nint)num3, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDITupleIterator_003E_002E_0026((PFComPtrWithParent_003CMDITupleIterator_003E*)(&pFComPtr_003CMDITupleIterator_003E)));
							if (num4 < 0)
							{
								throw new AdomdException(num4, revertToErrorCount);
							}
							SetObjectPtr((global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CMDITupleIterator_003E_002E_002EPEAVMDITupleIterator_0040_0040((PFComPtrWithParent_003CMDITupleIterator_003E*)(&pFComPtr_003CMDITupleIterator_003E)));
							global::_003CModule_003E.PFComPtr_003CMDITupleInfo_003E_002E_007Bctor_007D(&pFComPtr_003CMDITupleInfo_003E);
							try
							{
								_PFNoAddRefReleaseOnPFComPtr_003CMDSet_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002D_003E((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E));
								int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDITupleInfo**, int>)(*(ulong*)(*(long*)ptr2 + 656)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDITupleInfo_003E_002E_0026((PFComPtrWithParent_003CMDITupleInfo_003E*)(&pFComPtr_003CMDITupleInfo_003E)));
								if (num5 < 0)
								{
									throw new AdomdException(num5, revertToErrorCount);
								}
								m_mpTupleInfo = new InternalObject((global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CMDITupleInfo_003E_002E_002EPEAVMDITupleInfo_0040_0040((PFComPtrWithParent_003CMDITupleInfo_003E*)(&pFComPtr_003CMDITupleInfo_003E)));
								global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bctor_007D(&pFComPtr_003CMDITuple_003E);
								try
								{
									_PFNoAddRefReleaseOnPFComPtr_003CMDITupleIterator_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CMDITupleIterator_003E_002E_002D_003E((PFComPtrWithParent_003CMDITupleIterator_003E*)(&pFComPtr_003CMDITupleIterator_003E));
									int num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDITuple**, int>)(*(ulong*)(*(long*)ptr3 + 32)))((nint)ptr3, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDITuple_003E_002E_0026((PFComPtrWithParent_003CMDITuple_003E*)(&pFComPtr_003CMDITuple_003E)));
									if (num6 < 0)
									{
										throw new AdomdException(num6, revertToErrorCount);
									}
									m_mpStaticTuple = new InternalObject((global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CMDITuple_003E_002E_002EPEAVMDITuple_0040_0040((PFComPtrWithParent_003CMDITuple_003E*)(&pFComPtr_003CMDITuple_003E)));
									m_fEndOfSet = false;
									_PFNoAddRefReleaseOnPFComPtr_003CMDITupleIterator_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CMDITupleIterator_003E_002E_002D_003E((PFComPtrWithParent_003CMDITupleIterator_003E*)(&pFComPtr_003CMDITupleIterator_003E));
									int num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDITuple*, int>)(*(ulong*)(*(long*)ptr4 + 40)))((nint)ptr4, global::_003CModule_003E.PFComPtrWithParent_003CMDITuple_003E_002E_002EPEAVMDITuple_0040_0040((PFComPtrWithParent_003CMDITuple_003E*)(&pFComPtr_003CMDITuple_003E)));
									if (num7 < 0)
									{
										throw new AdomdException(num7, revertToErrorCount);
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITuple_003E);
									throw;
								}
								global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bdtor_007D(&pFComPtr_003CMDITuple_003E);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITupleInfo_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITupleInfo_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITupleInfo_003E);
								throw;
							}
							global::_003CModule_003E.PFComPtr_003CMDITupleInfo_003E_002E_007Bdtor_007D(&pFComPtr_003CMDITupleInfo_003E);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITupleIterator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITupleIterator_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bdtor_007D(&pFComPtr_003CMDITupleIterator_003E);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSonarRegistrySet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSonarRegistrySet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSonarRegistrySet_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDSonarRegistrySet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSonarRegistrySet_003E);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
				throw;
			}
			global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
			try
			{
				try
				{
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
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITuple_003E);
									throw;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITupleInfo_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITupleInfo_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITupleInfo_003E);
								throw;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITupleIterator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITupleIterator_003E);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSonarRegistrySet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSonarRegistrySet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSonarRegistrySet_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
				throw;
			}
		}
		catch
		{
			//try-fault
			base._007Bdtor_007D();
			throw;
		}
	}

	internal override void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		base.Dispose(fDestruction);
		if (!fDestruction)
		{
			m_mpStaticTuple?.Dispose(fDestruction: false);
			m_mpTupleInfo?.Dispose(fDestruction: false);
			m_mpParentCollection = null;
			m_mpStaticTuple = null;
			m_mpTupleInfo = null;
			GC.SuppressFinalize(this);
		}
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
