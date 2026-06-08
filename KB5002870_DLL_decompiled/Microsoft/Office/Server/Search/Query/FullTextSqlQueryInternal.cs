using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceProcess;
using ATL;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class FullTextSqlQueryInternal : QueryInternal
{
	public FullTextSqlQueryProperties FullTextSqlQueryProperties => (FullTextSqlQueryProperties)base.QueryProperties;

	public unsafe sealed override ResultTableCollection Execute()
	{
		//Discarded unreachable code: IL_03cf
		//IL_002d: Expected I, but got I8
		//IL_002d: Expected I, but got I8
		//IL_002d: Expected I, but got I8
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected I, but got I8
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected I4, but got Unknown
		//IL_0075: Expected I8, but got I
		//IL_0097: Expected I, but got I8
		//IL_0097: Expected I, but got I8
		//IL_0084: Expected I, but got I8
		//IL_00b5: Expected I, but got I8
		//IL_00b5: Expected I, but got I8
		//IL_00c3: Expected I, but got I8
		//IL_00dc: Expected I, but got I8
		//IL_00dc: Expected I, but got I8
		//IL_012f: Expected I, but got I8
		//IL_012f: Expected I, but got I8
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected O, but got Unknown
		//IL_015d: Expected I, but got I8
		//IL_015d: Expected I, but got I8
		//IL_015d: Expected I, but got I8
		//IL_015d: Expected I, but got I8
		//IL_015d: Expected I, but got I8
		//IL_02b7: Expected I, but got I8
		//IL_030f: Expected I, but got I8
		//IL_030f: Expected I, but got I8
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Expected I, but got I8
		//IL_0336: Expected I, but got I8
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Expected I, but got I8
		//IL_035d: Expected I, but got I8
		//IL_037e: Expected I, but got I8
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Expected I, but got I8
		//IL_03a5: Expected I, but got I8
		//IL_03cc: Expected I, but got I8
		//IL_03cc: Expected I, but got I8
		DateTime now = DateTime.Now;
		ThrowIfProductExpired();
		ThrowIfUnSupportedTopologyForMSSExpress();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CICommand_003E cComPtr_003CICommand_003E);
		*(long*)(&cComPtr_003CICommand_003E) = 0L;
		ResultTableCollection val;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIMSSApplicationCacheInterfaces_003E cComPtr_003CIMSSApplicationCacheInterfaces_003E);
			*(long*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E) = 0L;
			try
			{
				_GetInterfaces((ICommand**)(&cComPtr_003CICommand_003E), (IMSSApplicationCacheInterfaces**)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E), null, null, null);
				SPUrlZone urlZone = ((QueryProperties)FullTextSqlQueryProperties).UrlZone;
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
					System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CICommandProperties_003E cComPtr_003CICommandProperties_003E);
					*(long*)(&cComPtr_003CICommandProperties_003E) = 0L;
					try
					{
						Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, global::_GUID*, void**, int>)(*(ulong*)(*(ulong*)(*(ulong*)(&cComPtr_003CICommand_003E)))))((nint)(*(long*)(&cComPtr_003CICommand_003E)), (global::_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.IID_ICommandProperties), (void**)(&cComPtr_003CICommandProperties_003E)));
						SetProperties((ICommandProperties*)(*(ulong*)(&cComPtr_003CICommandProperties_003E)));
						System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CICommandText_003E cComPtr_003CICommandText_003E);
						*(long*)(&cComPtr_003CICommandText_003E) = 0L;
						try
						{
							Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, global::_GUID*, void**, int>)(*(ulong*)(*(ulong*)(*(ulong*)(&cComPtr_003CICommand_003E)))))((nint)(*(long*)(&cComPtr_003CICommand_003E)), (global::_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.IID_ICommandText), (void**)(&cComPtr_003CICommandText_003E)));
							base.PagingCookie.SetQueryText(((QueryProperties)FullTextSqlQueryProperties).QueryText);
							ref byte reference = ref *(byte*)((QueryProperties)FullTextSqlQueryProperties).QueryText;
							if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
							{
								reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
							}
							fixed (char* ptr3 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
							{
								Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, global::_GUID*, char*, int>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CICommandText_003E)) + 56)))((nint)(*(long*)(&cComPtr_003CICommandText_003E)), (global::_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.DBGUID_SQL), ptr3));
								val = new ResultTableCollection();
								System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIMSSMultipleDataReader_003E cComPtr_003CIMSSMultipleDataReader_003E);
								*(long*)(&cComPtr_003CIMSSMultipleDataReader_003E) = 0L;
								try
								{
									int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, global::IUnknown*, global::_GUID*, tagDBPARAMS*, long*, global::IUnknown**, int>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CICommandText_003E)) + 32)))((nint)(*(long*)(&cComPtr_003CICommandText_003E)), null, (global::_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._GUID_a991cc6a_e117_4ef5_8b84_4c02cfba7f57), null, null, (global::IUnknown**)(&cComPtr_003CIMSSMultipleDataReader_003E));
									if (num < 0)
									{
										string errDescription = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002EGetInternalErrorDescription();
										switch (num)
										{
										case -2147217835:
											global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2970), errDescription);
											throw new InvalidPropertyException(string.Empty);
										case -2147217871:
											global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(string.Empty, errDescription);
											throw new System.ServiceProcess.TimeoutException();
										case -2147217913:
										case -2147217908:
										case -2147217900:
											global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2968), errDescription);
											throw new QueryMalformedException();
										case -2147215867:
											global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2963), errDescription);
											throw new AllNoiseQueryException();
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
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CICommandText_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CICommandText_003E_002E_007Bdtor_007D), &cComPtr_003CICommandText_003E);
							throw;
						}
						if (*(long*)(&cComPtr_003CICommandText_003E) != 0L)
						{
							((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CICommandText_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CICommandText_003E)));
						}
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
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CICommand_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CICommand_003E_002E_007Bdtor_007D), &cComPtr_003CICommand_003E);
			throw;
		}
		if (*(long*)(&cComPtr_003CICommand_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CICommand_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CICommand_003E)));
		}
		return val;
	}

	public FullTextSqlQueryInternal(string strApplication)
		: base(strApplication)
	{
	}

	public FullTextSqlQueryInternal(SearchServiceApplication searchApp)
		: base(searchApp)
	{
	}

	public sealed override QueryProperties CreateQueryProperties()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		return (QueryProperties)new FullTextSqlQueryProperties();
	}
}
