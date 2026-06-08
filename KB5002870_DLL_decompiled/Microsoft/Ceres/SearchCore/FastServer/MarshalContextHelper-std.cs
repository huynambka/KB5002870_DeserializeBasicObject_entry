using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Ceres.SearchCore.FastServer.IndexDump;
using fs.config;
using std;

namespace Microsoft.Ceres.SearchCore.FastServer;

internal static class MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E
{
	public unsafe static basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* Add(basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* P_0, MarshalContext owner, string source)
	{
		//IL_002c: Expected I, but got I8
		//IL_002c: Expected I, but got I8
		//IL_002c: Expected I, but got I8
		//IL_00bd: Expected I, but got I8
		//IL_00dc: Expected I, but got I8
		//IL_00dc: Expected I, but got I8
		//IL_00b9->IL00bc: Incompatible stack types: I vs I8
		uint num = 0u;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj);
		MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E.Add(&obj, owner, source);
		try
		{
			int num2;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj2);
			try
			{
				num2 = global::_003CModule_003E.WideCharToMultiByte(65001u, 0u, global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002Ec_str(&obj), (int)System.Runtime.CompilerServices.Unsafe.As<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj, 16)), null, 0, null, null);
				global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(&obj2, (ulong)num2, 0);
				try
				{
					if (num2 == 0)
					{
						global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(P_0, &obj2);
						num = 1u;
						goto IL_0059;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj2);
					throw;
				}
				goto end_IL_000c;
				IL_0059:
				try
				{
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj2);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
					throw;
				}
				goto IL_0081;
				end_IL_000c:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			try
			{
				try
				{
					sbyte* ptr = (sbyte*)(&obj2);
					ptr = (sbyte*)(((byte)((16uL <= (ulong)System.Runtime.CompilerServices.Unsafe.As<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 24))) ? 1u : 0u) != 0) ? (*(ulong*)(&obj2)) : ((ulong)(nint)ptr));
					global::_003CModule_003E.WideCharToMultiByte(65001u, 0u, global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002Ec_str(&obj), (int)System.Runtime.CompilerServices.Unsafe.As<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj, 16)), ptr, num2, null, null);
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(P_0, &obj2);
					num = 1u;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj2);
					throw;
				}
				try
				{
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj2);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			try
			{
				global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_Tidy_deallocate(&obj);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			return P_0;
			IL_0081:
			try
			{
				global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_Tidy_deallocate(&obj);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
internal static class MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E
{
	public unsafe static basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E* Add(basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E* P_0, MarshalContext owner, string source)
	{
		uint num = 0u;
		string text = source;
		try
		{
			try
			{
				try
				{
					global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cclass_0020std_003A_003Abasic_string_003Cwchar_t_002Cstruct_0020std_003A_003Achar_traits_003Cwchar_t_003E_002Cclass_0020std_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002Cclass_0020System_003A_003AString_0020_005E_003E(P_0, &text);
					num = 4u;
					num = 0u;
				}
				catch
				{
					//try-fault
					if ((num & 4) != 0)
					{
						num &= 0xFFFFFFFBu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), P_0);
					}
					throw;
				}
				num |= 2;
				num &= 0xFFFFFFFDu;
			}
			catch
			{
				//try-fault
				if ((num & 2) != 0)
				{
					num &= 0xFFFFFFFDu;
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), P_0);
				}
				throw;
			}
			num |= 1;
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
internal static class MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E
{
	public unsafe static basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E* Add(basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E* P_0, MarshalContext __unnamed000, string source)
	{
		//IL_002c: Expected I, but got I8
		//IL_002c: Expected I, but got I8
		//IL_002c: Expected I, but got I8
		//IL_00bd: Expected I, but got I8
		//IL_00dc: Expected I, but got I8
		//IL_00dc: Expected I, but got I8
		//IL_00b9->IL00bc: Incompatible stack types: I vs I8
		uint num = 0u;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cwchar_t_003E_0020_003E obj);
		global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cclass_0020std_003A_003Abasic_string_003Cwchar_t_002Cstruct_0020std_003A_003Achar_traits_003Cwchar_t_003E_002Cclass_0020fl_003A_003Adlls_003A_003Amalloc_allocator_003Cwchar_t_003E_0020_003E_002Cclass_0020System_003A_003AString_0020_005E_003E(&obj, &source);
		try
		{
			int num2;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E obj2);
			try
			{
				num2 = global::_003CModule_003E.WideCharToMultiByte(65001u, 0u, global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cwchar_t_003E_0020_003E_002Ec_str(&obj), (int)System.Runtime.CompilerServices.Unsafe.As<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cwchar_t_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj, 16)), null, 0, null, null);
				global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(&obj2, (ulong)num2, 0);
				try
				{
					if (num2 == 0)
					{
						global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(P_0, &obj2);
						num = 1u;
						goto IL_0059;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj2);
					throw;
				}
				goto end_IL_000c;
				IL_0059:
				try
				{
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj2);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
					throw;
				}
				goto IL_0081;
				end_IL_000c:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			try
			{
				try
				{
					sbyte* ptr = (sbyte*)(&obj2);
					ptr = (sbyte*)(((byte)((16uL <= (ulong)System.Runtime.CompilerServices.Unsafe.As<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 24))) ? 1u : 0u) != 0) ? (*(ulong*)(&obj2)) : ((ulong)(nint)ptr));
					global::_003CModule_003E.WideCharToMultiByte(65001u, 0u, global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cwchar_t_003E_0020_003E_002Ec_str(&obj), (int)System.Runtime.CompilerServices.Unsafe.As<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cwchar_t_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj, 16)), ptr, num2, null, null);
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(P_0, &obj2);
					num = 1u;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj2);
					throw;
				}
				try
				{
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj2);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			try
			{
				global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cwchar_t_003E_0020_003E_002E_Tidy_deallocate(&obj);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			return P_0;
			IL_0081:
			try
			{
				global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cwchar_t_003E_0020_003E_002E_Tidy_deallocate(&obj);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
internal static class MarshalContextHelper_003Cstd_003A_003Avector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AProperty_0020_005E_003E_0020_005E_003E
{
	public unsafe static vector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E* Add(vector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E* P_0, MarshalContext owner, IList<Property> source)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num);
		try
		{
			num = 0u;
			*(long*)P_0 = 0L;
			*(long*)((ulong)(nint)P_0 + 8uL) = 0L;
			*(long*)((ulong)(nint)P_0 + 16uL) = 0L;
			num = 1u;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out property property);
			foreach (Property item in source)
			{
				try
				{
					property* _003C_Val_0_003E = MarshalContextHelper_003Cfs_003A_003Aconfig_003A_003Aproperty_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AProperty_0020_005E_003E.Add(&property, owner, item);
					num |= 2;
					global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E_002Eemplace_back_003Cclass_0020fs_003A_003Aconfig_003A_003Aproperty_003E(P_0, _003C_Val_0_003E);
					num &= 0xFFFFFFFDu;
				}
				catch
				{
					//try-fault
					if ((num & 2) != 0)
					{
						num &= 0xFFFFFFFDu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<property*, void>)(&global::_003CModule_003E.fs_002Econfig_002Eproperty_002E_007Bdtor_007D), &property);
					}
					throw;
				}
				global::_003CModule_003E.fs_002Econfig_002Eproperty_002E_007Bdtor_007D(&property);
			}
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
internal static class MarshalContextHelper_003Cstd_003A_003Avector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CSystem_003A_003AString_0020_005E_003E_0020_005E_003E
{
	public unsafe static vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E* Add(vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E* P_0, MarshalContext owner, IList<string> source)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num);
		try
		{
			num = 0u;
			*(long*)P_0 = 0L;
			*(long*)((ulong)(nint)P_0 + 8uL) = 0L;
			*(long*)((ulong)(nint)P_0 + 16uL) = 0L;
			num = 1u;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj);
			foreach (string item in source)
			{
				try
				{
					basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* _003C_Val_0_003E = MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E.Add(&obj, owner, item);
					num |= 2;
					global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002Eemplace_back_003Cclass_0020std_003A_003Abasic_string_003Cchar_002Cstruct_0020std_003A_003Achar_traits_003Cchar_003E_002Cclass_0020std_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E(P_0, _003C_Val_0_003E);
					num &= 0xFFFFFFFDu;
				}
				catch
				{
					//try-fault
					if ((num & 2) != 0)
					{
						num &= 0xFFFFFFFDu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj);
					}
					throw;
				}
				try
				{
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
			}
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
internal static class MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003ARankingModel_0020_005E_003E
{
	public unsafe static shared_ptr_003Cranking_003A_003Amodel_003E* Add(shared_ptr_003Cranking_003A_003Amodel_003E* P_0, MarshalContext owner, RankingModel source)
	{
		uint num = 0u;
		ManagedAsserts.Verify<ArgumentNullException>(source.RankingModelXML != null, "source->RankingModelXML");
		System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cranking_003A_003Amodel_003E shared_ptr_003Cranking_003A_003Amodel_003E);
		*(long*)(&shared_ptr_003Cranking_003A_003Amodel_003E) = 0L;
		System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cranking_003A_003Amodel_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cranking_003A_003Amodel_003E, 8)) = 0L;
		try
		{
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj);
				owner.Add_003Cstd_003A_003Abasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj, source.RankingModelXML);
				try
				{
					fixed (byte* ptr = &source.TenantId.ToByteArray()[0])
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out _GUID gUID);
						// IL cpblk instruction
						System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref gUID, ptr, 16);
						bool isDefault = source.IsDefault;
						global::_003CModule_003E.ranking_002Eparsing_002Ecreate_model_from_xml(P_0, &obj, &gUID, isDefault);
						num = 1u;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				try
				{
					global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_Tidy_deallocate(&obj);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cranking_003A_003Amodel_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cranking_003A_003Amodel_003E_002E_007Bdtor_007D), &shared_ptr_003Cranking_003A_003Amodel_003E);
				throw;
			}
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cranking_003A_003Amodel_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cranking_003A_003Amodel_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
internal static class MarshalContextHelper_003Cstd_003A_003Amap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003ADictionary_003CSystem_003A_003AString_0020_005E_002CSystem_003A_003AString_0020_005E_003E_0020_005E_003E
{
	public unsafe static map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E* Add(map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E* P_0, MarshalContext owner, Dictionary<string, string> source)
	{
		//IL_0015: Expected I8, but got I
		//IL_008d: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num);
		try
		{
			num = 0u;
			*(long*)P_0 = 0L;
			*(long*)((ulong)(nint)P_0 + 8uL) = 0L;
			*(long*)P_0 = (nint)global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_Buyheadnode((_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)P_0);
			num = 1u;
			Dictionary<string, string>.Enumerator enumerator = source.GetEnumerator();
			if (enumerator.MoveNext())
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj2);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out pair_003Cstd_003A_003A_Tree_iterator_003Cstd_003A_003A_Tree_val_003Cstd_003A_003A_Tree_simple_types_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_0020_003E_002Cbool_003E obj3);
				do
				{
					ValueType valueType = enumerator.Current;
					string value = ((KeyValuePair<string, string>)valueType).Value;
					try
					{
						basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* right = MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E.Add(&obj, owner, value);
						num |= 2;
						string key = ((KeyValuePair<string, string>)valueType).Key;
						try
						{
							basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* keyval = MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E.Add(&obj2, owner, key);
							num |= 4;
							global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_Try_emplace_003Cclass_0020std_003A_003Abasic_string_003Cchar_002Cstruct_0020std_003A_003Achar_traits_003Cchar_003E_002Cclass_0020std_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E(P_0, &obj3, keyval);
							global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)(*(long*)(&obj3) + 32 + 32), right);
							num &= 0xFFFFFFFBu;
						}
						catch
						{
							//try-fault
							if ((num & 4) != 0)
							{
								num &= 0xFFFFFFFBu;
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj2);
							}
							throw;
						}
						try
						{
							global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj2);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
							throw;
						}
						num &= 0xFFFFFFFDu;
					}
					catch
					{
						//try-fault
						if ((num & 2) != 0)
						{
							num &= 0xFFFFFFFDu;
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj);
						}
						throw;
					}
					try
					{
						global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
						throw;
					}
				}
				while (enumerator.MoveNext());
			}
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
internal static class MarshalContextHelper_003Cstd_003A_003Avector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003ARankingModel_0020_005E_003E_0020_005E_003E
{
	public unsafe static vector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E* Add(vector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E* P_0, MarshalContext owner, IList<RankingModel> source)
	{
		//IL_0081: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num);
		try
		{
			num = 0u;
			*(long*)P_0 = 0L;
			*(long*)((ulong)(nint)P_0 + 8uL) = 0L;
			*(long*)((ulong)(nint)P_0 + 16uL) = 0L;
			num = 1u;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cranking_003A_003Amodel_003E shared_ptr_003Cranking_003A_003Amodel_003E);
			foreach (RankingModel item in source)
			{
				try
				{
					MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003ARankingModel_0020_005E_003E.Add(&shared_ptr_003Cranking_003A_003Amodel_003E, owner, item);
					num |= 2;
					if ((byte)((*(long*)(&shared_ptr_003Cranking_003A_003Amodel_003E) != 0) ? 1u : 0u) != 0)
					{
						global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E_002Eemplace_back_003Cclass_0020std_003A_003Ashared_ptr_003Cclass_0020ranking_003A_003Amodel_003E_0020const_0020_0026_003E(P_0, &shared_ptr_003Cranking_003A_003Amodel_003E);
					}
					num &= 0xFFFFFFFDu;
				}
				catch
				{
					//try-fault
					if ((num & 2) != 0)
					{
						num &= 0xFFFFFFFDu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cranking_003A_003Amodel_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cranking_003A_003Amodel_003E_002E_007Bdtor_007D), &shared_ptr_003Cranking_003A_003Amodel_003E);
					}
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cranking_003A_003Amodel_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cranking_003A_003Amodel_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cranking_003A_003Amodel_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cranking_003A_003Amodel_003E, 8)));
				}
			}
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
internal static class MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AAttributeVectorsDumpParameters_0020_005E_003E
{
	public unsafe static shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E* Add(shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E* P_0, MarshalContext owner, AttributeVectorsDumpParameters source)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		//IL_0042: Expected I, but got I8
		//IL_00a9: Expected I, but got I8
		uint num = 0u;
		if (source != null)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E);
			global::_003CModule_003E.std_002Emake_shared_003Cstruct_0020fs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E(&shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E);
			try
			{
				try
				{
					*(int*)(*(ulong*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E)) = (int)source.Options;
					if (source.Names != null)
					{
						IList<string> names = source.Names;
						System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E obj);
						try
						{
							MarshalContextHelper_003Cstd_003A_003Avector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CSystem_003A_003AString_0020_005E_003E_0020_005E_003E.Add(&obj, owner, names);
							num = 2u;
							global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002E_003D((vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E) + 8), &obj);
							num = 0u;
						}
						catch
						{
							//try-fault
							if ((num & 2) != 0)
							{
								num &= 0xFFFFFFFDu;
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
							}
							throw;
						}
						global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002E_Tidy(&obj);
					}
					*(long*)P_0 = *(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E);
					*(long*)((ulong)(nint)P_0 + 8uL) = System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E, 8));
					*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E) = 0L;
					System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E, 8)) = 0L;
					num |= 1;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E);
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E, 8)));
				}
				return P_0;
			}
			catch
			{
				//try-fault
				if ((num & 1) != 0)
				{
					num &= 0xFFFFFFFEu;
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E_002E_007Bdtor_007D), P_0);
				}
				throw;
			}
		}
		*(long*)P_0 = 0L;
		*(long*)((ulong)(nint)P_0 + 8uL) = 0L;
		try
		{
			num = 1u;
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
internal static class MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003ABooleanOccurencesDumpParameters_0020_005E_003E
{
	public unsafe static shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E* Add(shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E* P_0, MarshalContext owner, BooleanOccurencesDumpParameters source)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		//IL_0065: Expected I, but got I8
		uint num = 0u;
		if (source != null)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E);
			global::_003CModule_003E.std_002Emake_shared_003Cstruct_0020fs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E(&shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E);
			try
			{
				try
				{
					*(int*)(*(ulong*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E)) = (int)source.Options;
					*(bool*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E) + 4) = source.Merge;
					*(long*)P_0 = *(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E);
					*(long*)((ulong)(nint)P_0 + 8uL) = System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E, 8));
					*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E) = 0L;
					System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E, 8)) = 0L;
					num = 1u;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E);
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E, 8)));
				}
				return P_0;
			}
			catch
			{
				//try-fault
				if ((num & 1) != 0)
				{
					num &= 0xFFFFFFFEu;
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E_002E_007Bdtor_007D), P_0);
				}
				throw;
			}
		}
		*(long*)P_0 = 0L;
		*(long*)((ulong)(nint)P_0 + 8uL) = 0L;
		try
		{
			num = 1u;
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
internal static class MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003ADictionaryDumpParameters_0020_005E_003E
{
	public unsafe static shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E* Add(shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E* P_0, MarshalContext owner, DictionaryDumpParameters source)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected I4, but got Unknown
		//IL_0055: Expected I, but got I8
		uint num = 0u;
		if (source != null)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E);
			global::_003CModule_003E.std_002Emake_shared_003Cstruct_0020fs_003A_003Adump_003A_003Adictionary_dump_parameters_003E(&shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E);
			try
			{
				try
				{
					*(int*)(*(ulong*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E)) = (int)source.Options;
					*(long*)P_0 = *(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E);
					*(long*)((ulong)(nint)P_0 + 8uL) = System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E, 8));
					*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E) = 0L;
					System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E, 8)) = 0L;
					num = 1u;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E);
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E, 8)));
				}
				return P_0;
			}
			catch
			{
				//try-fault
				if ((num & 1) != 0)
				{
					num &= 0xFFFFFFFEu;
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E_002E_007Bdtor_007D), P_0);
				}
				throw;
			}
		}
		*(long*)P_0 = 0L;
		*(long*)((ulong)(nint)P_0 + 8uL) = 0L;
		try
		{
			num = 1u;
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
internal static class MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003ADocumentSummariesDumpParameters_0020_005E_003E
{
	public unsafe static shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E* Add(shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E* P_0, MarshalContext owner, DocumentSummariesDumpParameters source)
	{
		//IL_008e: Expected I, but got I8
		//IL_0037: Expected I, but got I8
		//IL_0106: Expected I, but got I8
		uint num = 0u;
		if (source != null)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E);
			global::_003CModule_003E.std_002Emake_shared_003Cstruct_0020fs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E(&shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E);
			try
			{
				try
				{
					if (source.Names != null)
					{
						IList<string> names = source.Names;
						System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E obj);
						try
						{
							MarshalContextHelper_003Cstd_003A_003Avector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CSystem_003A_003AString_0020_005E_003E_0020_005E_003E.Add(&obj, owner, names);
							num = 2u;
							global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002E_003D((vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E*)(*(ulong*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E)), &obj);
							num = 0u;
						}
						catch
						{
							//try-fault
							if ((num & 2) != 0)
							{
								num &= 0xFFFFFFFDu;
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
							}
							throw;
						}
						global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002E_Tidy(&obj);
					}
					*(bool*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E) + 24) = source.IncludeAttributeVectorData;
					string separator = source.Separator;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj2);
					try
					{
						basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* right = MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E.Add(&obj2, owner, separator);
						num |= 4;
						global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E) + 32), right);
						num &= 0xFFFFFFFBu;
					}
					catch
					{
						//try-fault
						if ((num & 4) != 0)
						{
							num &= 0xFFFFFFFBu;
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						}
						throw;
					}
					try
					{
						global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj2);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						throw;
					}
					*(long*)P_0 = *(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E);
					*(long*)((ulong)(nint)P_0 + 8uL) = System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E, 8));
					*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E) = 0L;
					System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E, 8)) = 0L;
					num |= 1;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E);
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E, 8)));
				}
				return P_0;
			}
			catch
			{
				//try-fault
				if ((num & 1) != 0)
				{
					num &= 0xFFFFFFFEu;
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E_002E_007Bdtor_007D), P_0);
				}
				throw;
			}
		}
		*(long*)P_0 = 0L;
		*(long*)((ulong)(nint)P_0 + 8uL) = 0L;
		try
		{
			num = 1u;
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
internal static class MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AExclusionListDumpParameters_0020_005E_003E
{
	public unsafe static shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E* Add(shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E* P_0, MarshalContext owner, ExclusionListDumpParameters source)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected I4, but got Unknown
		//IL_0055: Expected I, but got I8
		uint num = 0u;
		if (source != null)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E);
			global::_003CModule_003E.std_002Emake_shared_003Cstruct_0020fs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E(&shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E);
			try
			{
				try
				{
					*(int*)(*(ulong*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E)) = (int)source.Options;
					*(long*)P_0 = *(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E);
					*(long*)((ulong)(nint)P_0 + 8uL) = System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E, 8));
					*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E) = 0L;
					System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E, 8)) = 0L;
					num = 1u;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E);
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E, 8)));
				}
				return P_0;
			}
			catch
			{
				//try-fault
				if ((num & 1) != 0)
				{
					num &= 0xFFFFFFFEu;
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E_002E_007Bdtor_007D), P_0);
				}
				throw;
			}
		}
		*(long*)P_0 = 0L;
		*(long*)((ulong)(nint)P_0 + 8uL) = 0L;
		try
		{
			num = 1u;
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
internal static class MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AIdMapDumpParameters_0020_005E_003E
{
	public unsafe static shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E* Add(shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E* P_0, MarshalContext owner, IdMapDumpParameters source)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected I4, but got Unknown
		//IL_0055: Expected I, but got I8
		uint num = 0u;
		if (source != null)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E);
			global::_003CModule_003E.std_002Emake_shared_003Cstruct_0020fs_003A_003Adump_003A_003Aid_map_dump_parameters_003E(&shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E);
			try
			{
				try
				{
					*(int*)(*(ulong*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E)) = (int)source.Options;
					*(long*)P_0 = *(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E);
					*(long*)((ulong)(nint)P_0 + 8uL) = System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E, 8));
					*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E) = 0L;
					System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E, 8)) = 0L;
					num = 1u;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E);
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E, 8)));
				}
				return P_0;
			}
			catch
			{
				//try-fault
				if ((num & 1) != 0)
				{
					num &= 0xFFFFFFFEu;
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E_002E_007Bdtor_007D), P_0);
				}
				throw;
			}
		}
		*(long*)P_0 = 0L;
		*(long*)((ulong)(nint)P_0 + 8uL) = 0L;
		try
		{
			num = 1u;
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
internal static class MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AMfsDumpParameters_0020_005E_003E
{
	public unsafe static shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E* Add(shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E* P_0, MarshalContext owner, MfsDumpParameters source)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		//IL_0039: Expected I, but got I8
		//IL_00b1: Expected I, but got I8
		uint num = 0u;
		if (source != null)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E);
			global::_003CModule_003E.std_002Emake_shared_003Cstruct_0020fs_003A_003Adump_003A_003Amfs_dump_parameters_003E(&shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E);
			try
			{
				try
				{
					*(int*)(*(ulong*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E)) = (int)source.Options;
					string pathInIndexDirectory = source.PathInIndexDirectory;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj);
					try
					{
						basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* right = MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E.Add(&obj, owner, pathInIndexDirectory);
						num = 2u;
						global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E) + 8), right);
						num = 0u;
					}
					catch
					{
						//try-fault
						if ((num & 2) != 0)
						{
							num &= 0xFFFFFFFDu;
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj);
						}
						throw;
					}
					try
					{
						global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
						throw;
					}
					*(long*)P_0 = *(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E);
					*(long*)((ulong)(nint)P_0 + 8uL) = System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E, 8));
					*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E) = 0L;
					System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E, 8)) = 0L;
					num |= 1;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E);
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E, 8)));
				}
				return P_0;
			}
			catch
			{
				//try-fault
				if ((num & 1) != 0)
				{
					num &= 0xFFFFFFFEu;
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E_002E_007Bdtor_007D), P_0);
				}
				throw;
			}
		}
		*(long*)P_0 = 0L;
		*(long*)((ulong)(nint)P_0 + 8uL) = 0L;
		try
		{
			num = 1u;
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
internal static class MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003APositionOccurencesDumpParameters_0020_005E_003E
{
	public unsafe static shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E* Add(shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E* P_0, MarshalContext owner, PositionOccurencesDumpParameters source)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected I4, but got Unknown
		//IL_0055: Expected I, but got I8
		uint num = 0u;
		if (source != null)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E);
			global::_003CModule_003E.std_002Emake_shared_003Cstruct_0020fs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E(&shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E);
			try
			{
				try
				{
					*(int*)(*(ulong*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E)) = (int)source.Options;
					*(long*)P_0 = *(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E);
					*(long*)((ulong)(nint)P_0 + 8uL) = System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E, 8));
					*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E) = 0L;
					System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E, 8)) = 0L;
					num = 1u;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E);
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E, 8)));
				}
				return P_0;
			}
			catch
			{
				//try-fault
				if ((num & 1) != 0)
				{
					num &= 0xFFFFFFFEu;
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E_002E_007Bdtor_007D), P_0);
				}
				throw;
			}
		}
		*(long*)P_0 = 0L;
		*(long*)((ulong)(nint)P_0 + 8uL) = 0L;
		try
		{
			num = 1u;
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
internal static class MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AIndexDumpParameters_0020_005E_003E
{
	public unsafe static shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E* Add(shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E* P_0, MarshalContext owner, IndexDumpParameters source)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected I4, but got Unknown
		//IL_0068: Expected I, but got I8
		//IL_0099: Expected I, but got I8
		//IL_00bf: Expected I, but got I8
		//IL_00f0: Expected I, but got I8
		//IL_0116: Expected I, but got I8
		//IL_0147: Expected I, but got I8
		//IL_016e: Expected I, but got I8
		//IL_01a0: Expected I, but got I8
		//IL_01c7: Expected I, but got I8
		//IL_01f9: Expected I, but got I8
		//IL_0220: Expected I, but got I8
		//IL_0252: Expected I, but got I8
		//IL_027c: Expected I, but got I8
		//IL_02b7: Expected I, but got I8
		//IL_02e1: Expected I, but got I8
		//IL_031c: Expected I, but got I8
		//IL_0349: Expected I, but got I8
		//IL_0439: Expected I, but got I8
		//IL_03db: Expected I, but got I8
		//IL_04ad: Expected I, but got I8
		//IL_046b: Expected I, but got I8
		//IL_0521: Expected I, but got I8
		//IL_0595: Expected I, but got I8
		//IL_0633: Expected I, but got I8
		//IL_06e1: Expected I, but got I8
		uint num = 0u;
		byte condition = ((source != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition != 0, "source");
		byte condition2 = ((source.Filters != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition2 != 0, "source->Filters");
		System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E);
		global::_003CModule_003E.std_002Emake_shared_003Cstruct_0020fs_003A_003Adump_003A_003Aindex_dump_parameters_003E(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E);
		try
		{
			try
			{
				*(int*)(*(ulong*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E)) = (int)source.OperationType;
				BooleanOccurencesDumpParameters booleanOccurencesParameters = source.BooleanOccurencesParameters;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E);
				try
				{
					shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E* right = MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003ABooleanOccurencesDumpParameters_0020_005E_003E.Add(&shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E, owner, booleanOccurencesParameters);
					num = 2u;
					global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E_002E_003D((shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 8), right);
					num = 0u;
				}
				catch
				{
					//try-fault
					if ((num & 2) != 0)
					{
						num &= 0xFFFFFFFDu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E);
					}
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E, 8)));
				}
				PositionOccurencesDumpParameters positionOccurencesParameters = source.PositionOccurencesParameters;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E);
				try
				{
					shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E* right2 = MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003APositionOccurencesDumpParameters_0020_005E_003E.Add(&shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E, owner, positionOccurencesParameters);
					num |= 4;
					global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E_002E_003D((shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 24), right2);
					num &= 0xFFFFFFFBu;
				}
				catch
				{
					//try-fault
					if ((num & 4) != 0)
					{
						num &= 0xFFFFFFFBu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E);
					}
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E, 8)));
				}
				DictionaryDumpParameters dictionaryDumpParameters = source.DictionaryDumpParameters;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E);
				try
				{
					shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E* right3 = MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003ADictionaryDumpParameters_0020_005E_003E.Add(&shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E, owner, dictionaryDumpParameters);
					num |= 8;
					global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E_002E_003D((shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 40), right3);
					num &= 0xFFFFFFF7u;
				}
				catch
				{
					//try-fault
					if ((num & 8) != 0)
					{
						num &= 0xFFFFFFF7u;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E);
					}
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E, 8)));
				}
				DocumentSummariesDumpParameters documentSummariesParameters = source.DocumentSummariesParameters;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E);
				try
				{
					shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E* right4 = MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003ADocumentSummariesDumpParameters_0020_005E_003E.Add(&shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E, owner, documentSummariesParameters);
					num |= 0x10;
					global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E_002E_003D((shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 56), right4);
					num &= 0xFFFFFFEFu;
				}
				catch
				{
					//try-fault
					if ((num & 0x10) != 0)
					{
						num &= 0xFFFFFFEFu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E);
					}
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E, 8)));
				}
				AttributeVectorsDumpParameters attributeVectorsParameters = source.AttributeVectorsParameters;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E);
				try
				{
					shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E* right5 = MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AAttributeVectorsDumpParameters_0020_005E_003E.Add(&shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E, owner, attributeVectorsParameters);
					num |= 0x20;
					global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E_002E_003D((shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 72), right5);
					num &= 0xFFFFFFDFu;
				}
				catch
				{
					//try-fault
					if ((num & 0x20) != 0)
					{
						num &= 0xFFFFFFDFu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E);
					}
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E, 8)));
				}
				ExclusionListDumpParameters exclusionListParameters = source.ExclusionListParameters;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E);
				try
				{
					shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E* right6 = MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AExclusionListDumpParameters_0020_005E_003E.Add(&shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E, owner, exclusionListParameters);
					num |= 0x40;
					global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E_002E_003D((shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 88), right6);
					num &= 0xFFFFFFBFu;
				}
				catch
				{
					//try-fault
					if ((num & 0x40) != 0)
					{
						num &= 0xFFFFFFBFu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E);
					}
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E, 8)));
				}
				IdMapDumpParameters idMapParameters = source.IdMapParameters;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E);
				try
				{
					shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E* right7 = MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AIdMapDumpParameters_0020_005E_003E.Add(&shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E, owner, idMapParameters);
					num |= 0x80;
					global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E_002E_003D((shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 104), right7);
					num &= 0xFFFFFF7Fu;
				}
				catch
				{
					//try-fault
					if ((num & 0x80) != 0)
					{
						num &= 0xFFFFFF7Fu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E);
					}
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E, 8)));
				}
				MfsDumpParameters mfsDumpParameters = source.MfsDumpParameters;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E);
				try
				{
					shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E* right8 = MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AMfsDumpParameters_0020_005E_003E.Add(&shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E, owner, mfsDumpParameters);
					num |= 0x100;
					global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E_002E_003D((shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 120), right8);
					num &= 0xFFFFFEFFu;
				}
				catch
				{
					//try-fault
					if ((num & 0x100) != 0)
					{
						num &= 0xFFFFFEFFu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E);
					}
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E, 8)));
				}
				string separator = source.Separator;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj);
				try
				{
					basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* right9 = MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E.Add(&obj, owner, separator);
					num |= 0x200;
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 328), right9);
					num &= 0xFFFFFDFFu;
				}
				catch
				{
					//try-fault
					if ((num & 0x200) != 0)
					{
						num &= 0xFFFFFDFFu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj);
					}
					throw;
				}
				try
				{
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				*(ulong*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 360) = source.DumpSizeLimit;
				if (source.Filters.UpdateGroups != null)
				{
					IList<string> updateGroups = source.Filters.UpdateGroups;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E obj2);
					try
					{
						vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E* right10 = MarshalContextHelper_003Cstd_003A_003Avector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CSystem_003A_003AString_0020_005E_003E_0020_005E_003E.Add(&obj2, owner, updateGroups);
						num |= 0x400;
						global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002E_003D((vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 136), right10);
						num &= 0xFFFFFBFFu;
					}
					catch
					{
						//try-fault
						if ((num & 0x400) != 0)
						{
							num &= 0xFFFFFBFFu;
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						}
						throw;
					}
					global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002E_Tidy(&obj2);
				}
				if (source.Filters.DocumentIds != null)
				{
					global::_003CModule_003E.std_002Evector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_002Ereserve((vector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 160), (ulong)source.Filters.DocumentIds.Count);
					foreach (ulong documentId in source.Filters.DocumentIds)
					{
						ulong current = documentId;
						global::_003CModule_003E.std_002Evector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_002Eemplace_back_003Cunsigned_0020__int64_003E((vector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 160), &current);
					}
				}
				string catalog = source.Filters.Catalog;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj3);
				try
				{
					basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* right11 = MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E.Add(&obj3, owner, catalog);
					num |= 0x800;
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 184), right11);
					num &= 0xFFFFF7FFu;
				}
				catch
				{
					//try-fault
					if ((num & 0x800) != 0)
					{
						num &= 0xFFFFF7FFu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj3);
					}
					throw;
				}
				try
				{
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj3);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				string wordStart = source.Filters.WordStart;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj4);
				try
				{
					basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* right12 = MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E.Add(&obj4, owner, wordStart);
					num |= 0x1000;
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 216), right12);
					num &= 0xFFFFEFFFu;
				}
				catch
				{
					//try-fault
					if ((num & 0x1000) != 0)
					{
						num &= 0xFFFFEFFFu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj4);
					}
					throw;
				}
				try
				{
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj4);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj4);
					throw;
				}
				string wordEnd = source.Filters.WordEnd;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj5);
				try
				{
					basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* right13 = MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E.Add(&obj5, owner, wordEnd);
					num |= 0x2000;
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 248), right13);
					num &= 0xFFFFDFFFu;
				}
				catch
				{
					//try-fault
					if ((num & 0x2000) != 0)
					{
						num &= 0xFFFFDFFFu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj5);
					}
					throw;
				}
				try
				{
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj5);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj5);
					throw;
				}
				*(uint*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 280) = source.Filters.WordIndexStart;
				*(uint*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 284) = source.Filters.WordIndexEnd;
				string wordPrefix = source.Filters.WordPrefix;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj6);
				try
				{
					basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* right14 = MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E.Add(&obj6, owner, wordPrefix);
					num |= 0x4000;
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 288), right14);
					num &= 0xFFFFBFFFu;
				}
				catch
				{
					//try-fault
					if ((num & 0x4000) != 0)
					{
						num &= 0xFFFFBFFFu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj6);
					}
					throw;
				}
				try
				{
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj6);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj6);
					throw;
				}
				*(bool*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 320) = source.Filters.NoExclusionList;
				*(bool*)(*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) + 321) = source.Filters.StripTenantId;
				*(long*)P_0 = *(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E);
				*(long*)((ulong)(nint)P_0 + 8uL) = System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E, 8));
				*(long*)(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E) = 0L;
				System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E, 8)) = 0L;
				num |= 1;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E);
				throw;
			}
			if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E, 8)) != 0L)
			{
				global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E, 8)));
			}
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
