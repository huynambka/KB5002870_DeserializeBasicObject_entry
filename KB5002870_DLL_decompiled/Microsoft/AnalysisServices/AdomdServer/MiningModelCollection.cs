using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningModelCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public MiningModel Current => m_mpInternalEnumerator.Current as MiningModel;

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

	private InternalObject m_parentStruct;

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

	public MiningModel this[string name] => m_parent.GetItemIgnoreCase(name) as MiningModel;

	public MiningModel this[int index] => m_parent.GetItem(index) as MiningModel;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	public MiningModel Find(string name)
	{
		return m_parent.GetItemIgnoreCase(name) as MiningModel;
	}

	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			InternalObject parentStruct = m_parentStruct;
			if (null != parentStruct)
			{
				parentStruct.Dispose(fDestruction: false);
				m_parentStruct = null;
			}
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

	public void CopyTo(MiningModel[] array, int index)
	{
		((ICollection)m_parent).CopyTo((Array)array, index);
	}

	public void Refresh()
	{
		m_parent.GetInnerList().Clear();
		InternalInitialize();
	}

	internal unsafe MiningModelCollection(ASMiningStructure* in_pStruct)
	{
		m_parent = new PXMGDOMCollection();
		(m_parentStruct = new InternalObject()).SetObjectPtr((global::IUnknown*)in_pStruct);
		InternalInitialize();
	}

	internal MiningModelCollection()
	{
		m_parent = new PXMGDOMCollection();
		m_parentStruct = null;
		InternalInitialize();
	}

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)m_parent).CopyTo(array, index);
	}

	private unsafe void LoadStructureModels(ASMiningStructure* in_pStruct)
	{
		//IL_002c: Expected I, but got I8
		//IL_003c: Expected I, but got I8
		//IL_004e: Expected I, but got I8
		//IL_00b5: Expected I, but got I8
		//IL_0108: Expected I, but got I8
		//IL_0142: Expected I, but got I8
		//IL_0193: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModels_003E pFComPtr_003CASMiningModels_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E obj);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
		if (in_pStruct != null)
		{
			MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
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
				global::_003CModule_003E.PFComPtr_003CASMiningModels_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModels_003E);
				try
				{
					int num = global::_003CModule_003E.ASMiningStructure_002EGetMiningModels(in_pStruct, global::_003CModule_003E.PFComPtrWithParent_003CASMiningModels_003E_002E_0026((PFComPtrWithParent_003CASMiningModels_003E*)(&pFComPtr_003CASMiningModels_003E)));
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					global::_003CModule_003E.PFComPtr_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E_002E_007Bctor_007D(&obj);
					try
					{
						_PFNoAddRefReleaseOnPFComPtr_003CASMiningModels_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CASMiningModels_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModels_003E*)(&pFComPtr_003CASMiningModels_003E));
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCMajorObjectIterator_003CASMiningModel_003E**, PCVersionMap*, ulong, PCExecutionContext*, int>)(*(ulong*)(*(long*)ptr4 + 496)))((nint)ptr4, global::_003CModule_003E.PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E_002E_0026((PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E*)(&obj)), ptr3, 8uL, global::_003CModule_003E.MDContext_002EGetExecCtx(ptr));
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount);
						}
						int num3 = global::_003CModule_003E.PCMajorObjectIterator_003CASMiningModel_003E_002EStart((PCMajorObjectIterator_003CASMiningModel_003E*)global::_003CModule_003E.PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E_002E_002D_003E((PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E*)(&obj)));
						if (num3 < 0)
						{
							throw new AdomdException(num3, revertToErrorCount);
						}
						global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
						int num4;
						try
						{
							_PFNoAddRefReleaseOnPFComPtr_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E_002E_002D_003E((PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E*)(&obj));
							num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ASMiningModel**, int>)(*(ulong*)(*(long*)ptr5 + 424)))((nint)ptr5, global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
							if (num4 < 0)
							{
								goto IL_01ab;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
							throw;
						}
						while (true)
						{
							try
							{
								if (0 == num4)
								{
									MiningModel miningModel = new MiningModel();
									miningModel.m_parentMM.SetObjectPtr((global::IUnknown*)(*(ulong*)(&pFComPtr_003CASMiningModel_003E)));
									m_parent.GetInnerList().Add(miningModel);
									goto IL_0165;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
								throw;
							}
							global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
							break;
							IL_0165:
							global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
							global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
							try
							{
								_PFNoAddRefReleaseOnPFComPtr_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E_002E_002D_003E((PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E*)(&obj));
								num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ASMiningModel**, int>)(*(ulong*)(*(long*)ptr5 + 424)))((nint)ptr5, global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
								if (num4 >= 0)
								{
									continue;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
								throw;
							}
							goto IL_01ab;
						}
						goto end_IL_0088;
						IL_01ab:
						try
						{
							throw new AdomdException(num4, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
							throw;
						}
						end_IL_0088:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E_002E_007Bdtor_007D), &obj);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E_002E_007Bdtor_007D(&obj);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModels_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModels_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModels_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CASMiningModels_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModels_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
				throw;
			}
			global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		}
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMajorObjectIterator_003CASMiningModel_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModels_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModels_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModels_003E);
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

	private unsafe void InternalInitialize()
	{
		//IL_0076: Expected I, but got I8
		//IL_0087: Expected I, but got I8
		//IL_009a: Expected I, but got I8
		//IL_00d0: Expected I, but got I8
		//IL_013f: Expected I, but got I8
		//IL_0192: Expected I, but got I8
		//IL_0201: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASDatabase_003E pFComPtr_003CASDatabase_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructures_003E pFComPtr_003CASMiningStructures_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E obj);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E2);
		if (m_parentStruct != null)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
			try
			{
				m_parentStruct.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
				LoadStructureModels(global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002EPEAVASMiningStructure_0040_0040((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E);
		}
		else
		{
			MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			try
			{
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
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
							global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E2);
							int num5;
							try
							{
								_PFNoAddRefReleaseOnPFComPtr_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E_002E_002D_003E((PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E*)(&obj));
								num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ASMiningStructure**, int>)(*(ulong*)(*(long*)ptr6 + 424)))((nint)ptr6, global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E2)));
								if (num5 < 0)
								{
									goto IL_0219;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E2);
								throw;
							}
							while (true)
							{
								try
								{
									if (0 == num5)
									{
										LoadStructureModels(global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002EPEAVASMiningStructure_0040_0040((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E2)));
										goto IL_01d3;
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E2);
									throw;
								}
								global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E2);
								break;
								IL_01d3:
								global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E2);
								global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E2);
								try
								{
									_PFNoAddRefReleaseOnPFComPtr_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E_002E_002D_003E((PFComPtrWithParent_003CPCMajorObjectIterator_003CASMiningStructure_003E_0020_003E*)(&obj));
									num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ASMiningStructure**, int>)(*(ulong*)(*(long*)ptr6 + 424)))((nint)ptr6, global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E2)));
									if (num5 >= 0)
									{
										continue;
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E2);
									throw;
								}
								goto IL_0219;
							}
							goto end_IL_0113;
							IL_0219:
							try
							{
								throw new AdomdException(num5, revertToErrorCount);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E2);
								throw;
							}
							end_IL_0113:;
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
		}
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
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E2);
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

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
