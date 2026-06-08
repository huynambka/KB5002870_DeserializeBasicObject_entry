using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class NamedSetCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public NamedSet Current => m_mpInternalEnumerator.Current as NamedSet;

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

	public NamedSet this[string name] => m_mpInternalCollection.GetItem(name) as NamedSet;

	public NamedSet this[int index] => m_mpInternalCollection.GetItem(index) as NamedSet;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	public NamedSet Find(string name)
	{
		return m_mpInternalCollection.GetItem(name) as NamedSet;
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

	public void CopyTo(NamedSet[] array, int index)
	{
		((ICollection)m_mpInternalCollection).CopyTo(array as Array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(m_mpInternalCollection.GetEnumerator());
	}

	internal unsafe NamedSetCollection(CubeDef parentCube)
	{
		//IL_007a: Expected I, but got I8
		//IL_00b7: Expected I, but got I8
		//IL_0117: Expected I, but got I8
		//IL_0168: Expected I, but got I8
		if (parentCube == null)
		{
			throw new ArgumentException();
		}
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		m_mpInternalCollection = new PXMGDOMCollection();
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCXMLARestrictions_003E pFComPtr_003CPCXMLARestrictions_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDDiscoverSets_003E pFComPtr_003CMDDiscoverSets_003E);
		try
		{
			global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bctor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
			try
			{
				PXMGDOMUtils.CreateRestrictionsObject(ptr, 13, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_0026((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)));
				global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
				try
				{
					PXMGDOMUtils.StringToVar(ptr, Context.CurrentDatabaseName, &pFVariant);
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr2 + 432)))((nint)ptr2, 0L, &pFVariant);
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					PXMGDOMUtils.StringToVar(ptr, parentCube.Name, &pFVariant);
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr3 + 432)))((nint)ptr3, 2L, &pFVariant);
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount);
					}
					global::_003CModule_003E.PFComPtr_003CMDDiscoverSets_003E_002E_007Bctor_007D(&pFComPtr_003CMDDiscoverSets_003E);
					try
					{
						PXMGDOMUtils.CreateDiscoverRowset(ptr, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002EPEAVPCXMLARestrictions_0040_0040((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)), (PCDiscoverRowset**)global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverSets_003E_002E_0026((PFComPtrWithParent_003CMDDiscoverSets_003E*)(&pFComPtr_003CMDDiscoverSets_003E)));
						int num3 = global::_003CModule_003E.MDDiscoverMetadata_002EStart((MDDiscoverMetadata*)global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverSets_003E_002E_002D_003E((PFComPtrWithParent_003CMDDiscoverSets_003E*)(&pFComPtr_003CMDDiscoverSets_003E)));
						if (num3 < 0)
						{
							throw new AdomdException(num3, revertToErrorCount);
						}
						_PFNoAddRefReleaseOnPFComPtr_003CMDDiscoverSets_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverSets_003E_002E_002D_003E((PFComPtrWithParent_003CMDDiscoverSets_003E*)(&pFComPtr_003CMDDiscoverSets_003E));
						_PFNoAddRefReleaseOnPFComPtr_003CMDDiscoverSets_003E* intPtr = ptr4;
						int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 448)))((nint)intPtr);
						if (num4 < 0)
						{
							goto IL_016d;
						}
						while (0 == num4)
						{
							NamedSet value = new NamedSet(parentCube, global::_003CModule_003E.MDDiscoverSets_002EGetCurrentSet((MDDiscoverSets*)global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverSets_003E_002E_002D_003E((PFComPtrWithParent_003CMDDiscoverSets_003E*)(&pFComPtr_003CMDDiscoverSets_003E))), (PCDiscoverRowset*)global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverSets_003E_002E_002EPEAVMDDiscoverSets_0040_0040((PFComPtrWithParent_003CMDDiscoverSets_003E*)(&pFComPtr_003CMDDiscoverSets_003E)));
							m_mpInternalCollection.GetInnerList().Add(value);
							ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverSets_003E_002E_002D_003E((PFComPtrWithParent_003CMDDiscoverSets_003E*)(&pFComPtr_003CMDDiscoverSets_003E));
							_PFNoAddRefReleaseOnPFComPtr_003CMDDiscoverSets_003E* intPtr2 = ptr4;
							num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 448)))((nint)intPtr2);
							if (num4 >= 0)
							{
								continue;
							}
							goto IL_016d;
						}
						goto end_IL_00cf;
						IL_016d:
						throw new AdomdException(num4, revertToErrorCount);
						end_IL_00cf:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDDiscoverSets_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDDiscoverSets_003E_002E_007Bdtor_007D), &pFComPtr_003CMDDiscoverSets_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDDiscoverSets_003E_002E_007Bdtor_007D(&pFComPtr_003CMDDiscoverSets_003E);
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
						return;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDDiscoverSets_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDDiscoverSets_003E_002E_007Bdtor_007D), &pFComPtr_003CMDDiscoverSets_003E);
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
