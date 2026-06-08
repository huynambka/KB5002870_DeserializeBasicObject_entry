using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class DimensionCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public Dimension Current => m_mpInternalEnumerator.Current as Dimension;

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

	internal CubeDef m_mpParentCube;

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

	public Dimension this[string name] => m_mpInternalCollection.GetItem(name) as Dimension;

	public Dimension this[int index] => m_mpInternalCollection.GetItem(index) as Dimension;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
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

	public Dimension Find(string name)
	{
		return m_mpInternalCollection.GetItem(name) as Dimension;
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(m_mpInternalCollection.GetEnumerator());
	}

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)m_mpInternalCollection).CopyTo(array, index);
	}

	public void CopyTo(Dimension[] array, int index)
	{
		((ICollection)m_mpInternalCollection).CopyTo(array as Array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(m_mpInternalCollection.GetEnumerator());
	}

	internal unsafe DimensionCollection(CubeDef parentCube)
	{
		//IL_0082: Expected I, but got I8
		//IL_00be: Expected I, but got I8
		//IL_0100: Expected I, but got I8
		//IL_0142: Expected I, but got I8
		//IL_016a: Expected I, but got I8
		//IL_01b4: Expected I, but got I8
		m_mpInternalCollection = new PXMGDOMCollection();
		m_mpParentCube = parentCube;
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCXMLARestrictions_003E pFComPtr_003CPCXMLARestrictions_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCDiscoverRowset_003E pFComPtr_003CPCDiscoverRowset_003E);
		try
		{
			global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bctor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
			try
			{
				PXMGDOMUtils.CreateRestrictionsObject(ptr, 5, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_0026((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)));
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
				try
				{
					int num = global::_003CModule_003E.PFVariantBase_002ESetI4((PFVariantBase*)(&pFVariant), 3);
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr2 + 432)))((nint)ptr2, 6L, &pFVariant);
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount);
					}
					PXMGDOMUtils.StringToVar(ptr, Context.CurrentDatabaseName, &pFVariant);
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr3 + 432)))((nint)ptr3, 0L, &pFVariant);
					if (num3 < 0)
					{
						throw new AdomdException(num3, revertToErrorCount);
					}
					PXMGDOMUtils.StringToVar(ptr, m_mpParentCube.Name, &pFVariant);
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr4 + 432)))((nint)ptr4, 2L, &pFVariant);
					if (num4 < 0)
					{
						throw new AdomdException(num4, revertToErrorCount);
					}
					global::_003CModule_003E.PFComPtr_003CPCDiscoverRowset_003E_002E_007Bctor_007D(&pFComPtr_003CPCDiscoverRowset_003E);
					try
					{
						PXMGDOMUtils.CreateDiscoverRowset(ptr, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002EPEAVPCXMLARestrictions_0040_0040((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)), global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_0026((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E)));
						_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E));
						int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 440)))((nint)intPtr);
						if (num5 < 0)
						{
							throw new AdomdException(num5, revertToErrorCount);
						}
						_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E));
						_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* intPtr2 = ptr5;
						int num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 448)))((nint)intPtr2);
						if (num6 < 0)
						{
							goto IL_01b9;
						}
						while (0 == num6)
						{
							Dimension value = new Dimension(m_mpParentCube, global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002EPEAVPCDiscoverRowset_0040_0040((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E)));
							m_mpInternalCollection.GetInnerList().Add(value);
							ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E));
							_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* intPtr3 = ptr5;
							num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr3 + 448)))((nint)intPtr3);
							if (num6 >= 0)
							{
								continue;
							}
							goto IL_01b9;
						}
						goto end_IL_0118;
						IL_01b9:
						throw new AdomdException(num6, revertToErrorCount);
						end_IL_0118:;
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
