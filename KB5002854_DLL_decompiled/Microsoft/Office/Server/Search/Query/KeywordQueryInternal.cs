#define DEBUG
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceProcess;
using System.Text;
using ATL;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class KeywordQueryInternal : QueryInternal
{
	private static string s_Path = "Path";

	private static string s_TwoDots = "..";

	private KeywordsInterpretation m_interpretation;

	private KeywordsInterpretation m_hiddenInterpretation;

	private string m_txtQueryRef;

	public unsafe KeywordsInterpretation KeywordsHiddenConstraintsInterpretation
	{
		get
		{
			//IL_001a: Expected I, but got I8
			//IL_001a: Expected I, but got I8
			//IL_001a: Expected I, but got I8
			//IL_0026: Expected I, but got I8
			//IL_0026: Expected I, but got I8
			//IL_0053: Expected I, but got I8
			//IL_0053: Expected I, but got I8
			//IL_007a: Expected I, but got I8
			//IL_007a: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIColumnMapper_003E cComPtr_003CIColumnMapper_003E);
			*(long*)(&cComPtr_003CIColumnMapper_003E) = 0L;
			KeywordsInterpretation hiddenInterpretation;
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIApplicationSchema_003E cComPtr_003CIApplicationSchema_003E);
				*(long*)(&cComPtr_003CIApplicationSchema_003E) = 0L;
				try
				{
					_GetInterfaces(null, null, (IColumnMapper**)(&cComPtr_003CIColumnMapper_003E), (IApplicationSchema**)(&cComPtr_003CIApplicationSchema_003E), null);
					VerifyParameters((IColumnMapper*)(*(ulong*)(&cComPtr_003CIColumnMapper_003E)), (IApplicationSchema*)(*(ulong*)(&cComPtr_003CIApplicationSchema_003E)));
					hiddenInterpretation = m_hiddenInterpretation;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIApplicationSchema_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIApplicationSchema_003E_002E_007Bdtor_007D), &cComPtr_003CIApplicationSchema_003E);
					throw;
				}
				if (*(long*)(&cComPtr_003CIApplicationSchema_003E) != 0L)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIApplicationSchema_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIApplicationSchema_003E)));
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIColumnMapper_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIColumnMapper_003E_002E_007Bdtor_007D), &cComPtr_003CIColumnMapper_003E);
				throw;
			}
			if (*(long*)(&cComPtr_003CIColumnMapper_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIColumnMapper_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIColumnMapper_003E)));
			}
			return hiddenInterpretation;
		}
	}

	public unsafe KeywordsInterpretation KeywordsInterpretation
	{
		get
		{
			//IL_001a: Expected I, but got I8
			//IL_001a: Expected I, but got I8
			//IL_001a: Expected I, but got I8
			//IL_0026: Expected I, but got I8
			//IL_0026: Expected I, but got I8
			//IL_0053: Expected I, but got I8
			//IL_0053: Expected I, but got I8
			//IL_007a: Expected I, but got I8
			//IL_007a: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIColumnMapper_003E cComPtr_003CIColumnMapper_003E);
			*(long*)(&cComPtr_003CIColumnMapper_003E) = 0L;
			KeywordsInterpretation interpretation;
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIApplicationSchema_003E cComPtr_003CIApplicationSchema_003E);
				*(long*)(&cComPtr_003CIApplicationSchema_003E) = 0L;
				try
				{
					_GetInterfaces(null, null, (IColumnMapper**)(&cComPtr_003CIColumnMapper_003E), (IApplicationSchema**)(&cComPtr_003CIApplicationSchema_003E), null);
					VerifyParameters((IColumnMapper*)(*(ulong*)(&cComPtr_003CIColumnMapper_003E)), (IApplicationSchema*)(*(ulong*)(&cComPtr_003CIApplicationSchema_003E)));
					interpretation = m_interpretation;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIApplicationSchema_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIApplicationSchema_003E_002E_007Bdtor_007D), &cComPtr_003CIApplicationSchema_003E);
					throw;
				}
				if (*(long*)(&cComPtr_003CIApplicationSchema_003E) != 0L)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIApplicationSchema_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIApplicationSchema_003E)));
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIColumnMapper_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIColumnMapper_003E_002E_007Bdtor_007D), &cComPtr_003CIColumnMapper_003E);
				throw;
			}
			if (*(long*)(&cComPtr_003CIColumnMapper_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIColumnMapper_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIColumnMapper_003E)));
			}
			return interpretation;
		}
	}

	public string SearchTerms
	{
		get
		{
			if (KeywordsInterpretation != null)
			{
				return KeywordsInterpretation.SearchTerms;
			}
			return string.Empty;
		}
	}

	public KeywordQueryProperties KeywordQueryProperties => (KeywordQueryProperties)base.QueryProperties;

	public unsafe sealed override ResultTableCollection Execute()
	{
		//Discarded unreachable code: IL_0427
		//IL_0037: Expected I, but got I8
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected I, but got I8
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected I4, but got Unknown
		//IL_007f: Expected I8, but got I
		//IL_00a1: Expected I, but got I8
		//IL_00a1: Expected I, but got I8
		//IL_00b2: Expected I, but got I8
		//IL_00b2: Expected I, but got I8
		//IL_008e: Expected I, but got I8
		//IL_00cb: Expected I, but got I8
		//IL_00cb: Expected I, but got I8
		//IL_00d9: Expected I, but got I8
		//IL_00e7: Expected I, but got I8
		//IL_00e7: Expected I, but got I8
		//IL_00e8: Expected I8, but got I
		//IL_0101: Expected I, but got I8
		//IL_0101: Expected I, but got I8
		//IL_010b: Expected I, but got I8
		//IL_0120: Expected I, but got I8
		//IL_0120: Expected I, but got I8
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		//IL_0153: Expected I, but got I8
		//IL_0153: Expected I, but got I8
		//IL_0153: Expected I, but got I8
		//IL_0153: Expected I, but got I8
		//IL_0153: Expected I, but got I8
		//IL_02a8: Expected I, but got I8
		//IL_0300: Expected I, but got I8
		//IL_0300: Expected I, but got I8
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Expected I, but got I8
		//IL_0329: Expected I, but got I8
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Expected I, but got I8
		//IL_0367: Expected I, but got I8
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Expected I, but got I8
		//IL_03af: Expected I, but got I8
		//IL_03af: Expected I, but got I8
		//IL_03d6: Expected I, but got I8
		//IL_03d6: Expected I, but got I8
		//IL_03fd: Expected I, but got I8
		//IL_03fd: Expected I, but got I8
		//IL_0424: Expected I, but got I8
		//IL_0424: Expected I, but got I8
		DateTime now = DateTime.Now;
		ThrowIfProductExpired();
		ThrowIfUnSupportedTopologyForMSSExpress();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CICommand_003E cComPtr_003CICommand_003E);
		*(long*)(&cComPtr_003CICommand_003E) = 0L;
		ResultTableCollection val;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIColumnMapper_003E cComPtr_003CIColumnMapper_003E);
			*(long*)(&cComPtr_003CIColumnMapper_003E) = 0L;
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIApplicationSchema_003E cComPtr_003CIApplicationSchema_003E);
				*(long*)(&cComPtr_003CIApplicationSchema_003E) = 0L;
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIMSSApplicationCacheInterfaces_003E cComPtr_003CIMSSApplicationCacheInterfaces_003E);
					*(long*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E) = 0L;
					try
					{
						_GetInterfaces((ICommand**)(&cComPtr_003CICommand_003E), (IMSSApplicationCacheInterfaces**)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E), (IColumnMapper**)(&cComPtr_003CIColumnMapper_003E), (IApplicationSchema**)(&cComPtr_003CIApplicationSchema_003E), null);
						SPUrlZone urlZone = ((QueryProperties)KeywordQueryProperties).UrlZone;
						CManagedResources* ptr = (CManagedResources*)global::_003CModule_003E.@new(72uL);
						CManagedResources* ptr2;
						try
						{
							ptr2 = ((ptr == null) ? null : global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECManagedResources_002E_007Bctor_007D(ptr, (uint)(int)urlZone, base.SearchApplication, (uint)AppDomain.CurrentDomain.Id));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.delete(ptr);
							throw;
						}
						System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACManagedResources_003E cComPtr_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACManagedResources_003E);
						*(long*)(&cComPtr_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACManagedResources_003E) = (nint)ptr2;
						if (ptr2 != null)
						{
							((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)ptr2 + 8)))((nint)ptr2);
						}
						try
						{
							Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IMSSManagedResources*, int>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E)) + 48)))((nint)(*(long*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E)), (IMSSManagedResources*)ptr2));
							VerifyParameters((IColumnMapper*)(*(ulong*)(&cComPtr_003CIColumnMapper_003E)), (IApplicationSchema*)(*(ulong*)(&cComPtr_003CIApplicationSchema_003E)));
							System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CICommandProperties_003E cComPtr_003CICommandProperties_003E);
							*(long*)(&cComPtr_003CICommandProperties_003E) = 0L;
							try
							{
								Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, global::_GUID*, void**, int>)(*(ulong*)(*(ulong*)(*(ulong*)(&cComPtr_003CICommand_003E)))))((nint)(*(long*)(&cComPtr_003CICommand_003E)), (global::_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.IID_ICommandProperties), (void**)(&cComPtr_003CICommandProperties_003E)));
								SetProperties((ICommandProperties*)(*(ulong*)(&cComPtr_003CICommandProperties_003E)));
								System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbCmdTreeNode_003E xPtr_003CCDbCmdTreeNode_003E);
								*(long*)(&xPtr_003CCDbCmdTreeNode_003E) = (nint)BuildCommandTree((IColumnMapper*)(*(ulong*)(&cComPtr_003CIColumnMapper_003E)), (IApplicationSchema*)(*(ulong*)(&cComPtr_003CIApplicationSchema_003E)));
								try
								{
									System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CICommandTree_003E cComPtr_003CICommandTree_003E);
									*(long*)(&cComPtr_003CICommandTree_003E) = 0L;
									try
									{
										Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, global::_GUID*, void**, int>)(*(ulong*)(*(ulong*)(*(ulong*)(&cComPtr_003CICommand_003E)))))((nint)(*(long*)(&cComPtr_003CICommand_003E)), (global::_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.IID_ICommandTree), (void**)(&cComPtr_003CICommandTree_003E)));
										tagDBCOMMANDTREE* ptr3 = (tagDBCOMMANDTREE*)(*(ulong*)(&xPtr_003CCDbCmdTreeNode_003E));
										Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagDBCOMMANDTREE**, uint, int, int>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CICommandTree_003E)) + 48)))((nint)(*(long*)(&cComPtr_003CICommandTree_003E)), &ptr3, 0u, 0));
										*(long*)(&xPtr_003CCDbCmdTreeNode_003E) = 0L;
										val = new ResultTableCollection();
										System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIMSSMultipleDataReader_003E cComPtr_003CIMSSMultipleDataReader_003E);
										*(long*)(&cComPtr_003CIMSSMultipleDataReader_003E) = 0L;
										try
										{
											int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, global::IUnknown*, global::_GUID*, tagDBPARAMS*, long*, global::IUnknown**, int>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CICommand_003E)) + 32)))((nint)(*(long*)(&cComPtr_003CICommand_003E)), null, (global::_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._GUID_a991cc6a_e117_4ef5_8b84_4c02cfba7f57), null, null, (global::IUnknown**)(&cComPtr_003CIMSSMultipleDataReader_003E));
											if (num < 0)
											{
												string errDescription = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002EGetInternalErrorDescription();
												switch (num)
												{
												case -2147215867:
													global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2963), errDescription);
													throw new AllNoiseQueryException();
												case -2147217871:
													global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(string.Empty, errDescription);
													throw new System.ServiceProcess.TimeoutException();
												case -2147217913:
												case -2147217908:
												case -2147217900:
													global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2968), errDescription);
													throw new QueryMalformedException();
												case -2147215866:
													global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2964), errDescription);
													throw new TooComplexQueryException();
												case -1073473485:
												case -1073473481:
													global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2973), errDescription);
													throw new RankingModelNotFoundException(base.QueryProperties.RankingModelId);
												case -2147204863:
													global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2969), errDescription);
													throw new ScopeNotFoundException();
												case -2147217895:
												case -2147215328:
													global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2966), errDescription);
													throw new SearchServiceNotFoundException();
												case -2147215847:
													global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2971), errDescription);
													throw new QueryContainsOnlyExcludedTermsException();
												}
												global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(string.Empty, errDescription);
												Marshal.ThrowExceptionForHR(num);
											}
											GetResults((IMSSMultipleDataReader*)(*(ulong*)(&cComPtr_003CIMSSMultipleDataReader_003E)), val);
											TimeSpan timeSpan = DateTime.Now - now;
											val.ElapsedTime = Convert.ToInt32(timeSpan.TotalMilliseconds);
											val.QueryProcessingTime = Convert.ToInt32(timeSpan.TotalMilliseconds);
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIMSSMultipleDataReader_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIMSSMultipleDataReader_003E_002E_007Bdtor_007D), &cComPtr_003CIMSSMultipleDataReader_003E);
											throw;
										}
										if (*(long*)(&cComPtr_003CIMSSMultipleDataReader_003E) != 0L)
										{
											((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIMSSMultipleDataReader_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIMSSMultipleDataReader_003E)));
										}
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CICommandTree_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CICommandTree_003E_002E_007Bdtor_007D), &cComPtr_003CICommandTree_003E);
										throw;
									}
									if (*(long*)(&cComPtr_003CICommandTree_003E) != 0L)
									{
										((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CICommandTree_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CICommandTree_003E)));
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbCmdTreeNode_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbCmdTreeNode_003E_002E_007Bdtor_007D), &xPtr_003CCDbCmdTreeNode_003E);
									throw;
								}
								global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbCmdTreeNode_003E_002E_007Bdtor_007D(&xPtr_003CCDbCmdTreeNode_003E);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CICommandProperties_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CICommandProperties_003E_002E_007Bdtor_007D), &cComPtr_003CICommandProperties_003E);
								throw;
							}
							if (*(long*)(&cComPtr_003CICommandProperties_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CICommandProperties_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CICommandProperties_003E)));
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACManagedResources_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACManagedResources_003E_002E_007Bdtor_007D), &cComPtr_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACManagedResources_003E);
							throw;
						}
						if (ptr2 != null)
						{
							((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)ptr2 + 16)))((nint)ptr2);
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIMSSApplicationCacheInterfaces_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIMSSApplicationCacheInterfaces_003E_002E_007Bdtor_007D), &cComPtr_003CIMSSApplicationCacheInterfaces_003E);
						throw;
					}
					if (*(long*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E) != 0L)
					{
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E)));
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIApplicationSchema_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIApplicationSchema_003E_002E_007Bdtor_007D), &cComPtr_003CIApplicationSchema_003E);
					throw;
				}
				if (*(long*)(&cComPtr_003CIApplicationSchema_003E) != 0L)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIApplicationSchema_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIApplicationSchema_003E)));
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIColumnMapper_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIColumnMapper_003E_002E_007Bdtor_007D), &cComPtr_003CIColumnMapper_003E);
				throw;
			}
			if (*(long*)(&cComPtr_003CIColumnMapper_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIColumnMapper_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIColumnMapper_003E)));
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CICommand_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CICommand_003E_002E_007Bdtor_007D), &cComPtr_003CICommand_003E);
			throw;
		}
		if (*(long*)(&cComPtr_003CICommand_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CICommand_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CICommand_003E)));
		}
		return val;
	}

	public KeywordQueryInternal(string strApplication)
		: base(strApplication)
	{
		try
		{
			FinishConstruction();
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(A_0: true);
			throw;
		}
	}

	public KeywordQueryInternal(SearchServiceApplication searchApp)
		: base(searchApp)
	{
		try
		{
			FinishConstruction();
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(A_0: true);
			throw;
		}
	}

	public sealed override QueryProperties CreateQueryProperties()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		return (QueryProperties)new KeywordQueryProperties();
	}

	public unsafe void VerifyParameters(IColumnMapper* pColMapper, IApplicationSchema* pAppSchema)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		if (!object.ReferenceEquals(m_txtQueryRef, ((QueryProperties)KeywordQueryProperties).QueryText) || m_interpretation == null || m_hiddenInterpretation == null || !KeywordQueryProperties.HiddenConstraintInterpretted)
		{
			SchemaInfoGetter schemaInfoGetter = null;
			try
			{
				schemaInfoGetter = new SchemaInfoGetter(pColMapper, pAppSchema);
				m_interpretation = new KeywordsInterpretation();
				m_interpretation.Parse(((QueryProperties)KeywordQueryProperties).QueryText, schemaInfoGetter);
				m_hiddenInterpretation = new KeywordsInterpretation();
				m_hiddenInterpretation.Parse(KeywordQueryProperties.HiddenConstraints, schemaInfoGetter);
				m_txtQueryRef = ((QueryProperties)KeywordQueryProperties).QueryText;
				KeywordQueryProperties.HiddenConstraintInterpretted = true;
			}
			finally
			{
				((IDisposable)schemaInfoGetter)?.Dispose();
			}
		}
	}

	public unsafe CDbCmdTreeNode* BuildCommandTree(IColumnMapper* pColMapper, IApplicationSchema* pAppSchema)
	{
		//Discarded unreachable code: IL_0a83
		//IL_004b: Expected I, but got I8
		//IL_0090: Expected I, but got I8
		//IL_00a5: Expected I8, but got I
		//IL_00b4: Expected I8, but got I
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Expected I, but got I8
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected I, but got I8
		//IL_02b0: Expected I8, but got I
		//IL_015d: Expected I, but got I8
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected I, but got I8
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Expected I4, but got Unknown
		//IL_03a0: Expected I, but got I8
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Expected I, but got I8
		//IL_080d: Expected I, but got I8
		//IL_07c0: Expected I8, but got I
		//IL_0541: Expected I8, but got I
		//IL_083a: Expected I, but got I8
		//IL_0844: Expected I8, but got I
		//IL_0835: Expected I, but got I8
		//IL_07e3: Expected I8, but got I
		//IL_0552: Expected I8, but got I
		//IL_05ae: Expected I, but got I8
		//IL_05c3: Expected I8, but got I
		//IL_0866: Expected I, but got I8
		//IL_0626: Expected I, but got I8
		//IL_089d: Expected I8, but got I
		//IL_08a7: Expected I, but got I8
		//IL_076d: Expected I, but got I8
		//IL_076d: Expected I, but got I8
		//IL_0676: Expected I, but got I8
		//IL_08d4: Expected I, but got I8
		//IL_08c3: Expected I4, but got I8
		//IL_068a: Expected I8, but got I
		//IL_0694: Expected I, but got I8
		//IL_08fa: Expected I, but got I8
		//IL_091b: Expected I, but got I8
		//IL_090c: Expected I, but got I8
		//IL_093d: Expected I8, but got I
		//IL_094b: Expected I, but got I8
		//IL_096c: Expected I, but got I8
		//IL_095d: Expected I, but got I8
		//IL_06f5: Expected I, but got I8
		//IL_09c3: Expected I, but got I8
		//IL_070f: Expected I, but got I8
		//IL_098c: Expected I, but got I8
		//IL_09af: Expected I, but got I8
		//IL_09af: Expected I, but got I8
		//IL_099e: Expected I, but got I8
		//IL_09b4: Expected I, but got I8
		//IL_09be: Expected I8, but got I
		//The blocks IL_0750, IL_0755, IL_075b, IL_0762, IL_0774 are reachable both inside and outside the pinned region starting at IL_0611. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		//The blocks IL_0750, IL_0755, IL_075b, IL_0762, IL_0774 are reachable both inside and outside the pinned region starting at IL_06ae. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		//The blocks IL_00f4, IL_010d, IL_011a, IL_012b, IL_016f, IL_017a, IL_0186, IL_018c, IL_01b8, IL_01c3, IL_01d0, IL_01ff, IL_022e, IL_023a, IL_0247, IL_0a4b are reachable both inside and outside the pinned region starting at IL_01dd. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		StringBuilder stringBuilder = new StringBuilder();
		if (((QueryProperties)KeywordQueryProperties).QueryText != null)
		{
			stringBuilder.Append(((QueryProperties)KeywordQueryProperties).QueryText);
		}
		CDbColumns* ptr = (CDbColumns*)global::_003CModule_003E.CoTaskMemAlloc(16uL);
		CDbColumns* ptr2;
		try
		{
			ptr2 = ((ptr == null) ? null : global::_003CModule_003E.CDbColumns_002E_007Bctor_007D(ptr, 0u));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbColumns_002Edelete), (void*)ptr);
			throw;
		}
		if (ptr2 == null)
		{
			throw new OutOfMemoryException();
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbProjectListAnchor_003E xPtr_003CCDbProjectListAnchor_003E);
		*(long*)(&xPtr_003CCDbProjectListAnchor_003E) = 0L;
		CDbCmdTreeNode* result;
		try
		{
			CDbProjectListAnchor* ptr3 = (CDbProjectListAnchor*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
			CDbProjectListAnchor* ptr4;
			try
			{
				if (ptr3 != null)
				{
					global::_003CModule_003E.CDbListAnchor_002E_007Bctor_007D((CDbListAnchor*)ptr3, 183, 0);
					ptr4 = ptr3;
				}
				else
				{
					ptr4 = null;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr3);
				throw;
			}
			*(long*)(&xPtr_003CCDbProjectListAnchor_003E) = (nint)ptr4;
			if (ptr4 == null)
			{
				throw new OutOfMemoryException();
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbColumns_003E xPtr_003CCDbColumns_003E);
			*(long*)(&xPtr_003CCDbColumns_003E) = (nint)ptr2;
			try
			{
				if (KeywordQueryProperties.SelectProperties.Count == 0)
				{
					KeywordQueryProperties.SelectProperties = Configuration.Properties;
				}
				StringEnumerator enumerator = KeywordQueryProperties.SelectProperties.GetEnumerator();
				System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbSortNode_003E xPtr_003CCDbSortNode_003E);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out tagDBID tagDBID2);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out ushort num8);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num9);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out CDbColId cDbColId3);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out CDbSortKey cDbSortKey);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbCmdTreeNode_003E xPtr_003CCDbCmdTreeNode_003E);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbRestriction_003E xPtr_003CCDbRestriction_003E);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbRestriction_003E xPtr_003CCDbRestriction_003E2);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbBooleanNodeRestriction_003E xPtr_003CCDbBooleanNodeRestriction_003E);
				int num12;
				bool num14;
				int num15;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbNatLangRestriction_003E xPtr_003CCDbNatLangRestriction_003E);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out tagDBID tagDBID3);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out ushort num17);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out CStorageVariant cStorageVariant);
				ref XPtr_003CCDbRestriction_003E reference5;
				KeywordQueryInternal keywordQueryInternal;
				ref XPtr_003CCDbRestriction_003E reference6;
				KeywordQueryInternal keywordQueryInternal2;
				long num18;
				KeywordQueryInternal keywordQueryInternal3;
				long num19;
				KeywordQueryInternal keywordQueryInternal4;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbCmdTreeNode_003E xPtr_003CCDbCmdTreeNode_003E2);
				if (enumerator.MoveNext())
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out tagDBID tagDBID);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out ushort num);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num2);
					if (global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EGetSchemaInfo(enumerator.Current, &tagDBID, &num, &num2, pColMapper, pAppSchema) == 0 || (num2 & 0x200) == 0)
					{
						throw new InvalidPropertyException(enumerator.Current);
					}
					uint num3 = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<uint>((void*)(*(long*)(&xPtr_003CCDbColumns_003E)));
					uint num4 = 0u;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out CDbColId cDbColId);
					long num5;
					if (0 < num3)
					{
						do
						{
							global::_003CModule_003E.CDbColId_002E_007Bctor_007D(&cDbColId, &tagDBID);
							int num6;
							try
							{
								num5 = ((num4 >= (uint)System.Runtime.CompilerServices.Unsafe.ReadUnaligned<int>((void*)(*(long*)(&xPtr_003CCDbColumns_003E)))) ? 0 : ((long)num4 * 32L + System.Runtime.CompilerServices.Unsafe.ReadUnaligned<long>((void*)(*(long*)(&xPtr_003CCDbColumns_003E) + 4))));
								num6 = global::_003CModule_003E.CDbColId_002E_003D_003D((CDbColId*)num5, &cDbColId);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbColId*, void>)(&global::_003CModule_003E.CDbColId_002E_007Bdtor_007D), &cDbColId);
								throw;
							}
							global::_003CModule_003E.CDbColId_002ECleanup(&cDbColId);
							if (num6 != 0)
							{
								break;
							}
							num4++;
						}
						while (num4 < num3);
					}
					if (num4 != num3)
					{
						throw new QueryMalformedException(string.Format(args: new object[1] { enumerator.Current }, provider: CultureInfo.InvariantCulture, format: StringResourceManager.GetString((LocStringId)2977)));
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out CDbColId cDbColId2);
					global::_003CModule_003E.CDbColId_002E_007Bctor_007D(&cDbColId2, &tagDBID);
					byte b;
					try
					{
						b = ((global::_003CModule_003E.CDbColumns_002EAdd((CDbColumns*)(*(ulong*)(&xPtr_003CCDbColumns_003E)), &cDbColId2, num3) == 0) ? ((byte)1) : ((byte)0));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbColId*, void>)(&global::_003CModule_003E.CDbColId_002E_007Bdtor_007D), &cDbColId2);
						throw;
					}
					global::_003CModule_003E.CDbColId_002ECleanup(&cDbColId2);
					if (b != 0)
					{
						throw new OutOfMemoryException();
					}
					ref byte reference = ref *(byte*)enumerator.Current;
					if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
					{
						reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
					}
					while (true)
					{
						fixed (char* ptr5 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
						{
							if (global::_003CModule_003E.CDbProjectListAnchor_002EAppendListElement((CDbProjectListAnchor*)(*(ulong*)(&xPtr_003CCDbProjectListAnchor_003E)), &tagDBID, ptr5) != 0)
							{
								if (enumerator.MoveNext())
								{
									if (global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EGetSchemaInfo(enumerator.Current, &tagDBID, &num, &num2, pColMapper, pAppSchema) != 0 && (num2 & 0x200) != 0)
									{
										num3 = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<uint>((void*)(*(long*)(&xPtr_003CCDbColumns_003E)));
										num4 = 0u;
										if (0 < num3)
										{
											do
											{
												global::_003CModule_003E.CDbColId_002E_007Bctor_007D(&cDbColId, &tagDBID);
												int num6;
												try
												{
													num5 = ((num4 >= (uint)System.Runtime.CompilerServices.Unsafe.ReadUnaligned<int>((void*)(*(long*)(&xPtr_003CCDbColumns_003E)))) ? 0 : ((long)num4 * 32L + System.Runtime.CompilerServices.Unsafe.ReadUnaligned<long>((void*)(*(long*)(&xPtr_003CCDbColumns_003E) + 4))));
													num6 = global::_003CModule_003E.CDbColId_002E_003D_003D((CDbColId*)num5, &cDbColId);
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbColId*, void>)(&global::_003CModule_003E.CDbColId_002E_007Bdtor_007D), &cDbColId);
													throw;
												}
												global::_003CModule_003E.CDbColId_002ECleanup(&cDbColId);
												if (num6 != 0)
												{
													break;
												}
												num4++;
											}
											while (num4 < num3);
										}
										if (num4 == num3)
										{
											global::_003CModule_003E.CDbColId_002E_007Bctor_007D(&cDbColId2, &tagDBID);
											try
											{
												b = ((global::_003CModule_003E.CDbColumns_002EAdd((CDbColumns*)(*(ulong*)(&xPtr_003CCDbColumns_003E)), &cDbColId2, num3) == 0) ? ((byte)1) : ((byte)0));
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbColId*, void>)(&global::_003CModule_003E.CDbColId_002E_007Bdtor_007D), &cDbColId2);
												throw;
											}
											global::_003CModule_003E.CDbColId_002ECleanup(&cDbColId2);
											if (b == 0)
											{
												reference = ref *(byte*)enumerator.Current;
												if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
												{
													reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
												}
												continue;
											}
											throw new OutOfMemoryException();
										}
										throw new QueryMalformedException(string.Format(args: new object[1] { enumerator.Current }, provider: CultureInfo.InvariantCulture, format: StringResourceManager.GetString((LocStringId)2977)));
									}
									throw new InvalidPropertyException(enumerator.Current);
								}
								*(long*)(&xPtr_003CCDbSortNode_003E) = 0L;
								try
								{
									if (KeywordQueryProperties.SortList.Count == 0)
									{
										KeywordQueryProperties.SortList = Configuration.SortList;
									}
									CDbSortNode* ptr6 = (CDbSortNode*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
									CDbSortNode* ptr7;
									try
									{
										if (ptr6 != null)
										{
											global::_003CModule_003E.CDbCmdTreeNode_002E_007Bctor_007D((CDbCmdTreeNode*)ptr6, 15, 0);
											ptr7 = ptr6;
										}
										else
										{
											ptr7 = null;
										}
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr6);
										throw;
									}
									if (ptr7 == null)
									{
										throw new OutOfMemoryException();
									}
									*(long*)(&xPtr_003CCDbSortNode_003E) = (nint)ptr7;
									int num7 = 0;
									if (0 < KeywordQueryProperties.SortList.Count)
									{
										do
										{
											Sort val = KeywordQueryProperties.SortList[num7];
											string property = val.Property;
											if (property != null)
											{
												stringBuilder.Append(property);
												stringBuilder.Append(val.Direction);
											}
											if (global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EGetSchemaInfo(property, &tagDBID2, &num8, &num9, pColMapper, pAppSchema) != 0 && (num9 & 0x200) != 0)
											{
												global::_003CModule_003E.CDbColId_002E_007Bctor_007D(&cDbColId3, &tagDBID2);
												try
												{
													uint lCID = (uint)((QueryProperties)KeywordQueryProperties).Culture.LCID;
													uint num10 = (uint)(int)val.Direction;
													global::_003CModule_003E.CDbColId_002E_007Bctor_007D((CDbColId*)(&cDbSortKey), &cDbColId3);
													try
													{
														System.Runtime.CompilerServices.Unsafe.As<CDbSortKey, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref cDbSortKey, 32)) = num10;
														System.Runtime.CompilerServices.Unsafe.As<CDbSortKey, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref cDbSortKey, 36)) = lCID;
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbColId*, void>)(&global::_003CModule_003E.CDbColId_002E_007Bdtor_007D), &cDbSortKey);
														throw;
													}
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbColId*, void>)(&global::_003CModule_003E.CDbColId_002E_007Bdtor_007D), &cDbColId3);
													throw;
												}
												try
												{
													global::_003CModule_003E.CDbColId_002ECleanup(&cDbColId3);
													if (global::_003CModule_003E.CDbSortNode_002EAddSortColumn((CDbSortNode*)(*(ulong*)(&xPtr_003CCDbSortNode_003E)), &cDbSortKey) == 0)
													{
														goto IL_03db;
													}
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbSortKey*, void>)(&global::_003CModule_003E.CDbSortKey_002E_007Bdtor_007D), &cDbSortKey);
													throw;
												}
												global::_003CModule_003E.CDbColId_002ECleanup((CDbColId*)(&cDbSortKey));
												num7++;
												continue;
											}
											throw new InvalidPropertyException(property);
											IL_03db:
											try
											{
												throw new OutOfMemoryException();
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbSortKey*, void>)(&global::_003CModule_003E.CDbSortKey_002E_007Bdtor_007D), &cDbSortKey);
												throw;
											}
										}
										while (num7 < KeywordQueryProperties.SortList.Count);
									}
									base.PagingCookie.SetQueryText(stringBuilder.ToString());
									*(long*)(&xPtr_003CCDbCmdTreeNode_003E) = 0L;
									try
									{
										*(long*)(&xPtr_003CCDbRestriction_003E) = 0L;
										try
										{
											*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
											try
											{
												global::_003CModule_003E._Init_thread_header_m((int*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x1501880b_002E_003F_0024TSS0_0040_003F1_003F_003FBuildCommandTree_0040KeywordQueryInternal_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040QE_0024AAMPEAVCDbCmdTreeNode_0040_0040PEAUIColumnMapper_0040_0040PEAUIApplicationSchema_0040_0040_0040Z_00404HA));
												if (global::_003CModule_003E._003FA0x1501880b_002E_003F_0024TSS0_0040_003F1_003F_003FBuildCommandTree_0040KeywordQueryInternal_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040QE_0024AAMPEAVCDbCmdTreeNode_0040_0040PEAUIColumnMapper_0040_0040PEAUIApplicationSchema_0040_0040_0040Z_00404HA == -1)
												{
													try
													{
														// IL cpblk instruction
														System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref global::_003CModule_003E._003FA0x1501880b_002E_003Fs_dbColsDefaultProps_0040_003F1_003F_003FBuildCommandTree_0040KeywordQueryInternal_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040QE_0024AAMPEAVCDbCmdTreeNode_0040_0040PEAUIColumnMapper_0040_0040PEAUIApplicationSchema_0040_0040_0040Z_00404UtagDBID_0040_0040A, ref global::_003CModule_003E.PROPSET_JUSTPROPID, 16);
														System.Runtime.CompilerServices.Unsafe.As<tagDBID, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref global::_003CModule_003E._003FA0x1501880b_002E_003Fs_dbColsDefaultProps_0040_003F1_003F_003FBuildCommandTree_0040KeywordQueryInternal_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040QE_0024AAMPEAVCDbCmdTreeNode_0040_0040PEAUIColumnMapper_0040_0040PEAUIApplicationSchema_0040_0040_0040Z_00404UtagDBID_0040_0040A, 16)) = 1;
														System.Runtime.CompilerServices.Unsafe.As<tagDBID, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref global::_003CModule_003E._003FA0x1501880b_002E_003Fs_dbColsDefaultProps_0040_003F1_003F_003FBuildCommandTree_0040KeywordQueryInternal_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040QE_0024AAMPEAVCDbCmdTreeNode_0040_0040PEAUIColumnMapper_0040_0040PEAUIApplicationSchema_0040_0040_0040Z_00404UtagDBID_0040_0040A, 24)) = 2147450879L;
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<int*, void>)(&global::_003CModule_003E._Init_thread_abort_m), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x1501880b_002E_003F_0024TSS0_0040_003F1_003F_003FBuildCommandTree_0040KeywordQueryInternal_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040QE_0024AAMPEAVCDbCmdTreeNode_0040_0040PEAUIColumnMapper_0040_0040PEAUIApplicationSchema_0040_0040_0040Z_00404HA));
														throw;
													}
													global::_003CModule_003E._Init_thread_footer_m((int*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x1501880b_002E_003F_0024TSS0_0040_003F1_003F_003FBuildCommandTree_0040KeywordQueryInternal_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040QE_0024AAMPEAVCDbCmdTreeNode_0040_0040PEAUIColumnMapper_0040_0040PEAUIApplicationSchema_0040_0040_0040Z_00404HA));
												}
												*(long*)(&xPtr_003CCDbBooleanNodeRestriction_003E) = 0L;
												try
												{
													int num11 = 0;
													int num13;
													num12 = (num13 = ((m_interpretation.RichConstraints != null) ? 1 : 0));
													num14 = m_hiddenInterpretation.RichConstraints != null;
													string text = m_interpretation.SearchTerms + " " + m_hiddenInterpretation.SearchTerms;
													num15 = (num11 = ((text.Trim().Length > 0) ? 1 : num11));
													int num16 = (num14 ? 1 : 0) + num13 + num11;
													if (num16 == 0)
													{
														throw new QueryMalformedException();
													}
													if (num16 > 1)
													{
														CDbBooleanNodeRestriction* ptr8 = (CDbBooleanNodeRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
														CDbBooleanNodeRestriction* ptr9;
														try
														{
															if (ptr8 != null)
															{
																global::_003CModule_003E.CDbRestriction_002E_007Bctor_007D((CDbRestriction*)ptr8, 116);
																try
																{
																	*(short*)((ulong)(nint)ptr8 + 2uL) = 3;
																	System.Runtime.CompilerServices.Unsafe.WriteUnaligned((void*)((long)(nint)ptr8 + 24L), 0);
																}
																catch
																{
																	//try-fault
																	global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbNodeRestriction*, void>)(&global::_003CModule_003E.CDbNodeRestriction_002E_007Bdtor_007D), ptr8);
																	throw;
																}
																ptr9 = ptr8;
															}
															else
															{
																ptr9 = null;
															}
														}
														catch
														{
															//try-fault
															global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr8);
															throw;
														}
														*(long*)(&xPtr_003CCDbBooleanNodeRestriction_003E) = (nint)ptr9;
														if (0L == (nint)ptr9)
														{
															throw new OutOfMemoryException();
														}
														*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr9;
														*(long*)(&xPtr_003CCDbBooleanNodeRestriction_003E) = 0L;
													}
													if (num11 != 0)
													{
														*(long*)(&xPtr_003CCDbNatLangRestriction_003E) = 0L;
														try
														{
															ref byte reference2 = ref *(byte*)text;
															if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) != null)
															{
																reference2 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference2)));
															}
															fixed (char* ptr10 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference2))
															{
																CDbNatLangRestriction* ptr11 = (CDbNatLangRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
																CDbNatLangRestriction* ptr12;
																try
																{
																	ptr12 = ((ptr11 == null) ? null : global::_003CModule_003E.CDbNatLangRestriction_002E_007Bctor_007D(ptr11, ptr10, (tagDBID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x1501880b_002E_003Fs_dbColsDefaultProps_0040_003F1_003F_003FBuildCommandTree_0040KeywordQueryInternal_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040QE_0024AAMPEAVCDbCmdTreeNode_0040_0040PEAUIColumnMapper_0040_0040PEAUIApplicationSchema_0040_0040_0040Z_00404UtagDBID_0040_0040A), (uint)((QueryProperties)KeywordQueryProperties).Culture.LCID));
																}
																catch
																{
																	//try-fault
																	global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr11);
																	throw;
																}
																*(long*)(&xPtr_003CCDbNatLangRestriction_003E) = (nint)ptr12;
																if (KeywordQueryProperties.EnableUrlSmashing)
																{
																	string text2 = "http://" + m_interpretation.SearchTerms.Replace(" ", "");
																	ref byte reference3 = ref *(byte*)s_Path;
																	if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3) != null)
																	{
																		reference3 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference3)));
																	}
																	fixed (char* ptr13 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference3))
																	{
																		if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, tagDBID*, ushort*, int>)(*(ulong*)(*(long*)pColMapper + 56)))((nint)pColMapper, ptr13, &tagDBID3, &num17) < 0)
																		{
																			*(long*)(&xPtr_003CCDbRestriction_003E2) = *(long*)(&xPtr_003CCDbNatLangRestriction_003E);
																			*(long*)(&xPtr_003CCDbNatLangRestriction_003E) = 0L;
																			if (*(long*)(&xPtr_003CCDbRestriction_003E2) == 0L)
																			{
																				throw new OutOfMemoryException();
																			}
																			if (0 != *(long*)(&xPtr_003CCDbRestriction_003E))
																			{
																				global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E)), (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E2)));
																				*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
																			}
																			else
																			{
																				*(long*)(&xPtr_003CCDbRestriction_003E) = *(long*)(&xPtr_003CCDbRestriction_003E2);
																				*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
																			}
																		}
																		else
																		{
																			CDbBooleanNodeRestriction* ptr14 = (CDbBooleanNodeRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
																			CDbBooleanNodeRestriction* ptr15;
																			try
																			{
																				if (ptr14 != null)
																				{
																					global::_003CModule_003E.CDbRestriction_002E_007Bctor_007D((CDbRestriction*)ptr14, 117);
																					try
																					{
																						*(short*)((ulong)(nint)ptr14 + 2uL) = 3;
																						System.Runtime.CompilerServices.Unsafe.WriteUnaligned((void*)((long)(nint)ptr14 + 24L), 0);
																					}
																					catch
																					{
																						//try-fault
																						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbNodeRestriction*, void>)(&global::_003CModule_003E.CDbNodeRestriction_002E_007Bdtor_007D), ptr14);
																						throw;
																					}
																					ptr15 = ptr14;
																				}
																				else
																				{
																					ptr15 = null;
																				}
																			}
																			catch
																			{
																				//try-fault
																				global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr14);
																				throw;
																			}
																			*(long*)(&xPtr_003CCDbRestriction_003E2) = (nint)ptr15;
																			global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)ptr15, (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbNatLangRestriction_003E)));
																			*(long*)(&xPtr_003CCDbNatLangRestriction_003E) = 0L;
																			ref byte reference4 = ref *(byte*)text2;
																			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference4) != null)
																			{
																				reference4 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference4)));
																			}
																			fixed (char* pwsz = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference4))
																			{
																				*(short*)(&cStorageVariant) = 0;
																				try
																				{
																					*(short*)(&cStorageVariant) = 0;
																				}
																				catch
																				{
																					//try-fault
																					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
																					throw;
																				}
																				try
																				{
																					global::_003CModule_003E.CStorageVariant_002ESetLPWSTR(&cStorageVariant, pwsz);
																					CDbPropertyRestriction* ptr16 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
																					CDbPropertyRestriction* ptr17;
																					try
																					{
																						ptr17 = ((ptr16 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr16, 68, &tagDBID3, &cStorageVariant));
																					}
																					catch
																					{
																						//try-fault
																						global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr16);
																						throw;
																					}
																					global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E2)), (CDbCmdTreeNode*)ptr17);
																				}
																				catch
																				{
																					//try-fault
																					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStorageVariant*, void>)(&global::_003CModule_003E.CStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
																					throw;
																				}
																				try
																				{
																					global::_003CModule_003E.CAllocStorageVariant_002EResetType((CAllocStorageVariant*)(&cStorageVariant), (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
																				}
																				catch
																				{
																					//try-fault
																					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
																					throw;
																				}
																				global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D((CAllocStorageVariant*)(&cStorageVariant));
																				if (*(long*)(&xPtr_003CCDbRestriction_003E2) == 0L)
																				{
																					throw new OutOfMemoryException();
																				}
																				if (0 != *(long*)(&xPtr_003CCDbRestriction_003E))
																				{
																					global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E)), (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E2)));
																					*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
																				}
																				else
																				{
																					*(long*)(&xPtr_003CCDbRestriction_003E) = *(long*)(&xPtr_003CCDbRestriction_003E2);
																					*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
																				}
																			}
																		}
																	}
																}
																else
																{
																	*(long*)(&xPtr_003CCDbRestriction_003E2) = *(long*)(&xPtr_003CCDbNatLangRestriction_003E);
																	*(long*)(&xPtr_003CCDbNatLangRestriction_003E) = 0L;
																	if (*(long*)(&xPtr_003CCDbRestriction_003E2) == 0L)
																	{
																		throw new OutOfMemoryException();
																	}
																	if (0 != *(long*)(&xPtr_003CCDbRestriction_003E))
																	{
																		global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E)), (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E2)));
																		*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
																	}
																	else
																	{
																		*(long*)(&xPtr_003CCDbRestriction_003E) = *(long*)(&xPtr_003CCDbRestriction_003E2);
																		*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
																	}
																}
															}
														}
														catch
														{
															//try-fault
															global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbNatLangRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbNatLangRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbNatLangRestriction_003E);
															throw;
														}
														global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbNatLangRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbNatLangRestriction_003E);
													}
													if (0 == *(long*)(&xPtr_003CCDbRestriction_003E))
													{
														if (m_interpretation.RichConstraints != null)
														{
															reference5 = ref xPtr_003CCDbRestriction_003E;
															keywordQueryInternal = this;
															System.Runtime.CompilerServices.Unsafe.As<XPtr_003CCDbRestriction_003E, long>(ref reference5) = (nint)keywordQueryInternal.ParseConstraint(keywordQueryInternal.m_interpretation.RichConstraints, pColMapper, pAppSchema);
														}
														if (m_hiddenInterpretation.RichConstraints != null)
														{
															reference6 = ref xPtr_003CCDbRestriction_003E;
															keywordQueryInternal2 = this;
															System.Runtime.CompilerServices.Unsafe.As<XPtr_003CCDbRestriction_003E, long>(ref reference6) = (nint)keywordQueryInternal2.ParseConstraint(keywordQueryInternal2.m_hiddenInterpretation.RichConstraints, pColMapper, pAppSchema);
														}
													}
													else
													{
														if (m_interpretation.RichConstraints != null)
														{
															num18 = *(long*)(&xPtr_003CCDbRestriction_003E);
															keywordQueryInternal3 = this;
															global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)num18, (CDbCmdTreeNode*)keywordQueryInternal3.ParseConstraint(keywordQueryInternal3.m_interpretation.RichConstraints, pColMapper, pAppSchema));
														}
														if (m_hiddenInterpretation.RichConstraints != null)
														{
															num19 = *(long*)(&xPtr_003CCDbRestriction_003E);
															keywordQueryInternal4 = this;
															global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)num19, (CDbCmdTreeNode*)keywordQueryInternal4.ParseConstraint(keywordQueryInternal4.m_hiddenInterpretation.RichConstraints, pColMapper, pAppSchema));
														}
													}
													CDbRestriction* ptr18 = (CDbRestriction*)(*(ulong*)(&xPtr_003CCDbRestriction_003E));
													*(long*)(&xPtr_003CCDbRestriction_003E) = 0L;
													*(long*)(&xPtr_003CCDbCmdTreeNode_003E) = (nint)ptr18;
													*(long*)(&xPtr_003CCDbCmdTreeNode_003E2) = 0L;
													try
													{
														CDbSelectNode* ptr19 = (CDbSelectNode*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
														CDbSelectNode* ptr20;
														try
														{
															ptr20 = ((ptr19 == null) ? null : global::_003CModule_003E.CDbSelectNode_002E_007Bctor_007D(ptr19));
														}
														catch
														{
															//try-fault
															global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr19);
															throw;
														}
														if (ptr20 == null)
														{
															throw new OutOfMemoryException();
														}
														if (global::_003CModule_003E.CDbSelectNode_002EIsValid(ptr20) == 0)
														{
															global::_003CModule_003E.CDbSelectNode_002E__delDtor(ptr20, 1u);
															throw new OutOfMemoryException();
														}
														*(long*)(&xPtr_003CCDbCmdTreeNode_003E2) = (nint)ptr20;
														global::_003CModule_003E.CDbSelectNode_002EAddRestriction(ptr20, (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbCmdTreeNode_003E)));
														*(long*)(&xPtr_003CCDbCmdTreeNode_003E) = 0L;
														CDbProjectNode* ptr21 = (CDbProjectNode*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
														CDbProjectNode* ptr22;
														try
														{
															if (ptr21 != null)
															{
																// IL initblk instruction
																System.Runtime.CompilerServices.Unsafe.InitBlockUnaligned(ptr21, 0, 40);
																*(short*)ptr21 = 52;
																*(short*)((ulong)(nint)ptr21 + 2uL) = 0;
																ptr22 = ptr21;
															}
															else
															{
																ptr22 = null;
															}
														}
														catch
														{
															//try-fault
															global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr21);
															throw;
														}
														if (ptr22 == null)
														{
															throw new OutOfMemoryException();
														}
														long num20 = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<long>((void*)((long)(nint)ptr22 + 8L));
														CDbCmdTreeNode* ptr23 = (CDbCmdTreeNode*)num20;
														int num21;
														if (0L != (nint)ptr23)
														{
															ptr23 = (CDbCmdTreeNode*)System.Runtime.CompilerServices.Unsafe.ReadUnaligned<ulong>((void*)(num20 + 16));
															if (0L != (nint)ptr23)
															{
																num21 = 0;
																goto IL_0923;
															}
														}
														global::_003CModule_003E.CDbCmdTreeNode_002EInsertChild((CDbCmdTreeNode*)ptr22, (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbCmdTreeNode_003E2)));
														num21 = 1;
														goto IL_0923;
														IL_096c:
														*(long*)(&xPtr_003CCDbProjectListAnchor_003E) = 0L;
														if (0 != *(long*)(&xPtr_003CCDbSortNode_003E))
														{
															long num22 = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<long>((void*)(*(long*)(&xPtr_003CCDbSortNode_003E) + 8));
															if (num22 != 0L)
															{
																CDbCmdTreeNode* ptr24 = (CDbCmdTreeNode*)num22;
																if (0L != (nint)ptr24)
																{
																	CDbCmdTreeNode* ptr25 = (CDbCmdTreeNode*)System.Runtime.CompilerServices.Unsafe.ReadUnaligned<ulong>((void*)(num22 + 16));
																	if (0L != (nint)ptr25)
																	{
																		goto IL_09af;
																	}
																}
																global::_003CModule_003E.CDbCmdTreeNode_002EInsertChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbSortNode_003E)), (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbCmdTreeNode_003E2)));
																goto IL_09af;
															}
														}
														goto IL_09be;
														IL_09be:
														result = (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbCmdTreeNode_003E2));
														*(long*)(&xPtr_003CCDbCmdTreeNode_003E2) = 0L;
														goto end_IL_0849;
														IL_0923:
														bool condition = (byte)num21 != 0;
														ULS.AssertTag(1651650938u, ULSCat.msoulscat_SEARCH_Query, condition);
														*(long*)(&xPtr_003CCDbCmdTreeNode_003E2) = (nint)ptr22;
														num20 = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<long>((void*)((long)(nint)ptr22 + 8L));
														CDbCmdTreeNode* ptr26 = (CDbCmdTreeNode*)num20;
														if (0L != (nint)ptr26)
														{
															ptr26 = (CDbCmdTreeNode*)System.Runtime.CompilerServices.Unsafe.ReadUnaligned<ulong>((void*)(num20 + 16));
															if (0L != (nint)ptr26)
															{
																goto IL_096c;
															}
														}
														global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)ptr22, (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbProjectListAnchor_003E)));
														goto IL_096c;
														IL_09af:
														CDbSortNode* ptr27 = (CDbSortNode*)(*(ulong*)(&xPtr_003CCDbSortNode_003E));
														*(long*)(&xPtr_003CCDbSortNode_003E) = 0L;
														*(long*)(&xPtr_003CCDbCmdTreeNode_003E2) = (nint)ptr27;
														goto IL_09be;
														end_IL_0849:;
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbCmdTreeNode_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbCmdTreeNode_003E_002E_007Bdtor_007D), &xPtr_003CCDbCmdTreeNode_003E2);
														throw;
													}
													global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbCmdTreeNode_003E_002E_007Bdtor_007D(&xPtr_003CCDbCmdTreeNode_003E2);
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbBooleanNodeRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbBooleanNodeRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbBooleanNodeRestriction_003E);
													throw;
												}
												global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbBooleanNodeRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbBooleanNodeRestriction_003E);
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbRestriction_003E2);
												throw;
											}
											global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbRestriction_003E2);
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbRestriction_003E);
											throw;
										}
										global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbRestriction_003E);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbCmdTreeNode_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbCmdTreeNode_003E_002E_007Bdtor_007D), &xPtr_003CCDbCmdTreeNode_003E);
										throw;
									}
									global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbCmdTreeNode_003E_002E_007Bdtor_007D(&xPtr_003CCDbCmdTreeNode_003E);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbSortNode_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbSortNode_003E_002E_007Bdtor_007D), &xPtr_003CCDbSortNode_003E);
									throw;
								}
								global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbSortNode_003E_002E_007Bdtor_007D(&xPtr_003CCDbSortNode_003E);
								break;
							}
							throw new OutOfMemoryException();
						}
					}
				}
				else
				{
					*(long*)(&xPtr_003CCDbSortNode_003E) = 0L;
					try
					{
						if (KeywordQueryProperties.SortList.Count == 0)
						{
							KeywordQueryProperties.SortList = Configuration.SortList;
						}
						CDbSortNode* ptr6 = (CDbSortNode*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
						CDbSortNode* ptr7;
						try
						{
							if (ptr6 != null)
							{
								global::_003CModule_003E.CDbCmdTreeNode_002E_007Bctor_007D((CDbCmdTreeNode*)ptr6, 15, 0);
								ptr7 = ptr6;
							}
							else
							{
								ptr7 = null;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr6);
							throw;
						}
						if (ptr7 == null)
						{
							throw new OutOfMemoryException();
						}
						*(long*)(&xPtr_003CCDbSortNode_003E) = (nint)ptr7;
						int num7 = 0;
						if (0 < KeywordQueryProperties.SortList.Count)
						{
							do
							{
								Sort val = KeywordQueryProperties.SortList[num7];
								string property = val.Property;
								if (property != null)
								{
									stringBuilder.Append(property);
									stringBuilder.Append(val.Direction);
								}
								if (global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EGetSchemaInfo(property, &tagDBID2, &num8, &num9, pColMapper, pAppSchema) != 0 && (num9 & 0x200) != 0)
								{
									global::_003CModule_003E.CDbColId_002E_007Bctor_007D(&cDbColId3, &tagDBID2);
									try
									{
										uint lCID = (uint)((QueryProperties)KeywordQueryProperties).Culture.LCID;
										uint num10 = (uint)(int)val.Direction;
										global::_003CModule_003E.CDbColId_002E_007Bctor_007D((CDbColId*)(&cDbSortKey), &cDbColId3);
										try
										{
											System.Runtime.CompilerServices.Unsafe.As<CDbSortKey, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref cDbSortKey, 32)) = num10;
											System.Runtime.CompilerServices.Unsafe.As<CDbSortKey, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref cDbSortKey, 36)) = lCID;
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbColId*, void>)(&global::_003CModule_003E.CDbColId_002E_007Bdtor_007D), &cDbSortKey);
											throw;
										}
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbColId*, void>)(&global::_003CModule_003E.CDbColId_002E_007Bdtor_007D), &cDbColId3);
										throw;
									}
									try
									{
										global::_003CModule_003E.CDbColId_002ECleanup(&cDbColId3);
										if (global::_003CModule_003E.CDbSortNode_002EAddSortColumn((CDbSortNode*)(*(ulong*)(&xPtr_003CCDbSortNode_003E)), &cDbSortKey) == 0)
										{
											goto IL_03db_2;
										}
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbSortKey*, void>)(&global::_003CModule_003E.CDbSortKey_002E_007Bdtor_007D), &cDbSortKey);
										throw;
									}
									global::_003CModule_003E.CDbColId_002ECleanup((CDbColId*)(&cDbSortKey));
									num7++;
									continue;
								}
								throw new InvalidPropertyException(property);
								IL_03db_2:
								try
								{
									throw new OutOfMemoryException();
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbSortKey*, void>)(&global::_003CModule_003E.CDbSortKey_002E_007Bdtor_007D), &cDbSortKey);
									throw;
								}
							}
							while (num7 < KeywordQueryProperties.SortList.Count);
						}
						base.PagingCookie.SetQueryText(stringBuilder.ToString());
						*(long*)(&xPtr_003CCDbCmdTreeNode_003E) = 0L;
						try
						{
							*(long*)(&xPtr_003CCDbRestriction_003E) = 0L;
							try
							{
								*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
								try
								{
									global::_003CModule_003E._Init_thread_header_m((int*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x1501880b_002E_003F_0024TSS0_0040_003F1_003F_003FBuildCommandTree_0040KeywordQueryInternal_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040QE_0024AAMPEAVCDbCmdTreeNode_0040_0040PEAUIColumnMapper_0040_0040PEAUIApplicationSchema_0040_0040_0040Z_00404HA));
									if (global::_003CModule_003E._003FA0x1501880b_002E_003F_0024TSS0_0040_003F1_003F_003FBuildCommandTree_0040KeywordQueryInternal_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040QE_0024AAMPEAVCDbCmdTreeNode_0040_0040PEAUIColumnMapper_0040_0040PEAUIApplicationSchema_0040_0040_0040Z_00404HA == -1)
									{
										try
										{
											// IL cpblk instruction
											System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref global::_003CModule_003E._003FA0x1501880b_002E_003Fs_dbColsDefaultProps_0040_003F1_003F_003FBuildCommandTree_0040KeywordQueryInternal_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040QE_0024AAMPEAVCDbCmdTreeNode_0040_0040PEAUIColumnMapper_0040_0040PEAUIApplicationSchema_0040_0040_0040Z_00404UtagDBID_0040_0040A, ref global::_003CModule_003E.PROPSET_JUSTPROPID, 16);
											System.Runtime.CompilerServices.Unsafe.As<tagDBID, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref global::_003CModule_003E._003FA0x1501880b_002E_003Fs_dbColsDefaultProps_0040_003F1_003F_003FBuildCommandTree_0040KeywordQueryInternal_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040QE_0024AAMPEAVCDbCmdTreeNode_0040_0040PEAUIColumnMapper_0040_0040PEAUIApplicationSchema_0040_0040_0040Z_00404UtagDBID_0040_0040A, 16)) = 1;
											System.Runtime.CompilerServices.Unsafe.As<tagDBID, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref global::_003CModule_003E._003FA0x1501880b_002E_003Fs_dbColsDefaultProps_0040_003F1_003F_003FBuildCommandTree_0040KeywordQueryInternal_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040QE_0024AAMPEAVCDbCmdTreeNode_0040_0040PEAUIColumnMapper_0040_0040PEAUIApplicationSchema_0040_0040_0040Z_00404UtagDBID_0040_0040A, 24)) = 2147450879L;
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<int*, void>)(&global::_003CModule_003E._Init_thread_abort_m), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x1501880b_002E_003F_0024TSS0_0040_003F1_003F_003FBuildCommandTree_0040KeywordQueryInternal_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040QE_0024AAMPEAVCDbCmdTreeNode_0040_0040PEAUIColumnMapper_0040_0040PEAUIApplicationSchema_0040_0040_0040Z_00404HA));
											throw;
										}
										global::_003CModule_003E._Init_thread_footer_m((int*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x1501880b_002E_003F_0024TSS0_0040_003F1_003F_003FBuildCommandTree_0040KeywordQueryInternal_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040QE_0024AAMPEAVCDbCmdTreeNode_0040_0040PEAUIColumnMapper_0040_0040PEAUIApplicationSchema_0040_0040_0040Z_00404HA));
									}
									*(long*)(&xPtr_003CCDbBooleanNodeRestriction_003E) = 0L;
									try
									{
										int num11 = 0;
										int num13;
										num12 = (num13 = ((m_interpretation.RichConstraints != null) ? 1 : 0));
										num14 = m_hiddenInterpretation.RichConstraints != null;
										string text = m_interpretation.SearchTerms + " " + m_hiddenInterpretation.SearchTerms;
										num15 = (num11 = ((text.Trim().Length > 0) ? 1 : num11));
										int num16 = (num14 ? 1 : 0) + num13 + num11;
										if (num16 == 0)
										{
											throw new QueryMalformedException();
										}
										if (num16 > 1)
										{
											CDbBooleanNodeRestriction* ptr8 = (CDbBooleanNodeRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
											CDbBooleanNodeRestriction* ptr9;
											try
											{
												if (ptr8 != null)
												{
													global::_003CModule_003E.CDbRestriction_002E_007Bctor_007D((CDbRestriction*)ptr8, 116);
													try
													{
														*(short*)((ulong)(nint)ptr8 + 2uL) = 3;
														System.Runtime.CompilerServices.Unsafe.WriteUnaligned((void*)((long)(nint)ptr8 + 24L), 0);
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbNodeRestriction*, void>)(&global::_003CModule_003E.CDbNodeRestriction_002E_007Bdtor_007D), ptr8);
														throw;
													}
													ptr9 = ptr8;
												}
												else
												{
													ptr9 = null;
												}
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr8);
												throw;
											}
											*(long*)(&xPtr_003CCDbBooleanNodeRestriction_003E) = (nint)ptr9;
											if (0L == (nint)ptr9)
											{
												throw new OutOfMemoryException();
											}
											*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr9;
											*(long*)(&xPtr_003CCDbBooleanNodeRestriction_003E) = 0L;
										}
										if (num11 != 0)
										{
											*(long*)(&xPtr_003CCDbNatLangRestriction_003E) = 0L;
											try
											{
												ref byte reference2 = ref *(byte*)text;
												if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) != null)
												{
													reference2 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference2)));
												}
												fixed (char* ptr10 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference2))
												{
													CDbNatLangRestriction* ptr11 = (CDbNatLangRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
													CDbNatLangRestriction* ptr12;
													try
													{
														ptr12 = ((ptr11 == null) ? null : global::_003CModule_003E.CDbNatLangRestriction_002E_007Bctor_007D(ptr11, ptr10, (tagDBID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x1501880b_002E_003Fs_dbColsDefaultProps_0040_003F1_003F_003FBuildCommandTree_0040KeywordQueryInternal_0040Query_0040Search_0040Server_0040Office_0040Microsoft_0040_0040QE_0024AAMPEAVCDbCmdTreeNode_0040_0040PEAUIColumnMapper_0040_0040PEAUIApplicationSchema_0040_0040_0040Z_00404UtagDBID_0040_0040A), (uint)((QueryProperties)KeywordQueryProperties).Culture.LCID));
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr11);
														throw;
													}
													*(long*)(&xPtr_003CCDbNatLangRestriction_003E) = (nint)ptr12;
													if (KeywordQueryProperties.EnableUrlSmashing)
													{
														string text2 = "http://" + m_interpretation.SearchTerms.Replace(" ", "");
														ref byte reference3 = ref *(byte*)s_Path;
														if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3) != null)
														{
															reference3 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference3)));
														}
														fixed (char* ptr13 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference3))
														{
															if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, tagDBID*, ushort*, int>)(*(ulong*)(*(long*)pColMapper + 56)))((nint)pColMapper, ptr13, &tagDBID3, &num17) < 0)
															{
																*(long*)(&xPtr_003CCDbRestriction_003E2) = *(long*)(&xPtr_003CCDbNatLangRestriction_003E);
																*(long*)(&xPtr_003CCDbNatLangRestriction_003E) = 0L;
																if (*(long*)(&xPtr_003CCDbRestriction_003E2) == 0L)
																{
																	throw new OutOfMemoryException();
																}
																if (0 != *(long*)(&xPtr_003CCDbRestriction_003E))
																{
																	global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E)), (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E2)));
																	*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
																}
																else
																{
																	*(long*)(&xPtr_003CCDbRestriction_003E) = *(long*)(&xPtr_003CCDbRestriction_003E2);
																	*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
																}
															}
															else
															{
																CDbBooleanNodeRestriction* ptr14 = (CDbBooleanNodeRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
																CDbBooleanNodeRestriction* ptr15;
																try
																{
																	if (ptr14 != null)
																	{
																		global::_003CModule_003E.CDbRestriction_002E_007Bctor_007D((CDbRestriction*)ptr14, 117);
																		try
																		{
																			*(short*)((ulong)(nint)ptr14 + 2uL) = 3;
																			System.Runtime.CompilerServices.Unsafe.WriteUnaligned((void*)((long)(nint)ptr14 + 24L), 0);
																		}
																		catch
																		{
																			//try-fault
																			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbNodeRestriction*, void>)(&global::_003CModule_003E.CDbNodeRestriction_002E_007Bdtor_007D), ptr14);
																			throw;
																		}
																		ptr15 = ptr14;
																	}
																	else
																	{
																		ptr15 = null;
																	}
																}
																catch
																{
																	//try-fault
																	global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr14);
																	throw;
																}
																*(long*)(&xPtr_003CCDbRestriction_003E2) = (nint)ptr15;
																global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)ptr15, (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbNatLangRestriction_003E)));
																*(long*)(&xPtr_003CCDbNatLangRestriction_003E) = 0L;
																ref byte reference4 = ref *(byte*)text2;
																if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference4) != null)
																{
																	reference4 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference4)));
																}
																fixed (char* pwsz = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference4))
																{
																	*(short*)(&cStorageVariant) = 0;
																	try
																	{
																		*(short*)(&cStorageVariant) = 0;
																	}
																	catch
																	{
																		//try-fault
																		global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
																		throw;
																	}
																	try
																	{
																		global::_003CModule_003E.CStorageVariant_002ESetLPWSTR(&cStorageVariant, pwsz);
																		CDbPropertyRestriction* ptr16 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
																		CDbPropertyRestriction* ptr17;
																		try
																		{
																			ptr17 = ((ptr16 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr16, 68, &tagDBID3, &cStorageVariant));
																		}
																		catch
																		{
																			//try-fault
																			global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr16);
																			throw;
																		}
																		global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E2)), (CDbCmdTreeNode*)ptr17);
																	}
																	catch
																	{
																		//try-fault
																		global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStorageVariant*, void>)(&global::_003CModule_003E.CStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
																		throw;
																	}
																	try
																	{
																		global::_003CModule_003E.CAllocStorageVariant_002EResetType((CAllocStorageVariant*)(&cStorageVariant), (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
																	}
																	catch
																	{
																		//try-fault
																		global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
																		throw;
																	}
																	global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D((CAllocStorageVariant*)(&cStorageVariant));
																	if (*(long*)(&xPtr_003CCDbRestriction_003E2) == 0L)
																	{
																		throw new OutOfMemoryException();
																	}
																	if (0 != *(long*)(&xPtr_003CCDbRestriction_003E))
																	{
																		global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E)), (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E2)));
																		*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
																	}
																	else
																	{
																		*(long*)(&xPtr_003CCDbRestriction_003E) = *(long*)(&xPtr_003CCDbRestriction_003E2);
																		*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
																	}
																}
															}
														}
													}
													else
													{
														*(long*)(&xPtr_003CCDbRestriction_003E2) = *(long*)(&xPtr_003CCDbNatLangRestriction_003E);
														*(long*)(&xPtr_003CCDbNatLangRestriction_003E) = 0L;
														if (*(long*)(&xPtr_003CCDbRestriction_003E2) == 0L)
														{
															throw new OutOfMemoryException();
														}
														if (0 != *(long*)(&xPtr_003CCDbRestriction_003E))
														{
															global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E)), (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E2)));
															*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
														}
														else
														{
															*(long*)(&xPtr_003CCDbRestriction_003E) = *(long*)(&xPtr_003CCDbRestriction_003E2);
															*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
														}
													}
												}
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbNatLangRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbNatLangRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbNatLangRestriction_003E);
												throw;
											}
											global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbNatLangRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbNatLangRestriction_003E);
										}
										if (0 == *(long*)(&xPtr_003CCDbRestriction_003E))
										{
											if (m_interpretation.RichConstraints != null)
											{
												reference5 = ref xPtr_003CCDbRestriction_003E;
												keywordQueryInternal = this;
												System.Runtime.CompilerServices.Unsafe.As<XPtr_003CCDbRestriction_003E, long>(ref reference5) = (nint)keywordQueryInternal.ParseConstraint(keywordQueryInternal.m_interpretation.RichConstraints, pColMapper, pAppSchema);
											}
											if (m_hiddenInterpretation.RichConstraints != null)
											{
												reference6 = ref xPtr_003CCDbRestriction_003E;
												keywordQueryInternal2 = this;
												System.Runtime.CompilerServices.Unsafe.As<XPtr_003CCDbRestriction_003E, long>(ref reference6) = (nint)keywordQueryInternal2.ParseConstraint(keywordQueryInternal2.m_hiddenInterpretation.RichConstraints, pColMapper, pAppSchema);
											}
										}
										else
										{
											if (m_interpretation.RichConstraints != null)
											{
												num18 = *(long*)(&xPtr_003CCDbRestriction_003E);
												keywordQueryInternal3 = this;
												global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)num18, (CDbCmdTreeNode*)keywordQueryInternal3.ParseConstraint(keywordQueryInternal3.m_interpretation.RichConstraints, pColMapper, pAppSchema));
											}
											if (m_hiddenInterpretation.RichConstraints != null)
											{
												num19 = *(long*)(&xPtr_003CCDbRestriction_003E);
												keywordQueryInternal4 = this;
												global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)num19, (CDbCmdTreeNode*)keywordQueryInternal4.ParseConstraint(keywordQueryInternal4.m_hiddenInterpretation.RichConstraints, pColMapper, pAppSchema));
											}
										}
										CDbRestriction* ptr18 = (CDbRestriction*)(*(ulong*)(&xPtr_003CCDbRestriction_003E));
										*(long*)(&xPtr_003CCDbRestriction_003E) = 0L;
										*(long*)(&xPtr_003CCDbCmdTreeNode_003E) = (nint)ptr18;
										*(long*)(&xPtr_003CCDbCmdTreeNode_003E2) = 0L;
										try
										{
											CDbSelectNode* ptr19 = (CDbSelectNode*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
											CDbSelectNode* ptr20;
											try
											{
												ptr20 = ((ptr19 == null) ? null : global::_003CModule_003E.CDbSelectNode_002E_007Bctor_007D(ptr19));
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr19);
												throw;
											}
											if (ptr20 == null)
											{
												throw new OutOfMemoryException();
											}
											if (global::_003CModule_003E.CDbSelectNode_002EIsValid(ptr20) == 0)
											{
												global::_003CModule_003E.CDbSelectNode_002E__delDtor(ptr20, 1u);
												throw new OutOfMemoryException();
											}
											*(long*)(&xPtr_003CCDbCmdTreeNode_003E2) = (nint)ptr20;
											global::_003CModule_003E.CDbSelectNode_002EAddRestriction(ptr20, (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbCmdTreeNode_003E)));
											*(long*)(&xPtr_003CCDbCmdTreeNode_003E) = 0L;
											CDbProjectNode* ptr21 = (CDbProjectNode*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
											CDbProjectNode* ptr22;
											try
											{
												if (ptr21 != null)
												{
													// IL initblk instruction
													System.Runtime.CompilerServices.Unsafe.InitBlockUnaligned(ptr21, 0, 40);
													*(short*)ptr21 = 52;
													*(short*)((ulong)(nint)ptr21 + 2uL) = 0;
													ptr22 = ptr21;
												}
												else
												{
													ptr22 = null;
												}
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr21);
												throw;
											}
											if (ptr22 == null)
											{
												throw new OutOfMemoryException();
											}
											long num20 = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<long>((void*)((long)(nint)ptr22 + 8L));
											CDbCmdTreeNode* ptr23 = (CDbCmdTreeNode*)num20;
											int num21;
											if (0L != (nint)ptr23)
											{
												ptr23 = (CDbCmdTreeNode*)System.Runtime.CompilerServices.Unsafe.ReadUnaligned<ulong>((void*)(num20 + 16));
												if (0L != (nint)ptr23)
												{
													num21 = 0;
													goto IL_0923_2;
												}
											}
											global::_003CModule_003E.CDbCmdTreeNode_002EInsertChild((CDbCmdTreeNode*)ptr22, (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbCmdTreeNode_003E2)));
											num21 = 1;
											goto IL_0923_2;
											IL_096c_2:
											*(long*)(&xPtr_003CCDbProjectListAnchor_003E) = 0L;
											if (0 != *(long*)(&xPtr_003CCDbSortNode_003E))
											{
												long num22 = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<long>((void*)(*(long*)(&xPtr_003CCDbSortNode_003E) + 8));
												if (num22 != 0L)
												{
													CDbCmdTreeNode* ptr24 = (CDbCmdTreeNode*)num22;
													if (0L != (nint)ptr24)
													{
														CDbCmdTreeNode* ptr25 = (CDbCmdTreeNode*)System.Runtime.CompilerServices.Unsafe.ReadUnaligned<ulong>((void*)(num22 + 16));
														if (0L != (nint)ptr25)
														{
															goto IL_09af_2;
														}
													}
													global::_003CModule_003E.CDbCmdTreeNode_002EInsertChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbSortNode_003E)), (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbCmdTreeNode_003E2)));
													goto IL_09af_2;
												}
											}
											goto IL_09be_2;
											IL_09be_2:
											result = (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbCmdTreeNode_003E2));
											*(long*)(&xPtr_003CCDbCmdTreeNode_003E2) = 0L;
											goto end_IL_0849_2;
											IL_0923_2:
											bool condition = (byte)num21 != 0;
											ULS.AssertTag(1651650938u, ULSCat.msoulscat_SEARCH_Query, condition);
											*(long*)(&xPtr_003CCDbCmdTreeNode_003E2) = (nint)ptr22;
											num20 = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<long>((void*)((long)(nint)ptr22 + 8L));
											CDbCmdTreeNode* ptr26 = (CDbCmdTreeNode*)num20;
											if (0L != (nint)ptr26)
											{
												ptr26 = (CDbCmdTreeNode*)System.Runtime.CompilerServices.Unsafe.ReadUnaligned<ulong>((void*)(num20 + 16));
												if (0L != (nint)ptr26)
												{
													goto IL_096c_2;
												}
											}
											global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)ptr22, (CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbProjectListAnchor_003E)));
											goto IL_096c_2;
											IL_09af_2:
											CDbSortNode* ptr27 = (CDbSortNode*)(*(ulong*)(&xPtr_003CCDbSortNode_003E));
											*(long*)(&xPtr_003CCDbSortNode_003E) = 0L;
											*(long*)(&xPtr_003CCDbCmdTreeNode_003E2) = (nint)ptr27;
											goto IL_09be_2;
											end_IL_0849_2:;
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbCmdTreeNode_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbCmdTreeNode_003E_002E_007Bdtor_007D), &xPtr_003CCDbCmdTreeNode_003E2);
											throw;
										}
										global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbCmdTreeNode_003E_002E_007Bdtor_007D(&xPtr_003CCDbCmdTreeNode_003E2);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbBooleanNodeRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbBooleanNodeRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbBooleanNodeRestriction_003E);
										throw;
									}
									global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbBooleanNodeRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbBooleanNodeRestriction_003E);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbRestriction_003E2);
									throw;
								}
								global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbRestriction_003E2);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbRestriction_003E);
								throw;
							}
							global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbRestriction_003E);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbCmdTreeNode_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbCmdTreeNode_003E_002E_007Bdtor_007D), &xPtr_003CCDbCmdTreeNode_003E);
							throw;
						}
						global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbCmdTreeNode_003E_002E_007Bdtor_007D(&xPtr_003CCDbCmdTreeNode_003E);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbSortNode_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbSortNode_003E_002E_007Bdtor_007D), &xPtr_003CCDbSortNode_003E);
						throw;
					}
					global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbSortNode_003E_002E_007Bdtor_007D(&xPtr_003CCDbSortNode_003E);
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbColumns_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbColumns_003E_002E_007Bdtor_007D), &xPtr_003CCDbColumns_003E);
				throw;
			}
			global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbColumns_003E_002E_007Bdtor_007D(&xPtr_003CCDbColumns_003E);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbProjectListAnchor_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbProjectListAnchor_003E_002E_007Bdtor_007D), &xPtr_003CCDbProjectListAnchor_003E);
			throw;
		}
		global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbProjectListAnchor_003E_002E_007Bdtor_007D(&xPtr_003CCDbProjectListAnchor_003E);
		return result;
	}

	public sealed override string GetSearchTerms(KeywordQueryProperties properties)
	{
		base.QueryProperties = (QueryProperties)(object)properties;
		return SearchTerms;
	}

	public sealed override KeywordsInterpretation GetKeywordsInterpretation(KeywordQueryProperties properties)
	{
		base.QueryProperties = (QueryProperties)(object)properties;
		return KeywordsInterpretation;
	}

	private void FinishConstruction()
	{
		m_txtQueryRef = string.Empty;
		m_interpretation = null;
		m_hiddenInterpretation = null;
	}

	private unsafe CDbRestriction* ParseConstraint(Constraint pConstraint, IColumnMapper* pColMapper, IApplicationSchema* pAppSchema)
	{
		//Discarded unreachable code: IL_07ad
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected I, but got I8
		//IL_001c: Expected I4, but got I8
		//IL_0046: Expected I8, but got I
		//IL_0065: Expected I, but got I8
		//IL_0618: Expected I, but got I8
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Expected I, but got I8
		//IL_0631: Expected I8, but got I
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected O, but got Unknown
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected O, but got Unknown
		//IL_010a: Expected I, but got I8
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Expected O, but got Unknown
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Invalid comparison between Unknown and I4
		//IL_01ce: Expected I, but got I8
		//IL_06f1: Expected I, but got I8
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_075a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Expected I, but got I8
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Expected I4, but got Unknown
		//IL_0681: Expected I, but got I8
		//IL_066a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected I, but got I8
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Expected I8, but got I
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Expected I8, but got I
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Expected I8, but got I
		//IL_069a: Expected I8, but got I
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Expected I, but got I8
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Expected I8, but got I
		//The blocks IL_006a, IL_0077, IL_00a2, IL_0119, IL_011d, IL_0123, IL_0140, IL_016d, IL_0183, IL_01dd, IL_01e1, IL_01e7, IL_020e, IL_0224, IL_0254, IL_03d5, IL_03eb, IL_0410, IL_072b, IL_0747, IL_0754, IL_0770, IL_077b are reachable both inside and outside the pinned region starting at IL_0261. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		Exception ex = null;
		CDbRestriction* ptr = (CDbRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
		CDbRestriction* ptr2;
		try
		{
			if (ptr != null)
			{
				// IL initblk instruction
				System.Runtime.CompilerServices.Unsafe.InitBlockUnaligned(ptr, 0, 40);
				*(short*)ptr = 1;
				*(short*)((ulong)(nint)ptr + 2uL) = 0;
				ptr2 = ptr;
			}
			else
			{
				ptr2 = null;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr);
			throw;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbRestriction_003E xPtr_003CCDbRestriction_003E);
		*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr2;
		CDbCmdTreeNode* result;
		try
		{
			if (0 == *(long*)(&xPtr_003CCDbRestriction_003E))
			{
				throw new OutOfMemoryException();
			}
			Queue<ParseQueueData> queue = new Queue<ParseQueueData>();
			queue.Enqueue(new ParseQueueData((CDbRestriction*)(*(ulong*)(&xPtr_003CCDbRestriction_003E)), pConstraint));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out tagDBID tagDBID);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ushort num4);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num5);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CStorageVariant cStorageVariant);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CStorageVariant cStorageVariant2);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out tagDBID tagDBID2);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ushort num6);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num7);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbRestriction_003E xPtr_003CCDbRestriction_003E2);
			while (true)
			{
				long num11;
				if (queue.Count > 0)
				{
					ParseQueueData parseQueueData = queue.Dequeue();
					Type type = ((object)parseQueueData.Node).GetType();
					DBCOMMANDOPENUM num;
					if (type.IsSubclassOf(typeof(ConstraintCollection)))
					{
						ConstraintCollection val = (ConstraintCollection)parseQueueData.Node;
						CDbBooleanNodeRestriction* ptr3 = (CDbBooleanNodeRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
						CDbBooleanNodeRestriction* ptr4;
						try
						{
							if (ptr3 != null)
							{
								DBCOMMANDOPENUM dBCOMMANDOPENUM;
								num = (dBCOMMANDOPENUM = (type.Equals(typeof(AndConstraintCollection)) ? ((DBCOMMANDOPENUM)116) : ((DBCOMMANDOPENUM)117)));
								global::_003CModule_003E.CDbRestriction_002E_007Bctor_007D((CDbRestriction*)ptr3, (ushort)dBCOMMANDOPENUM);
								try
								{
									*(short*)((ulong)(nint)ptr3 + 2uL) = 3;
									System.Runtime.CompilerServices.Unsafe.WriteUnaligned((void*)((long)(nint)ptr3 + 24L), 0);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbNodeRestriction*, void>)(&global::_003CModule_003E.CDbNodeRestriction_002E_007Bdtor_007D), ptr3);
									throw;
								}
								ptr4 = ptr3;
							}
							else
							{
								ptr4 = null;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr3);
							throw;
						}
						if (ptr4 == null)
						{
							throw new OutOfMemoryException();
						}
						global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)parseQueueData.Parent, (CDbCmdTreeNode*)ptr4);
						int num2 = 0;
						if (0 < val.Count)
						{
							do
							{
								queue.Enqueue(new ParseQueueData((CDbRestriction*)ptr4, val[num2]));
								num2++;
							}
							while (num2 < val.Count);
						}
						continue;
					}
					if (type.Equals(typeof(NotConstraint)))
					{
						NotConstraint val2 = (NotConstraint)parseQueueData.Node;
						CDbNotRestriction* ptr5 = (CDbNotRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
						CDbNotRestriction* ptr6;
						try
						{
							if (ptr5 != null)
							{
								global::_003CModule_003E.CDbCmdTreeNode_002E_007Bctor_007D((CDbCmdTreeNode*)ptr5, 120, 0);
								try
								{
									*(short*)((ulong)(nint)ptr5 + 2uL) = 3;
									System.Runtime.CompilerServices.Unsafe.WriteUnaligned((void*)((long)(nint)ptr5 + 24L), 0);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbRestriction*, void>)(&global::_003CModule_003E.CDbRestriction_002E_007Bdtor_007D), ptr5);
									throw;
								}
								ptr6 = ptr5;
							}
							else
							{
								ptr6 = null;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr5);
							throw;
						}
						if (ptr6 == null)
						{
							throw new OutOfMemoryException();
						}
						global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)parseQueueData.Parent, (CDbCmdTreeNode*)ptr6);
						queue.Enqueue(new ParseQueueData((CDbRestriction*)ptr6, val2.Child));
						continue;
					}
					byte num10;
					if (type.Equals(typeof(ContainsConstraint)))
					{
						ContainsConstraint val3 = (ContainsConstraint)parseQueueData.Node;
						int num3 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EGetSchemaInfo(val3.Property, &tagDBID, &num4, &num5, pColMapper, pAppSchema);
						ref byte reference = ref *(byte*)val3.Value;
						if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
						{
							reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
						}
						while (true)
						{
							fixed (char* ptr7 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
							{
								if ((int)val3.Behavior == 4096)
								{
									if (num3 == 0 || (ushort)(num4 & 0x82) == 0 || (num5 & 0x200) == 0)
									{
										throw new InvalidPropertyException(val3.Property);
									}
									*(short*)(&cStorageVariant) = 0;
									try
									{
										*(short*)(&cStorageVariant) = 0;
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
										throw;
									}
									try
									{
										global::_003CModule_003E.CStorageVariant_002ESetLPWSTR(&cStorageVariant, ptr7);
										CDbPropertyRestriction* ptr8 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
										CDbPropertyRestriction* ptr9;
										try
										{
											ptr9 = ((ptr8 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr8, 109, &tagDBID, &cStorageVariant));
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr8);
											throw;
										}
										if (ptr9 == null)
										{
											throw new OutOfMemoryException();
										}
										global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)parseQueueData.Parent, (CDbCmdTreeNode*)ptr9);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStorageVariant*, void>)(&global::_003CModule_003E.CStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
										throw;
									}
									try
									{
										global::_003CModule_003E.CAllocStorageVariant_002EResetType((CAllocStorageVariant*)(&cStorageVariant), (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
										throw;
									}
									global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D((CAllocStorageVariant*)(&cStorageVariant));
								}
								else
								{
									if (num3 == 0 || (ushort)(num4 & 0x82) == 0 || (num5 & 0x100) == 0)
									{
										throw new InvalidPropertyException(val3.Property);
									}
									CDbContentRestriction* ptr10 = (CDbContentRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
									CDbContentRestriction* ptr11;
									try
									{
										ptr11 = ((ptr10 == null) ? null : global::_003CModule_003E.CDbContentRestriction_002E_007Bctor_007D(ptr10, ptr7, &tagDBID, (uint)(int)val3.Behavior, (uint)((QueryProperties)KeywordQueryProperties).Culture.LCID));
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr10);
										throw;
									}
									if (ptr11 == null)
									{
										throw new OutOfMemoryException();
									}
									global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)parseQueueData.Parent, (CDbCmdTreeNode*)ptr11);
								}
								while (true)
								{
									if (queue.Count > 0)
									{
										parseQueueData = queue.Dequeue();
										type = ((object)parseQueueData.Node).GetType();
										if (type.IsSubclassOf(typeof(ConstraintCollection)))
										{
											ConstraintCollection val = (ConstraintCollection)parseQueueData.Node;
											CDbBooleanNodeRestriction* ptr3 = (CDbBooleanNodeRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
											CDbBooleanNodeRestriction* ptr4;
											try
											{
												if (ptr3 != null)
												{
													DBCOMMANDOPENUM dBCOMMANDOPENUM;
													num = (dBCOMMANDOPENUM = (type.Equals(typeof(AndConstraintCollection)) ? ((DBCOMMANDOPENUM)116) : ((DBCOMMANDOPENUM)117)));
													global::_003CModule_003E.CDbRestriction_002E_007Bctor_007D((CDbRestriction*)ptr3, (ushort)dBCOMMANDOPENUM);
													try
													{
														*(short*)((ulong)(nint)ptr3 + 2uL) = 3;
														System.Runtime.CompilerServices.Unsafe.WriteUnaligned((void*)((long)(nint)ptr3 + 24L), 0);
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbNodeRestriction*, void>)(&global::_003CModule_003E.CDbNodeRestriction_002E_007Bdtor_007D), ptr3);
														throw;
													}
													ptr4 = ptr3;
												}
												else
												{
													ptr4 = null;
												}
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr3);
												throw;
											}
											if (ptr4 == null)
											{
												throw new OutOfMemoryException();
											}
											global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)parseQueueData.Parent, (CDbCmdTreeNode*)ptr4);
											int num2 = 0;
											if (0 < val.Count)
											{
												do
												{
													queue.Enqueue(new ParseQueueData((CDbRestriction*)ptr4, val[num2]));
													num2++;
												}
												while (num2 < val.Count);
											}
											continue;
										}
										if (type.Equals(typeof(NotConstraint)))
										{
											NotConstraint val2 = (NotConstraint)parseQueueData.Node;
											CDbNotRestriction* ptr5 = (CDbNotRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
											CDbNotRestriction* ptr6;
											try
											{
												if (ptr5 != null)
												{
													global::_003CModule_003E.CDbCmdTreeNode_002E_007Bctor_007D((CDbCmdTreeNode*)ptr5, 120, 0);
													try
													{
														*(short*)((ulong)(nint)ptr5 + 2uL) = 3;
														System.Runtime.CompilerServices.Unsafe.WriteUnaligned((void*)((long)(nint)ptr5 + 24L), 0);
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbRestriction*, void>)(&global::_003CModule_003E.CDbRestriction_002E_007Bdtor_007D), ptr5);
														throw;
													}
													ptr6 = ptr5;
												}
												else
												{
													ptr6 = null;
												}
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr5);
												throw;
											}
											if (ptr6 == null)
											{
												throw new OutOfMemoryException();
											}
											global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)parseQueueData.Parent, (CDbCmdTreeNode*)ptr6);
											queue.Enqueue(new ParseQueueData((CDbRestriction*)ptr6, val2.Child));
											continue;
										}
										if (type.Equals(typeof(ContainsConstraint)))
										{
											val3 = (ContainsConstraint)parseQueueData.Node;
											num3 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EGetSchemaInfo(val3.Property, &tagDBID, &num4, &num5, pColMapper, pAppSchema);
											reference = ref *(byte*)val3.Value;
											if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
											{
												reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
											}
											break;
										}
										if (type.IsSubclassOf(typeof(ValueConstraint)))
										{
											ValueConstraint val4 = (ValueConstraint)parseQueueData.Node;
											*(short*)(&cStorageVariant2) = 0;
											try
											{
												*(short*)(&cStorageVariant2) = 0;
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
												throw;
											}
											try
											{
												if (global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EGetSchemaInfo(val4.Property, &tagDBID2, &num6, &num7, pColMapper, pAppSchema) != 0 && ((num7 & 0x600) != 0 || System.Runtime.CompilerServices.Unsafe.As<tagDBID, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tagDBID2, 24)) == 2147418080))
												{
													num6 &= 0xAFFF;
													ushort num8 = 0;
													*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
													try
													{
														try
														{
															switch (num6)
															{
															default:
																throw new InvalidPropertyException(val4.Property);
															case 130:
																fixed (char* pwsz = &global::_003CModule_003E.PtrToStringChars(Convert.ToString(val4.Value, CultureInfo.InvariantCulture)))
																{
																	global::_003CModule_003E.CStorageVariant_002ESetLPWSTR(&cStorageVariant2, pwsz);
																	CDbPropertyRestriction* ptr20 = (CDbPropertyRestriction*)global::_003CModule_003E.CDbCmdTreeNode_002Enew(40uL);
																	CDbPropertyRestriction* ptr21;
																	try
																	{
																		ptr21 = ((ptr20 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr20, (ushort)val4.Op, &tagDBID2, &cStorageVariant2));
																		CDbPropertyRestriction* ptr22 = ptr21;
																	}
																	catch
																	{
																		//try-fault
																		global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr20);
																		throw;
																	}
																	*(long*)(&xPtr_003CCDbRestriction_003E2) = (nint)ptr21;
																	if (0L == (nint)ptr21)
																	{
																		throw new OutOfMemoryException();
																	}
																}
																break;
															case 64:
															{
																CDbRestriction* ptr23 = CreateRestriction_FILETIME(&tagDBID2, (ushort)val4.Op, 0, val4.Value);
																*(long*)(&xPtr_003CCDbRestriction_003E2) = (nint)ptr23;
																break;
															}
															case 20:
																if (string.Compare(val4.Property, "detectedlanguage", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
																{
																	CDbRestriction* ptr15 = CreateRestriction_I8Language(&tagDBID2, (ushort)val4.Op, 0, val4.Value.ToString());
																	*(long*)(&xPtr_003CCDbRestriction_003E2) = (nint)ptr15;
																}
																else
																{
																	CDbRestriction* ptr16 = CreateRestriction_I8(&tagDBID2, (ushort)val4.Op, 0, val4.Value);
																	*(long*)(&xPtr_003CCDbRestriction_003E2) = (nint)ptr16;
																}
																break;
															case 11:
															{
																int num9 = -1;
																try
																{
																	num9 = Convert.ToInt32(val4.Value, base.ParsingCulture);
																}
																catch (FormatException ex2)
																{
																	num9 = -1;
																}
																bool flag;
																if (num9 == 1)
																{
																	flag = true;
																}
																else
																{
																	bool flag2 = num9 != 0 && Convert.ToBoolean(val4.Value, base.ParsingCulture);
																	flag = flag2;
																}
																bool flag3 = flag;
																global::_003CModule_003E.CAllocStorageVariant_002EResetType((CAllocStorageVariant*)(&cStorageVariant2), (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
																*(short*)(&cStorageVariant2) = 11;
																System.Runtime.CompilerServices.Unsafe.As<CStorageVariant, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref cStorageVariant2, 8)) = (flag ? ((short)1) : ((short)0));
																CDbPropertyRestriction* ptr17 = (CDbPropertyRestriction*)global::_003CModule_003E.CDbCmdTreeNode_002Enew(40uL);
																CDbPropertyRestriction* ptr18;
																try
																{
																	ptr18 = ((ptr17 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr17, (ushort)((ushort)val4.Op + num8), &tagDBID2, &cStorageVariant2));
																	CDbPropertyRestriction* ptr19 = ptr18;
																}
																catch
																{
																	//try-fault
																	global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr17);
																	throw;
																}
																*(long*)(&xPtr_003CCDbRestriction_003E2) = (nint)ptr18;
																if (0L == (nint)ptr18)
																{
																	throw new OutOfMemoryException();
																}
																break;
															}
															case 5:
															{
																double d = Convert.ToDouble(val4.Value, base.ParsingCulture);
																global::_003CModule_003E.CStorageVariant_002ESetR8(&cStorageVariant2, d);
																CDbPropertyRestriction* ptr12 = (CDbPropertyRestriction*)global::_003CModule_003E.CDbCmdTreeNode_002Enew(40uL);
																CDbPropertyRestriction* ptr13;
																try
																{
																	ptr13 = ((ptr12 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr12, (ushort)val4.Op, &tagDBID2, &cStorageVariant2));
																	CDbPropertyRestriction* ptr14 = ptr13;
																}
																catch
																{
																	//try-fault
																	global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr12);
																	throw;
																}
																*(long*)(&xPtr_003CCDbRestriction_003E2) = (nint)ptr13;
																if (0L == (nint)ptr13)
																{
																	throw new OutOfMemoryException();
																}
																break;
															}
															}
														}
														catch (OutOfMemoryException ex3)
														{
															throw;
														}
														catch (Exception ex4)
														{
															ex = ex4;
															throw new InvalidPropertyException(val4.Property, ex);
														}
														catch (object obj)
														{
															throw new InvalidPropertyException(val4.Property);
														}
														byte condition;
														num10 = (condition = (byte)((0 != *(long*)(&xPtr_003CCDbRestriction_003E2)) ? 1 : 0));
														ULS.AssertTag(1651651124u, ULSCat.msoulscat_SEARCH_Query, condition != 0);
														CDbRestriction* ptr24 = (CDbRestriction*)(*(ulong*)(&xPtr_003CCDbRestriction_003E2));
														global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)parseQueueData.Parent, (CDbCmdTreeNode*)ptr24);
														*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbRestriction_003E2);
														throw;
													}
													global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbRestriction_003E2);
													goto IL_072b;
												}
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStorageVariant*, void>)(&global::_003CModule_003E.CStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
												throw;
											}
											try
											{
												throw new InvalidPropertyException(val4.Property);
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStorageVariant*, void>)(&global::_003CModule_003E.CStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
												throw;
											}
										}
										throw new QueryMalformedException("Query contained unknown constraint type.");
									}
									num11 = *(long*)(&xPtr_003CCDbRestriction_003E) + 8;
									result = (CDbCmdTreeNode*)System.Runtime.CompilerServices.Unsafe.ReadUnaligned<ulong>((void*)num11);
									System.Runtime.CompilerServices.Unsafe.WriteUnaligned((void*)num11, 0L);
									goto end_IL_026f;
									IL_072b:
									try
									{
										global::_003CModule_003E.CAllocStorageVariant_002EResetType((CAllocStorageVariant*)(&cStorageVariant2), (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
										throw;
									}
									global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D((CAllocStorageVariant*)(&cStorageVariant2));
								}
								continue;
								end_IL_026f:;
							}
							break;
						}
						break;
					}
					if (type.IsSubclassOf(typeof(ValueConstraint)))
					{
						ValueConstraint val4 = (ValueConstraint)parseQueueData.Node;
						*(short*)(&cStorageVariant2) = 0;
						try
						{
							*(short*)(&cStorageVariant2) = 0;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
							throw;
						}
						try
						{
							if (global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EGetSchemaInfo(val4.Property, &tagDBID2, &num6, &num7, pColMapper, pAppSchema) != 0 && ((num7 & 0x600) != 0 || System.Runtime.CompilerServices.Unsafe.As<tagDBID, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tagDBID2, 24)) == 2147418080))
							{
								num6 &= 0xAFFF;
								ushort num8 = 0;
								*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
								try
								{
									try
									{
										switch (num6)
										{
										default:
											throw new InvalidPropertyException(val4.Property);
										case 130:
											fixed (char* pwsz = &global::_003CModule_003E.PtrToStringChars(Convert.ToString(val4.Value, CultureInfo.InvariantCulture)))
											{
												global::_003CModule_003E.CStorageVariant_002ESetLPWSTR(&cStorageVariant2, pwsz);
												CDbPropertyRestriction* ptr20 = (CDbPropertyRestriction*)global::_003CModule_003E.CDbCmdTreeNode_002Enew(40uL);
												CDbPropertyRestriction* ptr21;
												try
												{
													ptr21 = ((ptr20 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr20, (ushort)val4.Op, &tagDBID2, &cStorageVariant2));
													CDbPropertyRestriction* ptr22 = ptr21;
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr20);
													throw;
												}
												*(long*)(&xPtr_003CCDbRestriction_003E2) = (nint)ptr21;
												if (0L == (nint)ptr21)
												{
													throw new OutOfMemoryException();
												}
											}
											break;
										case 64:
										{
											CDbRestriction* ptr23 = CreateRestriction_FILETIME(&tagDBID2, (ushort)val4.Op, 0, val4.Value);
											*(long*)(&xPtr_003CCDbRestriction_003E2) = (nint)ptr23;
											break;
										}
										case 20:
											if (string.Compare(val4.Property, "detectedlanguage", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
											{
												CDbRestriction* ptr15 = CreateRestriction_I8Language(&tagDBID2, (ushort)val4.Op, 0, val4.Value.ToString());
												*(long*)(&xPtr_003CCDbRestriction_003E2) = (nint)ptr15;
											}
											else
											{
												CDbRestriction* ptr16 = CreateRestriction_I8(&tagDBID2, (ushort)val4.Op, 0, val4.Value);
												*(long*)(&xPtr_003CCDbRestriction_003E2) = (nint)ptr16;
											}
											break;
										case 11:
										{
											int num9 = -1;
											try
											{
												num9 = Convert.ToInt32(val4.Value, base.ParsingCulture);
											}
											catch (FormatException ex2)
											{
												num9 = -1;
											}
											bool flag;
											if (num9 == 1)
											{
												flag = true;
											}
											else
											{
												bool flag2 = num9 != 0 && Convert.ToBoolean(val4.Value, base.ParsingCulture);
												flag = flag2;
											}
											bool flag3 = flag;
											global::_003CModule_003E.CAllocStorageVariant_002EResetType((CAllocStorageVariant*)(&cStorageVariant2), (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
											*(short*)(&cStorageVariant2) = 11;
											System.Runtime.CompilerServices.Unsafe.As<CStorageVariant, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref cStorageVariant2, 8)) = (flag ? ((short)1) : ((short)0));
											CDbPropertyRestriction* ptr17 = (CDbPropertyRestriction*)global::_003CModule_003E.CDbCmdTreeNode_002Enew(40uL);
											CDbPropertyRestriction* ptr18;
											try
											{
												ptr18 = ((ptr17 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr17, (ushort)((ushort)val4.Op + num8), &tagDBID2, &cStorageVariant2));
												CDbPropertyRestriction* ptr19 = ptr18;
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr17);
												throw;
											}
											*(long*)(&xPtr_003CCDbRestriction_003E2) = (nint)ptr18;
											if (0L == (nint)ptr18)
											{
												throw new OutOfMemoryException();
											}
											break;
										}
										case 5:
										{
											double d = Convert.ToDouble(val4.Value, base.ParsingCulture);
											global::_003CModule_003E.CStorageVariant_002ESetR8(&cStorageVariant2, d);
											CDbPropertyRestriction* ptr12 = (CDbPropertyRestriction*)global::_003CModule_003E.CDbCmdTreeNode_002Enew(40uL);
											CDbPropertyRestriction* ptr13;
											try
											{
												ptr13 = ((ptr12 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr12, (ushort)val4.Op, &tagDBID2, &cStorageVariant2));
												CDbPropertyRestriction* ptr14 = ptr13;
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr12);
												throw;
											}
											*(long*)(&xPtr_003CCDbRestriction_003E2) = (nint)ptr13;
											if (0L == (nint)ptr13)
											{
												throw new OutOfMemoryException();
											}
											break;
										}
										}
									}
									catch (OutOfMemoryException ex3)
									{
										throw;
									}
									catch (Exception ex4)
									{
										ex = ex4;
										throw new InvalidPropertyException(val4.Property, ex);
									}
									catch (object obj)
									{
										throw new InvalidPropertyException(val4.Property);
									}
									byte condition;
									num10 = (condition = (byte)((0 != *(long*)(&xPtr_003CCDbRestriction_003E2)) ? 1 : 0));
									ULS.AssertTag(1651651124u, ULSCat.msoulscat_SEARCH_Query, condition != 0);
									CDbRestriction* ptr24 = (CDbRestriction*)(*(ulong*)(&xPtr_003CCDbRestriction_003E2));
									global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)parseQueueData.Parent, (CDbCmdTreeNode*)ptr24);
									*(long*)(&xPtr_003CCDbRestriction_003E2) = 0L;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbRestriction_003E2);
									throw;
								}
								global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbRestriction_003E2);
								goto IL_072b_2;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStorageVariant*, void>)(&global::_003CModule_003E.CStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
							throw;
						}
						try
						{
							throw new InvalidPropertyException(val4.Property);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStorageVariant*, void>)(&global::_003CModule_003E.CStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
							throw;
						}
					}
					throw new QueryMalformedException("Query contained unknown constraint type.");
				}
				num11 = *(long*)(&xPtr_003CCDbRestriction_003E) + 8;
				result = (CDbCmdTreeNode*)System.Runtime.CompilerServices.Unsafe.ReadUnaligned<ulong>((void*)num11);
				System.Runtime.CompilerServices.Unsafe.WriteUnaligned((void*)num11, 0L);
				break;
				IL_072b_2:
				try
				{
					global::_003CModule_003E.CAllocStorageVariant_002EResetType((CAllocStorageVariant*)(&cStorageVariant2), (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
					throw;
				}
				global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D((CAllocStorageVariant*)(&cStorageVariant2));
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbRestriction_003E);
			throw;
		}
		global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbRestriction_003E);
		return (CDbRestriction*)result;
	}

	private unsafe CDbRestriction* CreateRestriction_FILETIME(tagDBID* dbid, ushort op, ushort cVectorOffset, object value)
	{
		//Discarded unreachable code: IL_052e
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_03a1: Expected I, but got I8
		//IL_03b5: Expected I8, but got I
		//IL_0340: Expected I, but got I8
		//IL_0355: Expected I8, but got I
		//IL_02f7: Expected I, but got I8
		//IL_030c: Expected I8, but got I
		//IL_02ae: Expected I, but got I8
		//IL_04a7: Expected I, but got I8
		//IL_02c3: Expected I8, but got I
		//IL_0265: Expected I, but got I8
		//IL_0155: Expected I, but got I8
		//IL_03eb: Expected I, but got I8
		//IL_027a: Expected I8, but got I
		//IL_0169: Expected I8, but got I
		//IL_0400: Expected I8, but got I
		//IL_0416: Expected I, but got I8
		//IL_043e: Expected I, but got I8
		//IL_019f: Expected I, but got I8
		//IL_0452: Expected I8, but got I
		//IL_01b4: Expected I8, but got I
		//IL_0466: Expected I, but got I8
		//IL_01ca: Expected I, but got I8
		//IL_01f4: Expected I, but got I8
		//IL_0209: Expected I8, but got I
		//IL_021f: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbRestriction_003E xPtr_003CCDbRestriction_003E);
		*(long*)(&xPtr_003CCDbRestriction_003E) = 0L;
		CDbRestriction* result;
		try
		{
			DatePeriod val = new DatePeriod(value, base.ParsingCulture, KeywordQueryProperties);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CStorageVariant cStorageVariant);
			*(short*)(&cStorageVariant) = 0;
			try
			{
				*(short*)(&cStorageVariant) = 0;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
				throw;
			}
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out CStorageVariant cStorageVariant2);
				*(short*)(&cStorageVariant2) = 0;
				try
				{
					*(short*)(&cStorageVariant2) = 0;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
					throw;
				}
				try
				{
					long num = val.UtcMin.ToFileTimeUtc();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out global::_FILETIME fILETIME);
					System.Runtime.CompilerServices.Unsafe.As<global::_FILETIME, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref fILETIME, 4)) = (int)(num >> 32);
					*(int*)(&fILETIME) = (int)num;
					if (cVectorOffset != 0)
					{
						global::_003CModule_003E.CStorageVariant_002ESetFILETIME(&cStorageVariant, fILETIME, 0u);
					}
					else
					{
						global::_FILETIME ft = fILETIME;
						global::_003CModule_003E.CAllocStorageVariant_002ESetFILETIME((CAllocStorageVariant*)(&cStorageVariant), ft, (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
					}
					long num2 = val.UtcMax.ToFileTimeUtc();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out global::_FILETIME fILETIME2);
					System.Runtime.CompilerServices.Unsafe.As<global::_FILETIME, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref fILETIME2, 4)) = (int)(num2 >> 32);
					*(int*)(&fILETIME2) = (int)num2;
					if (cVectorOffset != 0)
					{
						global::_003CModule_003E.CStorageVariant_002ESetFILETIME(&cStorageVariant2, fILETIME2, 0u);
					}
					else
					{
						global::_FILETIME ft2 = fILETIME2;
						global::_003CModule_003E.CAllocStorageVariant_002ESetFILETIME((CAllocStorageVariant*)(&cStorageVariant2), ft2, (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
					}
					if (op != 69)
					{
						if (op != 70)
						{
							if (op != 71)
							{
								if (op != 72)
								{
									if (op != 73)
									{
										byte condition = ((op == 68) ? ((byte)1) : ((byte)0));
										ULS.AssertTag(1651651120u, ULSCat.msoulscat_SEARCH_Query, condition != 0);
										CDbBooleanNodeRestriction* ptr = (CDbBooleanNodeRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
										CDbBooleanNodeRestriction* ptr2;
										try
										{
											if (ptr != null)
											{
												global::_003CModule_003E.CDbRestriction_002E_007Bctor_007D((CDbRestriction*)ptr, 116);
												try
												{
													*(short*)((ulong)(nint)ptr + 2uL) = 3;
													System.Runtime.CompilerServices.Unsafe.WriteUnaligned((void*)((long)(nint)ptr + 24L), 0);
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbNodeRestriction*, void>)(&global::_003CModule_003E.CDbNodeRestriction_002E_007Bdtor_007D), ptr);
													throw;
												}
												ptr2 = ptr;
											}
											else
											{
												ptr2 = null;
											}
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr);
											throw;
										}
										*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr2;
										if (0L == (nint)ptr2)
										{
											throw new OutOfMemoryException();
										}
										System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbPropertyRestriction_003E xPtr_003CCDbPropertyRestriction_003E);
										*(long*)(&xPtr_003CCDbPropertyRestriction_003E) = 0L;
										try
										{
											CDbPropertyRestriction* ptr3 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
											CDbPropertyRestriction* ptr4;
											try
											{
												ptr4 = ((ptr3 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr3, (ushort)(cVectorOffset + 73), dbid, &cStorageVariant));
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr3);
												throw;
											}
											*(long*)(&xPtr_003CCDbPropertyRestriction_003E) = (nint)ptr4;
											if (0L == (nint)ptr4)
											{
												throw new OutOfMemoryException();
											}
											global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E)), (CDbCmdTreeNode*)ptr4);
											*(long*)(&xPtr_003CCDbPropertyRestriction_003E) = 0L;
											CDbPropertyRestriction* ptr5 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
											CDbPropertyRestriction* ptr6;
											try
											{
												ptr6 = ((ptr5 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr5, (ushort)(cVectorOffset + 70), dbid, &cStorageVariant2));
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr5);
												throw;
											}
											*(long*)(&xPtr_003CCDbPropertyRestriction_003E) = (nint)ptr6;
											if (0L == (nint)ptr6)
											{
												throw new OutOfMemoryException();
											}
											global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E)), (CDbCmdTreeNode*)ptr6);
											*(long*)(&xPtr_003CCDbPropertyRestriction_003E) = 0L;
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbPropertyRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbPropertyRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbPropertyRestriction_003E);
											throw;
										}
										global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbPropertyRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbPropertyRestriction_003E);
										goto IL_0482;
									}
									CDbPropertyRestriction* ptr7 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
									CDbPropertyRestriction* ptr8;
									try
									{
										ptr8 = ((ptr7 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr7, (ushort)(cVectorOffset + 73), dbid, &cStorageVariant));
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr7);
										throw;
									}
									*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr8;
									if (0L == (nint)ptr8)
									{
										throw new OutOfMemoryException();
									}
								}
								else
								{
									CDbPropertyRestriction* ptr9 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
									CDbPropertyRestriction* ptr10;
									try
									{
										ptr10 = ((ptr9 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr9, (ushort)(cVectorOffset + 73), dbid, &cStorageVariant2));
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr9);
										throw;
									}
									*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr10;
									if (0L == (nint)ptr10)
									{
										throw new OutOfMemoryException();
									}
								}
							}
							else
							{
								CDbPropertyRestriction* ptr11 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
								CDbPropertyRestriction* ptr12;
								try
								{
									ptr12 = ((ptr11 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr11, (ushort)(cVectorOffset + 70), dbid, &cStorageVariant2));
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr11);
									throw;
								}
								*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr12;
								if (0L == (nint)ptr12)
								{
									throw new OutOfMemoryException();
								}
							}
						}
						else
						{
							CDbPropertyRestriction* ptr13 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
							CDbPropertyRestriction* ptr14;
							try
							{
								ptr14 = ((ptr13 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr13, (ushort)(cVectorOffset + 70), dbid, &cStorageVariant));
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr13);
								throw;
							}
							*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr14;
							if (0L == (nint)ptr14)
							{
								throw new OutOfMemoryException();
							}
						}
						goto IL_0489;
					}
					CDbBooleanNodeRestriction* ptr15 = (CDbBooleanNodeRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
					CDbBooleanNodeRestriction* ptr16;
					try
					{
						if (ptr15 != null)
						{
							global::_003CModule_003E.CDbRestriction_002E_007Bctor_007D((CDbRestriction*)ptr15, 117);
							try
							{
								*(short*)((ulong)(nint)ptr15 + 2uL) = 3;
								System.Runtime.CompilerServices.Unsafe.WriteUnaligned((void*)((long)(nint)ptr15 + 24L), 0);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbNodeRestriction*, void>)(&global::_003CModule_003E.CDbNodeRestriction_002E_007Bdtor_007D), ptr15);
								throw;
							}
							ptr16 = ptr15;
						}
						else
						{
							ptr16 = null;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr15);
						throw;
					}
					*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr16;
					if (0L == (nint)ptr16)
					{
						throw new OutOfMemoryException();
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbPropertyRestriction_003E xPtr_003CCDbPropertyRestriction_003E2);
					*(long*)(&xPtr_003CCDbPropertyRestriction_003E2) = 0L;
					try
					{
						CDbPropertyRestriction* ptr17 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
						CDbPropertyRestriction* ptr18;
						try
						{
							ptr18 = ((ptr17 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr17, (ushort)(cVectorOffset + 70), dbid, &cStorageVariant));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr17);
							throw;
						}
						*(long*)(&xPtr_003CCDbPropertyRestriction_003E2) = (nint)ptr18;
						if (0L == (nint)ptr18)
						{
							throw new OutOfMemoryException();
						}
						global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E)), (CDbCmdTreeNode*)ptr18);
						*(long*)(&xPtr_003CCDbPropertyRestriction_003E2) = 0L;
						CDbPropertyRestriction* ptr19 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
						CDbPropertyRestriction* ptr20;
						try
						{
							ptr20 = ((ptr19 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr19, (ushort)(cVectorOffset + 73), dbid, &cStorageVariant2));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr19);
							throw;
						}
						*(long*)(&xPtr_003CCDbPropertyRestriction_003E2) = (nint)ptr20;
						if (0L == (nint)ptr20)
						{
							throw new OutOfMemoryException();
						}
						global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E)), (CDbCmdTreeNode*)ptr20);
						*(long*)(&xPtr_003CCDbPropertyRestriction_003E2) = 0L;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbPropertyRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbPropertyRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbPropertyRestriction_003E2);
						throw;
					}
					global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbPropertyRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbPropertyRestriction_003E2);
					goto IL_0482;
					IL_0491:
					byte condition2;
					ULS.AssertTag(1651651121u, ULSCat.msoulscat_SEARCH_Query, condition2 != 0);
					result = (CDbRestriction*)(*(ulong*)(&xPtr_003CCDbRestriction_003E));
					*(long*)(&xPtr_003CCDbRestriction_003E) = 0L;
					goto end_IL_004c;
					IL_0482:
					if (0 != *(long*)(&xPtr_003CCDbRestriction_003E))
					{
						goto IL_0489;
					}
					condition2 = 0;
					goto IL_0491;
					IL_0489:
					condition2 = 1;
					goto IL_0491;
					end_IL_004c:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStorageVariant*, void>)(&global::_003CModule_003E.CStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
					throw;
				}
				try
				{
					global::_003CModule_003E.CAllocStorageVariant_002EResetType((CAllocStorageVariant*)(&cStorageVariant2), (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
					throw;
				}
				global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D((CAllocStorageVariant*)(&cStorageVariant2));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStorageVariant*, void>)(&global::_003CModule_003E.CStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
				throw;
			}
			try
			{
				global::_003CModule_003E.CAllocStorageVariant_002EResetType((CAllocStorageVariant*)(&cStorageVariant), (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
				throw;
			}
			global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D((CAllocStorageVariant*)(&cStorageVariant));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbRestriction_003E);
			throw;
		}
		global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbRestriction_003E);
		return result;
	}

	private unsafe CDbRestriction* CreateRestriction_I8(tagDBID* dbid, ushort op, ushort cVectorOffset, object value)
	{
		//Discarded unreachable code: IL_060d
		//IL_0480: Expected I, but got I8
		//IL_041f: Expected I, but got I8
		//IL_03ce: Expected I, but got I8
		//IL_0494: Expected I8, but got I
		//IL_0434: Expected I8, but got I
		//IL_03e3: Expected I8, but got I
		//IL_0385: Expected I, but got I8
		//IL_039a: Expected I8, but got I
		//IL_033c: Expected I, but got I8
		//IL_0586: Expected I, but got I8
		//IL_0351: Expected I8, but got I
		//IL_02f3: Expected I, but got I8
		//IL_0308: Expected I8, but got I
		//IL_01e3: Expected I, but got I8
		//IL_0182: Expected I, but got I8
		//IL_04ca: Expected I, but got I8
		//IL_01f7: Expected I8, but got I
		//IL_0197: Expected I8, but got I
		//IL_04df: Expected I8, but got I
		//IL_04f5: Expected I, but got I8
		//IL_051d: Expected I, but got I8
		//IL_022d: Expected I, but got I8
		//IL_0531: Expected I8, but got I
		//IL_0242: Expected I8, but got I
		//IL_0545: Expected I, but got I8
		//IL_0258: Expected I, but got I8
		//IL_0282: Expected I, but got I8
		//IL_0297: Expected I8, but got I
		//IL_02ad: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbRestriction_003E xPtr_003CCDbRestriction_003E);
		*(long*)(&xPtr_003CCDbRestriction_003E) = 0L;
		CDbRestriction* result;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _LARGE_INTEGER lARGE_INTEGER);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _LARGE_INTEGER lARGE_INTEGER2);
			if (value.GetType().Equals(typeof(string)))
			{
				string text = (string)value;
				int num = text.IndexOf(s_TwoDots);
				if (num >= 0)
				{
					*(long*)(&lARGE_INTEGER) = Convert.ToInt64(text.Substring(0, num), base.ParsingCulture);
					*(long*)(&lARGE_INTEGER2) = Convert.ToInt64(text.Substring(s_TwoDots.Length + num), base.ParsingCulture);
				}
				else
				{
					*(long*)(&lARGE_INTEGER) = Convert.ToInt64(text, base.ParsingCulture);
					*(long*)(&lARGE_INTEGER2) = *(long*)(&lARGE_INTEGER);
				}
			}
			else
			{
				*(long*)(&lARGE_INTEGER) = Convert.ToInt64(value, base.ParsingCulture);
				*(long*)(&lARGE_INTEGER2) = *(long*)(&lARGE_INTEGER);
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CStorageVariant cStorageVariant);
			*(short*)(&cStorageVariant) = 0;
			try
			{
				*(short*)(&cStorageVariant) = 0;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
				throw;
			}
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out CStorageVariant cStorageVariant2);
				*(short*)(&cStorageVariant2) = 0;
				try
				{
					*(short*)(&cStorageVariant2) = 0;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
					throw;
				}
				try
				{
					if (cVectorOffset != 0)
					{
						global::_003CModule_003E.CStorageVariant_002ESetI8(&cStorageVariant, lARGE_INTEGER, 0u);
						global::_003CModule_003E.CStorageVariant_002ESetI8(&cStorageVariant2, lARGE_INTEGER2, 0u);
					}
					else
					{
						_LARGE_INTEGER li = lARGE_INTEGER;
						global::_003CModule_003E.CAllocStorageVariant_002ESetI8((CAllocStorageVariant*)(&cStorageVariant), li, (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
						_LARGE_INTEGER li2 = lARGE_INTEGER2;
						global::_003CModule_003E.CAllocStorageVariant_002ESetI8((CAllocStorageVariant*)(&cStorageVariant2), li2, (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
					}
					if (op != 69)
					{
						if (op != 70)
						{
							if (op != 71)
							{
								if (op != 72)
								{
									if (op != 73)
									{
										byte condition = ((op == 68) ? ((byte)1) : ((byte)0));
										ULS.AssertTag(1651651122u, ULSCat.msoulscat_SEARCH_Query, condition != 0);
										if (*(long*)(&lARGE_INTEGER) != *(long*)(&lARGE_INTEGER2))
										{
											CDbBooleanNodeRestriction* ptr = (CDbBooleanNodeRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
											CDbBooleanNodeRestriction* ptr2;
											try
											{
												if (ptr != null)
												{
													global::_003CModule_003E.CDbRestriction_002E_007Bctor_007D((CDbRestriction*)ptr, 116);
													try
													{
														*(short*)((ulong)(nint)ptr + 2uL) = 3;
														System.Runtime.CompilerServices.Unsafe.WriteUnaligned((void*)((long)(nint)ptr + 24L), 0);
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbNodeRestriction*, void>)(&global::_003CModule_003E.CDbNodeRestriction_002E_007Bdtor_007D), ptr);
														throw;
													}
													ptr2 = ptr;
												}
												else
												{
													ptr2 = null;
												}
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr);
												throw;
											}
											*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr2;
											if (0L == (nint)ptr2)
											{
												throw new OutOfMemoryException();
											}
											System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbPropertyRestriction_003E xPtr_003CCDbPropertyRestriction_003E);
											*(long*)(&xPtr_003CCDbPropertyRestriction_003E) = 0L;
											try
											{
												CDbPropertyRestriction* ptr3 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
												CDbPropertyRestriction* ptr4;
												try
												{
													ptr4 = ((ptr3 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr3, (ushort)(cVectorOffset + 73), dbid, &cStorageVariant));
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr3);
													throw;
												}
												*(long*)(&xPtr_003CCDbPropertyRestriction_003E) = (nint)ptr4;
												if (0L == (nint)ptr4)
												{
													throw new OutOfMemoryException();
												}
												global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E)), (CDbCmdTreeNode*)ptr4);
												*(long*)(&xPtr_003CCDbPropertyRestriction_003E) = 0L;
												CDbPropertyRestriction* ptr5 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
												CDbPropertyRestriction* ptr6;
												try
												{
													ptr6 = ((ptr5 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr5, (ushort)(cVectorOffset + 71), dbid, &cStorageVariant2));
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr5);
													throw;
												}
												*(long*)(&xPtr_003CCDbPropertyRestriction_003E) = (nint)ptr6;
												if (0L == (nint)ptr6)
												{
													throw new OutOfMemoryException();
												}
												global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E)), (CDbCmdTreeNode*)ptr6);
												*(long*)(&xPtr_003CCDbPropertyRestriction_003E) = 0L;
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbPropertyRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbPropertyRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbPropertyRestriction_003E);
												throw;
											}
											global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbPropertyRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbPropertyRestriction_003E);
											goto IL_0561;
										}
										CDbPropertyRestriction* ptr7 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
										CDbPropertyRestriction* ptr8;
										try
										{
											ptr8 = ((ptr7 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr7, (ushort)(cVectorOffset + 68), dbid, &cStorageVariant));
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr7);
											throw;
										}
										*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr8;
										if (0L == (nint)ptr8)
										{
											throw new OutOfMemoryException();
										}
									}
									else
									{
										CDbPropertyRestriction* ptr9 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
										CDbPropertyRestriction* ptr10;
										try
										{
											ptr10 = ((ptr9 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr9, (ushort)(cVectorOffset + 73), dbid, &cStorageVariant));
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr9);
											throw;
										}
										*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr10;
										if (0L == (nint)ptr10)
										{
											throw new OutOfMemoryException();
										}
									}
								}
								else
								{
									CDbPropertyRestriction* ptr11 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
									CDbPropertyRestriction* ptr12;
									try
									{
										ptr12 = ((ptr11 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr11, (ushort)(cVectorOffset + 72), dbid, &cStorageVariant2));
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr11);
										throw;
									}
									*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr12;
									if (0L == (nint)ptr12)
									{
										throw new OutOfMemoryException();
									}
								}
							}
							else
							{
								CDbPropertyRestriction* ptr13 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
								CDbPropertyRestriction* ptr14;
								try
								{
									ptr14 = ((ptr13 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr13, (ushort)(cVectorOffset + 71), dbid, &cStorageVariant2));
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr13);
									throw;
								}
								*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr14;
								if (0L == (nint)ptr14)
								{
									throw new OutOfMemoryException();
								}
							}
						}
						else
						{
							CDbPropertyRestriction* ptr15 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
							CDbPropertyRestriction* ptr16;
							try
							{
								ptr16 = ((ptr15 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr15, (ushort)(cVectorOffset + 70), dbid, &cStorageVariant));
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr15);
								throw;
							}
							*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr16;
							if (0L == (nint)ptr16)
							{
								throw new OutOfMemoryException();
							}
						}
					}
					else
					{
						if (*(long*)(&lARGE_INTEGER) != *(long*)(&lARGE_INTEGER2))
						{
							CDbBooleanNodeRestriction* ptr17 = (CDbBooleanNodeRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
							CDbBooleanNodeRestriction* ptr18;
							try
							{
								if (ptr17 != null)
								{
									global::_003CModule_003E.CDbRestriction_002E_007Bctor_007D((CDbRestriction*)ptr17, 117);
									try
									{
										*(short*)((ulong)(nint)ptr17 + 2uL) = 3;
										System.Runtime.CompilerServices.Unsafe.WriteUnaligned((void*)((long)(nint)ptr17 + 24L), 0);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CDbNodeRestriction*, void>)(&global::_003CModule_003E.CDbNodeRestriction_002E_007Bdtor_007D), ptr17);
										throw;
									}
									ptr18 = ptr17;
								}
								else
								{
									ptr18 = null;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr17);
								throw;
							}
							*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr18;
							if (0L == (nint)ptr18)
							{
								throw new OutOfMemoryException();
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbPropertyRestriction_003E xPtr_003CCDbPropertyRestriction_003E2);
							*(long*)(&xPtr_003CCDbPropertyRestriction_003E2) = 0L;
							try
							{
								CDbPropertyRestriction* ptr19 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
								CDbPropertyRestriction* ptr20;
								try
								{
									ptr20 = ((ptr19 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr19, (ushort)(cVectorOffset + 70), dbid, &cStorageVariant));
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr19);
									throw;
								}
								*(long*)(&xPtr_003CCDbPropertyRestriction_003E2) = (nint)ptr20;
								if (0L == (nint)ptr20)
								{
									throw new OutOfMemoryException();
								}
								global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E)), (CDbCmdTreeNode*)ptr20);
								*(long*)(&xPtr_003CCDbPropertyRestriction_003E2) = 0L;
								CDbPropertyRestriction* ptr21 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
								CDbPropertyRestriction* ptr22;
								try
								{
									ptr22 = ((ptr21 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr21, (ushort)(cVectorOffset + 72), dbid, &cStorageVariant2));
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr21);
									throw;
								}
								*(long*)(&xPtr_003CCDbPropertyRestriction_003E2) = (nint)ptr22;
								if (0L == (nint)ptr22)
								{
									throw new OutOfMemoryException();
								}
								global::_003CModule_003E.CDbCmdTreeNode_002EAppendChild((CDbCmdTreeNode*)(*(ulong*)(&xPtr_003CCDbRestriction_003E)), (CDbCmdTreeNode*)ptr22);
								*(long*)(&xPtr_003CCDbPropertyRestriction_003E2) = 0L;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbPropertyRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbPropertyRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbPropertyRestriction_003E2);
								throw;
							}
							global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbPropertyRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbPropertyRestriction_003E2);
							goto IL_0561;
						}
						CDbPropertyRestriction* ptr23 = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
						CDbPropertyRestriction* ptr24;
						try
						{
							ptr24 = ((ptr23 == null) ? null : global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr23, (ushort)(cVectorOffset + 69), dbid, &cStorageVariant));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr23);
							throw;
						}
						*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr24;
						if (0L == (nint)ptr24)
						{
							throw new OutOfMemoryException();
						}
					}
					goto IL_0568;
					IL_0568:
					byte condition2 = 1;
					goto IL_0570;
					IL_0561:
					if (0 != *(long*)(&xPtr_003CCDbRestriction_003E))
					{
						goto IL_0568;
					}
					condition2 = 0;
					goto IL_0570;
					IL_0570:
					ULS.AssertTag(1651651123u, ULSCat.msoulscat_SEARCH_Query, condition2 != 0);
					result = (CDbRestriction*)(*(ulong*)(&xPtr_003CCDbRestriction_003E));
					*(long*)(&xPtr_003CCDbRestriction_003E) = 0L;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStorageVariant*, void>)(&global::_003CModule_003E.CStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
					throw;
				}
				try
				{
					global::_003CModule_003E.CAllocStorageVariant_002EResetType((CAllocStorageVariant*)(&cStorageVariant2), (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
					throw;
				}
				global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D((CAllocStorageVariant*)(&cStorageVariant2));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStorageVariant*, void>)(&global::_003CModule_003E.CStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
				throw;
			}
			try
			{
				global::_003CModule_003E.CAllocStorageVariant_002EResetType((CAllocStorageVariant*)(&cStorageVariant), (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
				throw;
			}
			global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D((CAllocStorageVariant*)(&cStorageVariant));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbRestriction_003E);
			throw;
		}
		global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbRestriction_003E);
		return result;
	}

	private unsafe CDbRestriction* CreateRestriction_I8Language(tagDBID* dbid, ushort op, ushort cVectorOffset, object value)
	{
		//Discarded unreachable code: IL_01cd
		//IL_010c: Expected I, but got I8
		//IL_0121: Expected I8, but got I
		//IL_017a: Expected I, but got I8
		uint num = 0u;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003CCDbRestriction_003E xPtr_003CCDbRestriction_003E);
		*(long*)(&xPtr_003CCDbRestriction_003E) = 0L;
		CDbRestriction* result;
		try
		{
			uint num2 = 0u;
			try
			{
				num2 = (uint)Convert.ToInt32(value, base.ParsingCulture);
			}
			catch (FormatException)
			{
				num2 = (uint)new CultureInfo(value.ToString(), useUserOverride: false).LCID;
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _LARGE_INTEGER lARGE_INTEGER);
			if ((ushort)(num2 & 0x3FF) == 4)
			{
				ushort num3 = (ushort)((uint)(ushort)num2 >> 10);
				if (num3 != 1 && num3 != 3 && num3 != 5)
				{
					*(long*)(&lARGE_INTEGER) = 2052L;
				}
				else
				{
					*(long*)(&lARGE_INTEGER) = 1028L;
				}
			}
			else
			{
				*(long*)(&lARGE_INTEGER) = (long)(ushort)num2 & 0x3FFL;
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CStorageVariant cStorageVariant);
			*(short*)(&cStorageVariant) = 0;
			try
			{
				*(short*)(&cStorageVariant) = 0;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
				throw;
			}
			try
			{
				if (cVectorOffset != 0)
				{
					global::_003CModule_003E.CStorageVariant_002ESetI8(&cStorageVariant, lARGE_INTEGER, 0u);
				}
				else
				{
					_LARGE_INTEGER li = lARGE_INTEGER;
					global::_003CModule_003E.CAllocStorageVariant_002ESetI8((CAllocStorageVariant*)(&cStorageVariant), li, (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
				}
				CDbPropertyRestriction* ptr = (CDbPropertyRestriction*)global::_003CModule_003E.CoTaskMemAlloc(40uL);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out CStorageVariant cStorageVariant2);
				CDbPropertyRestriction* ptr2;
				try
				{
					if (ptr != null)
					{
						*(short*)(&cStorageVariant2) = 0;
						try
						{
							*(short*)(&cStorageVariant2) = 20;
							// IL cpblk instruction
							System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref cStorageVariant2, 8), ref lARGE_INTEGER, 8);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
							throw;
						}
						try
						{
							num |= 1;
							ptr2 = global::_003CModule_003E.CDbPropertyRestriction_002E_007Bctor_007D(ptr, (ushort)(op + cVectorOffset), dbid, &cStorageVariant2);
						}
						catch
						{
							//try-fault
							if ((num & 1) != 0)
							{
								num &= 0xFFFFFFFEu;
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStorageVariant*, void>)(&global::_003CModule_003E.CStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
							}
							throw;
						}
					}
					else
					{
						ptr2 = null;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDelDtor((delegate*<void*, void>)(&global::_003CModule_003E.CDbCmdTreeNode_002Edelete), (void*)ptr);
					throw;
				}
				try
				{
					*(long*)(&xPtr_003CCDbRestriction_003E) = (nint)ptr2;
				}
				catch
				{
					//try-fault
					if ((num & 1) != 0)
					{
						num &= 0xFFFFFFFEu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStorageVariant*, void>)(&global::_003CModule_003E.CStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
					}
					throw;
				}
				if ((num & 1) != 0)
				{
					num &= 0xFFFFFFFEu;
					try
					{
						global::_003CModule_003E.CAllocStorageVariant_002EResetType((CAllocStorageVariant*)(&cStorageVariant2), (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant2);
						throw;
					}
					global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D((CAllocStorageVariant*)(&cStorageVariant2));
				}
				if (0 == *(long*)(&xPtr_003CCDbRestriction_003E))
				{
					throw new OutOfMemoryException();
				}
				result = (CDbRestriction*)(*(ulong*)(&xPtr_003CCDbRestriction_003E));
				*(long*)(&xPtr_003CCDbRestriction_003E) = 0L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStorageVariant*, void>)(&global::_003CModule_003E.CStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
				throw;
			}
			try
			{
				global::_003CModule_003E.CAllocStorageVariant_002EResetType((CAllocStorageVariant*)(&cStorageVariant), (PMemoryAllocator*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.CoTaskAllocator));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CAllocStorageVariant*, void>)(&global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D), &cStorageVariant);
				throw;
			}
			global::_003CModule_003E.CAllocStorageVariant_002E_007Bdtor_007D((CAllocStorageVariant*)(&cStorageVariant));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003CCDbRestriction_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D), &xPtr_003CCDbRestriction_003E);
			throw;
		}
		global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003CCDbRestriction_003E_002E_007Bdtor_007D(&xPtr_003CCDbRestriction_003E);
		return result;
	}
}
