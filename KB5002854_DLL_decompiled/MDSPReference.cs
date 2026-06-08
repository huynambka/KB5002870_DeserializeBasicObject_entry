using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.AdomdServer;

internal sealed class MDSPReference : MarshalByRefObject
{
	private class MDMethodInfo
	{
		internal MethodInfo m_mpMethodInfo;

		internal int m_Weight;

		internal MDMethodInfo(MethodInfo in_methodInfo, int in_weight)
		{
			m_mpMethodInfo = in_methodInfo;
			m_Weight = in_weight;
		}
	}

	private Server m_mpServer;

	private MDAdomdConnectionsContainer m_mpConnectionsContainer;

	private List<MDMethodInfo> m_mpFunctionsList;

	private bool m_fIsNetVBA;

	public MDSPReference(Server m_mpServer, MDAdomdConnectionsContainer mpConnectionsContainer)
	{
		this.m_mpServer = m_mpServer;
		m_mpConnectionsContainer = mpConnectionsContainer;
		m_mpFunctionsList = new List<MDMethodInfo>();
		m_fIsNetVBA = false;
	}

	public sealed override object InitializeLifetimeService()
	{
		return null;
	}

	internal void ClearContents()
	{
		m_mpFunctionsList.Clear();
		m_fIsNetVBA = false;
	}

	internal void AddMethods(IEnumerable<MethodInfo> in_mpMethods)
	{
		IEnumerator<MethodInfo> enumerator = in_mpMethods.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				m_mpFunctionsList.Add(new MDMethodInfo(enumerator.Current, 0));
			}
			while (enumerator.MoveNext());
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal bool IsNetVBA()
	{
		return m_fIsNetVBA;
	}

	internal void SetNetVBA([MarshalAs(UnmanagedType.U1)] bool in_fIsNetVBA)
	{
		m_fIsNetVBA = in_fIsNetVBA;
	}

	internal unsafe void GetReturnType(IntPtr in_pMDContext, long in_cArgs, IntPtr in_ppArgs, IntPtr out_pResultType)
	{
		MethodInfo io_rmpFunction = null;
		MDContext* ptr = (MDContext*)in_pMDContext.ToPointer();
		MDFormula** in_pArgs = (MDFormula**)in_ppArgs.ToPointer();
		int* out_pVarType = (int*)out_pResultType.ToPointer();
		if (ptr == null)
		{
			throw new ArgumentException();
		}
		if (!global::_003CModule_003E.MDContext_002EIsDMXDialect(ptr))
		{
			throw new ArgumentException();
		}
		FindFunction(ptr, in_cArgs, in_pArgs, ref io_rmpFunction);
		PXMGDOMUtils.ConvertRuntimeToValue(ptr, io_rmpFunction.ReturnType, out_pVarType);
	}

