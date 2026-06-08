using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.AdomdServer;

internal sealed class MDAssemblyContext : MarshalByRefObject
{
	private string m_mpAssemblyName;

	private string m_mpAssemblyPath;

	private Assembly m_mpAssembly;

	private List<Type> m_mpListOfPluginTypes;

	private Server m_mpServer;

	private MDAdomdConnectionsContainer m_mpConnectionsContainer;

	private static MDAssemblyCallbackHelper m_mpCallbackHelper;

	public MDAssemblyContext()
	{
		m_mpServer = new Server();
		m_mpConnectionsContainer = new MDAdomdConnectionsContainer();
	}

	public sealed override object InitializeLifetimeService()
	{
		return null;
	}

	internal unsafe static void AppDomainDelegate(PCAssemblyBase* in_pAssembly, MDManagedAssembly* in_pManagedAssembly, PFString* in_strAssemblyPath, PFString* in_strClassName, PFString* in_strFunctionName, MDSpFunction** out_ppFunction)
	{
		//IL_002c: Expected I, but got I8
		//IL_00a2: Expected I, but got I8
		//IL_0123: Expected I, but got I8
		//IL_0130: Expected I8, but got I
		MDAssemblyContext out_mpAssemblyContext = null;
		MDSPReference out_mpSPReference = null;
		if (out_ppFunction == null)
		{
			throw new ArgumentException();
		}
		*(long*)out_ppFunction = 0L;
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		int num = global::_003CModule_003E.MDManagedAssembly_002EGetOrCreateAssemblyContext(in_pManagedAssembly, in_strAssemblyPath, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)in_pAssembly + 144)))((nint)in_pAssembly), ref out_mpAssemblyContext);
		if (num < 0)
		{
			throw new AdomdException(num, revertToErrorCount);
		}
		int num2 = global::_003CModule_003E.MDManagedAssembly_002EGetSPReference(in_pManagedAssembly, ref out_mpSPReference);
		if (num2 < 0)
		{
			throw new AdomdException(num2, revertToErrorCount);
		}
		try
		{
			byte netVBA = ((2 == global::_003CModule_003E._003FGetSystemAssemblyType_0040PCAssemblyBase_0040_0040_0024_0024FQEBA_003FAW4PC_SystemAssemblyType_0040_0040XZ(in_pAssembly)) ? ((byte)1) : ((byte)0));
			out_mpSPReference.SetNetVBA(netVBA != 0);
			IntPtr in_pstrClassName = new IntPtr(in_strClassName);
			IntPtr in_pstrFunctionName = new IntPtr(in_strFunctionName);
			if (!out_mpAssemblyContext.FindFunctionInAssembly(in_pstrClassName, in_pstrFunctionName, out_mpSPReference))
			{
				return;
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDManagedSpFunction_003E pFComPtr_003CMDManagedSpFunction_003E);
			global::_003CModule_003E.PFComPtr_003CMDManagedSpFunction_003E_002E_007Bctor_007D(&pFComPtr_003CMDManagedSpFunction_003E);
			try
			{
				int num3 = global::_003CModule_003E.PFComPtr_003CMDManagedSpFunction_003E_002ECreateInstance(&pFComPtr_003CMDManagedSpFunction_003E, null);
				if (num3 < 0)
				{
					throw new AdomdException(num3, revertToErrorCount);
				}
				int num4 = global::_003CModule_003E.MDManagedSpFunction_002ESetFunctionName((MDManagedSpFunction*)global::_003CModule_003E.PFComPtrWithParent_003CMDManagedSpFunction_003E_002E_002D_003E((PFComPtrWithParent_003CMDManagedSpFunction_003E*)(&pFComPtr_003CMDManagedSpFunction_003E)), in_strFunctionName);
				if (num4 < 0)
				{
					throw new AdomdException(num4, revertToErrorCount);
				}
				*(sbyte*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDManagedSpFunction_003E_002E_002D_003E((PFComPtrWithParent_003CMDManagedSpFunction_003E*)(&pFComPtr_003CMDManagedSpFunction_003E)) + 136uL) = 0;
				global::_003CModule_003E.MDSpFunction_002ESetImpersonationInfo((MDSpFunction*)global::_003CModule_003E.PFComPtrWithParent_003CMDManagedSpFunction_003E_002E_002D_003E((PFComPtrWithParent_003CMDManagedSpFunction_003E*)(&pFComPtr_003CMDManagedSpFunction_003E)), global::_003CModule_003E.PCAssemblyBase_002EGetImpersonationInfo(in_pAssembly));
				global::_003CModule_003E._003FSetSystemAssemblyType_0040MDSpFunction_0040_0040_0024_0024FQEAAXW4PC_SystemAssemblyType_0040_0040_0040Z((MDSpFunction*)global::_003CModule_003E.PFComPtrWithParent_003CMDManagedSpFunction_003E_002E_002D_003E((PFComPtrWithParent_003CMDManagedSpFunction_003E*)(&pFComPtr_003CMDManagedSpFunction_003E)), global::_003CModule_003E._003FGetSystemAssemblyType_0040PCAssemblyBase_0040_0040_0024_0024FQEBA_003FAW4PC_SystemAssemblyType_0040_0040XZ(in_pAssembly));
				global::_003CModule_003E.MDManagedSpFunction_002ESetManagedAssembly((MDManagedSpFunction*)global::_003CModule_003E.PFComPtrWithParent_003CMDManagedSpFunction_003E_002E_002D_003E((PFComPtrWithParent_003CMDManagedSpFunction_003E*)(&pFComPtr_003CMDManagedSpFunction_003E)), in_pManagedAssembly);
				MDSPReference t = out_mpSPReference;
				global::_003CModule_003E.gcroot_003CMDSPReference_0020_005E_003E_002E_003D((gcroot_003CMDSPReference_0020_005E_003E*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDManagedSpFunction_003E_002E_002D_003E((PFComPtrWithParent_003CMDManagedSpFunction_003E*)(&pFComPtr_003CMDManagedSpFunction_003E)) + 128uL), t);
				out_mpSPReference = null;
				*(long*)out_ppFunction = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDManagedSpFunction_003E_002EDetach((PFComPtrWithParent_003CMDManagedSpFunction_003E*)(&pFComPtr_003CMDManagedSpFunction_003E));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDManagedSpFunction_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDManagedSpFunction_003E_002E_007Bdtor_007D), &pFComPtr_003CMDManagedSpFunction_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDManagedSpFunction_003E_002E_007Bdtor_007D(&pFComPtr_003CMDManagedSpFunction_003E);
		}
		finally
		{
			if (out_mpSPReference != null)
			{
				long num5 = global::_003CModule_003E.PFGetErrorsCount();
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFAutoDisableErrDevTraceSection pFAutoDisableErrDevTraceSection);
				global::_003CModule_003E.PFAutoDisableErrDevTraceSection_002E_007Bctor_007D(&pFAutoDisableErrDevTraceSection);
				try
				{
					int num6 = global::_003CModule_003E.MDManagedAssembly_002EPutSPReference(in_pManagedAssembly, out_mpSPReference);
					if (0 != num6)
					{
						global::_003CModule_003E.PFResetLastError(num5);
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFAutoDisableErrDevTraceSection*, void>)(&global::_003CModule_003E.PFAutoDisableErrDevTraceSection_002E_007Bdtor_007D), &pFAutoDisableErrDevTraceSection);
					throw;
				}
				global::_003CModule_003E.PFAutoDisableErrDevTraceSection_002E_007Bdtor_007D(&pFAutoDisableErrDevTraceSection);
			}
		}
	}

	internal void SetNameAndPath(string in_mpName, string in_mpPath)
	{
		m_mpAssemblyName = in_mpName;
		m_mpAssemblyPath = in_mpPath;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe bool FindFunctionInAssembly(IntPtr in_pstrClassName, IntPtr in_pstrFunctionName, MDSPReference in_mpSPReference)
	{
		PFString* ptr = (PFString*)in_pstrClassName.ToPointer();
		void* intPtr = in_pstrFunctionName.ToPointer();
		LoadPlugInTypes();
		List<MethodInfo> list = new List<MethodInfo>();
		string in_strFunctionName = new string((char*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)intPtr));
		if (global::_003CModule_003E.PFBaseString_002EIsEmpty((PFBaseString*)ptr))
		{
			Type[] exportedTypes = m_mpAssembly.GetExportedTypes();
			int length = exportedTypes.Length;
			int num = 0;
			if (0 < length)
			{
				do
				{
					Type in_mpType = (Type)((IList)exportedTypes)[num];
					if (CanTypeBeUsedInSPCalls(in_mpType))
					{
						FindFunctionInType(in_mpType, in_strFunctionName, list);
					}
					num++;
				}
				while (num < length);
			}
		}
		else
		{
			string name = new string((char*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr));
			Type type = m_mpAssembly.GetType(name, throwOnError: false, ignoreCase: true);
			if ((object)null != type && CanTypeBeUsedInSPCalls(type))
			{
				FindFunctionInType(type, in_strFunctionName, list);
			}
		}
		if (list.Count != 0)
		{
			in_mpSPReference.AddMethods(list);
			return true;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal bool CheckPlugInsExist()
	{
		LoadPlugInTypes();
		return m_mpListOfPluginTypes.Count > 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe bool LoadPlugIns()
	{
		//IL_0062: Expected I, but got I8
		LoadPlugInTypes();
		int count = m_mpListOfPluginTypes.Count;
		int num = 0;
		int num2;
		if (0 < count)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDManagedCallContext mDManagedCallContext);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoManagedCallContext mDAutoManagedCallContext);
			do
			{
				global::_003CModule_003E.MDManagedCallContext_002E_007Bctor_007D(&mDManagedCallContext, m_mpServer);
				try
				{
					global::_003CModule_003E.MDAutoManagedCallContext_002E_007Bctor_007D(&mDAutoManagedCallContext, &mDManagedCallContext);
					try
					{
						Activator.CreateInstance(m_mpListOfPluginTypes[num]);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoManagedCallContext*, void>)(&global::_003CModule_003E.MDAutoManagedCallContext_002E_007Bdtor_007D), &mDAutoManagedCallContext);
						throw;
					}
					global::_003CModule_003E.PFThreadContext_002ESetManagedCallContext(global::_003CModule_003E.PFThreadContext_002EGetThreadContextFast(), (MDManagedCallContext*)(*(ulong*)(&mDAutoManagedCallContext)));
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
				num++;
			}
			while (num < count);
			if (count > 0)
			{
				num2 = 1;
				goto IL_00ce;
			}
		}
		num2 = 0;
		goto IL_00ce;
		IL_00ce:
		return (byte)num2 != 0;
	}

	internal unsafe void OnEvent(IntPtr in_pSession, IntPtr in_pExecContext, IntPtr in_pContext, int in_eEvent)
	{
		//IL_0022: Expected I, but got I8
		//IL_031d: Expected I, but got I8
		//IL_0203: Expected I, but got I8
		//IL_035e: Expected I, but got I8
		//IL_0250: Expected I, but got I8
		//IL_00cb: Expected I, but got I8
		//IL_03db: Expected I, but got I8
		//IL_03db: Expected I, but got I8
		//IL_03db: Expected I, but got I8
		//IL_0108: Expected I, but got I8
		//IL_0108: Expected I, but got I8
		//IL_0108: Expected I, but got I8
		//IL_02cd: Expected I, but got I8
		//IL_02cd: Expected I, but got I8
		//IL_02cd: Expected I, but got I8
		//IL_01c8: Expected I, but got I8
		//IL_01c8: Expected I, but got I8
		//IL_01c8: Expected I, but got I8
		PXSession* ptr = (PXSession*)in_pSession.ToPointer();
		PCExecutionContext* ptr2 = (PCExecutionContext*)in_pExecContext.ToPointer();
		MDContext* ptr3 = (MDContext*)in_pContext.ToPointer();
		uint in_idOfSession = global::_003CModule_003E.PXSession_002EGetSPID((PXSession*)((ulong)(nint)ptr + 48uL));
		switch (in_eEvent)
		{
		default:
			global::_003CModule_003E.PFSetInternalErrorInfo((ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1HG_0040LNONPMOO_0040_003F_0024AAf_003F_0024AA_003F3_003F_0024AA_003F2_003F_0024AA__003F_0024AAw_003F_0024AAr_003F_0024AAk_003F_0024AA_003F2_003F_0024AA1_003F_0024AA_003F2_003F_0024AAs_003F_0024AAr_003F_0024AAc_003F_0024AA_003F2_003F_0024AAs_003F_0024AAq_003F_0024AAl_003F_0024AA_003F2_003F_0024AAp_003F_0024AAi_003F_0024AAc_003F_0024AAa_003F_0024AAs_003F_0024AAs_003F_0024AAo_003F_0024AA_003F2_003F_0024AAe_003F_0024AAn_003F_0024AAg_003F_0024AAi_003F_0024AAn_003F_0024AAe_0040), 1236, (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1DG_0040PCOGMCAM_0040_003F_0024AAM_003F_0024AAD_003F_0024AAA_003F_0024AAs_003F_0024AAs_003F_0024AAe_003F_0024AAm_003F_0024AAb_003F_0024AAl_003F_0024AAy_003F_0024AAC_003F_0024AAo_003F_0024AAn_003F_0024AAt_003F_0024AAe_003F_0024AAx_003F_0024AAt_003F_0024AA_003F3_003F_0024AA_003F3_003F_0024AAO_003F_0024AAn_003F_0024AAE_003F_0024AAv_003F_0024AAe_003F_0024AAn_003F_0024AAt_003F_0024AA_003F_0024AA_0040));
			break;
		case 3:
		{
			AdomdConnection connection4 = m_mpConnectionsContainer.GetConnection(in_idOfSession);
			if (connection4 == null)
			{
				break;
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out AutoTraceBoundary autoTraceBoundary4);
			global::_003CModule_003E._003F_003F0AutoTraceBoundary_0040_0040_0024_0024FQEAA_0040PEAVPXSession_0040_0040PEAVPCExecutionContext_0040_0040PEAVMDContext_0040_0040W4PX_ServerEvent_0040_0040_0040Z(&autoTraceBoundary4, ptr, ptr2, ptr3, 3);
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDManagedCallContext mDManagedCallContext4);
				global::_003CModule_003E._003F_003F0MDManagedCallContext_0040_0040_0024_0024FQEAM_0040PEAVPXSession_0040_0040PEAVPCExecutionContext_0040_0040PEAVMDContext_0040_0040PE_0024AAVServer_0040AdomdServer_0040AnalysisServices_0040Microsoft_0040_0040PE_0024AAVAdomdConnection_0040567_0040PE_0024AAVLocalConnection_0040567_0040W4PX_ServerEvent_0040_0040_0040Z(&mDManagedCallContext4, ptr, ptr2, ptr3, m_mpServer, connection4, null, 3);
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoManagedCallContext mDAutoManagedCallContext4);
					global::_003CModule_003E.MDAutoManagedCallContext_002E_007Bctor_007D(&mDAutoManagedCallContext4, &mDManagedCallContext4);
					try
					{
						connection4.raise_CubeClosingEvent(m_mpAssemblyName, null);
						global::_003CModule_003E.AutoTraceBoundary_002EDone(&autoTraceBoundary4);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoManagedCallContext*, void>)(&global::_003CModule_003E.MDAutoManagedCallContext_002E_007Bdtor_007D), &mDAutoManagedCallContext4);
						throw;
					}
					global::_003CModule_003E.PFThreadContext_002ESetManagedCallContext(global::_003CModule_003E.PFThreadContext_002EGetThreadContextFast(), (MDManagedCallContext*)(*(ulong*)(&mDAutoManagedCallContext4)));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDManagedCallContext*, void>)(&global::_003CModule_003E.MDManagedCallContext_002E_007Bdtor_007D), &mDManagedCallContext4);
					throw;
				}
				global::_003CModule_003E.MDManagedCallContext_002E_007Bdtor_007D(&mDManagedCallContext4);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<AutoTraceBoundary*, void>)(&global::_003CModule_003E.AutoTraceBoundary_002E_007Bdtor_007D), &autoTraceBoundary4);
				throw;
			}
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void*, void>)(*(ulong*)(*(long*)(*(ulong*)(&autoTraceBoundary4)) + 32)))((nint)(*(long*)(&autoTraceBoundary4)), (void*)System.Runtime.CompilerServices.Unsafe.As<AutoTraceBoundary, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref autoTraceBoundary4, 8)));
			break;
		}
		case 2:
		{
			AdomdConnection connection2 = m_mpConnectionsContainer.GetConnection(in_idOfSession);
			if (connection2 == null)
			{
				break;
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out AutoTraceBoundary autoTraceBoundary2);
			global::_003CModule_003E._003F_003F0AutoTraceBoundary_0040_0040_0024_0024FQEAA_0040PEAVPXSession_0040_0040PEAVPCExecutionContext_0040_0040PEAVMDContext_0040_0040W4PX_ServerEvent_0040_0040_0040Z(&autoTraceBoundary2, ptr, ptr2, ptr3, 2);
			try
			{
				LocalConnection localConnection = new LocalConnection();
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDManagedCallContext mDManagedCallContext2);
					global::_003CModule_003E._003F_003F0MDManagedCallContext_0040_0040_0024_0024FQEAM_0040PEAVPXSession_0040_0040PEAVPCExecutionContext_0040_0040PEAVMDContext_0040_0040PE_0024AAVServer_0040AdomdServer_0040AnalysisServices_0040Microsoft_0040_0040PE_0024AAVAdomdConnection_0040567_0040PE_0024AAVLocalConnection_0040567_0040W4PX_ServerEvent_0040_0040_0040Z(&mDManagedCallContext2, ptr, ptr2, ptr3, m_mpServer, connection2, localConnection, 2);
					try
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoManagedCallContext mDAutoManagedCallContext2);
						global::_003CModule_003E.MDAutoManagedCallContext_002E_007Bctor_007D(&mDAutoManagedCallContext2, &mDManagedCallContext2);
						try
						{
							connection2.raise_CubeOpenedEvent(m_mpAssemblyName, null);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoManagedCallContext*, void>)(&global::_003CModule_003E.MDAutoManagedCallContext_002E_007Bdtor_007D), &mDAutoManagedCallContext2);
							throw;
						}
						global::_003CModule_003E.MDAutoManagedCallContext_002E_007Bdtor_007D(&mDAutoManagedCallContext2);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDManagedCallContext*, void>)(&global::_003CModule_003E.MDManagedCallContext_002E_007Bdtor_007D), &mDManagedCallContext2);
						throw;
					}
					global::_003CModule_003E.MDManagedCallContext_002E_007Bdtor_007D(&mDManagedCallContext2);
				}
				finally
				{
					localConnection.Dispose();
				}
				global::_003CModule_003E.AutoTraceBoundary_002EDone(&autoTraceBoundary2);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<AutoTraceBoundary*, void>)(&global::_003CModule_003E.AutoTraceBoundary_002E_007Bdtor_007D), &autoTraceBoundary2);
				throw;
			}
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void*, void>)(*(ulong*)(*(long*)(*(ulong*)(&autoTraceBoundary2)) + 32)))((nint)(*(long*)(&autoTraceBoundary2)), (void*)System.Runtime.CompilerServices.Unsafe.As<AutoTraceBoundary, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref autoTraceBoundary2, 8)));
			break;
		}
		case 1:
		{
			AdomdConnection connection3 = m_mpConnectionsContainer.GetConnection(in_idOfSession);
			if (connection3 == null)
			{
				break;
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out AutoTraceBoundary autoTraceBoundary3);
			global::_003CModule_003E._003F_003F0AutoTraceBoundary_0040_0040_0024_0024FQEAA_0040PEAVPXSession_0040_0040PEAVPCExecutionContext_0040_0040PEAVMDContext_0040_0040W4PX_ServerEvent_0040_0040_0040Z(&autoTraceBoundary3, ptr, ptr2, ptr3, 1);
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDManagedCallContext mDManagedCallContext3);
				global::_003CModule_003E._003F_003F0MDManagedCallContext_0040_0040_0024_0024FQEAM_0040PEAVPXSession_0040_0040PEAVPCExecutionContext_0040_0040PEAVMDContext_0040_0040PE_0024AAVServer_0040AdomdServer_0040AnalysisServices_0040Microsoft_0040_0040PE_0024AAVAdomdConnection_0040567_0040PE_0024AAVLocalConnection_0040567_0040W4PX_ServerEvent_0040_0040_0040Z(&mDManagedCallContext3, ptr, ptr2, null, m_mpServer, connection3, null, 1);
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoManagedCallContext mDAutoManagedCallContext3);
					global::_003CModule_003E.MDAutoManagedCallContext_002E_007Bctor_007D(&mDAutoManagedCallContext3, &mDManagedCallContext3);
					try
					{
						m_mpServer.raise_SessionClosingEvent(m_mpAssemblyName, null);
						m_mpConnectionsContainer.RemoveConnection(in_idOfSession);
						global::_003CModule_003E.AutoTraceBoundary_002EDone(&autoTraceBoundary3);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoManagedCallContext*, void>)(&global::_003CModule_003E.MDAutoManagedCallContext_002E_007Bdtor_007D), &mDAutoManagedCallContext3);
						throw;
					}
					global::_003CModule_003E.PFThreadContext_002ESetManagedCallContext(global::_003CModule_003E.PFThreadContext_002EGetThreadContextFast(), (MDManagedCallContext*)(*(ulong*)(&mDAutoManagedCallContext3)));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDManagedCallContext*, void>)(&global::_003CModule_003E.MDManagedCallContext_002E_007Bdtor_007D), &mDManagedCallContext3);
					throw;
				}
				try
				{
					try
					{
						global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003ALocalConnection_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003ALocalConnection_0020_005E_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref mDManagedCallContext3, 56)));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AAdomdConnection_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AAdomdConnection_0020_005E_003E_002E_007Bdtor_007D), System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref mDManagedCallContext3, 48)));
						throw;
					}
					global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AAdomdConnection_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AAdomdConnection_0020_005E_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref mDManagedCallContext3, 48)));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AServer_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AServer_0020_005E_003E_002E_007Bdtor_007D), System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref mDManagedCallContext3, 40)));
					throw;
				}
				global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AServer_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AServer_0020_005E_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref mDManagedCallContext3, 40)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<AutoTraceBoundary*, void>)(&global::_003CModule_003E.AutoTraceBoundary_002E_007Bdtor_007D), &autoTraceBoundary3);
				throw;
			}
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void*, void>)(*(ulong*)(*(long*)(*(ulong*)(&autoTraceBoundary3)) + 32)))((nint)(*(long*)(&autoTraceBoundary3)), (void*)System.Runtime.CompilerServices.Unsafe.As<AutoTraceBoundary, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref autoTraceBoundary3, 8)));
			break;
		}
		case 0:
		{
			AdomdConnection connection = m_mpConnectionsContainer.GetConnection(in_idOfSession);
			if (connection != null)
			{
				break;
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out AutoTraceBoundary autoTraceBoundary);
			global::_003CModule_003E._003F_003F0AutoTraceBoundary_0040_0040_0024_0024FQEAA_0040PEAVPXSession_0040_0040PEAVPCExecutionContext_0040_0040PEAVMDContext_0040_0040W4PX_ServerEvent_0040_0040_0040Z(&autoTraceBoundary, ptr, ptr2, ptr3, 0);
			try
			{
				connection = new AdomdConnection();
				m_mpConnectionsContainer.SetConnection(in_idOfSession, connection);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDManagedCallContext mDManagedCallContext);
				global::_003CModule_003E._003F_003F0MDManagedCallContext_0040_0040_0024_0024FQEAM_0040PEAVPXSession_0040_0040PEAVPCExecutionContext_0040_0040PEAVMDContext_0040_0040PE_0024AAVServer_0040AdomdServer_0040AnalysisServices_0040Microsoft_0040_0040PE_0024AAVAdomdConnection_0040567_0040PE_0024AAVLocalConnection_0040567_0040W4PX_ServerEvent_0040_0040_0040Z(&mDManagedCallContext, ptr, ptr2, null, m_mpServer, connection, null, 0);
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoManagedCallContext mDAutoManagedCallContext);
					global::_003CModule_003E.MDAutoManagedCallContext_002E_007Bctor_007D(&mDAutoManagedCallContext, &mDManagedCallContext);
					try
					{
						m_mpServer.raise_SessionOpenedEvent(m_mpAssemblyName, null);
						global::_003CModule_003E.AutoTraceBoundary_002EDone(&autoTraceBoundary);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoManagedCallContext*, void>)(&global::_003CModule_003E.MDAutoManagedCallContext_002E_007Bdtor_007D), &mDAutoManagedCallContext);
						throw;
					}
					global::_003CModule_003E.PFThreadContext_002ESetManagedCallContext(global::_003CModule_003E.PFThreadContext_002EGetThreadContextFast(), (MDManagedCallContext*)(*(ulong*)(&mDAutoManagedCallContext)));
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
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<AutoTraceBoundary*, void>)(&global::_003CModule_003E.AutoTraceBoundary_002E_007Bdtor_007D), &autoTraceBoundary);
				throw;
			}
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void*, void>)(*(ulong*)(*(long*)(*(ulong*)(&autoTraceBoundary)) + 32)))((nint)(*(long*)(&autoTraceBoundary)), (void*)System.Runtime.CompilerServices.Unsafe.As<AutoTraceBoundary, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref autoTraceBoundary, 8)));
			break;
		}
		}
	}

	internal MDAssemblyCallbackHelper GetCallbackHelper()
	{
		return m_mpCallbackHelper;
	}

	internal void SetCallbackHelper(MDAssemblyCallbackHelper in_mpCallbackHelper)
	{
		m_mpCallbackHelper = in_mpCallbackHelper;
	}

	internal MDSPReference CreateSPReference()
	{
		return new MDSPReference(m_mpServer, m_mpConnectionsContainer);
	}

	[SuppressMessage("Microsoft.Reliability", "CA2001:AvoidCallingProblematicMethods")]
	private unsafe void LoadAssembly()
	{
		try
		{
			if ((object)m_mpAssembly == null)
			{
				m_mpAssembly = Assembly.LoadFrom(m_mpAssemblyPath);
			}
		}
		catch (Exception ex)
		{
			if (global::_003CModule_003E.PCIsBadException(ex))
			{
				throw;
			}
			AdomdException ex2 = new AdomdException(-1056309166, ex);
			ex2.AddLastErrorNote(m_mpAssemblyName, new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_04MEMAJGDJ_0040name_003F_0024AA_0040)));
			throw ex2;
		}
		catch
		{
			throw;
		}
	}

	private void FindFunctionInType(Type in_mpType, string in_strFunctionName, ICollection<MethodInfo> in_mpMethodInfos)
	{
		MethodInfo[] methods = in_mpType.GetMethods();
		int length = methods.Length;
		int num = 0;
		if (0 >= length)
		{
			return;
		}
		do
		{
			MethodInfo methodInfo = (MethodInfo)((IList)methods)[num];
			if (methodInfo.IsPublic)
			{
				string name = methodInfo.Name;
				if (0 == string.Compare(name, in_strFunctionName, StringComparison.OrdinalIgnoreCase))
				{
					in_mpMethodInfos.Add(methodInfo);
				}
			}
			num++;
		}
		while (num < length);
	}

	private void LoadPlugInTypes()
	{
		if (m_mpListOfPluginTypes != null)
		{
			return;
		}
		LoadAssembly();
		m_mpListOfPluginTypes = new List<Type>(1);
		Type[] exportedTypes = m_mpAssembly.GetExportedTypes();
		int length = exportedTypes.Length;
		int num = 0;
		if (0 >= length)
		{
			return;
		}
		do
		{
			Type type = (Type)((IList)exportedTypes)[num];
			if (type.GetCustomAttributes(typeof(PlugInAttribute), inherit: false).Length > 0)
			{
				m_mpListOfPluginTypes.Add(type);
			}
			num++;
		}
		while (num < length);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool CanTypeBeUsedInSPCalls(Type in_mpType)
	{
		int num = ((in_mpType.IsPublic && m_mpListOfPluginTypes.IndexOf(in_mpType) < 0) ? 1 : 0);
		return (byte)num != 0;
	}
}
