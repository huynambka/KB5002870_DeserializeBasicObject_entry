using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class LevelPropertyCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public LevelProperty Current => m_mpInternalEnumerator.Current as LevelProperty;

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

	public LevelProperty this[string name] => m_mpInternalCollection.GetItem(name) as LevelProperty;

	public LevelProperty this[int index] => m_mpInternalCollection.GetItem(index) as LevelProperty;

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

	public LevelProperty Find(string name)
	{
		return m_mpInternalCollection.GetItem(name) as LevelProperty;
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(m_mpInternalCollection.GetEnumerator());
	}

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)m_mpInternalCollection).CopyTo(array, index);
	}

	public void CopyTo(LevelProperty[] array, int index)
	{
		((ICollection)m_mpInternalCollection).CopyTo(array as Array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(m_mpInternalCollection.GetEnumerator());
	}

	internal unsafe LevelPropertyCollection(Level parentLevel)
	{
		//IL_00a0: Expected I, but got I8
		//IL_00dc: Expected I, but got I8
		//IL_011a: Expected I, but got I8
		//IL_0158: Expected I, but got I8
		//IL_0196: Expected I, but got I8
		//IL_01d3: Expected I, but got I8
		//IL_0215: Expected I, but got I8
		//IL_023d: Expected I, but got I8
		//IL_0282: Expected I, but got I8
		if (parentLevel == null)
		{
			throw new ArgumentException();
		}
		m_mpInternalCollection = new PXMGDOMCollection();
		Hierarchy parentHierarchy = parentLevel.ParentHierarchy;
		Dimension parentDimension = parentHierarchy.ParentDimension;
		CubeDef parentCube = parentDimension.ParentCube;
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCXMLARestrictions_003E pFComPtr_003CPCXMLARestrictions_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCDiscoverRowset_003E pFComPtr_003CPCDiscoverRowset_003E);
		try
		{
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bctor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
			try
			{
				PXMGDOMUtils.CreateRestrictionsObject(ptr, 9, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_0026((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)));
				global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
				try
				{
					int num = global::_003CModule_003E.PFVariantBase_002ESetI4((PFVariantBase*)(&pFVariant), 3);
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr2 + 432)))((nint)ptr2, 12L, &pFVariant);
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
					PXMGDOMUtils.StringToVar(ptr, parentCube.Name, &pFVariant);
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr4 + 432)))((nint)ptr4, 2L, &pFVariant);
					if (num4 < 0)
					{
						throw new AdomdException(num4, revertToErrorCount);
					}
					PXMGDOMUtils.StringToVar(ptr, parentDimension.UniqueName, &pFVariant);
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr5 + 432)))((nint)ptr5, 3L, &pFVariant);
					if (num5 < 0)
					{
						throw new AdomdException(num5, revertToErrorCount);
					}
					PXMGDOMUtils.StringToVar(ptr, parentHierarchy.UniqueName, &pFVariant);
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr6 + 432)))((nint)ptr6, 4L, &pFVariant);
					if (num6 < 0)
					{
						throw new AdomdException(num6, revertToErrorCount);
					}
					PXMGDOMUtils.StringToVar(ptr, parentLevel.UniqueName, &pFVariant);
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr7 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr7 + 432)))((nint)ptr7, 5L, &pFVariant);
					if (num7 < 0)
					{
						throw new AdomdException(num7, revertToErrorCount);
					}
					global::_003CModule_003E.PFComPtr_003CPCDiscoverRowset_003E_002E_007Bctor_007D(&pFComPtr_003CPCDiscoverRowset_003E);
					try
					{
						PXMGDOMUtils.CreateDiscoverRowset(ptr, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002EPEAVPCXMLARestrictions_0040_0040((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)), global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_0026((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E)));
						_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E));
						int num8 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 440)))((nint)intPtr);
						if (num8 < 0)
						{
							throw new AdomdException(num8, revertToErrorCount);
						}
						_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* ptr8 = global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E));
						_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* intPtr2 = ptr8;
						int num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 448)))((nint)intPtr2);
						if (num9 < 0)
						{
							goto IL_0287;
						}
						while (0 == num9)
						{
							LevelProperty value = new LevelProperty(parentLevel, global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002EPEAVPCDiscoverRowset_0040_0040((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E)));
							m_mpInternalCollection.GetInnerList().Add(value);
							ptr8 = global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E));
							_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* intPtr3 = ptr8;
							num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr3 + 448)))((nint)intPtr3);
							if (num9 >= 0)
							{
								continue;
							}
							goto IL_0287;
						}
						goto end_IL_01eb;
						IL_0287:
						throw new AdomdException(num9, revertToErrorCount);
						end_IL_01eb:;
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
