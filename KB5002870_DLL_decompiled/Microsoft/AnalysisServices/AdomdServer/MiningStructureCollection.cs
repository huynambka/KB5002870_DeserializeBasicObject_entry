using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningStructureCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public MiningStructure Current => m_mpInternalEnumerator.Current as MiningStructure;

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

	public MiningStructure this[string name] => m_parent.GetItemIgnoreCase(name) as MiningStructure;

	public MiningStructure this[int index] => m_parent.GetItem(index) as MiningStructure;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	public MiningStructure Find(string name)
	{
		return m_parent.GetItemIgnoreCase(name) as MiningStructure;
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

	public void CopyTo(MiningStructure[] array, int index)
	{
		((ICollection)m_parent).CopyTo((Array)array, index);
	}

	public void Refresh()
	{
		m_parent.GetInnerList().Clear();
		InternalInitialize();
	}

	internal MiningStructureCollection()
	{
		m_parent = new PXMGDOMCollection();
		InternalInitialize();
	}

	internal unsafe void InternalInitialize()
	{
		//IL_0025: Expected I, but got I8
		//IL_0036: Expected I, but got I8
		//IL_0049: Expected I, but got I8
		//IL_0085: Expected I, but got I8
		//IL_00f4: Expected I, but got I8
		//IL_0147: Expected I, but got I8
		//IL_01d6: Expected I, but got I8
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASDatabase_003E pFComPtr_003CASDatabase_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructures_003E pFComPtr_003CASMiningStructures_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E obj);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
		try
		{
			PCSession* ptr2 = global::_003CModule_003E.MDContext_002EGetPCSession(ptr);
			if (ptr2 == null)
			{
				throw new ArgumentException();
			}
			PCVersionMap* ptr3 = null;
			if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCTransaction*>)(*(ulong*)(*(long*)ptr2 + 928)))((nint)ptr2) != null)
			{
				ptr3 = global::_003CModule_003E.PCTransaction_002EGetVersionMap(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCTransaction*>)(*(ulong*)(*(long*)ptr2 + 928)))((nint)ptr2));
			}
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			global::_003CModule_003E.PFComPtr_003CASDatabase_003E_002E_007Bctor_007D(&pFComPtr_003CASDatabase_003E);
			try
			{
				PCSession* ptr4 = global::_003CModule_003E.PCExecutionContext_002EGetPCSession(global::_003CModule_003E.MDContext_002EGetExecCtx(ptr));
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ASDatabase**, byte, int>)(*(ulong*)(*(long*)ptr4 + 776)))((nint)ptr4, global::_003CModule_003E.PFComPtrWithParent_003CASDatabase_003E_002E_0026((PFComPtrWithParent_003CASDatabase_003E*)(&pFComPtr_003CASDatabase_003E)), 1);
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				global::_003CModule_003E.PFComPtr_003CASMiningStructures_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructures_003E);
				try
				{
					int num2 = global::_003CModule_003E.ASDatabase_002EGetMiningStructures((ASDatabase*)global::_003CModule_003E.PFComPtrWithParent_003CASDatabase_003E_002E_002D_003E((PFComPtrWithParent_003CASDatabase_003E*)(&pFComPtr_003CASDatabase_003E)), global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructures_003E_002E_0026((PFComPtrWithParent_003CASMiningStructures_003E*)(&pFComPtr_003CASMiningStructures_003E)));
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount);
					}
					global::_003CModule_003E.PFComPtr_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E_002E_007Bctor_007D(&obj);
					try
					{
						_PFNoAddRefReleaseOnPFComPtr_003CASMiningStructures_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructures_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningStructures_003E*)(&pFComPtr_003CASMiningStructures_003E));
						int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCMajorObjectIterator_003CASMiningStructure_003E**, PCVersionMap*, ulong, PCExecutionContext*, int>)(*(ulong*)(*(long*)ptr5 + 496)))((nint)ptr5, global::_003CModule_003E.PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E_002E_0026((PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E*)(&obj)), ptr3, 8uL, global::_003CModule_003E.MDContext_002EGetExecCtx(ptr));
						if (num3 < 0)
						{
							throw new AdomdException(num3, revertToErrorCount);
						}
						int num4 = global::_003CModule_003E.PCMajorObjectIterator_003CASMiningStructure_003E_002EStart((PCMajorObjectIterator_003CASMiningStructure_003E*)global::_003CModule_003E.PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E_002E_002D_003E((PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E*)(&obj)));
						if (num4 < 0)
						{
							throw new AdomdException(num4, revertToErrorCount);
						}
						global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
						int num5;
						try
						{
							_PFNoAddRefReleaseOnPFComPtr_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E_002E_002D_003E((PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E*)(&obj));
							num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ASMiningStructure**, int>)(*(ulong*)(*(long*)ptr6 + 424)))((nint)ptr6, global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
							if (num5 < 0)
							{
								goto IL_01ee;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
							throw;
						}
						while (true)
						{
							try
							{
								if (0 == num5)
								{
									MiningStructure miningStructure = new MiningStructure();
									miningStructure.m_parentMS.SetObjectPtr((global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002EPEAVASMiningStructure_0040_0040((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
									m_parent.GetInnerList().Add(miningStructure);
									goto IL_01a8;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
								throw;
							}
							global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E);
							break;
							IL_01a8:
							global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E);
							global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
							try
							{
								_PFNoAddRefReleaseOnPFComPtr_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E_002E_002D_003E((PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E*)(&obj));
								num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ASMiningStructure**, int>)(*(ulong*)(*(long*)ptr6 + 424)))((nint)ptr6, global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
								if (num5 >= 0)
								{
									continue;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
								throw;
							}
							goto IL_01ee;
						}
						goto end_IL_00c8;
						IL_01ee:
						try
						{
							throw new AdomdException(num5, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
							throw;
						}
						end_IL_00c8:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E_002E_007Bdtor_007D), &obj);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E_002E_007Bdtor_007D(&obj);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructures_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructures_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructures_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CASMiningStructures_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructures_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASDatabase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASDatabase_003E_002E_007Bdtor_007D), &pFComPtr_003CASDatabase_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASDatabase_003E_002E_007Bdtor_007D(&pFComPtr_003CASDatabase_003E);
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
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E_002E_007Bdtor_007D), &obj);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructures_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructures_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructures_003E);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASDatabase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASDatabase_003E_002E_007Bdtor_007D), &pFComPtr_003CASDatabase_003E);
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

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)m_parent).CopyTo(array, index);
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
