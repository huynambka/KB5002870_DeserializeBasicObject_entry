using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Mso;
using Mso.Logging;
using std;

namespace Microsoft.Office.Web.Security;

internal class LoggerRegistration
{
	private static LoggerRegistration Instance = new LoggerRegistration();

	public unsafe static void IncUsage()
	{
		//IL_0030: Expected I, but got I8
		//IL_0051: Expected I, but got I8
		//IL_005c: Expected I, but got I8
		//IL_0063: Expected I8, but got I
		//IL_008f: Expected I, but got I8
		//IL_0099: Expected I, but got I8
		//IL_00c1: Expected I, but got I8
		//IL_00c1: Expected I, but got I8
		Monitor.Enter(Instance);
		try
		{
			global::_003CModule_003E.Microsoft_002EOffice_002EWeb_002ESecurity_002E_003FA0xa582b958_002Es_users++;
			if (global::_003CModule_003E.Microsoft_002EOffice_002EWeb_002ESecurity_002E_003FA0xa582b958_002Es_users != 1)
			{
				return;
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMicrosoft_003A_003AOffice_003A_003AWeb_003A_003ASecurity_003A_003AConvertLogWriter_003E tCntPtr_003CMicrosoft_003A_003AOffice_003A_003AWeb_003A_003ASecurity_003A_003AConvertLogWriter_003E);
			TCntPtr_003CMicrosoft_003A_003AOffice_003A_003AWeb_003A_003ASecurity_003A_003AConvertLogWriter_003E* ptr = global::_003CModule_003E.Mso_002EMake_003Cstruct_0020Microsoft_003A_003AOffice_003A_003AWeb_003A_003ASecurity_003A_003AConvertLogWriter_002Cstruct_0020Microsoft_003A_003AOffice_003A_003AWeb_003A_003ASecurity_003A_003AConvertLogWriter_003E(&tCntPtr_003CMicrosoft_003A_003AOffice_003A_003AWeb_003A_003ASecurity_003A_003AConvertLogWriter_003E);
			TCntPtr_003CMicrosoft_003A_003AOffice_003A_003AWeb_003A_003ASecurity_003A_003AConvertLogWriter_003E* ptr2 = ptr;
			try
			{
				ConvertLogWriter* _003C_Args_0_003E = (ConvertLogWriter*)(*(ulong*)ptr);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out unique_ptr_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_002Cstd_003A_003Adefault_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E_0020_003E obj);
				unique_ptr_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_002Cstd_003A_003Adefault_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E_0020_003E* ptr3 = global::_003CModule_003E.std_002Emake_unique_003Cstruct_0020Mso_003A_003ALogging_003A_003ARegisterLogWriterScope_002Cstruct_0020Microsoft_003A_003AOffice_003A_003AWeb_003A_003ASecurity_003A_003AConvertLogWriter_0020_0026_002C0_003E(&obj, _003C_Args_0_003E);
				unique_ptr_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_002Cstd_003A_003Adefault_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E_0020_003E* ptr4 = ptr3;
				try
				{
					unique_ptr_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_002Cstd_003A_003Adefault_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E_0020_003E* ptr5 = (unique_ptr_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_002Cstd_003A_003Adefault_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.Microsoft_002EOffice_002EWeb_002ESecurity_002E_003FA0xa582b958_002Es_writerScope);
					if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.Microsoft_002EOffice_002EWeb_002ESecurity_002E_003FA0xa582b958_002Es_writerScope) != ptr3)
					{
						RegisterLogWriterScope* ptr6 = (RegisterLogWriterScope*)(*(ulong*)ptr3);
						*(long*)ptr3 = 0L;
						RegisterLogWriterScope* ptr7 = (RegisterLogWriterScope*)System.Runtime.CompilerServices.Unsafe.As<unique_ptr_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_002Cstd_003A_003Adefault_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E_0020_003E, ulong>(ref global::_003CModule_003E.Microsoft_002EOffice_002EWeb_002ESecurity_002E_003FA0xa582b958_002Es_writerScope);
						System.Runtime.CompilerServices.Unsafe.As<unique_ptr_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_002Cstd_003A_003Adefault_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E_0020_003E, long>(ref global::_003CModule_003E.Microsoft_002EOffice_002EWeb_002ESecurity_002E_003FA0xa582b958_002Es_writerScope) = (nint)ptr6;
						if (ptr7 != null)
						{
							global::_003CModule_003E.std_002Edefault_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E_002E_0028_0029((default_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.Microsoft_002EOffice_002EWeb_002ESecurity_002E_003FA0xa582b958_002Es_writerScope), ptr7);
						}
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<unique_ptr_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_002Cstd_003A_003Adefault_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Eunique_ptr_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_002Cstd_003A_003Adefault_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				if (*(long*)(&obj) != 0L)
				{
					RegisterLogWriterScope* ptr8 = (RegisterLogWriterScope*)(*(ulong*)(&obj));
					global::_003CModule_003E.std_002Edefault_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E_002E_0028_0029((default_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E*)(&obj), (RegisterLogWriterScope*)(*(ulong*)(&obj)));
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMicrosoft_003A_003AOffice_003A_003AWeb_003A_003ASecurity_003A_003AConvertLogWriter_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMicrosoft_003A_003AOffice_003A_003AWeb_003A_003ASecurity_003A_003AConvertLogWriter_003E_002E_007Bdtor_007D), &tCntPtr_003CMicrosoft_003A_003AOffice_003A_003AWeb_003A_003ASecurity_003A_003AConvertLogWriter_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CMicrosoft_003A_003AOffice_003A_003AWeb_003A_003ASecurity_003A_003AConvertLogWriter_003E) != 0L)
			{
				long num = *(long*)(&tCntPtr_003CMicrosoft_003A_003AOffice_003A_003AWeb_003A_003ASecurity_003A_003AConvertLogWriter_003E);
				*(long*)(&tCntPtr_003CMicrosoft_003A_003AOffice_003A_003AWeb_003A_003ASecurity_003A_003AConvertLogWriter_003E) = 0L;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
		}
		finally
		{
			Monitor.Exit(Instance);
		}
	}

	public unsafe static void DecUsage()
	{
		//IL_0024: Expected I, but got I8
		Monitor.Enter(Instance);
		try
		{
			global::_003CModule_003E.Microsoft_002EOffice_002EWeb_002ESecurity_002E_003FA0xa582b958_002Es_users += uint.MaxValue;
			if (global::_003CModule_003E.Microsoft_002EOffice_002EWeb_002ESecurity_002E_003FA0xa582b958_002Es_users == 0)
			{
				RegisterLogWriterScope* ptr = (RegisterLogWriterScope*)System.Runtime.CompilerServices.Unsafe.As<unique_ptr_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_002Cstd_003A_003Adefault_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E_0020_003E, ulong>(ref global::_003CModule_003E.Microsoft_002EOffice_002EWeb_002ESecurity_002E_003FA0xa582b958_002Es_writerScope);
				System.Runtime.CompilerServices.Unsafe.As<unique_ptr_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_002Cstd_003A_003Adefault_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E_0020_003E, long>(ref global::_003CModule_003E.Microsoft_002EOffice_002EWeb_002ESecurity_002E_003FA0xa582b958_002Es_writerScope) = 0L;
				if (ptr != null)
				{
					global::_003CModule_003E.std_002Edefault_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E_002E_0028_0029((default_delete_003CMso_003A_003ALogging_003A_003ARegisterLogWriterScope_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.Microsoft_002EOffice_002EWeb_002ESecurity_002E_003FA0xa582b958_002Es_writerScope), ptr);
				}
			}
		}
		finally
		{
			Monitor.Exit(Instance);
		}
	}
}
