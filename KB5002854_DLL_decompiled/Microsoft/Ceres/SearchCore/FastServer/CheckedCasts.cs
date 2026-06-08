using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using boost.numeric;

namespace Microsoft.Ceres.SearchCore.FastServer;

internal static class CheckedCasts
{
	public unsafe static ulong Cast_003Cunsigned_0020__int64_002Cint_003E(int source)
	{
		//IL_0008: Expected I8, but got I
		//IL_007a: Expected I, but got I8
		//IL_0040: Expected I, but got I8
		//IL_004d: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		System.Runtime.CompilerServices.Unsafe.SkipInit(out bad_numeric_cast* ptr);
		try
		{
			range_check_result r = ((source < 0) ? ((range_check_result)1) : ((range_check_result)0));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out def_overflow_handler def_overflow_handler);
			global::_003CModule_003E.boost_002Enumeric_002Edef_overflow_handler_002E_0028_0029(&def_overflow_handler, r);
			return (ulong)source;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVbad_numeric_cast_0040numeric_0040boost_0040_0040_00408), 8, &ptr) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					bad_numeric_cast* intPtr = ptr;
					throw new OverflowException(new string(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, sbyte*>)(*(ulong*)(*(long*)intPtr + 8)))((nint)intPtr)));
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
		return 0uL;
	}

	public unsafe static ulong Cast_003Cunsigned_0020__int64_002C__int64_003E(long source)
	{
		//IL_0008: Expected I8, but got I
		//IL_007a: Expected I, but got I8
		//IL_0040: Expected I, but got I8
		//IL_004d: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		System.Runtime.CompilerServices.Unsafe.SkipInit(out bad_numeric_cast* ptr);
		try
		{
			range_check_result r = ((source < 0) ? ((range_check_result)1) : ((range_check_result)0));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out def_overflow_handler def_overflow_handler);
			global::_003CModule_003E.boost_002Enumeric_002Edef_overflow_handler_002E_0028_0029(&def_overflow_handler, r);
			return (ulong)source;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVbad_numeric_cast_0040numeric_0040boost_0040_0040_00408), 8, &ptr) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					bad_numeric_cast* intPtr = ptr;
					throw new OverflowException(new string(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, sbyte*>)(*(ulong*)(*(long*)intPtr + 8)))((nint)intPtr)));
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
		return 0uL;
	}

	public unsafe static int Cast_003Cint_002Cunsigned_0020__int64_003E(ulong source)
	{
		//IL_0008: Expected I8, but got I
		//IL_0083: Expected I, but got I8
		//IL_0049: Expected I, but got I8
		//IL_0056: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		System.Runtime.CompilerServices.Unsafe.SkipInit(out bad_numeric_cast* ptr);
		try
		{
			range_check_result r = ((source > int.MaxValue) ? ((range_check_result)2) : ((range_check_result)0));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out def_overflow_handler def_overflow_handler);
			global::_003CModule_003E.boost_002Enumeric_002Edef_overflow_handler_002E_0028_0029(&def_overflow_handler, r);
			return (int)source;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVbad_numeric_cast_0040numeric_0040boost_0040_0040_00408), 8, &ptr) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					bad_numeric_cast* intPtr = ptr;
					throw new OverflowException(new string(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, sbyte*>)(*(ulong*)(*(long*)intPtr + 8)))((nint)intPtr)));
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
		return 0;
	}

	public unsafe static uint Cast_003Cunsigned_0020long_002Cint_003E(int source)
	{
		//IL_0008: Expected I8, but got I
		//IL_0079: Expected I, but got I8
		//IL_003f: Expected I, but got I8
		//IL_004c: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		System.Runtime.CompilerServices.Unsafe.SkipInit(out bad_numeric_cast* ptr);
		try
		{
			range_check_result r = ((source < 0) ? ((range_check_result)1) : ((range_check_result)0));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out def_overflow_handler def_overflow_handler);
			global::_003CModule_003E.boost_002Enumeric_002Edef_overflow_handler_002E_0028_0029(&def_overflow_handler, r);
			return (uint)source;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVbad_numeric_cast_0040numeric_0040boost_0040_0040_00408), 8, &ptr) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					bad_numeric_cast* intPtr = ptr;
					throw new OverflowException(new string(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, sbyte*>)(*(ulong*)(*(long*)intPtr + 8)))((nint)intPtr)));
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
		return 0u;
	}

	public unsafe static uint Cast_003Cunsigned_0020int_002C__int64_003E(long source)
	{
		//IL_0008: Expected I8, but got I
		//IL_0070: Expected I, but got I8
		//IL_0036: Expected I, but got I8
		//IL_0043: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		System.Runtime.CompilerServices.Unsafe.SkipInit(out bad_numeric_cast* ptr);
		try
		{
			global::_003CModule_003E.boost_002Enumeric_002Econvdetail_002Egeneric_range_checker_003Cboost_003A_003Anumeric_003A_003Aconversion_traits_003Cunsigned_0020int_002C__int64_003E_002Cboost_003A_003Anumeric_003A_003Aconvdetail_003A_003ALT_Zero_003Cboost_003A_003Anumeric_003A_003Aconversion_traits_003Cunsigned_0020int_002C__int64_003E_0020_003E_002Cboost_003A_003Anumeric_003A_003Aconvdetail_003A_003AGT_HiT_003Cboost_003A_003Anumeric_003A_003Aconversion_traits_003Cunsigned_0020int_002C__int64_003E_0020_003E_002Cboost_003A_003Anumeric_003A_003Adef_overflow_handler_003E_002Evalidate_range(source);
			return (uint)source;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVbad_numeric_cast_0040numeric_0040boost_0040_0040_00408), 8, &ptr) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					bad_numeric_cast* intPtr = ptr;
					throw new OverflowException(new string(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, sbyte*>)(*(ulong*)(*(long*)intPtr + 8)))((nint)intPtr)));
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
		return 0u;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe static bool TryCast_003Cint_002Cint_003E(int source)
	{
		//IL_0008: Expected I8, but got I
		//IL_0057: Expected I, but got I8
		//IL_0022: Expected I, but got I8
		//IL_0032: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		try
		{
			return true;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVbad_numeric_cast_0040numeric_0040boost_0040_0040_00408), 8, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					return false;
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
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe static bool TryCast_003Cunsigned_0020long_002Cint_003E(int source)
	{
		//IL_0008: Expected I8, but got I
		//IL_0064: Expected I, but got I8
		//IL_002f: Expected I, but got I8
		//IL_003f: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		try
		{
			range_check_result r = ((source < 0) ? ((range_check_result)1) : ((range_check_result)0));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out def_overflow_handler def_overflow_handler);
			global::_003CModule_003E.boost_002Enumeric_002Edef_overflow_handler_002E_0028_0029(&def_overflow_handler, r);
			return true;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVbad_numeric_cast_0040numeric_0040boost_0040_0040_00408), 8, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					return false;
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
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe static bool TryCast_003Cunsigned_0020int_002Cunsigned_0020int_003E(uint source)
	{
		//IL_0008: Expected I8, but got I
		//IL_0057: Expected I, but got I8
		//IL_0022: Expected I, but got I8
		//IL_0032: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		try
		{
			return true;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVbad_numeric_cast_0040numeric_0040boost_0040_0040_00408), 8, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					return false;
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
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe static bool TryCast_003Cunsigned_0020__int64_002C__int64_003E(long source)
	{
		//IL_0008: Expected I8, but got I
		//IL_0065: Expected I, but got I8
		//IL_0030: Expected I, but got I8
		//IL_0040: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		try
		{
			range_check_result r = ((source < 0) ? ((range_check_result)1) : ((range_check_result)0));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out def_overflow_handler def_overflow_handler);
			global::_003CModule_003E.boost_002Enumeric_002Edef_overflow_handler_002E_0028_0029(&def_overflow_handler, r);
			return true;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVbad_numeric_cast_0040numeric_0040boost_0040_0040_00408), 8, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					return false;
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
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe static bool TryCast_003C__int64_002C__int64_003E(long source)
	{
		//IL_0008: Expected I8, but got I
		//IL_0057: Expected I, but got I8
		//IL_0022: Expected I, but got I8
		//IL_0032: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		try
		{
			return true;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVbad_numeric_cast_0040numeric_0040boost_0040_0040_00408), 8, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					return false;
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
		return false;
	}
}
