using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningModelColumnCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public MiningModelColumn Current => m_mpInternalEnumerator.Current as MiningModelColumn;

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

		internal Enumerator(IEnumerator mpInternalEnumerator)
		{
			m_mpInternalEnumerator = mpInternalEnumerator;
		}

		[SpecialName]
		object IEnumerator.get_Current()
		{
			return m_mpInternalEnumerator.Current;
		}

		public void _007Bdtor_007D()
		{
			GC.SuppressFinalize(this);
			Finalize();
		}
	}

	internal PXMGDOMCollection m_parent;

	private object parentObject;

	public sealed override object SyncRoot => ((ICollection)m_parent).SyncRoot;

	public sealed override bool IsSynchronized
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return ((ICollection)m_parent).IsSynchronized;
		}
	}

	public sealed override int Count => m_parent.Count;

	public MiningModelColumn this[string name] => m_parent.GetItemIgnoreCase(name) as MiningModelColumn;

	public MiningModelColumn this[int index] => m_parent.GetItem(index) as MiningModelColumn;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	public MiningModelColumn Find(string name)
	{
		return m_parent.GetItemIgnoreCase(name) as MiningModelColumn;
	}

	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			PXMGDOMCollection parent = m_parent;
			if (null != parent)
			{
				parent.Dispose(fDestruction: false);
				m_parent = null;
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
		return new Enumerator(m_parent.GetEnumerator());
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(m_parent.GetEnumerator());
	}

	public void CopyTo(MiningModelColumn[] array, int index)
	{
		((ICollection)m_parent).CopyTo((Array)array, index);
	}

	internal unsafe MiningModelColumnCollection(object parent, ASMiningModel* in_pMM)
	{
		//IL_003a: Expected I, but got I8
		//IL_007e: Expected I, but got I8
		m_parent = new PXMGDOMCollection();
		parentObject = parent;
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
		try
		{
			DMObjectUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
			if (in_pMM != null)
			{
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				long num = global::_003CModule_003E.PCMiningModel_002EGetColumnCount(global::_003CModule_003E.ASTxnObject_003CPCMiningModel_003E_002EGetMajorObject((ASTxnObject_003CPCMiningModel_003E*)in_pMM));
				long num2 = 0L;
				if (0 < num)
				{
					do
					{
						global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
						int num3;
						try
						{
							num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ASMiningModel*, long, PCMiningModelColumn**, int>)(*(ulong*)(*(long*)ptr2 + 16)))((nint)ptr2, in_pMM, num2, global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
							if (num3 >= 0)
							{
								AddPCColumnToCollection(global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002EPEAVPCMiningModelColumn_0040_0040((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)), in_pMM);
								goto IL_00a3;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
							throw;
						}
						try
						{
							throw new AdomdException(num3, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
							throw;
						}
						IL_00a3:
						global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
						num2++;
					}
					while (num2 < num);
				}
			}
			try
			{
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
				throw;
			}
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
				return;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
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

	internal unsafe MiningModelColumnCollection(object parent, PCMiningModelColumn* in_pColumn, ASMiningModel* in_pMM)
	{
		//IL_003a: Expected I, but got I8
		//IL_007b: Expected I, but got I8
		m_parent = new PXMGDOMCollection();
		parentObject = parent;
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
		try
		{
			DMObjectUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
			if (in_pColumn != null)
			{
				long num = global::_003CModule_003E.PCMiningModelColumn_002EGetNestedColumnCount(in_pColumn);
				long num2 = 0L;
				if (0 < num)
				{
					do
					{
						global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
						long revertToErrorCount;
						int num3;
						try
						{
							revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
							num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCMiningModelColumn*, long, PCMiningModelColumn**, int>)(*(ulong*)(*(long*)ptr2 + 8)))((nint)ptr2, in_pColumn, num2, global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
							if (num3 >= 0)
							{
								AddPCColumnToCollection(global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002EPEAVPCMiningModelColumn_0040_0040((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)), in_pMM);
								goto IL_00a0;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
							throw;
						}
						try
						{
							throw new AdomdException(num3, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
							throw;
						}
						IL_00a0:
						global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
						num2++;
					}
					while (num2 < num);
				}
			}
			try
			{
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
				throw;
			}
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
				return;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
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

	internal MiningModelColumnCollection(object parent)
	{
		m_parent = new PXMGDOMCollection();
	}

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)m_parent).CopyTo(array, index);
	}

	private unsafe void AddPCColumnToCollection(PCMiningModelColumn* in_pColumn, ASMiningModel* in_pAS_MM)
	{
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		try
		{
			MiningModelColumn miningModelColumn = new MiningModelColumn(in_pAS_MM);
			miningModelColumn.m_parent.SetObjectPtr((global::IUnknown*)in_pColumn);
			miningModelColumn.parentObject = parentObject;
			m_parent.GetInnerList().Add(miningModelColumn);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
