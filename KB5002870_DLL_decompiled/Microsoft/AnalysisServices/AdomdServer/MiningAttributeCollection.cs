using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningAttributeCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public MiningAttribute Current => m_mpInternalEnumerator.Current as MiningAttribute;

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

	private MiningModel parentModel;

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

	public MiningAttribute this[string name] => m_parent.GetItemIgnoreCase(name) as MiningAttribute;

	public MiningAttribute this[int index] => m_parent.GetItem(index) as MiningAttribute;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	public MiningAttribute Find(string name)
	{
		return m_parent.GetItemIgnoreCase(name) as MiningAttribute;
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
			parentModel = null;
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

	public void CopyTo(MiningAttribute[] array, int index)
	{
		((ICollection)m_parent).CopyTo((Array)array, index);
	}

	internal unsafe MiningAttributeCollection(MiningModel parent, ASMiningModel* in_pASModel, MiningFeatureSelection in_dmFS)
	{
		//IL_003f: Expected I, but got I8
		//IL_0065: Expected I, but got I8
		m_parent = new PXMGDOMCollection();
		parentModel = parent;
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMAttributesHelper_003E pFComPtr_003CDMAttributesHelper_003E);
		try
		{
			PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
			DMObjectUtils* ptr3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
			global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMAttributesHelper_003E);
			try
			{
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, ASMiningModel*, DMAttributesHelper**, int>)(*(ulong*)(*(long*)ptr3 + 56)))((nint)ptr3, ptr2, in_pASModel, global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_0026((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				PopulateCollection(global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_002EPEAVDMAttributesHelper_0040_0040((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E)), in_dmFS);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMAttributesHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMAttributesHelper_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMAttributesHelper_003E);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMAttributesHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMAttributesHelper_003E);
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

	private unsafe void PopulateCollection(DMAttributesHelper* in_pDistHelper, MiningFeatureSelection in_dmFS)
	{
		//IL_0071: Expected I, but got I8
		//IL_00de: Expected I, but got I8
		//IL_053d: Expected I, but got I8
		//IL_01a7: Expected I, but got I8
		//IL_02bb: Expected I, but got I8
		//IL_03d6: Expected I, but got I8
		//IL_05e3: Expected I, but got I8
		//IL_0546: Expected I, but got I8
		//IL_054a: Expected I, but got I8
		//IL_0560: Expected I, but got I8
		//IL_01b1: Expected I, but got I8
		//IL_02c5: Expected I, but got I8
		//IL_0492: Expected I, but got I8
		//IL_03df: Expected I, but got I8
		//IL_03e3: Expected I, but got I8
		//IL_03f9: Expected I, but got I8
		//IL_0114: Expected I, but got I8
		//IL_04c7: Expected I, but got I8
		//IL_020c: Expected I, but got I8
		//IL_0320: Expected I, but got I8
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E obj3);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVector_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E obj4);
		try
		{
			PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out long num2);
			switch (in_dmFS)
			{
			case MiningFeatureSelection.All:
			{
				int num27 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long*, int>)(*(ulong*)(*(long*)in_pDistHelper + 504)))((nint)in_pDistHelper, &num2);
				if (num27 < 0)
				{
					throw new AdomdException(num27, revertToErrorCount);
				}
				long num28 = 0L;
				if (0 < num2)
				{
					do
					{
						MiningAttribute miningAttribute8 = new MiningAttribute((int)num28);
						miningAttribute8.m_parent.SetObjectPtr((global::IUnknown*)in_pDistHelper);
						miningAttribute8.parentModel = parentModel;
						m_parent.GetInnerList().Add(miningAttribute8);
						num28++;
					}
					while (num28 < num2);
				}
				break;
			}
			case MiningFeatureSelection.NotSelected:
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E obj5);
				global::_003CModule_003E.PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002E_007Bctor_007D(&obj5, null);
				try
				{
					int num24 = global::_003CModule_003E.PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002EInit((PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E*)(&obj5), global::_003CModule_003E.PFContext_002EGetVectorAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr2)));
					if (num24 < 0)
					{
						throw new AdomdException(num24, revertToErrorCount);
					}
					int num25 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E*, int>)(*(ulong*)(*(long*)in_pDistHelper + 512)))((nint)in_pDistHelper, &obj5);
					if (num25 < 0)
					{
						throw new AdomdException(num25, revertToErrorCount);
					}
					num2 = global::_003CModule_003E.PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002ECount((PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E*)(&obj5));
					long num26 = 0L;
					if (0 < num2)
					{
						do
						{
							MiningAttribute miningAttribute7 = new MiningAttribute(*global::_003CModule_003E.PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002E_005B_005D((PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E*)(&obj5), num26), 0u);
							miningAttribute7.m_parent.SetObjectPtr((global::IUnknown*)in_pDistHelper);
							miningAttribute7.parentModel = parentModel;
							m_parent.GetInnerList().Add(miningAttribute7);
							num26++;
						}
						while (num26 < num2);
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E*, void>)(&global::_003CModule_003E.PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002E_007Bdtor_007D), &obj5);
					throw;
				}
				global::_003CModule_003E.PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002E_007Bdtor_007D(&obj5);
				break;
			}
			case MiningFeatureSelection.Input:
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E obj);
				global::_003CModule_003E.PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002E_007Bctor_007D(&obj, null);
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVector_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E obj2);
					global::_003CModule_003E.PFVector_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E_002E_007Bctor_007D(&obj2, null);
					try
					{
						int num7 = global::_003CModule_003E.PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002EInit((PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E*)(&obj), global::_003CModule_003E.PFContext_002EGetVectorAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr2)));
						if (num7 < 0)
						{
							throw new AdomdException(num7, revertToErrorCount);
						}
						int num8 = global::_003CModule_003E.PFVectorBase_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E_002EInit((PFVectorBase_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E*)(&obj2), global::_003CModule_003E.PFContext_002EGetVectorAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr2)));
						if (num8 < 0)
						{
							throw new AdomdException(num8, revertToErrorCount);
						}
						int num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E*, PFVector_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E*, int>)(*(ulong*)(*(long*)in_pDistHelper + 520)))((nint)in_pDistHelper, &obj, &obj2);
						if (num9 < 0)
						{
							throw new AdomdException(num9, revertToErrorCount);
						}
						num2 = global::_003CModule_003E.PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002ECount((PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E*)(&obj));
						long num10 = 0L;
						if (0 < num2)
						{
							do
							{
								uint* ptr5 = global::_003CModule_003E.PFVectorBase_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E_002E_005B_005D((PFVectorBase_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E*)(&obj2), num10);
								MiningAttribute miningAttribute3 = new MiningAttribute(*global::_003CModule_003E.PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002E_005B_005D((PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E*)(&obj), num10), *ptr5);
								miningAttribute3.m_parent.SetObjectPtr((global::IUnknown*)in_pDistHelper);
								miningAttribute3.parentModel = parentModel;
								m_parent.GetInnerList().Add(miningAttribute3);
								num10++;
							}
							while (num10 < num2);
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVector_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E*, void>)(&global::_003CModule_003E.PFVector_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						throw;
					}
					global::_003CModule_003E.PFVectorBase_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E_002E_007Bdtor_007D((PFVectorBase_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E*)(&obj2));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E*, void>)(&global::_003CModule_003E.PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				global::_003CModule_003E.PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002E_007Bdtor_007D(&obj);
				break;
			}
			case MiningFeatureSelection.Output:
				global::_003CModule_003E.PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002E_007Bctor_007D(&obj3, null);
				try
				{
					global::_003CModule_003E.PFVector_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E_002E_007Bctor_007D(&obj4, null);
					try
					{
						int num11 = global::_003CModule_003E.PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002EInit((PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E*)(&obj3), global::_003CModule_003E.PFContext_002EGetVectorAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr2)));
						if (num11 < 0)
						{
							throw new AdomdException(num11, revertToErrorCount);
						}
						int num12 = global::_003CModule_003E.PFVectorBase_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E_002EInit((PFVectorBase_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E*)(&obj4), global::_003CModule_003E.PFContext_002EGetVectorAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr2)));
						if (num12 < 0)
						{
							throw new AdomdException(num12, revertToErrorCount);
						}
						int num13 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E*, PFVector_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E*, int>)(*(ulong*)(*(long*)in_pDistHelper + 528)))((nint)in_pDistHelper, &obj3, &obj4);
						if (num13 < 0)
						{
							throw new AdomdException(num13, revertToErrorCount);
						}
						num2 = global::_003CModule_003E.PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002ECount((PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E*)(&obj3));
						long num14 = 0L;
						if (0 < num2)
						{
							do
							{
								uint* ptr6 = global::_003CModule_003E.PFVectorBase_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E_002E_005B_005D((PFVectorBase_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E*)(&obj4), num14);
								MiningAttribute miningAttribute4 = new MiningAttribute(*global::_003CModule_003E.PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002E_005B_005D((PFVectorBase_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E*)(&obj3), num14), *ptr6);
								miningAttribute4.m_parent.SetObjectPtr((global::IUnknown*)in_pDistHelper);
								miningAttribute4.parentModel = parentModel;
								m_parent.GetInnerList().Add(miningAttribute4);
								num14++;
							}
							while (num14 < num2);
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVector_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E*, void>)(&global::_003CModule_003E.PFVector_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					global::_003CModule_003E.PFVectorBase_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E_002E_007Bdtor_007D((PFVectorBase_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E*)(&obj4));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E*, void>)(&global::_003CModule_003E.PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				global::_003CModule_003E.PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002E_007Bdtor_007D(&obj3);
				break;
			case MiningFeatureSelection.InputAndOutput:
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)in_pDistHelper + 496)))((nint)in_pDistHelper) != 0)
				{
					int* ptr7 = null;
					uint* ptr8 = null;
					int num15 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long*, int**, uint**, int>)(*(ulong*)(*(long*)in_pDistHelper + 536)))((nint)in_pDistHelper, &num2, &ptr7, &ptr8);
					if (num15 < 0)
					{
						throw new AdomdException(num15, revertToErrorCount);
					}
					long num16 = 0L;
					if (0 >= num2)
					{
						break;
					}
					do
					{
						long num17 = num16 * 4;
						uint num18 = *(uint*)(num17 + (nint)ptr8);
						if ((num18 & 0x600) == 1536)
						{
							MiningAttribute miningAttribute5 = new MiningAttribute(*(int*)(num17 + (nint)ptr7), num18);
							miningAttribute5.m_parent.SetObjectPtr((global::IUnknown*)in_pDistHelper);
							miningAttribute5.parentModel = parentModel;
							m_parent.GetInnerList().Add(miningAttribute5);
						}
						num16++;
					}
					while (num16 < num2);
					break;
				}
				int num19 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long*, int>)(*(ulong*)(*(long*)in_pDistHelper + 504)))((nint)in_pDistHelper, &num2);
				if (num19 < 0)
				{
					throw new AdomdException(num19, revertToErrorCount);
				}
				long num20 = 0L;
				if (0 >= num2)
				{
					break;
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num23);
				do
				{
					int num21 = (int)num20;
					int num22 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, uint*, int>)(*(ulong*)(*(long*)in_pDistHelper + 480)))((nint)in_pDistHelper, num21, &num23);
					if (num22 >= 0)
					{
						if ((num23 & 0x600) == 1536)
						{
							MiningAttribute miningAttribute6 = new MiningAttribute(num21);
							miningAttribute6.m_parent.SetObjectPtr((global::IUnknown*)in_pDistHelper);
							miningAttribute6.parentModel = parentModel;
							m_parent.GetInnerList().Add(miningAttribute6);
						}
						num20++;
						continue;
					}
					throw new AdomdException(num22, revertToErrorCount);
				}
				while (num20 < num2);
				break;
			}
			case MiningFeatureSelection.Selected:
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)in_pDistHelper + 496)))((nint)in_pDistHelper) != 0)
				{
					int* ptr3 = null;
					uint* ptr4 = null;
					int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long*, int**, uint**, int>)(*(ulong*)(*(long*)in_pDistHelper + 536)))((nint)in_pDistHelper, &num2, &ptr3, &ptr4);
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					long num3 = 0L;
					if (0 < num2)
					{
						do
						{
							long num4 = num3 * 4;
							MiningAttribute miningAttribute = new MiningAttribute(*(int*)(num4 + (nint)ptr3), *(uint*)(num4 + (nint)ptr4));
							miningAttribute.m_parent.SetObjectPtr((global::IUnknown*)in_pDistHelper);
							miningAttribute.parentModel = parentModel;
							m_parent.GetInnerList().Add(miningAttribute);
							num3++;
						}
						while (num3 < num2);
					}
					break;
				}
				int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long*, int>)(*(ulong*)(*(long*)in_pDistHelper + 504)))((nint)in_pDistHelper, &num2);
				if (num5 < 0)
				{
					throw new AdomdException(num5, revertToErrorCount);
				}
				long num6 = 0L;
				if (0 < num2)
				{
					do
					{
						MiningAttribute miningAttribute2 = new MiningAttribute((int)num6);
						miningAttribute2.m_parent.SetObjectPtr((global::IUnknown*)in_pDistHelper);
						miningAttribute2.parentModel = parentModel;
						m_parent.GetInnerList().Add(miningAttribute2);
						num6++;
					}
					while (num6 < num2);
				}
				break;
			}
			case (MiningFeatureSelection)3:
			case (MiningFeatureSelection)5:
			case (MiningFeatureSelection)6:
			case (MiningFeatureSelection)7:
			case (MiningFeatureSelection)9:
			case (MiningFeatureSelection)10:
			case (MiningFeatureSelection)11:
				break;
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
				try
				{
					return;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVector_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E*, void>)(&global::_003CModule_003E.PFVector_003Cunsigned_0020long_002CPFVectorSupport_003A_003ADefaultElemManip_003Cunsigned_0020long_003E_0020_003E_002E_007Bdtor_007D), &obj4);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E*, void>)(&global::_003CModule_003E.PFVector_003Clong_002CPFVectorSupport_003A_003ADefaultElemManip_003Clong_003E_0020_003E_002E_007Bdtor_007D), &obj3);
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
