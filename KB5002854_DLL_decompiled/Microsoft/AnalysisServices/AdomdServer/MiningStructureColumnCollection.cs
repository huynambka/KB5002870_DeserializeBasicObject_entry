using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningStructureColumnCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public MiningStructureColumn Current => m_mpInternalEnumerator.Current as MiningStructureColumn;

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

	public MiningStructureColumn this[string name] => m_parent.GetItemIgnoreCase(name) as MiningStructureColumn;

	public MiningStructureColumn this[int index] => m_parent.GetItem(index) as MiningStructureColumn;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	public MiningStructureColumn Find(string name)
	{
		return m_parent.GetItemIgnoreCase(name) as MiningStructureColumn;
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

	public void CopyTo(MiningStructureColumn[] array, int index)
	{
		((ICollection)m_parent).CopyTo((Array)array, index);
	}

	internal unsafe MiningStructureColumnCollection(ASMiningStructure* in_pASStruct)
	{
		//IL_0033: Expected I, but got I8
		//IL_0078: Expected I, but got I8
		m_parent = new PXMGDOMCollection();
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
		try
		{
			DMObjectUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
			if (in_pASStruct != null)
			{
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				long num = global::_003CModule_003E.PCMiningStructure_002EGetColumnCount(global::_003CModule_003E.ASTxnObject_003CPCMiningStructure_003E_002EGetMajorObject((ASTxnObject_003CPCMiningStructure_003E*)in_pASStruct));
				long num2 = 0L;
				if (0 < num)
				{
					do
					{
						global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
						int num3;
						try
						{
							num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*, long, PCMiningStructColumn**, int>)(*(ulong*)(*(ulong*)ptr2)))((nint)ptr2, (PFMetadataObjectRoot*)global::_003CModule_003E.ASTxnObject_003CPCMiningStructure_003E_002EGetMajorObject((ASTxnObject_003CPCMiningStructure_003E*)in_pASStruct), num2, global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
							if (num3 >= 0)
							{
								AddPCColumnToCollection(global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002EPEAVPCMiningStructColumn_0040_0040((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)), in_pASStruct);
								goto IL_009d;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
							throw;
						}
						try
						{
							throw new AdomdException(num3, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
							throw;
						}
						IL_009d:
						global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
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

	internal unsafe MiningStructureColumnCollection(PCMiningStructColumn* in_pColumn, ASMiningStructure* in_pASStruct)
	{
		//IL_0033: Expected I, but got I8
		//IL_006e: Expected I, but got I8
		m_parent = new PXMGDOMCollection();
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
		try
		{
			DMObjectUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
			if (in_pColumn != null)
			{
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				long num = global::_003CModule_003E.PCMiningStructColumn_002EGetNestedColumnCount(in_pColumn);
				long num2 = 0L;
				if (0 < num)
				{
					do
					{
						global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
						int num3;
						try
						{
							num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*, long, PCMiningStructColumn**, int>)(*(ulong*)(*(ulong*)ptr2)))((nint)ptr2, (PFMetadataObjectRoot*)in_pColumn, num2, global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
							if (num3 >= 0)
							{
								AddPCColumnToCollection(global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002EPEAVPCMiningStructColumn_0040_0040((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)), in_pASStruct);
								goto IL_0093;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
							throw;
						}
						try
						{
							throw new AdomdException(num3, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
							throw;
						}
						IL_0093:
						global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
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

	internal MiningStructureColumnCollection()
	{
		m_parent = new PXMGDOMCollection();
	}

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)m_parent).CopyTo(array, index);
	}

	private unsafe void AddPCColumnToCollection(PCMiningStructColumn* in_pColumn, ASMiningStructure* in_pAS_MS)
	{
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		try
		{
			MiningStructureColumn miningStructureColumn = new MiningStructureColumn(in_pAS_MS);
			miningStructureColumn.m_parent.SetObjectPtr((global::IUnknown*)in_pColumn);
			m_parent.GetInnerList().Add(miningStructureColumn);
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
