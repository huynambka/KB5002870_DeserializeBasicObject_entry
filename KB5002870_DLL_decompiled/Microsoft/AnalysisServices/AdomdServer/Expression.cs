using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class Expression : IDisposable
{
	internal InternalObject m_parent;

	private string m_mpExprText;

	public unsafe string ExpressionText
	{
		get
		{
			return m_mpExprText;
		}
		set
		{
			//IL_000d: Expected I, but got I8
			//IL_005a: Expected I, but got I8
			//IL_005b: Expected I8, but got I
			//IL_0077: Expected I, but got I8
			//IL_0077: Expected I, but got I8
			//IL_0093: Expected I, but got I8
			m_parent.SetObjectPtr(null);
			m_mpExprText = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E);
			if (null != value)
			{
				MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
				global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
				try
				{
					ref byte reference = ref *(byte*)value;
					if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
					{
						reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
					}
					fixed (char* ptr2 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
					{
						global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E);
						try
						{
							long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
							long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
							int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, ushort*, MDFormula**, int, int>)(*(ulong*)(*(long*)num + 152)))((nint)num, ptr, (ushort*)ptr2, global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)), 13);
							if (num2 < 0)
							{
								throw new AdomdException(num2, revertToErrorCount);
							}
							m_parent.SetObjectPtr((global::IUnknown*)(*(ulong*)(&pFComPtr_003CMDFormula_003E)));
							m_mpExprText = value;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E);
					}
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
					return;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E);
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
	}

	internal unsafe Expression(MDFormula* in_pFormula)
	{
		InternalObject internalObject = (m_parent = new InternalObject());
		if (in_pFormula == null)
		{
			throw new ArgumentException();
		}
		internalObject.SetObjectPtr((global::IUnknown*)in_pFormula);
	}

	public Expression(string expressionText)
	{
		m_parent = new InternalObject();
		ExpressionText = expressionText;
	}

	public Expression()
	{
		m_parent = new InternalObject();
	}

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	public unsafe MDXValue CalculateMdxObject(Tuple tuple)
	{
		return CalculateHelper(tuple, (delegate* unmanaged[Cdecl, Cdecl]<MDContext*, MDFormula*, MDFTuple*, MDSonarRegistrySet*, MDValue**, void>)global::_003CModule_003E.__unep_0040_003FVCalculateFormula_0040_0040_0024_0024FYAXPEAVMDContext_0040_0040PEAVMDFormula_0040_0040PEAVMDFTuple_0040_0040PEAVMDSonarRegistrySet_0040_0040PEAPEAVMDValue_0040_0040_0040Z);
	}

	public unsafe MDXValue Calculate(Tuple tuple)
	{
		return CalculateHelper(tuple, (delegate* unmanaged[Cdecl, Cdecl]<MDContext*, MDFormula*, MDFTuple*, MDSonarRegistrySet*, MDValue**, void>)global::_003CModule_003E.__unep_0040_003FVCalculateFormulaScalar_0040_0040_0024_0024FYAXPEAVMDContext_0040_0040PEAVMDFormula_0040_0040PEAVMDFTuple_0040_0040PEAVMDSonarRegistrySet_0040_0040PEAPEAVMDValue_0040_0040_0040Z);
	}

	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			InternalObject parent = m_parent;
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

	private unsafe MDXValue CalculateHelper(Tuple tuple, delegate* unmanaged[Cdecl, Cdecl]<MDContext*, MDFormula*, MDFTuple*, MDSonarRegistrySet*, MDValue**, void> function)
	{
		//Discarded unreachable code: IL_0122
		//IL_00ac: Expected I, but got I8
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		MDXValue result;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E);
			global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E);
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)));
				if (global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0021((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)))
				{
					throw new ArgumentException();
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSonarRegistrySet_003E pFComPtr_003CMDSonarRegistrySet_003E);
				global::_003CModule_003E.PFComPtr_003CMDSonarRegistrySet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSonarRegistrySet_003E);
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFTuple_003E pFComPtr_003CMDFTuple_003E);
					global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bctor_007D(&pFComPtr_003CMDFTuple_003E);
					try
					{
						if (null != tuple)
						{
							tuple.m_MDFTuple.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002E_0026((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E)));
							if (null != tuple.m_set)
							{
								tuple.m_set.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDSonarRegistrySet_003E_002E_0026((PFComPtrWithParent_003CMDSonarRegistrySet_003E*)(&pFComPtr_003CMDSonarRegistrySet_003E)));
							}
						}
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDValue_003E pFComPtr_003CMDValue_003E);
						global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bctor_007D(&pFComPtr_003CMDValue_003E);
						try
						{
							function(ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_002EPEAVMDFormula_0040_0040((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002E_002EPEAVMDFTuple_0040_0040((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDSonarRegistrySet_003E_002E_002EPEAVMDSonarRegistrySet_0040_0040((PFComPtrWithParent_003CMDSonarRegistrySet_003E*)(&pFComPtr_003CMDSonarRegistrySet_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_0026((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E)));
							result = new MDXValue((MDValue*)(*(ulong*)(&pFComPtr_003CMDValue_003E)));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDValue_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D), &pFComPtr_003CMDValue_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D(&pFComPtr_003CMDValue_003E);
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSonarRegistrySet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSonarRegistrySet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSonarRegistrySet_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDSonarRegistrySet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSonarRegistrySet_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E);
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

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
