using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class SetBuilder : IDisposable
{
	internal ArrayList m_mpTupleList;

	public int Count => m_mpTupleList.Count;

	public Tuple this[int index] => m_mpTupleList[index] as Tuple;

	public SetBuilder(Tuple tuple)
	{
		ArrayList arrayList = (m_mpTupleList = new ArrayList());
		if (null != tuple)
		{
			arrayList.Add(tuple);
		}
	}

	public SetBuilder()
	{
		m_mpTupleList = new ArrayList();
	}

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	public void Add(Tuple tuple)
	{
		if (null != tuple)
		{
			m_mpTupleList.Add(tuple);
		}
	}

	public unsafe Set ToSet()
	{
		//Discarded unreachable code: IL_0161
		//IL_001f: Expected I, but got I8
		//IL_0030: Expected I, but got I8
		//IL_00b7: Expected I8, but got I
		//IL_00e4: Expected I, but got I8
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		Set result;
		try
		{
			MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVectorRefPtr_003CMDFTuple_003E pFVectorRefPtr_003CMDFTuple_003E);
			global::_003CModule_003E.PFVectorRefPtr_003CMDFTuple_003E_002E_007Bctor_007D(&pFVectorRefPtr_003CMDFTuple_003E, null);
			try
			{
				int num = global::_003CModule_003E.PFVectorBase_003CMDFTuple_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDFTuple_003E_0020_003E_002EInit((PFVectorBase_003CMDFTuple_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDFTuple_003E_0020_003E*)(&pFVectorRefPtr_003CMDFTuple_003E), global::_003CModule_003E.MDContext_002EGetVectorAlloc(ptr));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				long num2 = m_mpTupleList.Count;
				int num3 = global::_003CModule_003E.PFVectorBase_003CMDFTuple_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDFTuple_003E_0020_003E_002ESetSize((PFVectorBase_003CMDFTuple_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDFTuple_003E_0020_003E*)(&pFVectorRefPtr_003CMDFTuple_003E), num2, false);
				if (num3 < 0)
				{
					throw new AdomdException(num3, revertToErrorCount);
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFTuple_003E pFComPtr_003CMDFTuple_003E);
				global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bctor_007D(&pFComPtr_003CMDFTuple_003E);
				try
				{
					long num4 = 0L;
					if (num2 > 0)
					{
						do
						{
							(m_mpTupleList[(int)num4] as Tuple).m_MDFTuple.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002E_0026((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E)));
							*(long*)global::_003CModule_003E.PFVectorBase_003CMDFTuple_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDFTuple_003E_0020_003E_002E_005B_005D((PFVectorBase_003CMDFTuple_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDFTuple_003E_0020_003E*)(&pFVectorRefPtr_003CMDFTuple_003E), num4) = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002EDetach((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E));
							num4++;
						}
						while (num4 < num2);
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E);
					global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E);
					try
					{
						int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PFVectorRefPtr_003CMDFTuple_003E*, MDSet**, int>)(*(ulong*)(*(long*)ptr2 + 184)))((nint)ptr2, ptr, &pFVectorRefPtr_003CMDFTuple_003E, global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
						if (num5 < 0)
						{
							throw new AdomdException(num5, revertToErrorCount);
						}
						result = new Set(global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFTuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFTuple_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFTuple_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVectorRefPtr_003CMDFTuple_003E*, void>)(&global::_003CModule_003E.PFVectorRefPtr_003CMDFTuple_003E_002E_007Bdtor_007D), &pFVectorRefPtr_003CMDFTuple_003E);
				throw;
			}
			global::_003CModule_003E.PFVectorBase_003CMDFTuple_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDFTuple_003E_0020_003E_002E_007Bdtor_007D((PFVectorBase_003CMDFTuple_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDFTuple_003E_0020_003E*)(&pFVectorRefPtr_003CMDFTuple_003E));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		return result;
	}

	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			m_mpTupleList = null;
			GC.SuppressFinalize(this);
		}
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
