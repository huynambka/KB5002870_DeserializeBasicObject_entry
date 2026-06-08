using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;
using bling;
using msclr.interop;
using std;

namespace Bling;

public class Hints : IDisposable
{
	private unsafe BlingHints* m_pHints = null;

	public unsafe bool IsCountryValid
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			BlingHints* pHints = m_pHints;
			if (0L == (nint)pHints)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
				global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FG_0040DHGGDIOM_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 120, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BB_0040NGABELLI_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pHints_003F_0024AA_0040)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
				global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
				global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
			}
			return global::_003CModule_003E.bling_002EBlingHints_002EIsCountryValid(pHints);
		}
	}

	public unsafe int CountryWeight
	{
		get
		{
			BlingHints* pHints = m_pHints;
			if (0L == (nint)pHints)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
				global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FG_0040DHGGDIOM_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 106, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BB_0040NGABELLI_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pHints_003F_0024AA_0040)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
				global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
				global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
			}
			return global::_003CModule_003E.bling_002EBlingHints_002EGetCountryWeight(pHints);
		}
		set
		{
			BlingHints* pHints = m_pHints;
			if (0L == (nint)pHints)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
				global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FG_0040DHGGDIOM_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 113, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BB_0040NGABELLI_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pHints_003F_0024AA_0040)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
				global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
				global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
			}
			global::_003CModule_003E.bling_002EBlingHints_002ESetCountryWeight(pHints, value);
		}
	}

	public unsafe string Country
	{
		get
		{
			marshal_context marshal_context = null;
			if (0L == (nint)m_pHints)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
				global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FG_0040DHGGDIOM_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 72, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BB_0040NGABELLI_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pHints_003F_0024AA_0040)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
				global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
				global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
			}
			marshal_context marshal_context2 = new marshal_context();
			string result;
			try
			{
				marshal_context = marshal_context2;
				result = marshal_context.marshal_as_003CSystem_003A_003AString_0020_005E_003E(global::_003CModule_003E.bling_002EBlingCountry_002Ec_str(global::_003CModule_003E.bling_002EBlingHints_002EGetCountry(m_pHints)));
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
		set
		{
			//IL_008d: Expected I, but got I8
			marshal_context marshal_context = null;
			string text = null;
			if (0L == (nint)m_pHints)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
				global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FG_0040DHGGDIOM_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 81, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BB_0040NGABELLI_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pHints_003F_0024AA_0040)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
				global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
				global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
			}
			if (!(null == value) && value.Length == 2)
			{
				marshal_context marshal_context2 = new marshal_context();
				try
				{
					marshal_context = marshal_context2;
					text = value;
					sbyte* ptr = marshal_context.internal_marshaler_003Cchar_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text, marshal_context._clean_up_list);
					if (0L == (nint)ptr)
					{
						throw new Exception("Could not marshal country code from System::String to const char*");
					}
					sbyte* ptr2 = ptr;
					if (*ptr != 0)
					{
						do
						{
							ptr2 = (sbyte*)((ulong)(nint)ptr2 + 1uL);
						}
						while (*ptr2 != 0);
					}
					if ((long)(nint)(ptr2 - (nuint)ptr) != 2)
					{
						throw new Exception("Invalid country code length");
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out BlingCountry blingCountry);
					global::_003CModule_003E.bling_002EBlingCountry_002E_007Bctor_007D(&blingCountry, ptr);
					global::_003CModule_003E.bling_002EBlingHints_002ESetCountry(m_pHints, &blingCountry);
				}
				catch
				{
					//try-fault
					((IDisposable)marshal_context).Dispose();
					throw;
				}
				((IDisposable)marshal_context).Dispose();
				try
				{
					return;
				}
				catch
				{
					//try-fault
					((IDisposable)marshal_context).Dispose();
					throw;
				}
			}
			throw new Exception("Invalid country code");
		}
	}

	public unsafe bool IsCodePageValid
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			BlingHints* pHints = m_pHints;
			if (0L == (nint)pHints)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
				global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FG_0040DHGGDIOM_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 65, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BB_0040NGABELLI_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pHints_003F_0024AA_0040)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
				global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
				global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
			}
			return global::_003CModule_003E.bling_002EBlingHints_002EIsCodePageValid(pHints);
		}
	}

	public unsafe int CodePageWeight
	{
		get
		{
			BlingHints* pHints = m_pHints;
			if (0L == (nint)pHints)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
				global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FG_0040DHGGDIOM_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 51, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BB_0040NGABELLI_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pHints_003F_0024AA_0040)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
				global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
				global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
			}
			return global::_003CModule_003E.bling_002EBlingHints_002EGetCodePageWeight(pHints);
		}
		set
		{
			BlingHints* pHints = m_pHints;
			if (0L == (nint)pHints)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
				global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FG_0040DHGGDIOM_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 58, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BB_0040NGABELLI_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pHints_003F_0024AA_0040)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
				global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
				global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
			}
			global::_003CModule_003E.bling_002EBlingHints_002ESetCodePageWeight(pHints, value);
		}
	}

	public unsafe int CodePage
	{
		get
		{
			BlingHints* pHints = m_pHints;
			if (0L == (nint)pHints)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
				global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FG_0040DHGGDIOM_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 37, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BB_0040NGABELLI_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pHints_003F_0024AA_0040)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
				global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
				global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
			}
			return global::_003CModule_003E.bling_002EBlingHints_002EGetCodePage(pHints);
		}
		set
		{
			BlingHints* pHints = m_pHints;
			if (0L == (nint)pHints)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
				global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FG_0040DHGGDIOM_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 44, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BB_0040NGABELLI_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pHints_003F_0024AA_0040)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
				global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
				global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
			}
			global::_003CModule_003E.bling_002EBlingHints_002ESetCodePage(pHints, value);
		}
	}

	public unsafe Hints()
	{
		//IL_0008: Expected I, but got I8
		//IL_0029: Expected I, but got I8
		BlingHints* ptr = (BlingHints*)global::_003CModule_003E.@new(552uL);
		BlingHints* ptr2;
		try
		{
			ptr2 = ((ptr == null) ? null : global::_003CModule_003E.bling_002EBlingHints_002E_007Bctor_007D(ptr));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(ptr);
			throw;
		}
		m_pHints = ptr2;
		if (0L == (nint)ptr2)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FG_0040DHGGDIOM_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 15, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BB_0040NGABELLI_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pHints_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
			global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
	}

	private void _007EHints()
	{
		_0021Hints();
	}

	private unsafe void _0021Hints()
	{
		//IL_001a: Expected I, but got I8
		BlingHints* pHints = m_pHints;
		if (0L != (nint)pHints)
		{
			global::_003CModule_003E.delete(pHints);
			m_pHints = null;
		}
	}

	public unsafe BlingHints* GetHints()
	{
		return m_pHints;
	}

	public unsafe void Clear()
	{
		BlingHints* pHints = m_pHints;
		if (0L == (nint)pHints)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0EAA_0040D _0024ArrayType_0024_0024_0024BY0EAA_0040D);
			global::_003CModule_003E.sprintf_s((sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D), 1024uL, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040HMPGEGKE_0040_003F_0024CFs_003F0_003F5_003F_0024CFd_003F3_003F5assertion_003F5failed_003F3_003F5_003F_0024CFs_003F6_003F_0024AA_0040), __arglist((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FG_0040DHGGDIOM_0040d_003F3_003F2dbs_003F2sh_003F2me_003F20616_163627_6_003F2cmd_003F21_0040), 127, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BB_0040NGABELLI_0040NULL_003F5_003F_0024CB_003F_0024DN_003F5m_pHints_003F_0024AA_0040)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out runtime_error runtime_error);
			global::_003CModule_003E.std_002Eruntime_error_002E_007Bctor_007D(&runtime_error, (sbyte*)(&_0024ArrayType_0024_0024_0024BY0EAA_0040D));
			global::_003CModule_003E._CxxThrowException(&runtime_error, (_s__ThrowInfo*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._TI2_003FAVruntime_error_0040std_0040_0040));
		}
		global::_003CModule_003E.bling_002EBlingHints_002EClear(pHints);
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021Hints();
			return;
		}
		try
		{
			_0021Hints();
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

	~Hints()
	{
		Dispose(A_0: false);
	}
}
