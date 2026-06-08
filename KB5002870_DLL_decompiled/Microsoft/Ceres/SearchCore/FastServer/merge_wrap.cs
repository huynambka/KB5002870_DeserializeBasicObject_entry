using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using fs;
using std;

namespace Microsoft.Ceres.SearchCore.FastServer;

internal class merge_wrap(Plugin plugin, string update_group, Guid merge_guid, IList<Guid> old_guids, [MarshalAs(UnmanagedType.U1)] bool is_master)
{
	private Plugin _plugin = plugin;

	private string _update_group = update_group;

	private Guid _merge_guid = merge_guid;

	private IList<Guid> _old_guids = old_guids;

	private bool _is_master = is_master;

	public unsafe PartInfo[] Merge()
	{
		//IL_000e: Expected I8, but got I
		//IL_018e: Expected I, but got I8
		//IL_0145: Expected I, but got I8
		//IL_0074: Expected I, but got I8
		//IL_0076: Expected I8, but got I
		//IL_007f: Expected I, but got I8
		IList<Guid> list = null;
		string text = null;
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ifsplugin* plugin = plugin.get_plugin();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			Guid merge_guid = merge_guid;
			list = old_guids;
			text = update_group;
			_GUID gUID = global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cstruct_0020_GUID_002Cclass_0020System_003A_003AGuid_003E(&merge_guid);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003C_GUID_002Cstd_003A_003Aallocator_003C_GUID_003E_0020_003E obj);
			vector_003C_GUID_002Cstd_003A_003Aallocator_003C_GUID_003E_0020_003E* ptr = global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cclass_0020std_003A_003Avector_003Cstruct_0020_GUID_002Cclass_0020std_003A_003Aallocator_003Cstruct_0020_GUID_003E_0020_003E_002Cstruct_0020System_003A_003ACollections_003A_003AGeneric_003A_003AIList_003Cclass_0020System_003A_003AGuid_003E_0020_005E_003E(&obj, &list);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E obj4);
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj2);
				basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E* ptr2 = global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cclass_0020std_003A_003Abasic_string_003Cwchar_t_002Cstruct_0020std_003A_003Achar_traits_003Cwchar_t_003E_002Cclass_0020std_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002Cclass_0020System_003A_003AString_0020_005E_003E(&obj2, &text);
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E obj3);
					long num2 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*, basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, _GUID*, vector_003C_GUID_002Cstd_003A_003Aallocator_003C_GUID_003E_0020_003E*, byte, vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*>)(*(ulong*)(*(long*)plugin + 368)))((nint)plugin, &obj3, ptr2, &gUID, ptr, is_master ? ((byte)1) : ((byte)0));
					try
					{
						global::_003CModule_003E.std_002Evector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E_002E_007Bctor_007D(&obj4, (vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*)num2);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E_002E_007Bdtor_007D), &obj3);
						throw;
					}
					try
					{
						global::_003CModule_003E.std_002Evector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E_002E_Tidy(&obj3);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj2);
					throw;
				}
				try
				{
					try
					{
						global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_Tidy_deallocate(&obj2);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E_002E_007Bdtor_007D), &obj4);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003C_GUID_002Cstd_003A_003Aallocator_003C_GUID_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003C_GUID_002Cstd_003A_003Aallocator_003C_GUID_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			PartInfo[] result;
			try
			{
				global::_003CModule_003E.std_002Evector_003C_GUID_002Cstd_003A_003Aallocator_003C_GUID_003E_0020_003E_002E_Tidy(&obj);
				result = global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Ccli_003A_003Aarray_003Cclass_0020Microsoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003APartInfo_0020_005E_0020_003E_005E_002Cclass_0020std_003A_003Avector_003Cstruct_0020fs_003A_003Apart_info_002Cclass_0020std_003A_003Aallocator_003Cstruct_0020fs_003A_003Apart_info_003E_0020_003E_0020_003E(&obj4);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E_002E_007Bdtor_007D), &obj4);
				throw;
			}
			global::_003CModule_003E.std_002Evector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E_002E_Tidy(&obj4);
			return result;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num3 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new FastServerException(string.Concat(plugin.InstanceId() + ": ", global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
		finally
		{
			plugin.SubRef();
		}
		return null;
	}
}