	internal unsafe void Execute(IntPtr in_pMDContext, IntPtr in_pImpersonateInfo, IntPtr in_pstrFunctionName, long in_cArgs, IntPtr in_pArgs, IntPtr out_ppResult)
	{
		//IL_0061: Expected I, but got I8
		//IL_0079: Expected I, but got I8
		//IL_0155: Expected I, but got I8
		//IL_013e: Expected I, but got I8
		//IL_01b9: Expected I, but got I8
		//IL_038d: Expected I8, but got I
		//IL_0223: Expected I, but got I8
		//IL_0355: Expected I, but got I8
		//IL_024e: Expected I, but got I8
		//IL_0267: Expected I, but got I8
		//IL_02b2: Expected I, but got I8
		//IL_02f6: Expected I, but got I8
		//IL_030f: Expected I, but got I8
		MethodInfo io_rmpFunction = null;
		MDContext* ptr = (MDContext*)in_pMDContext.ToPointer();
		PCImpersonationInfo* in_pImpersonateInfo2 = (PCImpersonationInfo*)in_pImpersonateInfo.ToPointer();
		MDFormula** ptr2 = (MDFormula**)in_pArgs.ToPointer();
		MDValue** ptr3 = (MDValue**)out_ppResult.ToPointer();
		in_pstrFunctionName.ToPointer();
		*(long*)ptr3 = 0L;
		if (ptr == null)
		{
			throw new ArgumentException();
		}
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		PXSession* ptr4 = (PXSession*)global::_003CModule_003E.PCExecutionContext_002EGetPCSession(global::_003CModule_003E.MDContext_002EGetExecCtx(ptr));
		if (0L == (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCTransaction*>)(*(ulong*)(*(long*)ptr4 + 928)))((nint)ptr4))
		{
			throw new AdomdException(-1056309078);
		}
		uint in_idOfSession = global::_003CModule_003E.PXSession_002EGetSPID((PXSession*)((ulong)(nint)ptr4 + 48uL));
		AdomdConnection adomdConnection = m_mpConnectionsContainer.GetConnection(in_idOfSession);
		if (adomdConnection == null)
		{
			adomdConnection = new AdomdConnection();
		}
		LocalConnection localConnection = new LocalConnection();
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDManagedCallContext mDManagedCallContext);
			global::_003CModule_003E.MDManagedCallContext_002E_007Bctor_007D(&mDManagedCallContext, ptr4, global::_003CModule_003E.MDContext_002EGetExecCtx(ptr), ptr, m_mpServer, adomdConnection, localConnection);
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoManagedCallContext mDAutoManagedCallContext);
				global::_003CModule_003E.MDAutoManagedCallContext_002E_007Bctor_007D(&mDAutoManagedCallContext, &mDManagedCallContext);
				try
				{
					FindFunction(ptr, in_cArgs, ptr2, ref io_rmpFunction);
					if (!IsNetVBA() && global::_003CModule_003E.PCExecutionContext_002EIsPrepare(global::_003CModule_003E.MDContext_002EGetExecCtx(ptr)))
					{
						CheckSafeToPrepare(io_rmpFunction);
					}
					ParameterInfo[] parameters = io_rmpFunction.GetParameters();
					long num = parameters.Length;
					object[] array = new object[(int)num];
					for (long num2 = 0L; num2 < num; num2++)
					{
						int num3 = (int)num2;
						Type parameterType = ((ParameterInfo)((IList)parameters)[num3]).ParameterType;
						if (m_fIsNetVBA)
						{
							array[num3] = PXMGDOMUtils.ConvertScalarFormulaToRuntime(ptr, parameterType, (MDFormula*)(*(ulong*)(num2 * 8 + (nint)ptr2)));
						}
						else
						{
							array[num3] = PXMGDOMUtils.ConvertFormulaToRuntime(ptr, parameterType, (MDFormula*)(*(ulong*)(num2 * 8 + (nint)ptr2)));
						}
					}
					object obj = null;
					object obj2 = null;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoImpersonate mDAutoImpersonate);
					global::_003CModule_003E.MDAutoImpersonate_002E_007Bctor_007D(&mDAutoImpersonate, ptr, in_pImpersonateInfo2);
					object in_pObject;
					try
					{
						if (!io_rmpFunction.IsStatic)
						{
							obj = Activator.CreateInstance(io_rmpFunction.DeclaringType);
						}
						in_pObject = io_rmpFunction.Invoke(obj, array);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoImpersonate*, void>)(&global::_003CModule_003E.MDAutoImpersonate_002E_007Bdtor_007D), &mDAutoImpersonate);
						throw;
					}
					global::_003CModule_003E.MDAutoImpersonate_002E_007Bdtor_007D(&mDAutoImpersonate);
					if (0L == (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCTransaction*>)(*(ulong*)(*(long*)ptr4 + 928)))((nint)ptr4))
					{
						throw new AdomdException(-1056309078);
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDValue_003E pFComPtr_003CMDValue_003E);
					global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bctor_007D(&pFComPtr_003CMDValue_003E);
					try
					{
						PXMGDOMUtils.ConvertRuntimeToValue(ptr, in_pObject, global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_0026((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E)));
						if (global::_003CModule_003E.MDContext_002EIsInCall(ptr) && !global::_003CModule_003E.PCExecutionContext_002EIsResultRowset(global::_003CModule_003E.MDContext_002EGetExecCtx(ptr)))
						{
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E);
							global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E);
							try
							{
								_PFNoAddRefReleaseOnPFComPtr_003CMDValue_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_002D_003E((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E));
								int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)ptr5 + 552)))((nint)ptr5, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)));
								int num5 = num4;
								if (num4 < 0)
								{
									throw new AdomdException(num4, revertToErrorCount);
								}
								if (num4 == 0 && global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)) + 16uL)) == 13)
								{
									System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCRowset_003E pFComPtr_003CPCRowset_003E);
									global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bctor_007D(&pFComPtr_003CPCRowset_003E, (PCRowset*)global::_003CModule_003E.PFVariantBase_002EGetIUnknown((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)) + 16uL)));
									try
									{
										System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCXmlResult_003E pFComPtr_003CPCXmlResult_003E);
										global::_003CModule_003E.PFComPtr_003CPCXmlResult_003E_002E_007Bctor_007D(&pFComPtr_003CPCXmlResult_003E);
										try
										{
											int num6 = global::_003CModule_003E.PFComPtr_003CPCXmlResult_003E_002ECreateInstance(&pFComPtr_003CPCXmlResult_003E, global::_003CModule_003E.MDContext_002EGetGeneralAlloc(ptr));
											if (num6 < 0)
											{
												throw new AdomdException(num6, revertToErrorCount);
											}
											PCExecutionContext* ptr6 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
											int num7 = global::_003CModule_003E.PCXmlResult_002EInit((PCXmlResult*)global::_003CModule_003E.PFComPtrWithParent_003CPCXmlResult_003E_002E_002D_003E((PFComPtrWithParent_003CPCXmlResult_003E*)(&pFComPtr_003CPCXmlResult_003E)), ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFXMLWriter*>)(*(ulong*)(*(long*)ptr6 + 440)))((nint)ptr6));
											if (num7 < 0)
											{
												throw new AdomdException(num7, revertToErrorCount);
											}
											_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* ptr7 = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
											int num8 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCXmlResult*, int, ulong, int>)(*(ulong*)(*(long*)ptr7 + 584)))((nint)ptr7, global::_003CModule_003E.PFComPtrWithParent_003CPCXmlResult_003E_002E_002EPEAVPCXmlResult_0040_0040((PFComPtrWithParent_003CPCXmlResult_003E*)(&pFComPtr_003CPCXmlResult_003E)), global::_003CModule_003E._003FGetResultMask_0040PCExecutionContext_0040_0040_0024_0024FQEBA_003FAW4PCResultTypeMask_0040_0040XZ(global::_003CModule_003E.MDContext_002EGetExecCtx(ptr)), 0uL);
											if (num8 < 0)
											{
												throw new AdomdException(num8, revertToErrorCount);
											}
											global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_003D(&pFComPtr_003CMDValue_003E, null);
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXmlResult_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXmlResult_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXmlResult_003E);
											throw;
										}
										global::_003CModule_003E.PFComPtr_003CPCXmlResult_003E_002E_007Bdtor_007D(&pFComPtr_003CPCXmlResult_003E);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCRowset_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D), &pFComPtr_003CPCRowset_003E);
										throw;
									}
									global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D(&pFComPtr_003CPCRowset_003E);
								}
								else
								{
									PCExecutionContext* intPtr = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
									int num9 = global::_003CModule_003E.PFXMLWriterBase_002EEmptyResponse((PFXMLWriterBase*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFXMLWriter*>)(*(ulong*)(*(long*)intPtr + 440)))((nint)intPtr));
									if (num9 < 0)
									{
										throw new AdomdException(num9, revertToErrorCount);
									}
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E);
								throw;
							}
							global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E);
						}
						*(long*)ptr3 = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002EDetach((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E));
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoManagedCallContext*, void>)(&global::_003CModule_003E.MDAutoManagedCallContext_002E_007Bdtor_007D), &mDAutoManagedCallContext);
					throw;
				}
				global::_003CModule_003E.MDAutoManagedCallContext_002E_007Bdtor_007D(&mDAutoManagedCallContext);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDManagedCallContext*, void>)(&global::_003CModule_003E.MDManagedCallContext_002E_007Bdtor_007D), &mDManagedCallContext);
				throw;
			}
			try
			{
				try
				{
					global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003ALocalConnection_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003ALocalConnection_0020_005E_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref mDManagedCallContext, 56)));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AAdomdConnection_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AAdomdConnection_0020_005E_003E_002E_007Bdtor_007D), System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref mDManagedCallContext, 48)));
					throw;
				}
				global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AAdomdConnection_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AAdomdConnection_0020_005E_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref mDManagedCallContext, 48)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AServer_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AServer_0020_005E_003E_002E_007Bdtor_007D), System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref mDManagedCallContext, 40)));
				throw;
			}
			global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AServer_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AServer_0020_005E_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref mDManagedCallContext, 40)));
		}
		finally
		{
			localConnection.Dispose();
		}
	}

	private unsafe void FindFunction(MDContext* in_pMDContext, long in_cArgs, MDFormula** in_pArgs, ref MethodInfo io_rmpFunction)
	{
		//IL_0096: Expected I8, but got I
		//IL_00a1: Expected I8, but got I
		//IL_010a: Expected I, but got I8
		//IL_00d1: Expected I, but got I8
		//IL_00e1: Expected I, but got I8
		//IL_00e1: Expected I, but got I8
		//IL_0126: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFAlloca pFAlloca);
		global::_003CModule_003E.PFAlloca_002E_007Bctor_007D(&pFAlloca);
		long revertToErrorCount;
		List<MDMethodInfo> list;
		List<ParameterInfo[]> list2;
		int count2;
		try
		{
			revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			int count = m_mpFunctionsList.Count;
			list = new List<MDMethodInfo>(count);
			list2 = new List<ParameterInfo[]>(count);
			GetOverloadsWithMatchingArgCount(in_cArgs, list, list2);
			count2 = list.Count;
			switch (count2)
			{
			case 0:
				throw new AdomdException(-1056309139);
			case 1:
				io_rmpFunction = list[0].m_mpMethodInfo;
				goto IL_0074;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFAlloca*, void>)(&global::_003CModule_003E.PFAlloca_002E_007Bdtor_007D), &pFAlloca);
			throw;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoArray_003CPFComPtr_003CMDValue_003E_0020_003E obj);
		try
		{
			PFIAllocator* ptr = global::_003CModule_003E.PFAlloca_002EGetVectorAlloc(&pFAlloca);
			*(long*)(&obj) = 0L;
			System.Runtime.CompilerServices.Unsafe.As<MDAutoArray_003CPFComPtr_003CMDValue_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj, 8)) = (nint)ptr;
			*(long*)(&obj) = (nint)global::_003CModule_003E.PF_NEW_ARRAY_internal_003Cclass_0020PFComPtr_003Cclass_0020MDValue_003E_0020_003E(in_cArgs, ptr);
			if (0 == *(long*)(&obj))
			{
				throw new OutOfMemoryException();
			}
			try
			{
				long num = 0L;
				if (0 < in_cArgs)
				{
					do
					{
						long num2 = num * 8;
						long num3 = *(long*)(num2 + (nint)in_pArgs);
						int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDValue**, int>)(*(ulong*)(*(long*)num3 + 536)))((nint)num3, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_0026((PFComPtrWithParent_003CMDValue_003E*)(num2 + *(long*)(&obj))));
						if (num4 >= 0)
						{
							num++;
							continue;
						}
						throw new AdomdException(num4, revertToErrorCount);
					}
					while (num < in_cArgs);
				}
				CalculateOverloadWeights(in_pMDContext, (MDValue**)(*(ulong*)(&obj)), list, list2);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoArray_003CPFComPtr_003CMDValue_003E_0020_003E*, void>)(&global::_003CModule_003E.MDAutoArray_003CPFComPtr_003CMDValue_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			global::_003CModule_003E.PF_DELETE_ARRAY_003Cclass_0020PFComPtr_003Cclass_0020MDValue_003E_0020_003E((PFComPtr_003CMDValue_003E**)(&obj), (PFIAllocator*)System.Runtime.CompilerServices.Unsafe.As<MDAutoArray_003CPFComPtr_003CMDValue_003E_0020_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj, 8)));
			MDMethodInfo mDMethodInfo = new MDMethodInfo(null, 0);
			int num5 = 0;
			if (0 < count2)
			{
				do
				{
					MDMethodInfo mDMethodInfo2 = list[num5];
					if (mDMethodInfo2.m_Weight > mDMethodInfo.m_Weight)
					{
						mDMethodInfo = mDMethodInfo2;
					}
					num5++;
				}
				while (num5 < count2);
			}
			if (mDMethodInfo.m_Weight == 0)
			{
				throw new AdomdException(-1056309139);
			}
			io_rmpFunction = mDMethodInfo.m_mpMethodInfo;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFAlloca*, void>)(&global::_003CModule_003E.PFAlloca_002E_007Bdtor_007D), &pFAlloca);
			throw;
		}
		global::_003CModule_003E.PFAlloca_002E_007Bdtor_007D(&pFAlloca);
		goto IL_018d;
		IL_0074:
		global::_003CModule_003E.PFAlloca_002E_007Bdtor_007D(&pFAlloca);
		goto IL_018d;
		IL_018d:
		try
		{
			try
			{
				return;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoArray_003CPFComPtr_003CMDValue_003E_0020_003E*, void>)(&global::_003CModule_003E.MDAutoArray_003CPFComPtr_003CMDValue_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFAlloca*, void>)(&global::_003CModule_003E.PFAlloca_002E_007Bdtor_007D), &pFAlloca);
			throw;
		}
	}

	private unsafe void CheckSafeToPrepare(MethodInfo in_mpFunction)
	{
		object[] customAttributes = in_mpFunction.GetCustomAttributes(typeof(SafeToPrepareAttribute), inherit: false);
		int length = customAttributes.Length;
		int num = 0;
		if (0 < length)
		{
			do
			{
				if (!((SafeToPrepareAttribute)((IList)customAttributes)[num]).IsSafeToPrepare)
				{
					num++;
					continue;
				}
				return;
			}
			while (num < length);
		}
		AdomdException ex = new AdomdException(-1056309052);
		ex.AddLastErrorNote(in_mpFunction.Name, new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_05PGDEBNJC_0040sproc_003F_0024AA_0040)));
		throw ex;
	}

	private void GetOverloadsWithMatchingArgCount(long in_cArgs, List<MDMethodInfo> in_mpMDMethodInfos, List<ParameterInfo[]> in_mpParamInfos)
	{
		int count = m_mpFunctionsList.Count;
		int num = 0;
		if (0 >= count)
		{
			return;
		}
		do
		{
			MDMethodInfo mDMethodInfo = m_mpFunctionsList[num];
			ParameterInfo[] parameters = mDMethodInfo.m_mpMethodInfo.GetParameters();
			if (parameters.Length == in_cArgs)
			{
				in_mpMDMethodInfos.Add(mDMethodInfo);
				in_mpParamInfos.Add(parameters);
			}
			num++;
		}
		while (num < count);
	}

	private unsafe void CalculateOverloadWeights(MDContext* in_pMDContext, MDValue** in_ppArgs, List<MDMethodInfo> in_mpListOfOverloads, List<ParameterInfo[]> in_mpListOfParamInfos)
	{
		//IL_0059: Expected I, but got I8
		int count = in_mpListOfOverloads.Count;
		int num = 0;
		if (0 >= count)
		{
			return;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out long num4);
		do
		{
			MDMethodInfo mDMethodInfo = in_mpListOfOverloads[num];
			mDMethodInfo.m_Weight = 0;
			ParameterInfo[] array = in_mpListOfParamInfos[num];
			long num2 = array.Length;
			long num3 = 0L;
			if (0 < num2)
			{
				do
				{
					Type parameterType = ((ParameterInfo)((IList)array)[(int)num3]).ParameterType;
					PXMGDOMUtils.CanConvertValueToRuntime(in_pMDContext, parameterType, (MDValue*)(*(ulong*)(num3 * 8 + (nint)in_ppArgs)), &num4);
					mDMethodInfo.m_Weight = (int)(mDMethodInfo.m_Weight + num4);
					num3++;
				}
				while (num3 < num2);
			}
			num++;
		}
		while (num < count);
	}
}
