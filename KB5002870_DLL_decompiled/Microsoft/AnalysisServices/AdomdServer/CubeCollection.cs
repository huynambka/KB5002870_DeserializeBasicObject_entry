using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class CubeCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public CubeDef Current => m_mpInternalEnumerator.Current as CubeDef;

		protected sealed void Finalize()
		{
		}

		public sealed void Reset()
		{
			m_mpInternalEnumerator.Reset();
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public sealed bool MoveNext()
		{
			return m_mpInternalEnumerator.MoveNext();
		}

		[SpecialName]
		object IEnumerator.get_Current()
		{
			return m_mpInternalEnumerator.Current;
		}

		internal Enumerator(IEnumerator mpInternalEnumerator)
		{
			m_mpInternalEnumerator = mpInternalEnumerator;
		}

		public void _007Bdtor_007D()
		{
			GC.SuppressFinalize(this);
			Finalize();
		}
	}

	internal PXMGDOMCollection m_mpInternalCollection;

	public sealed override object SyncRoot => ((ICollection)m_mpInternalCollection).SyncRoot;

	public sealed override bool IsSynchronized
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return ((ICollection)m_mpInternalCollection).IsSynchronized;
		}
	}

	public sealed override int Count => m_mpInternalCollection.Count;

	public CubeDef this[string name] => m_mpInternalCollection.GetItem(name) as CubeDef;

	public CubeDef this[int index] => m_mpInternalCollection.GetItem(index) as CubeDef;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	public CubeDef Find(string name)
	{
		return m_mpInternalCollection.GetItem(name) as CubeDef;
	}

	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			PXMGDOMCollection mpInternalCollection = m_mpInternalCollection;
			if (null != mpInternalCollection)
			{
				mpInternalCollection.Dispose(fDestruction: false);
				m_mpInternalCollection = null;
			}
			GC.SuppressFinalize(this);
		}
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(m_mpInternalCollection.GetEnumerator());
	}

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)m_mpInternalCollection).CopyTo(array, index);
	}

	public void CopyTo(CubeDef[] array, int index)
	{
		((ICollection)m_mpInternalCollection).CopyTo(array as Array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(m_mpInternalCollection.GetEnumerator());
	}

	internal unsafe CubeCollection(string mpCubeName)
	{
		//IL_005c: Expected I, but got I8
		//IL_0088: Expected I, but got I8
		//IL_00d8: Expected I, but got I8
		//IL_0113: Expected I, but got I8
		//IL_0155: Expected I, but got I8
		//IL_017d: Expected I, but got I8
		//IL_01c1: Expected I, but got I8
		m_mpInternalCollection = new PXMGDOMCollection();
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCXMLARestrictions_003E pFComPtr_003CPCXMLARestrictions_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCDiscoverRowset_003E pFComPtr_003CPCDiscoverRowset_003E);
		try
		{
			global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bctor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
			try
			{
				PXMGDOMUtils.CreateRestrictionsObject(ptr, 4, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_0026((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)));
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
				global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
				try
				{
					int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PCExecutionContext_002EGetStringAlloc(ptr2), null);
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					PCSession* ptr3 = global::_003CModule_003E.MDContext_002EGetPCSession(ptr);
					int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*, int>)(*(ulong*)(*(long*)ptr3 + 752)))((nint)ptr3, &pFString);
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount);
					}
					global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
					try
					{
						int num3 = global::_003CModule_003E.PFVariantBase_002ESetString((PFVariantBase*)(&pFVariant), (PFBaseString*)(&pFString));
						if (num3 < 0)
						{
							throw new AdomdException(num3, revertToErrorCount);
						}
						_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
						int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr4 + 432)))((nint)ptr4, 0L, &pFVariant);
						if (num4 < 0)
						{
							throw new AdomdException(num4, revertToErrorCount);
						}
						if (mpCubeName != null)
						{
							PXMGDOMUtils.StringToVar(ptr, mpCubeName, &pFVariant);
							_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
							int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr5 + 432)))((nint)ptr5, 2L, &pFVariant);
							if (num5 < 0)
							{
								throw new AdomdException(num5, revertToErrorCount);
							}
						}
						global::_003CModule_003E.PFComPtr_003CPCDiscoverRowset_003E_002E_007Bctor_007D(&pFComPtr_003CPCDiscoverRowset_003E);
						try
						{
							PXMGDOMUtils.CreateDiscoverRowset(ptr, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002EPEAVPCXMLARestrictions_0040_0040((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)), global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_0026((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E)));
							_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E));
							int num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 440)))((nint)intPtr);
							if (num6 < 0)
							{
								throw new AdomdException(num6, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E));
							_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* intPtr2 = ptr6;
							int num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 448)))((nint)intPtr2);
							if (num7 < 0)
							{
								goto IL_01c6;
							}
							while (0 == num7)
							{
								CubeDef value = new CubeDef(global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002EPEAVPCDiscoverRowset_0040_0040((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E)));
								m_mpInternalCollection.GetInnerList().Add(value);
								ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E));
								_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* intPtr3 = ptr6;
								num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr3 + 448)))((nint)intPtr3);
								if (num7 >= 0)
								{
									continue;
								}
								goto IL_01c6;
							}
							goto end_IL_012b;
							IL_01c6:
							throw new AdomdException(num7, revertToErrorCount);
							end_IL_012b:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCDiscoverRowset_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCDiscoverRowset_003E_002E_007Bdtor_007D), &pFComPtr_003CPCDiscoverRowset_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CPCDiscoverRowset_003E_002E_007Bdtor_007D(&pFComPtr_003CPCDiscoverRowset_003E);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
						throw;
					}
					global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
					throw;
				}
				global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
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
							return;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCDiscoverRowset_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCDiscoverRowset_003E_002E_007Bdtor_007D), &pFComPtr_003CPCDiscoverRowset_003E);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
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
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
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

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
