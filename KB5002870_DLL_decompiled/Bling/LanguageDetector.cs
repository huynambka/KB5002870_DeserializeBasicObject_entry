using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;
using bling;
using msclr.interop;
using std;

namespace Bling;

public class LanguageDetector : IDisposable
{
	private unsafe BlingLanguageDetector* m_pDetector = null;

	public unsafe LanguageDetector(string[] args)
	{
		//IL_0008: Expected I, but got I8
		//IL_0025: Expected I, but got I8
		BlingLanguageDetector* ptr = (BlingLanguageDetector*)global::_003CModule_003E.@new(8uL);
		BlingLanguageDetector* ptr2;
		try
		{
			ptr2 = ((ptr == null) ? null : global::_003CModule_003E.bling_002EBlingLanguageDetector_002E_007Bctor_007D(ptr));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(ptr);
			throw;
		}
		m_pDetector = ptr2;
		if (0L == (nint)ptr2)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0GB_0040DFIGEAMN_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 34, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BE_0040MPEHMKOD_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pDetector_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
			global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
		if (!Initialize(args))
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D2);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D2), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0GB_0040DFIGEAMN_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 35, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BB_0040GMGPFIGG_0040Initialize_003F_0024CIargs_003F_0024CJ_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error2);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error2, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D2));
			global::_003CModule_003E._CxxThrowException(&runtime_error2, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
	}

	public unsafe LanguageDetector(string args)
	{
		//IL_0008: Expected I, but got I8
		//IL_0025: Expected I, but got I8
		BlingLanguageDetector* ptr = (BlingLanguageDetector*)global::_003CModule_003E.@new(8uL);
		BlingLanguageDetector* ptr2;
		try
		{
			ptr2 = ((ptr == null) ? null : global::_003CModule_003E.bling_002EBlingLanguageDetector_002E_007Bctor_007D(ptr));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(ptr);
			throw;
		}
		m_pDetector = ptr2;
		if (0L == (nint)ptr2)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0GB_0040DFIGEAMN_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 25, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BE_0040MPEHMKOD_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pDetector_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
			global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
		if (!Initialize(args))
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D2);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D2), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0GB_0040DFIGEAMN_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 26, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BB_0040GMGPFIGG_0040Initialize_003F_0024CIargs_003F_0024CJ_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error2);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error2, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D2));
			global::_003CModule_003E._CxxThrowException(&runtime_error2, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
	}

	public unsafe LanguageDetector()
	{
		//IL_0008: Expected I, but got I8
		//IL_0025: Expected I, but got I8
		BlingLanguageDetector* ptr = (BlingLanguageDetector*)global::_003CModule_003E.@new(8uL);
		BlingLanguageDetector* ptr2;
		try
		{
			ptr2 = ((ptr == null) ? null : global::_003CModule_003E.bling_002EBlingLanguageDetector_002E_007Bctor_007D(ptr));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(ptr);
			throw;
		}
		m_pDetector = ptr2;
		if (0L == (nint)ptr2)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0GB_0040DFIGEAMN_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 17, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BE_0040MPEHMKOD_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pDetector_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
			global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
	}

	private void _007ELanguageDetector()
	{
		_0021LanguageDetector();
	}

	private unsafe void _0021LanguageDetector()
	{
		//IL_0022: Expected I, but got I8
		BlingLanguageDetector* pDetector = m_pDetector;
		if (0L != (nint)pDetector)
		{
			BlingLanguageDetector* ptr = pDetector;
			global::_003CModule_003E.bling_002EBlingLanguageDetector_002E_007Bdtor_007D(ptr);
			global::_003CModule_003E.delete(ptr);
			m_pDetector = null;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool Initialize(string[] args)
	{
		//Discarded unreachable code: IL_015e
		//IL_000e: Expected I8, but got I
		//IL_013c: Expected I, but got I8
		//IL_00ef: Expected I, but got I8
		//IL_005a: Expected I, but got I8
		//IL_010e: Expected I, but got I8
		//IL_0101: Expected I, but got I8
		//IL_00c3: Expected I, but got I8
		//IL_00ad: Expected I8, but got I
		marshal_context marshal_context = null;
		string text = null;
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		if (0L == (nint)m_pDetector)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0GB_0040DFIGEAMN_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 97, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BE_0040MPEHMKOD_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pDetector_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
			global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
		bool result = false;
		if (null != args)
		{
			sbyte** ptr = null;
			marshal_context marshal_context2 = new marshal_context();
			try
			{
				marshal_context = marshal_context2;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ptr2);
				try
				{
					ulong num2 = (ulong)args.LongLength;
					ptr = (sbyte**)global::_003CModule_003E.new_005B_005D((num2 > 2305843009213693951L) ? ulong.MaxValue : (num2 * 8));
					for (int i = 0; i < (nint)args.LongLength; i++)
					{
						text = args[i];
						*(long*)((long)i * 8L + (nint)ptr) = (nint)marshal_context.internal_marshaler_003Cchar_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text, marshal_context._clean_up_list);
					}
					result = global::_003CModule_003E.bling_002EBlingLanguageDetector_002EInitialize(m_pDetector, args.Length, ptr, null);
				}
				catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ptr2) != 0)
				{
					uint num3 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
					try
					{
						try
						{
							if (0L != (nint)ptr)
							{
								sbyte** ptr3 = ptr;
								global::_003CModule_003E.delete_005B_005D(ptr);
								ptr = null;
							}
							exception* intPtr = ptr2;
							throw new Exception(new string(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, sbyte*>)(*(ulong*)(*(long*)intPtr + 8)))((nint)intPtr)));
						}
						catch when (((Func<bool>)delegate
						{
							// Could not convert BlockContainer to single expression
							num3 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
							return (byte)num3 != 0;
						}).Invoke())
						{
						}
						if (num3 != 0)
						{
							throw;
						}
					}
					finally
					{
						global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num3);
					}
				}
				if (0L != (nint)ptr)
				{
					global::_003CModule_003E.delete_005B_005D(ptr);
				}
			}
			catch
			{
				//try-fault
				((IDisposable)marshal_context).Dispose();
				throw;
			}
			((IDisposable)marshal_context).Dispose();
		}
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool Initialize(string args)
	{
		//Discarded unreachable code: IL_00ef
		//IL_000d: Expected I8, but got I
		//IL_00db: Expected I, but got I8
		//IL_00a0: Expected I, but got I8
		//IL_00ae: Expected I, but got I8
		//IL_0079: Expected I, but got I8
		marshal_context marshal_context = null;
		string text = null;
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		if (0L == (nint)m_pDetector)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0GB_0040DFIGEAMN_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 76, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BE_0040MPEHMKOD_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pDetector_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
			global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
		bool result = false;
		marshal_context marshal_context2 = new marshal_context();
		try
		{
			marshal_context = marshal_context2;
			text = args;
			sbyte* ptr = marshal_context.internal_marshaler_003Cchar_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text, marshal_context._clean_up_list);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ptr2);
			try
			{
				result = global::_003CModule_003E.bling_002EBlingLanguageDetector_002EInitialize(m_pDetector, ptr, null);
			}
			catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ptr2) != 0)
			{
				uint num2 = 0u;
				global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
				try
				{
					try
					{
						exception* intPtr = ptr2;
						throw new Exception(new string(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, sbyte*>)(*(ulong*)(*(long*)intPtr + 8)))((nint)intPtr)));
					}
					catch when (((Func<bool>)delegate
					{
						// Could not convert BlockContainer to single expression
						num2 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
						return (byte)num2 != 0;
					}).Invoke())
					{
					}
					if (num2 != 0)
					{
						throw;
					}
				}
				finally
				{
					global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
				}
			}
		}
		catch
		{
			//try-fault
			((IDisposable)marshal_context).Dispose();
			throw;
		}
		((IDisposable)marshal_context).Dispose();
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool Initialize()
	{
		//IL_0008: Expected I8, but got I
		//IL_00b5: Expected I, but got I8
		//IL_007b: Expected I, but got I8
		//IL_0088: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		if (0L == (nint)m_pDetector)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0GB_0040DFIGEAMN_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 57, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BE_0040MPEHMKOD_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pDetector_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
			global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
		bool result = false;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ptr);
		try
		{
			result = global::_003CModule_003E.bling_002EBlingLanguageDetector_002EInitialize(m_pDetector);
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ptr) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					exception* intPtr = ptr;
					throw new Exception(new string(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, sbyte*>)(*(ulong*)(*(long*)intPtr + 8)))((nint)intPtr)));
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num2 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num2 != 0;
				}).Invoke())
				{
				}
				if (num2 != 0)
				{
					throw;
				}
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
			}
		}
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool ApplyHints(LanguageScoreboard scoreboard, Hints hints)
	{
		//IL_009c: Expected I, but got I8
		if (0L == (nint)m_pDetector)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0GB_0040DFIGEAMN_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 146, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BE_0040MPEHMKOD_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pDetector_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
			global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
		if (null == scoreboard)
		{
			return false;
		}
		BlingLanguageScoreboard* scoreboard2 = scoreboard.GetScoreboard();
		if (0L == (nint)scoreboard2)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D2);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D2), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0GB_0040DFIGEAMN_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 155, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BE_0040JLFEMCAL_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5pScoreboard_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error2);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error2, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D2));
			global::_003CModule_003E._CxxThrowException(&runtime_error2, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
		BlingHints* ptr = ((null == hints) ? null : hints.GetHints());
		return global::_003CModule_003E.bling_002EBlingLanguageDetector_002EApplyHints(m_pDetector, scoreboard2, ptr);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool Detect(LanguageScoreboard scoreboard, string text, int priorWeight, int textWeight)
	{
		//Discarded unreachable code: IL_0204
		//IL_000e: Expected I8, but got I
		//IL_01e3: Expected I, but got I8
		//IL_0195: Expected I, but got I8
		//IL_0195: Expected I, but got I8
		//IL_01a7: Expected I, but got I8
		//IL_01b9: Expected I, but got I8
		//IL_00ed: Expected I, but got I8
		//IL_00ed: Expected I, but got I8
		//IL_00ed: Expected I, but got I8
		//IL_010f: Expected I, but got I8
		//IL_014a: Expected I, but got I8
		//IL_014a: Expected I, but got I8
		//IL_0179: Expected I, but got I8
		marshal_context marshal_context = null;
		string text2 = null;
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		if (0L == (nint)m_pDetector)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0GB_0040DFIGEAMN_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 180, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BE_0040MPEHMKOD_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pDetector_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
			global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
		if (null == scoreboard)
		{
			return false;
		}
		BlingLanguageScoreboard* scoreboard2 = scoreboard.GetScoreboard();
		if (0L == (nint)scoreboard2)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D2);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D2), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0GB_0040DFIGEAMN_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 189, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BE_0040JLFEMCAL_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5pScoreboard_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error2);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error2, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D2));
			global::_003CModule_003E._CxxThrowException(&runtime_error2, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
		marshal_context marshal_context2 = new marshal_context();
		byte b = 0;
		char* ptr;
		try
		{
			marshal_context = marshal_context2;
			text2 = text;
			ptr = marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text2, marshal_context._clean_up_list);
			if (0L != (nint)ptr)
			{
				goto IL_00d6;
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshal_context).Dispose();
			}
			throw;
		}
		((IDisposable)marshal_context).Dispose();
		return false;
		IL_01fb:
		((IDisposable)marshal_context).Dispose();
		bool result;
		return result;
		IL_010a:
		b = 0;
		bool result2;
		int num2;
		try
		{
			byte* ptr2 = null;
			result2 = true;
			try
			{
				byte* ptr3 = (byte*)global::_003CModule_003E.new_005B_005D((ulong)num2);
				ptr2 = ptr3;
				if (0L == (nint)ptr3)
				{
					bool flag = false;
					b = 1;
					((IDisposable)marshal_context).Dispose();
					return false;
				}
				int num3 = global::_003CModule_003E.WideCharToMultiByte(65001u, 0u, ptr, -1, (sbyte*)ptr3, num2, null, null);
				result2 = num3 == num2 && global::_003CModule_003E.bling_002EBlingLanguageDetector_002EDetect(m_pDetector, scoreboard2, ptr3, (ulong)num3, priorWeight, textWeight);
				byte* ptr4 = ptr3;
				global::_003CModule_003E.delete_005B_005D(ptr3);
				ptr2 = null;
			}
			catch when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				uint exceptionCode = (uint)Marshal.GetExceptionCode();
				return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
			}).Invoke())
			{
				uint num4 = 0u;
				global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
				try
				{
					try
					{
						if (0L != (nint)ptr2)
						{
							byte* ptr5 = ptr2;
							global::_003CModule_003E.delete_005B_005D(ptr2);
							ptr2 = null;
						}
						result = false;
					}
					catch when (((Func<bool>)delegate
					{
						// Could not convert BlockContainer to single expression
						num4 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
						return (byte)num4 != 0;
					}).Invoke())
					{
						goto IL_01d2;
					}
					goto end_IL_01a8;
					IL_01d2:
					if (num4 != 0)
					{
						throw;
					}
					goto end_IL_0197;
					end_IL_01a8:;
				}
				finally
				{
					global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num4);
				}
				goto IL_01fb;
				end_IL_0197:;
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshal_context).Dispose();
			}
			throw;
		}
		((IDisposable)marshal_context).Dispose();
		return result2;
		IL_00d6:
		b = 0;
		try
		{
			num2 = global::_003CModule_003E.WideCharToMultiByte(65001u, 0u, ptr, -1, null, 0, null, null);
			if (0 != num2)
			{
				goto IL_010a;
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshal_context).Dispose();
			}
			throw;
		}
		((IDisposable)marshal_context).Dispose();
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Detect(LanguageScoreboard scoreboard, string text)
	{
		return Detect(scoreboard, text, 1, 1);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool GetResults(ref LanguageScore[] arrDefinitive, int iMaxDefinitiveCount, ref LanguageScore[] arrMaybe, int iMaxMaybeCount, LanguageScoreboard scoreboard, Hints hints)
	{
		//IL_00ac: Expected I, but got I8
		//IL_00e9: Expected I, but got I8
		//IL_010c: Expected I, but got I8
		marshal_context marshal_context = null;
		if (0L == (nint)m_pDetector)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0GB_0040DFIGEAMN_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 303, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BE_0040MPEHMKOD_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pDetector_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
			global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
		arrDefinitive = null;
		arrMaybe = null;
		if (null == scoreboard)
		{
			return false;
		}
		BlingLanguageScoreboard* scoreboard2 = scoreboard.GetScoreboard();
		if (0L == (nint)scoreboard2)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D2);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D2), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0GB_0040DFIGEAMN_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 316, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BE_0040JLFEMCAL_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5pScoreboard_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error2);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error2, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D2));
			global::_003CModule_003E._CxxThrowException(&runtime_error2, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
		BlingHints* ptr = ((null == hints) ? null : hints.GetHints());
		int num = 122;
		iMaxDefinitiveCount = (122 < iMaxDefinitiveCount ? ref num : ref iMaxDefinitiveCount);
		int num2 = 122;
		iMaxMaybeCount = (122 < iMaxMaybeCount ? ref num2 : ref iMaxMaybeCount);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0HK_0040VBlingLanguageScore_0040bling_0040_0040 _0024ArrayType_0024_0024_0024BY0HK_0040VBlingLanguageScore_0040bling_0040_0040);
		void* ptr2 = &_0024ArrayType_0024_0024_0024BY0HK_0040VBlingLanguageScore_0040bling_0040_0040;
		int num3 = 121;
		do
		{
			global::_003CModule_003E.bling_002EBlingLanguageScore_002E_007Bctor_007D((BlingLanguageScore*)ptr2);
			ptr2 = (void*)((ulong)(nint)ptr2 + 40uL);
			num3 += -1;
		}
		while (num3 >= 0);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0HK_0040VBlingLanguageScore_0040bling_0040_0040 _0024ArrayType_0024_0024_0024BY0HK_0040VBlingLanguageScore_0040bling_0040_00402);
		void* ptr3 = &_0024ArrayType_0024_0024_0024BY0HK_0040VBlingLanguageScore_0040bling_0040_00402;
		int num4 = 121;
		do
		{
			global::_003CModule_003E.bling_002EBlingLanguageScore_002E_007Bctor_007D((BlingLanguageScore*)ptr3);
			ptr3 = (void*)((ulong)(nint)ptr3 + 40uL);
			num4 += -1;
		}
		while (num4 >= 0);
		int num5 = 0;
		int num6 = 0;
		bool flag = global::_003CModule_003E.bling_002EBlingLanguageDetector_002EGetResults(m_pDetector, (BlingLanguageScore*)(&_0024ArrayType_0024_0024_0024BY0HK_0040VBlingLanguageScore_0040bling_0040_0040), iMaxDefinitiveCount, &num5, (BlingLanguageScore*)(&_0024ArrayType_0024_0024_0024BY0HK_0040VBlingLanguageScore_0040bling_0040_00402), iMaxMaybeCount, &num6, scoreboard2, ptr);
		if (flag)
		{
			marshal_context marshal_context2 = new marshal_context();
			try
			{
				marshal_context = marshal_context2;
				if (num5 > 0)
				{
					arrDefinitive = new LanguageScore[num5];
					int num7 = 0;
					if (0 < num5)
					{
						do
						{
							LanguageScore languageScore = new LanguageScore();
							BlingLanguageScore* ptr4 = (BlingLanguageScore*)((ref *(_003F*)((long)num7 * 40L)) + (ref *(_003F*)(&_0024ArrayType_0024_0024_0024BY0HK_0040VBlingLanguageScore_0040bling_0040_0040)));
							BlingLanguageCode blingLanguageCode = global::_003CModule_003E.bling_002EBlingLanguageScore_002EGetLanguage(ptr4);
							sbyte* ptr5 = global::_003CModule_003E.bling_002EBlingLanguage_002EGetName(blingLanguageCode);
							sbyte* ptr6 = global::_003CModule_003E.bling_002EBlingLanguage_002EGetShortName(blingLanguageCode);
							sbyte* ptr7 = global::_003CModule_003E.bling_002EBlingLanguage_002EGetIso639_1_Name(blingLanguageCode);
							sbyte* ptr8 = global::_003CModule_003E.bling_002EBlingLanguage_002EGetIso639_3_Name(blingLanguageCode);
							sbyte* ptr9 = global::_003CModule_003E.bling_002EBlingLanguage_002EGetCultureName(blingLanguageCode);
							languageScore.Name = marshal_context.marshal_as_003CSystem_003A_003AString_0020_005E_003E(ptr5);
							languageScore.ShortName = marshal_context.marshal_as_003CSystem_003A_003AString_0020_005E_003E(ptr6);
							languageScore.Iso639_1_Name = marshal_context.marshal_as_003CSystem_003A_003AString_0020_005E_003E(ptr7);
							languageScore.Iso639_3_Name = marshal_context.marshal_as_003CSystem_003A_003AString_0020_005E_003E(ptr8);
							languageScore.CultureName = marshal_context.marshal_as_003CSystem_003A_003AString_0020_005E_003E(ptr9);
							languageScore.CharacterCount = global::_003CModule_003E.bling_002EBlingLanguageScore_002EGetCharacterCount(ptr4);
							languageScore.CharacterPercentage = global::_003CModule_003E.bling_002EBlingLanguageScore_002EGetCharacterPercentage(ptr4);
							languageScore.UnitPercentage = global::_003CModule_003E.bling_002EBlingLanguageScore_002EGetUnitPercentage(ptr4);
							languageScore.UnitCount = global::_003CModule_003E.bling_002EBlingLanguageScore_002EGetUnitCount(ptr4);
							languageScore.Score = global::_003CModule_003E.bling_002EBlingLanguageScore_002EGetScore(ptr4);
							arrDefinitive[num7] = languageScore;
							num7++;
						}
						while (num7 < num5);
					}
				}
				if (num6 > 0)
				{
					arrMaybe = new LanguageScore[num6];
					int num8 = 0;
					if (0 < num6)
					{
						do
						{
							LanguageScore languageScore2 = new LanguageScore();
							BlingLanguageScore* ptr10 = (BlingLanguageScore*)((ref *(_003F*)((long)num8 * 40L)) + (ref *(_003F*)(&_0024ArrayType_0024_0024_0024BY0HK_0040VBlingLanguageScore_0040bling_0040_00402)));
							BlingLanguageCode blingLanguageCode2 = global::_003CModule_003E.bling_002EBlingLanguageScore_002EGetLanguage(ptr10);
							sbyte* ptr11 = global::_003CModule_003E.bling_002EBlingLanguage_002EGetName(blingLanguageCode2);
							sbyte* ptr12 = global::_003CModule_003E.bling_002EBlingLanguage_002EGetShortName(blingLanguageCode2);
							sbyte* ptr13 = global::_003CModule_003E.bling_002EBlingLanguage_002EGetIso639_1_Name(blingLanguageCode2);
							sbyte* ptr14 = global::_003CModule_003E.bling_002EBlingLanguage_002EGetIso639_3_Name(blingLanguageCode2);
							sbyte* ptr15 = global::_003CModule_003E.bling_002EBlingLanguage_002EGetCultureName(blingLanguageCode2);
							languageScore2.Name = marshal_context.marshal_as_003CSystem_003A_003AString_0020_005E_003E(ptr11);
							languageScore2.ShortName = marshal_context.marshal_as_003CSystem_003A_003AString_0020_005E_003E(ptr12);
							languageScore2.Iso639_1_Name = marshal_context.marshal_as_003CSystem_003A_003AString_0020_005E_003E(ptr13);
							languageScore2.Iso639_3_Name = marshal_context.marshal_as_003CSystem_003A_003AString_0020_005E_003E(ptr14);
							languageScore2.CultureName = marshal_context.marshal_as_003CSystem_003A_003AString_0020_005E_003E(ptr15);
							languageScore2.CharacterCount = global::_003CModule_003E.bling_002EBlingLanguageScore_002EGetCharacterCount(ptr10);
							languageScore2.CharacterPercentage = global::_003CModule_003E.bling_002EBlingLanguageScore_002EGetCharacterPercentage(ptr10);
							languageScore2.UnitPercentage = global::_003CModule_003E.bling_002EBlingLanguageScore_002EGetUnitPercentage(ptr10);
							languageScore2.UnitCount = global::_003CModule_003E.bling_002EBlingLanguageScore_002EGetUnitCount(ptr10);
							languageScore2.Score = global::_003CModule_003E.bling_002EBlingLanguageScore_002EGetScore(ptr10);
							arrMaybe[num8] = languageScore2;
							num8++;
						}
						while (num8 < num6);
					}
				}
			}
			catch
			{
				//try-fault
				((IDisposable)marshal_context).Dispose();
				throw;
			}
			((IDisposable)marshal_context).Dispose();
		}
		return flag;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool GetResults(ref LanguageScore[] arrDefinitive, int iMaxDefinitiveCount, ref LanguageScore[] arrMaybe, int iMaxMaybeCount, LanguageScoreboard scoreboard)
	{
		return GetResults(ref arrDefinitive, iMaxDefinitiveCount, ref arrMaybe, iMaxMaybeCount, scoreboard, null);
	}

	public unsafe static string[] GetSupportedLanguages()
	{
		marshal_context marshal_context = null;
		string[] array = new string[120];
		marshal_context marshal_context2 = new marshal_context();
		try
		{
			marshal_context = marshal_context2;
			int num = 2;
			do
			{
				sbyte* ptr = global::_003CModule_003E.bling_002EBlingLanguage_002EGetName((BlingLanguageCode)num);
				array[num - 2] = marshal_context.marshal_as_003CSystem_003A_003AString_0020_005E_003E(ptr);
				num++;
			}
			while (num < 122);
			Array.Sort(array);
		}
		catch
		{
			//try-fault
			((IDisposable)marshal_context).Dispose();
			throw;
		}
		((IDisposable)marshal_context).Dispose();
		return array;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021LanguageDetector();
			return;
		}
		try
		{
			_0021LanguageDetector();
		}
		finally
		{
			base.Finalize();
		}
	}

	public virtual sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}

	~LanguageDetector()
	{
		Dispose(A_0: false);
	}
}
