using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix")]
[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords")]
public sealed class Set : IEnumerable, IDisposable
{
	internal InternalObject m_parent;

	internal TupleCollection m_mpTupleCollection;

	internal HierarchyCollection m_mpHierarchyCollection;

	public HierarchyCollection Hierarchies
	{
		get
		{
			if (m_mpHierarchyCollection == null)
			{
				m_mpHierarchyCollection = new HierarchyCollection(this);
			}
			return m_mpHierarchyCollection;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly")]
	public unsafe TupleCollection Tuples
	{
		get
		{
			if (m_mpTupleCollection == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E);
				global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
					m_mpTupleCollection = new TupleCollection();
					m_mpTupleCollection.m_parent.SetObjectPtr((global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E);
			}
			return m_mpTupleCollection;
		}
	}

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			InternalObject parent = m_parent;
			if (null != parent)
			{
				parent.Dispose(fDestruction: false);
				m_parent = null;
				m_mpTupleCollection = null;
				m_mpHierarchyCollection = null;
			}
			GC.SuppressFinalize(this);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	public TupleCollection.Enumerator GetEnumerator()
	{
		return Tuples.GetEnumerator();
	}

	internal unsafe Set(MDSet* in_pSet)
	{
		m_parent = new InternalObject();
		if (in_pSet == null)
		{
			throw new ArgumentException();
		}
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		try
		{
			m_parent.SetObjectPtr((global::IUnknown*)in_pSet);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return Tuples.GetEnumerator();
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
