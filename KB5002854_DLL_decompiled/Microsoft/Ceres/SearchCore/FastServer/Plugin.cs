using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using _003CCppImplementationDetails_003E;
using Microsoft.Ceres.SearchCore.FastServer.IndexDump;
using Microsoft.Ceres.SearchCore.FastServer.Operations;
using boost;
using boost.mpl;
using boost.noncopyable_;
using boost.optional_detail;
using fastos;
using fastservermessages;
using fl.io;
using fl.util;
using fs;
using fs.query;
using msclr.interop;
using std;

namespace Microsoft.Ceres.SearchCore.FastServer;

public class Plugin : IPlugin, IDisposable
{
	private int _references;

	private unsafe ifsplugin* _plugin;

	private string _path;

	private string _instance_id;

	private IList<Property> _propertyList;

	private bool _autoFulltext;

	private bool _autoQueryable;

	private bool _autoRetrievable;

	private bool _recordQueries;

	private bool _recordIndexing;

	private IList<RankingModel> _rankModelList;

	private Dictionary<string, string> _configList;

	private Recorder _recorder;

	private string _query_mode;

	private Action<int, string, int> _seeding_requested;

	public unsafe Plugin(string path, string instance_id, Action<int, string, int> seeding_requested)
	{
		//IL_0008: Expected I8, but got I
		//IL_00b9: Expected I, but got I8
		//IL_0084: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		_seeding_requested = seeding_requested;
		base._002Ector();
		global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EDLL_002ELoad();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			ManagedAsserts.Verify<ArgumentNullException>(path != null, "path");
			ManagedAsserts.Verify<ArgumentNullException>(instance_id != null, "instance_id");
			_path = path;
			_instance_id = instance_id;
			_references = 0;
			_recorder = null;
			SetUpRecorder();
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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

	public unsafe Plugin(string path)
	{
		//IL_0008: Expected I8, but got I
		//IL_00b1: Expected I, but got I8
		//IL_0077: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		_seeding_requested = null;
		base._002Ector();
		global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EDLL_002ELoad();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			ManagedAsserts.Verify<ArgumentNullException>(path != null, "path");
			_path = path;
			_instance_id = "";
			_references = 0;
			_recorder = null;
			SetUpRecorder();
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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

	private void _007EPlugin()
	{
		Stop();
		((IDisposable)_recorder)?.Dispose();
	}

	public unsafe virtual PartInfo[] Init(IList<Property> propertyList, IList<RankingModel> rankModelList, Dictionary<string, string> configList)
	{
		//IL_0008: Expected I8, but got I
		//IL_0107: Expected I, but got I8
		//IL_00cd: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			byte condition = ((propertyList != null) ? ((byte)1) : ((byte)0));
			ManagedAsserts.Verify<ArgumentNullException>(condition != 0, "propertyList");
			byte condition2 = ((rankModelList != null) ? ((byte)1) : ((byte)0));
			ManagedAsserts.Verify<ArgumentNullException>(condition2 != 0, "rankModelList");
			_propertyList = propertyList;
			_rankModelList = rankModelList;
			_configList = configList;
			_query_mode = "full";
			if (configList.ContainsKey("query_mode"))
			{
				_query_mode = configList["query_mode"];
			}
			if (_recorder != null)
			{
				_recorder.LogInit(new Init(propertyList, rankModelList, configList));
			}
			if (!Start())
			{
				throw new Exception("Unable to init fastserver");
			}
			return GetParts();
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
		return null;
	}

	public unsafe virtual PartInfo[] GetParts()
	{
		//IL_0008: Expected I8, but got I
		//IL_00a7: Expected I, but got I8
		//IL_006d: Expected I, but got I8
		//IL_0021: Expected I, but got I8
		//IL_0023: Expected I8, but got I
		//IL_002a: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ifsplugin* plugin = get_plugin();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E obj);
			long num2 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*, vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*>)(*(ulong*)(*(long*)plugin + 184)))((nint)plugin, &obj);
			PartInfo[] result;
			try
			{
				result = global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Ccli_003A_003Aarray_003Cclass_0020Microsoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003APartInfo_0020_005E_0020_003E_005E_002Cclass_0020std_003A_003Avector_003Cstruct_0020fs_003A_003Apart_info_002Cclass_0020std_003A_003Aallocator_003Cstruct_0020fs_003A_003Apart_info_003E_0020_003E_0020_003E((vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*)num2);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			global::_003CModule_003E.std_002Evector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E_002E_Tidy(&obj);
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
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
			SubRef();
		}
		return null;
	}

	public unsafe virtual string GetPartPath(string updateGroup, Guid id)
	{
		//IL_0008: Expected I8, but got I
		//IL_01ac: Expected I, but got I8
		//IL_0167: Expected I, but got I8
		//IL_017a: Expected I, but got I8
		//IL_004a: Expected I, but got I8
		//IL_004c: Expected I8, but got I
		//IL_0055: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ManagedAsserts.Verify<ArgumentNullException>(updateGroup != null, "updateGroup");
		ifsplugin* plugin = get_plugin();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ptr2);
		try
		{
			_GUID gUID = global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cstruct_0020_GUID_002Cclass_0020System_003A_003AGuid_003E(&id);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj);
			basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E* ptr = global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cclass_0020std_003A_003Abasic_string_003Cwchar_t_002Cstruct_0020std_003A_003Achar_traits_003Cwchar_t_003E_002Cclass_0020std_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002Cclass_0020System_003A_003AString_0020_005E_003E(&obj, &updateGroup);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj3);
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj2);
				long num2 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, _GUID*, basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*>)(*(ulong*)(*(long*)plugin + 192)))((nint)plugin, &obj2, ptr, &gUID);
				try
				{
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(&obj3, (basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)num2);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj2);
					throw;
				}
				try
				{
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			string result;
			try
			{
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
				System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj4);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _String_iterator_003Cstd_003A_003A_String_val_003Cstd_003A_003A_Simple_types_003Cchar_003E_0020_003E_0020_003E obj5);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _String_iterator_003Cstd_003A_003A_String_val_003Cstd_003A_003A_Simple_types_003Cchar_003E_0020_003E_0020_003E obj6);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out allocator_003Cwchar_t_003E allocator_003Cwchar_t_003E);
				global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bctor_007D_003Cclass_0020std_003A_003A_String_iterator_003Cclass_0020std_003A_003A_String_val_003Cstruct_0020std_003A_003A_Simple_types_003Cchar_003E_0020_003E_0020_003E_002Cvoid_003E(&obj4, *global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Ebegin(&obj3, &obj5), *global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Eend(&obj3, &obj6), &allocator_003Cwchar_t_003E);
				try
				{
					result = new string(global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002Ec_str(&obj4));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj4);
					throw;
				}
				try
				{
					global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_Tidy_deallocate(&obj4);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj4);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj3);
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
			return result;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ptr2) != 0)
		{
			uint num3 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					string instance_id = _instance_id;
					exception* intPtr = ptr2;
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(instance_id, new string(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, sbyte*>)(*(ulong*)(*(long*)intPtr + 8)))((nint)intPtr))));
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
			SubRef();
		}
		return null;
	}

	public unsafe virtual void UpdateConfig(IList<Property> propertyList, IList<RankingModel> rankModelList, Dictionary<string, string> configList)
	{
		//IL_000e: Expected I8, but got I
		//IL_0200: Expected I, but got I8
		//IL_01c4: Expected I, but got I8
		//IL_019d: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		byte condition = ((propertyList != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition != 0, "propertyList");
		byte condition2 = ((rankModelList != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition2 != 0, "rankModelList");
		byte condition3 = ((configList != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition3 != 0, "configList");
		bool flag = false;
		bool flag2 = false;
		bool deepReconfiguration = GetDeepReconfiguration();
		if (_propertyList != propertyList)
		{
			flag = true;
			if (!deepReconfiguration && configList.ContainsKey("restart_on_latent_refinable_change") && configList["restart_on_latent_refinable_change"].Equals("1"))
			{
				flag2 = LatentRefinableChanged(_propertyList, propertyList);
			}
			_propertyList = propertyList;
		}
		bool flag3 = false;
		if (_rankModelList != rankModelList)
		{
			flag3 = true;
			_rankModelList = rankModelList;
		}
		bool flag4 = false;
		if (_configList != configList)
		{
			flag4 = true;
			_configList = configList;
		}
		if (!deepReconfiguration && flag4)
		{
			string text = "full";
			if (configList.ContainsKey("query_mode"))
			{
				text = configList["query_mode"];
			}
			if (text != _query_mode)
			{
				_query_mode = text;
				Restart();
				goto IL_027b;
			}
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E obj);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E obj2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E obj3);
		if (flag2)
		{
			Restart();
		}
		else
		{
			MarshalContext marshalContext2 = new MarshalContext();
			try
			{
				marshalContext = marshalContext2;
				marshalContext.Add_003Cstd_003A_003Avector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AProperty_0020_005E_003E_0020_005E_003E(&obj, _propertyList);
				try
				{
					marshalContext.Add_003Cstd_003A_003Avector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003ARankingModel_0020_005E_003E_0020_005E_003E(&obj2, _rankModelList);
					try
					{
						marshalContext.Add_003Cstd_003A_003Amap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003ADictionary_003CSystem_003A_003AString_0020_005E_002CSystem_003A_003AString_0020_005E_003E_0020_005E_003E(&obj3, _configList);
						try
						{
							if (_recorder != null)
							{
								_recorder.LogInit(new Init(propertyList, rankModelList, configList));
							}
							ifsplugin* plugin = get_plugin();
							System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
							try
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte, map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E*, byte, vector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E*, byte, vector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E*, void>)(*(ulong*)(*(long*)plugin + 16)))((nint)plugin, flag4 ? ((byte)1) : ((byte)0), &obj3, flag ? ((byte)1) : ((byte)0), &obj, flag3 ? ((byte)1) : ((byte)0), &obj2);
							}
							catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
							{
								uint num3 = 0u;
								global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
								try
								{
									try
									{
										throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
									global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num3);
								}
							}
							finally
							{
								SubRef();
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
							throw;
						}
						try
						{
							global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_Tidy((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj3));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D), &obj3);
							throw;
						}
						global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D((_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj3));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						throw;
					}
					global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E_002E_Tidy(&obj2);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E_002E_Tidy(&obj);
			}
			catch
			{
				//try-fault
				((IDisposable)marshalContext).Dispose();
				throw;
			}
			((IDisposable)marshalContext).Dispose();
		}
		goto IL_027b;
		IL_027b:
		try
		{
			try
			{
				try
				{
					try
					{
						return;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
		}
		catch
		{
			//try-fault
			((IDisposable)marshalContext).Dispose();
			throw;
		}
	}

	public unsafe static void LoadDLLs(string path)
	{
		MarshalContext marshalContext = null;
		uint num = 0u;
		MarshalContext marshalContext2 = new MarshalContext();
		try
		{
			marshalContext = marshalContext2;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E obj);
			try
			{
				basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E* intPtr = MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E.Add(&obj, marshalContext, path);
				num = 1u;
				global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EDLL_002ELoad(intPtr);
				num = 0u;
			}
			catch
			{
				//try-fault
				if ((num & 1) != 0)
				{
					num &= 0xFFFFFFFEu;
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj);
				}
				throw;
			}
			try
			{
				global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
		}
		catch
		{
			//try-fault
			((IDisposable)marshalContext).Dispose();
			throw;
		}
		((IDisposable)marshalContext).Dispose();
	}

	public static void LoadDLLsFromRegistry()
	{
		global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EDLL_002ELoad();
	}

	public virtual void SetUpRecorder([MarshalAs(UnmanagedType.U1)] bool force)
	{
		if (_recorder == null)
		{
			if (force)
			{
				_recorder = new Recorder(_path);
				_recordQueries = true;
				_recordIndexing = true;
			}
			else
			{
				SetUpRecorder();
			}
		}
	}

	public unsafe virtual void SetUpRecorder()
	{
		//IL_0032: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY01PEBD _0024ArrayType_0024_0024_0024BY01PEBD);
		*(long*)(&_0024ArrayType_0024_0024_0024BY01PEBD) = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0EL_0040DCODPELJ_0040HKEY_LOCAL_MACHINE_003F2SOFTWARE_003F2Micr_0040);
		System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01PEBD, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01PEBD, 8)) = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FA_0040CBMCGAGI_0040HKEY_LOCAL_MACHINE_003F2SOFTWARE_003F2Micr_0040);
		_recordQueries = false;
		_recordIndexing = false;
		ulong num = 0uL;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out registry_key registry_key);
		while (true)
		{
			global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(&obj, (sbyte*)(*(ulong*)((ref *(_003F*)(num * 8)) + (ref *(_003F*)(&_0024ArrayType_0024_0024_0024BY01PEBD)))));
			try
			{
				try
				{
					*(long*)(&registry_key) = 0L;
					global::_003CModule_003E.fastos_002Eregistry_key_002Eopen(&registry_key, &obj);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<noncopyable*, void>)(&global::_003CModule_003E.boost_002Enoncopyable__002Enoncopyable_002E_007Bdtor_007D), &registry_key);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			try
			{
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
				if ((byte)((*(long*)(&registry_key) != 0) ? 1u : 0u) != 0)
				{
					break;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<registry_key*, void>)(&global::_003CModule_003E.fastos_002Eregistry_key_002E_007Bdtor_007D), &registry_key);
				throw;
			}
			global::_003CModule_003E.fastos_002Eregistry_key_002E_007Bdtor_007D(&registry_key);
			num++;
			if (num >= 2)
			{
				return;
			}
		}
		try
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj2);
			global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(&obj2, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_08HIBHIEGO_0040recorder_003F_0024AA_0040));
			try
			{
				global::_003CModule_003E.fastos_002Eregistry_key_002Eread_value(&registry_key, &obj2, &flag);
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
			System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj3);
			global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(&obj3, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0P_0040LNHPCKKE_0040record_queries_003F_0024AA_0040));
			try
			{
				global::_003CModule_003E.fastos_002Eregistry_key_002Eread_value(&registry_key, &obj3, &flag2);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj3);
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
			System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj4);
			global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(&obj4, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BA_0040HGHPCAJB_0040record_indexing_003F_0024AA_0040));
			try
			{
				global::_003CModule_003E.fastos_002Eregistry_key_002Eread_value(&registry_key, &obj4, &flag3);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj4);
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
			if (flag)
			{
				flag2 = true;
				flag3 = true;
			}
			_recordQueries = flag2;
			_recordIndexing = flag3;
			if (flag || flag2 || flag3)
			{
				_recorder = new Recorder(_path);
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<registry_key*, void>)(&global::_003CModule_003E.fastos_002Eregistry_key_002E_007Bdtor_007D), &registry_key);
			throw;
		}
		global::_003CModule_003E.fastos_002Eregistry_key_002E_007Bdtor_007D(&registry_key);
	}

	public unsafe virtual IIndexer CreateIndexer()
	{
		//IL_0009: Expected I8, but got I
		//IL_00d5: Expected I, but got I8
		//IL_0099: Expected I, but got I8
		//IL_001f: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_0029: Expected I, but got I8
		//IL_0050: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ifsplugin* plugin = get_plugin();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Aiindexer_003E shared_ptr_003Cfs_003A_003Aiindexer_003E);
			long num2 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, shared_ptr_003Cfs_003A_003Aiindexer_003E*, shared_ptr_003Cfs_003A_003Aiindexer_003E*>)(*(ulong*)(*(long*)plugin + 24)))((nint)plugin, &shared_ptr_003Cfs_003A_003Aiindexer_003E);
			Indexer indexer;
			try
			{
				indexer = new Indexer(this, global::_003CModule_003E.fs_002Eindexer_impl_002Ecreate((shared_ptr_003Cfs_003A_003Aiindexer_003E*)num2));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Aiindexer_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Aiindexer_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Aiindexer_003E);
				throw;
			}
			if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Aiindexer_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Aiindexer_003E, 8)) != 0L)
			{
				global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfs_003A_003Aiindexer_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfs_003A_003Aiindexer_003E, 8)));
			}
			Recorder recorder = _recorder;
			if (recorder != null && _recordIndexing)
			{
				indexer.SetRecorder(recorder);
			}
			AddRef();
			return indexer;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num3 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
			SubRef();
		}
		return null;
	}

	public unsafe ifsplugin* get_plugin()
	{
		//Discarded unreachable code: IL_0157, IL_0195
		//IL_005f: Expected I, but got I8
		//IL_0060: Expected I8, but got I
		//IL_007f: Expected I, but got I8
		//IL_0125: Expected I, but got I8
		//IL_011f->IL0124: Incompatible stack types: I vs I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out failure_code failure_code);
		*(int*)(&failure_code) = 0;
		System.Runtime.CompilerServices.Unsafe.As<failure_code, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 4)) = 255;
		basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* pThis = (basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 8));
		global::_003CModule_003E.std_002E_String_val_003Cstd_003A_003A_Simple_types_003Cchar_003E_0020_003E_002E_007Bctor_007D((_String_val_003Cstd_003A_003A_Simple_types_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 8)));
		try
		{
			global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_init((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 8)));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), pThis);
			throw;
		}
		ifsplugin* plugin2;
		try
		{
			Monitor.Enter(_path);
			try
			{
				ifsplugin* plugin = _plugin;
				if (plugin == null)
				{
					throw new InvalidOperationException("FastServer Plugin not Initialized");
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out failure_code failure_code2);
				long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, failure_code*, failure_code*>)(*(ulong*)(*(long*)plugin + 120)))((nint)plugin, &failure_code2);
				long num2 = num;
				try
				{
					*(int*)(&failure_code) = *(int*)num;
					System.Runtime.CompilerServices.Unsafe.As<failure_code, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 4)) = *(int*)(num + 4);
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 8)), (basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)(num + 8));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<failure_code*, void>)(&global::_003CModule_003E.fs_002Efailure_code_002E_007Bdtor_007D), &failure_code2);
					throw;
				}
				basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* pThis2 = (basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code2, 8));
				try
				{
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code2, 8)));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), pThis2);
					throw;
				}
				_references++;
				plugin2 = _plugin;
			}
			finally
			{
				Monitor.Exit(_path);
				if (global::_003CModule_003E.fs_002Efailure_code_002E_002E_N(&failure_code) && _seeding_requested != null)
				{
					failure_code.severity arg = System.Runtime.CompilerServices.Unsafe.As<failure_code, failure_code.severity>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 4));
					sbyte* ptr = (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 8));
					ptr = (sbyte*)(((byte)((16uL <= (ulong)System.Runtime.CompilerServices.Unsafe.As<failure_code, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 32))) ? 1u : 0u) != 0) ? System.Runtime.CompilerServices.Unsafe.As<failure_code, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 8)) : ((ulong)(nint)ptr));
					int arg2 = *(int*)(&failure_code);
					_seeding_requested(arg2, new string(ptr), (int)arg);
				}
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<failure_code*, void>)(&global::_003CModule_003E.fs_002Efailure_code_002E_007Bdtor_007D), &failure_code);
			throw;
		}
		basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* pThis3 = (basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 8));
		try
		{
			global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 8)));
			return plugin2;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), pThis3);
			throw;
		}
	}

	public void AddRef()
	{
		Monitor.Enter(_path);
		try
		{
			_references++;
		}
		finally
		{
			Monitor.Exit(_path);
		}
	}

	public unsafe void SubRef()
	{
		//IL_0008: Expected I8, but got I
		//IL_0076: Expected I, but got I8
		//IL_0031: Expected I, but got I8
		//IL_0031: Expected I, but got I8
		//IL_0041: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		Monitor.Enter(_path);
		try
		{
			SubRefLocked();
		}
		catch when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			uint exceptionCode = (uint)Marshal.GetExceptionCode();
			return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
		}).Invoke())
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					Monitor.Exit(_path);
					global::_003CModule_003E._CxxThrowException(null, null);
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
		Monitor.Exit(_path);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe virtual bool Stop()
	{
		//IL_0008: Expected I8, but got I
		//IL_00c1: Expected I, but got I8
		//IL_0086: Expected I, but got I8
		//IL_004e: Expected I, but got I8
		//IL_0056: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		Monitor.Enter(_path);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			if (_plugin == null)
			{
				return false;
			}
			while (_references > 0)
			{
				Monitor.Wait(_path);
			}
			ifsplugin* plugin = _plugin;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)plugin + 104)))((nint)plugin);
			_plugin = null;
			global::_003CModule_003E.fs_002Edelete_fsplugin(plugin);
			return true;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
		finally
		{
			Monitor.Exit(_path);
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe virtual bool Start()
	{
		//IL_0013: Expected I8, but got I
		//IL_023b: Expected I, but got I8
		//IL_01ff: Expected I, but got I8
		//IL_0153: Expected I, but got I8
		MarshalContext marshalContext = null;
		string text = null;
		string text2 = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		Monitor.Enter(_path);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			if (_plugin != null)
			{
				throw new InvalidOperationException("FastServer Plugin already Initialized");
			}
			MarshalContext marshalContext2 = new MarshalContext();
			bool flag;
			try
			{
				marshalContext = marshalContext2;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E obj);
				marshalContext.Add_003Cstd_003A_003Avector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AProperty_0020_005E_003E_0020_005E_003E(&obj, _propertyList);
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E obj2);
					marshalContext.Add_003Cstd_003A_003Amap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003ADictionary_003CSystem_003A_003AString_0020_005E_002CSystem_003A_003AString_0020_005E_003E_0020_005E_003E(&obj2, _configList);
					try
					{
						text = _path;
						marshal_context mc = marshalContext.mc;
						char* ptr = marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text, mc._clean_up_list);
						text2 = _instance_id;
						marshal_context mc2 = marshalContext.mc;
						char* ptr2 = marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text2, mc2._clean_up_list);
						System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj3);
						global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bctor_007D(&obj3, ptr2);
						try
						{
							System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj4);
							global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bctor_007D(&obj4, ptr);
							try
							{
								_plugin = global::_003CModule_003E.fs_002Ecreate_fsplugin_ptr(&obj4, &obj3, &obj, &obj2);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj4);
								throw;
							}
							try
							{
								global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_Tidy_deallocate(&obj4);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj4);
								throw;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj3);
							throw;
						}
						try
						{
							global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_Tidy_deallocate(&obj3);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
							throw;
						}
						flag = true;
						if (_plugin != null)
						{
							IList<RankingModel> rankModelList = _rankModelList;
							System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E obj5);
							try
							{
								MarshalContextHelper_003Cstd_003A_003Avector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003ARankingModel_0020_005E_003E_0020_005E_003E.Add(&obj5, marshalContext, rankModelList);
								num = 4u;
								ifsplugin* plugin = _plugin;
								System.Runtime.CompilerServices.Unsafe.SkipInit(out restart_t restart_t);
								flag = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, vector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E*, restart_t, byte>)(*(ulong*)(*(long*)plugin + 8)))((nint)plugin, &obj5, *global::_003CModule_003E.fs_002Erestart_t_002Eno(&restart_t)) != 0;
								num = 0u;
							}
							catch
							{
								//try-fault
								if ((num & 4) != 0)
								{
									num &= 0xFFFFFFFBu;
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj5);
								}
								throw;
							}
							global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E_002E_Tidy(&obj5);
						}
						bool flag2 = flag;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						throw;
					}
					try
					{
						global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_Tidy((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj2));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						throw;
					}
					global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D((_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj2));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E_002E_Tidy(&obj);
			}
			catch
			{
				//try-fault
				((IDisposable)marshalContext).Dispose();
				throw;
			}
			((IDisposable)marshalContext).Dispose();
			return flag;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num3 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
			try
			{
				try
				{
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num3);
			}
		}
		finally
		{
			Monitor.Exit(_path);
		}
		return false;
	}

	public unsafe virtual int Lookup(byte[] queryBuffer, long generationId, out byte[] resultBuffer, out byte[] refineBuffer, long maxNumHitsToReturn, long offsetInResultSet, [MarshalAs(UnmanagedType.U1)] bool enableRankLog, string ranking_model, string aggrspec, string sortspec, string defaultIndex, [MarshalAs(UnmanagedType.U1)] bool skiplistEnabled, [MarshalAs(UnmanagedType.U1)] bool precalcEnabled, TimeSpan timeout, Dictionary<string, string> perQueryFlights, string docACLs, [MarshalAs(UnmanagedType.U1)] bool expectSecurityTrimming, byte[] filterQueryBuffer, string dynamicContextLists)
	{
		//IL_000e: Expected I8, but got I
		//IL_07ea: Expected I, but got I8
		//IL_07ae: Expected I, but got I8
		//IL_0209: Expected I, but got I8
		//IL_0209: Expected I, but got I8
		//IL_020b: Expected I8, but got I
		//IL_022f: Expected I, but got I8
		//IL_022f: Expected I, but got I8
		//IL_0231: Expected I8, but got I
		//IL_02c7: Expected I, but got I8
		//IL_02c7: Expected I, but got I8
		//IL_0325: Expected I, but got I8
		//IL_0325: Expected I, but got I8
		//IL_039f: Expected I, but got I8
		//IL_039f: Expected I, but got I8
		//IL_03bb: Expected I, but got I8
		//IL_03bb: Expected I, but got I8
		//IL_03bd: Expected I8, but got I
		//IL_0353: Expected I, but got I8
		//IL_0353: Expected I, but got I8
		//IL_03c6: Expected I, but got I8
		//IL_0405: Expected I, but got I8
		//IL_040f: Expected I, but got I8
		//IL_0430: Expected I, but got I8
		//IL_05e0: Expected I, but got I8
		//IL_05e2: Expected I8, but got I
		//IL_05eb: Expected I, but got I8
		//IL_0653: Expected I, but got I8
		//IL_065e: Expected I, but got I8
		//IL_06bd: Expected I, but got I8
		//IL_0500: Expected I, but got I8
		//IL_0523: Expected I, but got I8
		//IL_074f: Expected I, but got I8
		//IL_0787: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		byte condition = ((queryBuffer != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition != 0, "queryBuffer");
		ManagedAsserts.Verify<ArgumentNullException>(aggrspec != null, "aggrspec");
		ManagedAsserts.Verify<ArgumentNullException>(sortspec != null, "sortspec");
		ManagedAsserts.Verify<ArgumentNullException>(defaultIndex != null, "defaultIndex");
		ManagedAsserts.Verify<ArgumentNullException>(ranking_model != null, "rankingModel");
		byte condition2 = ((perQueryFlights != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition2 != 0, "perQueryFlights");
		if (!CheckedCasts.TryCast_003Cunsigned_0020__int64_002C__int64_003E(generationId))
		{
			ManagedAsserts.VerifyArgumentRange(condition: false, "generationId", generationId, "Failed to convert 'generationId' to 'uint64_t'.");
		}
		if (!CheckedCasts.TryCast_003Cunsigned_0020__int64_002C__int64_003E(maxNumHitsToReturn))
		{
			ManagedAsserts.VerifyArgumentRange(condition: false, "maxNumHitsToReturn", maxNumHitsToReturn, "Failed to convert 'maxNumHitsToReturn' to 'size_t'.");
		}
		if (!CheckedCasts.TryCast_003Cunsigned_0020__int64_002C__int64_003E(offsetInResultSet))
		{
			ManagedAsserts.VerifyArgumentRange(condition: false, "offsetInResult", offsetInResultSet, "Failed to convert 'offsetInResult' to 'size_t'.");
		}
		ManagedAsserts.Verify<ArgumentNullException>(docACLs != null, "docACLs");
		if (_recorder != null && _recordQueries)
		{
			_recorder.LogQuery(new Query(queryBuffer, generationId, maxNumHitsToReturn, offsetInResultSet, enableRankLog, ranking_model, aggrspec, sortspec, defaultIndex, skiplistEnabled, precalcEnabled, perQueryFlights, timeout, docACLs, expectSecurityTrimming, filterQueryBuffer, dynamicContextLists));
		}
		MarshalContext marshalContext2 = new MarshalContext();
		byte b = 0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
		byte b2;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E obj);
		byte b3;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj2);
		byte b4;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj3);
		byte b5;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj4);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj5);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E obj6);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj7);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj8);
		byte b10;
		try
		{
			marshalContext = marshalContext2;
			marshalContext.Add_003Cfl_003A_003Autil_003A_003Abyte_buffer_002Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E(&byte_buffer, queryBuffer);
			b2 = 0;
			try
			{
				marshalContext.Add_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002C__int64_003E(&obj, generationId);
				b3 = 0;
				try
				{
					ulong num3 = CheckedCasts.Cast_003Cunsigned_0020__int64_002C__int64_003E(maxNumHitsToReturn);
					ulong num4 = CheckedCasts.Cast_003Cunsigned_0020__int64_002C__int64_003E(offsetInResultSet);
					marshalContext.Add_003Cstd_003A_003Abasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj2, ranking_model);
					b4 = 0;
					try
					{
						marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj3, aggrspec);
						b5 = 0;
						try
						{
							marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj4, sortspec);
							byte b6 = 0;
							try
							{
								marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj5, defaultIndex);
								byte b7 = 0;
								try
								{
									double totalSeconds = timeout.TotalSeconds;
									marshalContext.Add_003Cstd_003A_003Amap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003ADictionary_003CSystem_003A_003AString_0020_005E_002CSystem_003A_003AString_0020_005E_003E_0020_005E_003E(&obj6, perQueryFlights);
									byte b8 = 0;
									try
									{
										marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj7, _instance_id);
										byte b9 = 0;
										try
										{
											marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj8, docACLs);
											b10 = 0;
											try
											{
												ifsplugin* plugin = get_plugin();
												try
												{
													int result3;
													System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
													try
													{
														System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiquery_003E shared_ptr_003Cfastservermessages_003A_003Aiquery_003E);
														global::_003CModule_003E.fastservermessages_002Epacker_002Eunpack_query(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, (input_stream*)((ref *(_003F*)(*(int*)(*(long*)(&byte_buffer) + 12))) + (ref *(_003F*)(&byte_buffer))));
														try
														{
															long num5 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)) + 128)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)));
															System.Runtime.CompilerServices.Unsafe.SkipInit(out _GUID gUID);
															// IL cpblk instruction
															System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref gUID, num5, 16);
															System.Runtime.CompilerServices.Unsafe.SkipInit(out @params obj9);
															global::_003CModule_003E.fs_002Equery_002Eparams_002E_007Bctor_007D(&obj9);
															try
															{
																long num6 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)) + 64)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)));
																// IL cpblk instruction
																System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref obj9, num6, 16);
																global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 424)), &obj7);
																System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E obj10);
																*(long*)(&obj10) = *(long*)(&obj);
																id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E* ptr = &obj10;
																try
																{
																	System.Runtime.CompilerServices.Unsafe.As<@params, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 48)) = *(long*)(&obj10);
																}
																catch
																{
																	//try-fault
																	global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj10);
																	throw;
																}
																System.Runtime.CompilerServices.Unsafe.SkipInit(out pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E obj11);
																global::_003CModule_003E.fs_002Equery_002Ecreate(&obj11, &shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, &obj5);
																try
																{
																	global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002E_003D((shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 64)), (shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*)(&obj11));
																	global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_002E_003D((vector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 96)), (vector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 16)));
																	System.Runtime.CompilerServices.Unsafe.As<@params, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 120)) = num3;
																	System.Runtime.CompilerServices.Unsafe.As<@params, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 128)) = num4;
																	System.Runtime.CompilerServices.Unsafe.As<@params, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 136)) = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)) + 176)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)));
																	System.Runtime.CompilerServices.Unsafe.As<@params, bool>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 272)) = enableRankLog;
																	System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj12);
																	basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* right = global::_003CModule_003E.util_002Eguid_002Eguid_to_real_string(&obj12, &gUID);
																	try
																	{
																		global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 16)), right);
																	}
																	catch
																	{
																		//try-fault
																		global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj12);
																		throw;
																	}
																	try
																	{
																		global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj12);
																	}
																	catch
																	{
																		//try-fault
																		global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj12);
																		throw;
																	}
																	vector_003Cstd_003A_003Ashared_ptr_003Cfastservermessages_003A_003Aimodel_term_frequencies_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfastservermessages_003A_003Aimodel_term_frequencies_003E_0020_003E_0020_003E* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, vector_003Cstd_003A_003Ashared_ptr_003Cfastservermessages_003A_003Aimodel_term_frequencies_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfastservermessages_003A_003Aimodel_term_frequencies_003E_0020_003E_0020_003E*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)) + 88)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)));
																	vector_003Cstd_003A_003Ashared_ptr_003Cfastservermessages_003A_003Aimodel_term_frequencies_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfastservermessages_003A_003Aimodel_term_frequencies_003E_0020_003E_0020_003E* ptr3 = (vector_003Cstd_003A_003Ashared_ptr_003Cfastservermessages_003A_003Aimodel_term_frequencies_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfastservermessages_003A_003Aimodel_term_frequencies_003E_0020_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 392));
																	if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 392)) != ptr2)
																	{
																		global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cfastservermessages_003A_003Aimodel_term_frequencies_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfastservermessages_003A_003Aimodel_term_frequencies_003E_0020_003E_0020_003E_002Eassign_003Cclass_0020std_003A_003Ashared_ptr_003Cclass_0020fastservermessages_003A_003Aimodel_term_frequencies_003E_0020_002A_002Cvoid_003E((vector_003Cstd_003A_003Ashared_ptr_003Cfastservermessages_003A_003Aimodel_term_frequencies_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfastservermessages_003A_003Aimodel_term_frequencies_003E_0020_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 392)), (shared_ptr_003Cfastservermessages_003A_003Aimodel_term_frequencies_003E*)(*(ulong*)ptr2), (shared_ptr_003Cfastservermessages_003A_003Aimodel_term_frequencies_003E*)(*(ulong*)((ulong)(nint)ptr2 + 8uL)));
																	}
																	global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 144)), &obj3);
																	global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 176)), &obj4);
																	global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 240)), &obj5);
																	global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 208)), ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)) + 160)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E))));
																	System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E);
																	long num7 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E*, shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)) + 144)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)), &shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E);
																	try
																	{
																		System.Runtime.CompilerServices.Unsafe.SkipInit(out map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E obj13);
																		map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E* right2 = global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EAN_4EE85484_CD5A_4B4B_ACDF_62D69C276B37_002Econvert(&obj13, (shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E*)num7);
																		try
																		{
																			global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_003D((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 320)), (_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)right2);
																		}
																		catch
																		{
																			//try-fault
																			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj13);
																			throw;
																		}
																		try
																		{
																			global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_Tidy((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj13));
																		}
																		catch
																		{
																			//try-fault
																			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D), &obj13);
																			throw;
																		}
																		_Tree_node_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E* ptr4 = (_Tree_node_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E*)(*(ulong*)(&obj13));
																		global::_003CModule_003E.std_002E_Tree_node_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E_002E_Freenode0_003Cclass_0020std_003A_003Aallocator_003Cstruct_0020std_003A_003A_Tree_node_003Cstruct_0020std_003A_003Apair_003Cclass_0020std_003A_003Abasic_string_003Cchar_002Cstruct_0020std_003A_003Achar_traits_003Cchar_003E_002Cclass_0020std_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cclass_0020std_003A_003Abasic_string_003Cchar_002Cstruct_0020std_003A_003Achar_traits_003Cchar_003E_002Cclass_0020std_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E_0020_003E_0020_003E((allocator_003Cstd_003A_003A_Tree_node_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E_0020_003E*)(&obj13), (_Tree_node_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E*)(*(ulong*)(&obj13)));
																	}
																	catch
																	{
																		//try-fault
																		global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E);
																		throw;
																	}
																	if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E, 8)) != 0L)
																	{
																		global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E, 8)));
																	}
																	System.Runtime.CompilerServices.Unsafe.As<@params, bool>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 368)) = skiplistEnabled;
																	System.Runtime.CompilerServices.Unsafe.As<@params, bool>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 369)) = precalcEnabled;
																	System.Runtime.CompilerServices.Unsafe.As<@params, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 360)) = totalSeconds;
																	global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_003D((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 464)), (_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj6));
																	global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 480)), &obj8);
																	System.Runtime.CompilerServices.Unsafe.As<@params, bool>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 512)) = expectSecurityTrimming;
																	resultBuffer = null;
																	refineBuffer = null;
																	if (filterQueryBuffer != null)
																	{
																		System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer2);
																		marshalContext.Add_003Cfl_003A_003Autil_003A_003Abyte_buffer_002Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E(&byte_buffer2, filterQueryBuffer);
																		try
																		{
																			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiquery_003E shared_ptr_003Cfastservermessages_003A_003Aiquery_003E2);
																			global::_003CModule_003E.fastservermessages_002Epacker_002Eunpack_query(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E2, (input_stream*)((ref *(_003F*)(*(int*)(*(long*)(&byte_buffer2) + 12))) + (ref *(_003F*)(&byte_buffer2))));
																			try
																			{
																				System.Runtime.CompilerServices.Unsafe.SkipInit(out pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E obj14);
																				global::_003CModule_003E.fs_002Equery_002Ecreate(&obj14, &shared_ptr_003Cfastservermessages_003A_003Aiquery_003E2, &obj5);
																				try
																				{
																					global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002E_003D((shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 80)), (shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*)(&obj14));
																				}
																				catch
																				{
																					//try-fault
																					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Epair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj14);
																					throw;
																				}
																				try
																				{
																					global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_002E_Tidy((vector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj14, 16)));
																				}
																				catch
																				{
																					//try-fault
																					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002E_007Bdtor_007D), &obj14);
																					throw;
																				}
																				if (System.Runtime.CompilerServices.Unsafe.As<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj14, 8)) != 0L)
																				{
																					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj14, 8)));
																				}
																			}
																			catch
																			{
																				//try-fault
																				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiquery_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiquery_003E2);
																				throw;
																			}
																			if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E2, 8)) != 0L)
																			{
																				global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E2, 8)));
																			}
																		}
																		catch
																		{
																			//try-fault
																			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer2);
																			throw;
																		}
																		global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer2);
																	}
																	if (dynamicContextLists != null)
																	{
																		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj15);
																		marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj15, dynamicContextLists);
																		try
																		{
																			System.Runtime.CompilerServices.Unsafe.SkipInit(out map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_0020_003E_0020_003E_0020_003E obj16);
																			global::_003CModule_003E.ranking_002Eparsing_002Eparse_dynamic_context_lists(&obj16, &obj15);
																			try
																			{
																				global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_003D((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 344)), (_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj16));
																			}
																			catch
																			{
																				//try-fault
																				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj16);
																				throw;
																			}
																			try
																			{
																				global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_Tidy((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj16));
																			}
																			catch
																			{
																				//try-fault
																				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D), &obj16);
																				throw;
																			}
																			global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D((_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cdouble_003E_0020_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj16));
																		}
																		catch
																		{
																			//try-fault
																			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj15);
																			throw;
																		}
																		try
																		{
																			global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj15);
																		}
																		catch
																		{
																			//try-fault
																			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj15);
																			throw;
																		}
																	}
																	System.Runtime.CompilerServices.Unsafe.SkipInit(out result result);
																	long num8 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, result*, @params*, char*, result*>)(*(ulong*)(*(long*)plugin + 216)))((nint)plugin, &result, &obj9, global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002Ec_str(&obj2));
																	System.Runtime.CompilerServices.Unsafe.SkipInit(out result result2);
																	try
																	{
																		global::_003CModule_003E.fs_002Eresult_002E_007Bctor_007D(&result2, (result*)num8);
																	}
																	catch
																	{
																		//try-fault
																		global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<result*, void>)(&global::_003CModule_003E.fs_002Eresult_002E_007Bdtor_007D), &result);
																		throw;
																	}
																	try
																	{
																		global::_003CModule_003E.fs_002Eresult_002E_007Bdtor_007D(&result);
																		System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E obj17);
																		id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E* ptr5 = &obj17;
																		*(long*)(&obj17) = *(long*)(&obj);
																		System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer3);
																		global::_003CModule_003E.fs_002Eresult_002Eto_cheetah_buffer(&result2, &byte_buffer3, (_GUID*)(&obj9), num3, num4, &obj17, System.Runtime.CompilerServices.Unsafe.As<@params, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 136)), (basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 176)));
																		try
																		{
																			ulong num9 = System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer3, 40));
																			resultBuffer = new byte[CheckedCasts.Cast_003Cint_002Cunsigned_0020__int64_003E(System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer3, 40)))];
																			sbyte* ptr6 = (sbyte*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer3, 16));
																			IntPtr source = (IntPtr)(void*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer3, 16));
																			byte[] array = resultBuffer;
																			Marshal.Copy(source, array, 0, array.Length);
																			vector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* ptr7 = (vector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref result2, 304));
																			ulong num10 = (ulong)(System.Runtime.CompilerServices.Unsafe.As<result, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref result2, 312)) - System.Runtime.CompilerServices.Unsafe.As<result, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref result2, 304)));
																			if (num10 != 0)
																			{
																				vector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* ptr8 = (vector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref result2, 304));
																				ulong source2 = num10;
																				refineBuffer = new byte[CheckedCasts.Cast_003Cint_002Cunsigned_0020__int64_003E(source2)];
																				IntPtr source3 = (IntPtr)(void*)System.Runtime.CompilerServices.Unsafe.As<result, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref result2, 304));
																				byte[] array2 = refineBuffer;
																				Marshal.Copy(source3, array2, 0, array2.Length);
																			}
																			uint num11 = System.Runtime.CompilerServices.Unsafe.As<result, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref result2, 412));
																			result3 = System.Runtime.CompilerServices.Unsafe.As<result, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref result2, 412));
																		}
																		catch
																		{
																			//try-fault
																			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer3);
																			throw;
																		}
																		global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer3);
																	}
																	catch
																	{
																		//try-fault
																		global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<result*, void>)(&global::_003CModule_003E.fs_002Eresult_002E_007Bdtor_007D), &result2);
																		throw;
																	}
																	global::_003CModule_003E.fs_002Eresult_002E_007Bdtor_007D(&result2);
																}
																catch
																{
																	//try-fault
																	global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Epair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj11);
																	throw;
																}
																try
																{
																	global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_002E_Tidy((vector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 16)));
																}
																catch
																{
																	//try-fault
																	global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002E_007Bdtor_007D), &obj11);
																	throw;
																}
																if (System.Runtime.CompilerServices.Unsafe.As<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 8)) != 0L)
																{
																	global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 8)));
																}
															}
															catch
															{
																//try-fault
																global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<@params*, void>)(&global::_003CModule_003E.fs_002Equery_002Eparams_002E_007Bdtor_007D), &obj9);
																throw;
															}
															global::_003CModule_003E.fs_002Equery_002Eparams_002E_007Bdtor_007D(&obj9);
														}
														catch
														{
															//try-fault
															global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiquery_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiquery_003E);
															throw;
														}
														if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, 8)) != 0L)
														{
															global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, 8)));
														}
													}
													catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
													{
														uint num12 = 0u;
														global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
														try
														{
															try
															{
																throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
															}
															catch when (((Func<bool>)delegate
															{
																// Could not convert BlockContainer to single expression
																num12 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
																return (byte)num12 != 0;
															}).Invoke())
															{
															}
															if (num12 != 0)
															{
																throw;
															}
														}
														finally
														{
															global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num12);
														}
														goto end_IL_01e1;
													}
													b10 = 1;
													try
													{
														global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj8);
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj8);
														throw;
													}
													b9 = 1;
													try
													{
														global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj7);
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj7);
														throw;
													}
													b8 = 1;
													try
													{
														global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_Tidy((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj6));
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D), &obj6);
														throw;
													}
													global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D((_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj6));
													b7 = 1;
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
													b6 = 1;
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
													b5 = 1;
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
													b4 = 1;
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
													b3 = 1;
													b2 = 1;
													global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
													b = 1;
													((IDisposable)marshalContext).Dispose();
													return result3;
													end_IL_01e1:;
												}
												finally
												{
													SubRef();
												}
											}
											catch
											{
												//try-fault
												if (b10 == 0)
												{
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj8);
												}
												throw;
											}
											try
											{
												global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj8);
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj8);
												throw;
											}
										}
										catch
										{
											//try-fault
											if (b9 == 0)
											{
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj7);
											}
											throw;
										}
										try
										{
											global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj7);
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj7);
											throw;
										}
									}
									catch
									{
										//try-fault
										if (b8 == 0)
										{
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj6);
										}
										throw;
									}
									try
									{
										global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_Tidy((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj6));
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D), &obj6);
										throw;
									}
									global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D((_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj6));
								}
								catch
								{
									//try-fault
									if (b7 == 0)
									{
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
							}
							catch
							{
								//try-fault
								if (b6 == 0)
								{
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
						}
						catch
						{
							//try-fault
							if (b5 == 0)
							{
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
					}
					catch
					{
						//try-fault
						if (b4 == 0)
						{
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						}
						throw;
					}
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
					if (b3 == 0)
					{
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj);
					}
					throw;
				}
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
				}
				throw;
			}
			global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
		((IDisposable)marshalContext).Dispose();
		b10 = 0;
		try
		{
			byte b9 = 0;
			try
			{
				byte b8 = 0;
				try
				{
					byte b7 = 0;
					try
					{
						byte b6 = 0;
						try
						{
							b5 = 0;
							try
							{
								b4 = 0;
								try
								{
									b3 = 0;
									try
									{
										b2 = 0;
										try
										{
											b = 0;
											try
											{
												return 0;
											}
											catch
											{
												//try-fault
												if (b10 == 0)
												{
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj8);
												}
												throw;
											}
										}
										catch
										{
											//try-fault
											if (b9 == 0)
											{
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj7);
											}
											throw;
										}
									}
									catch
									{
										//try-fault
										if (b8 == 0)
										{
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj6);
										}
										throw;
									}
								}
								catch
								{
									//try-fault
									if (b7 == 0)
									{
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj5);
									}
									throw;
								}
							}
							catch
							{
								//try-fault
								if (b6 == 0)
								{
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj4);
								}
								throw;
							}
						}
						catch
						{
							//try-fault
							if (b5 == 0)
							{
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj3);
							}
							throw;
						}
					}
					catch
					{
						//try-fault
						if (b4 == 0)
						{
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						}
						throw;
					}
				}
				catch
				{
					//try-fault
					if (b3 == 0)
					{
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj);
					}
					throw;
				}
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
				}
				throw;
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
	}

	public unsafe virtual byte[] DocSums(byte[] queryBuffer, byte[] requestBuffer, long generationId, TimeSpan timeout)
	{
		//IL_000e: Expected I8, but got I
		//IL_02bd: Expected I, but got I8
		//IL_0281: Expected I, but got I8
		//IL_036d: Expected I, but got I8
		//IL_03ae: Expected I, but got I8
		//IL_03d5: Expected I, but got I8
		//IL_013b: Expected I, but got I8
		//IL_013b: Expected I, but got I8
		//IL_0167: Expected I, but got I8
		//IL_0167: Expected I, but got I8
		//IL_0174: Expected I, but got I8
		//IL_0174: Expected I, but got I8
		//IL_0199: Expected I, but got I8
		//IL_019b: Expected I8, but got I
		//IL_01b4: Expected I, but got I8
		//IL_01db: Expected I, but got I8
		//IL_01e5: Expected I, but got I8
		//IL_01d6: Expected I, but got I8
		//IL_0208: Expected I, but got I8
		//IL_0213: Expected I, but got I8
		//IL_025a: Expected I, but got I8
		//IL_02d6: Expected I, but got I8
		//IL_0303: Expected I, but got I8
		//IL_0317: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		byte condition = ((queryBuffer != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition != 0, "queryBuffer");
		byte condition2 = ((requestBuffer != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition2 != 0, "requestBuffer");
		if (!CheckedCasts.TryCast_003Cunsigned_0020__int64_002C__int64_003E(generationId))
		{
			ManagedAsserts.VerifyArgumentRange(condition: false, "generationId", generationId, "Failed to convert 'generationId' to 'uint64_t'.");
		}
		if (_recorder != null && _recordQueries)
		{
			_recorder.LogDocSumT(new DocSumT(queryBuffer, requestBuffer, generationId, timeout));
		}
		MarshalContext marshalContext2 = new MarshalContext();
		byte b = 0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
		byte b2;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer2);
		byte b3;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E obj);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiquery_003E shared_ptr_003Cfastservermessages_003A_003Aiquery_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E obj3);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E);
		byte b7;
		try
		{
			marshalContext = marshalContext2;
			marshalContext.Add_003Cfl_003A_003Autil_003A_003Abyte_buffer_002Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E(&byte_buffer, queryBuffer);
			b2 = 0;
			try
			{
				marshalContext.Add_003Cfl_003A_003Autil_003A_003Abyte_buffer_002Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E(&byte_buffer2, requestBuffer);
				b3 = 0;
				try
				{
					marshalContext.Add_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002C__int64_003E(&obj, generationId);
					byte b4 = 0;
					try
					{
						double totalSeconds = timeout.TotalSeconds;
						global::_003CModule_003E.fastservermessages_002Epacker_002Eunpack_query(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, (input_stream*)((ref *(_003F*)(*(int*)(*(long*)(&byte_buffer) + 12))) + (ref *(_003F*)(&byte_buffer))));
						byte b5 = 0;
						try
						{
							System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj2);
							global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(&obj2, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_07ICAJMOAO_0040content_003F_0024AA_0040));
							try
							{
								global::_003CModule_003E.fs_002Equery_002Ecreate(&obj3, &shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, &obj2);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj2);
								throw;
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out byte b6);
							try
							{
								b6 = 0;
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
								global::_003CModule_003E.fastservermessages_002Epacker_002Eunpack_doc_sum_request(&shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E, (input_stream*)((ref *(_003F*)(*(int*)(*(long*)(&byte_buffer2) + 12))) + (ref *(_003F*)(&byte_buffer2))));
								b7 = 0;
								try
								{
									if ((byte)((global::_003CModule_003E.IsEqualGUID(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E)) + 64)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E))), (_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.GUID_NULL)) != 0) ? 1u : 0u) != 0)
									{
										long num3 = *(long*)(&shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E);
										((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*, void>)(*(ulong*)(*(long*)num3 + 72)))((nint)num3, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)) + 64)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E))));
									}
									ifsplugin* plugin = get_plugin();
									try
									{
										byte[] result;
										System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
										try
										{
											System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E);
											long num4 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E*, id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E*, double, shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*, byte, shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E*>)(*(ulong*)(*(long*)plugin + 224)))((nint)plugin, &shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E, &obj, &shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E, totalSeconds, (shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*)(&obj3), 1);
											long num5 = num4;
											System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E2);
											try
											{
												*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E2) = 0L;
												System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E2, 8)) = 0L;
												global::_003CModule_003E.std_002E_Ptr_base_003Cfastservermessages_003A_003Aidoc_sums_003E_002E_Copy_construct_from_003Cclass_0020fastservermessages_003A_003Aidoc_sums_003E((_Ptr_base_003Cfastservermessages_003A_003Aidoc_sums_003E*)(&shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E2), (shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E*)num4);
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E);
												throw;
											}
											try
											{
												if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E, 8)) != 0L)
												{
													global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E, 8)));
												}
												idoc_sums* ptr = (idoc_sums*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E2));
												System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer3);
												global::_003CModule_003E.fastservermessages_002Epacker_002Epack(&byte_buffer3, (iserializable*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E2)));
												try
												{
													ulong num6 = System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer3, 40));
													byte[] array = new byte[CheckedCasts.Cast_003Cint_002Cunsigned_0020__int64_003E(System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer3, 40)))];
													sbyte* ptr2 = (sbyte*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer3, 16));
													Marshal.Copy((IntPtr)(void*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer3, 16)), array, 0, array.Length);
													result = array;
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer3);
													throw;
												}
												global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer3);
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E2);
												throw;
											}
											if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E2, 8)) != 0L)
											{
												global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aidoc_sums_003E2, 8)));
											}
										}
										catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
										{
											uint num7 = 0u;
											global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
											try
											{
												try
												{
													throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
												}
												catch when (((Func<bool>)delegate
												{
													// Could not convert BlockContainer to single expression
													num7 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
													return (byte)num7 != 0;
												}).Invoke())
												{
												}
												if (num7 != 0)
												{
													throw;
												}
											}
											finally
											{
												global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num7);
											}
											goto end_IL_017c;
										}
										if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E, 8)) != 0L)
										{
											global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E, 8)));
										}
										b6 = 1;
										try
										{
											global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_002E_Tidy((vector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 16)));
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002E_007Bdtor_007D), &obj3);
											throw;
										}
										if (System.Runtime.CompilerServices.Unsafe.As<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8)) != 0L)
										{
											global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8)));
											b5 = 1;
										}
										if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, 8)) != 0L)
										{
											global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, 8)));
											b4 = 1;
											b3 = 1;
										}
										global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer2);
										b2 = 1;
										global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
										b = 1;
										((IDisposable)marshalContext).Dispose();
										return result;
										end_IL_017c:;
									}
									finally
									{
										SubRef();
									}
								}
								catch
								{
									//try-fault
									if (b7 == 0)
									{
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E);
									}
									throw;
								}
								if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E, 8)) != 0L)
								{
									global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E, 8)));
								}
							}
							catch
							{
								//try-fault
								if (b6 == 0)
								{
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Epair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
								}
								throw;
							}
							try
							{
								global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_002E_Tidy((vector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 16)));
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002E_007Bdtor_007D), &obj3);
								throw;
							}
							if (System.Runtime.CompilerServices.Unsafe.As<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8)) != 0L)
							{
								global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8)));
							}
						}
						catch
						{
							//try-fault
							if (b5 == 0)
							{
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiquery_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiquery_003E);
							}
							throw;
						}
						if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, 8)) != 0L)
						{
							global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, 8)));
						}
					}
					catch
					{
						//try-fault
						if (b4 == 0)
						{
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj);
						}
						throw;
					}
				}
				catch
				{
					//try-fault
					if (b3 == 0)
					{
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer2);
					}
					throw;
				}
				global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer2);
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
				}
				throw;
			}
			global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
		((IDisposable)marshalContext).Dispose();
		b7 = 0;
		try
		{
			byte b6 = 0;
			try
			{
				byte b5 = 0;
				try
				{
					byte b4 = 0;
					try
					{
						b3 = 0;
						try
						{
							b2 = 0;
							try
							{
								b = 0;
								try
								{
									return null;
								}
								catch
								{
									//try-fault
									if (b7 == 0)
									{
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aidoc_sum_request_003E);
									}
									throw;
								}
							}
							catch
							{
								//try-fault
								if (b6 == 0)
								{
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Epair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
								}
								throw;
							}
						}
						catch
						{
							//try-fault
							if (b5 == 0)
							{
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiquery_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiquery_003E);
							}
							throw;
						}
					}
					catch
					{
						//try-fault
						if (b4 == 0)
						{
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj);
						}
						throw;
					}
				}
				catch
				{
					//try-fault
					if (b3 == 0)
					{
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer2);
					}
					throw;
				}
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
				}
				throw;
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
	}

	public unsafe virtual byte[] Refiners(byte[] queryBuffer, long generationId, string aggrspec, TimeSpan timeout, Dictionary<string, string> perQueryFlights, string docACLs, [MarshalAs(UnmanagedType.U1)] bool expectSecurityTrimming)
	{
		//IL_000e: Expected I8, but got I
		//IL_051f: Expected I, but got I8
		//IL_04df: Expected I, but got I8
		//IL_011a: Expected I, but got I8
		//IL_011a: Expected I, but got I8
		//IL_011c: Expected I8, but got I
		//IL_0140: Expected I, but got I8
		//IL_0140: Expected I, but got I8
		//IL_0142: Expected I8, but got I
		//IL_01d3: Expected I, but got I8
		//IL_02b8: Expected I, but got I8
		//IL_02b8: Expected I, but got I8
		//IL_02d4: Expected I, but got I8
		//IL_02d4: Expected I, but got I8
		//IL_02d6: Expected I8, but got I
		//IL_027b: Expected I, but got I8
		//IL_02df: Expected I, but got I8
		//IL_0322: Expected I, but got I8
		//IL_032c: Expected I, but got I8
		//IL_03ad: Expected I, but got I8
		//IL_03af: Expected I8, but got I
		//IL_034d: Expected I, but got I8
		//IL_03b8: Expected I, but got I8
		//IL_0401: Expected I, but got I8
		//IL_045f: Expected I, but got I8
		//IL_04b7: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		byte condition = ((queryBuffer != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition != 0, "queryBuffer");
		if (!CheckedCasts.TryCast_003Cunsigned_0020__int64_002C__int64_003E(generationId))
		{
			ManagedAsserts.VerifyArgumentRange(condition: false, "generationId", generationId, "Failed to convert 'generationId' to 'uint64_t'.");
		}
		ManagedAsserts.Verify<ArgumentNullException>(aggrspec != null, "aggrspec");
		ManagedAsserts.Verify<ArgumentNullException>(docACLs != null, "docACLs");
		if (_recorder != null && _recordQueries)
		{
			_recorder.LogRefiner(new Refiner(queryBuffer, generationId, aggrspec, timeout, perQueryFlights, docACLs, expectSecurityTrimming));
		}
		MarshalContext marshalContext2 = new MarshalContext();
		byte b = 0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
		byte b2;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E obj);
		byte b3;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E obj3);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj4);
		byte b6;
		try
		{
			marshalContext = marshalContext2;
			marshalContext.Add_003Cfl_003A_003Autil_003A_003Abyte_buffer_002Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E(&byte_buffer, queryBuffer);
			b2 = 0;
			try
			{
				marshalContext.Add_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002C__int64_003E(&obj, generationId);
				b3 = 0;
				try
				{
					marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj2, aggrspec);
					byte b4 = 0;
					try
					{
						double totalSeconds = timeout.TotalSeconds;
						marshalContext.Add_003Cstd_003A_003Amap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003ADictionary_003CSystem_003A_003AString_0020_005E_002CSystem_003A_003AString_0020_005E_003E_0020_005E_003E(&obj3, perQueryFlights);
						byte b5 = 0;
						try
						{
							marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj4, docACLs);
							b6 = 0;
							try
							{
								bool flag = expectSecurityTrimming;
								ifsplugin* plugin = get_plugin();
								try
								{
									byte[] result;
									byte[] result2;
									System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
									try
									{
										System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiquery_003E shared_ptr_003Cfastservermessages_003A_003Aiquery_003E);
										global::_003CModule_003E.fastservermessages_002Epacker_002Eunpack_query(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, (input_stream*)((ref *(_003F*)(*(int*)(*(long*)(&byte_buffer) + 12))) + (ref *(_003F*)(&byte_buffer))));
										System.Runtime.CompilerServices.Unsafe.SkipInit(out @params obj5);
										System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj12);
										try
										{
											long num3 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)) + 128)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)));
											System.Runtime.CompilerServices.Unsafe.SkipInit(out _GUID gUID);
											// IL cpblk instruction
											System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref gUID, num3, 16);
											global::_003CModule_003E.fs_002Equery_002Eparams_002E_007Bctor_007D(&obj5);
											try
											{
												long num4 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)) + 64)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)));
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref obj5, num4, 16);
												System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E obj6);
												*(long*)(&obj6) = *(long*)(&obj);
												id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E* ptr = &obj6;
												try
												{
													System.Runtime.CompilerServices.Unsafe.As<@params, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 48)) = *(long*)(&obj6);
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj6);
													throw;
												}
												System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj7);
												global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(&obj7, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_07ICAJMOAO_0040content_003F_0024AA_0040));
												try
												{
													System.Runtime.CompilerServices.Unsafe.SkipInit(out pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E obj8);
													pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E* right = global::_003CModule_003E.fs_002Equery_002Ecreate(&obj8, &shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, &obj7);
													try
													{
														global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002E_003D((shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 64)), (shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*)right);
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Epair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj8);
														throw;
													}
													try
													{
														global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_002E_Tidy((vector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj8, 16)));
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002E_007Bdtor_007D), &obj8);
														throw;
													}
													if (System.Runtime.CompilerServices.Unsafe.As<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj8, 8)) != 0L)
													{
														global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj8, 8)));
													}
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj7);
													throw;
												}
												try
												{
													global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj7);
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj7);
													throw;
												}
												System.Runtime.CompilerServices.Unsafe.As<@params, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 120)) = 1L;
												System.Runtime.CompilerServices.Unsafe.As<@params, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 128)) = 0L;
												System.Runtime.CompilerServices.Unsafe.As<@params, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 272)) = 0;
												System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj9);
												basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* right2 = global::_003CModule_003E.util_002Eguid_002Eguid_to_real_string(&obj9, &gUID);
												try
												{
													global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 16)), right2);
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj9);
													throw;
												}
												try
												{
													global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj9);
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj9);
													throw;
												}
												global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 144)), &obj2);
												sbyte* ptr2 = (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_08EPDCDIDH_0040_003F_0024CL_003F_0024FLdocid_003F_0024FN_003F_0024AA_0040);
												while (*ptr2 != 0)
												{
													ptr2 = (sbyte*)((ulong)(nint)ptr2 + 1uL);
												}
												ulong count = (ulong)((ref *(_003F*)ptr2) - (ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY08_0024_0024CBD, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_08EPDCDIDH_0040_003F_0024CL_003F_0024FLdocid_003F_0024FN_003F_0024AA_0040)));
												global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Eassign((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 176)), (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_08EPDCDIDH_0040_003F_0024CL_003F_0024FLdocid_003F_0024FN_003F_0024AA_0040), count);
												global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 208)), ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)) + 160)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E))));
												System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E);
												long num5 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E*, shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)) + 144)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)), &shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E);
												try
												{
													System.Runtime.CompilerServices.Unsafe.SkipInit(out map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E obj10);
													map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E* ptr3 = global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EAN_4EE85484_CD5A_4B4B_ACDF_62D69C276B37_002Econvert(&obj10, (shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E*)num5);
													map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E* ptr4 = ptr3;
													try
													{
														global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_003D((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 320)), (_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)ptr3);
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj10);
														throw;
													}
													try
													{
														global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_Tidy((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj10));
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D), &obj10);
														throw;
													}
													_Tree_node_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E* ptr5 = (_Tree_node_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E*)(*(ulong*)(&obj10));
													global::_003CModule_003E.std_002E_Tree_node_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E_002E_Freenode0_003Cclass_0020std_003A_003Aallocator_003Cstruct_0020std_003A_003A_Tree_node_003Cstruct_0020std_003A_003Apair_003Cclass_0020std_003A_003Abasic_string_003Cchar_002Cstruct_0020std_003A_003Achar_traits_003Cchar_003E_002Cclass_0020std_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cclass_0020std_003A_003Abasic_string_003Cchar_002Cstruct_0020std_003A_003Achar_traits_003Cchar_003E_002Cclass_0020std_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E_0020_003E_0020_003E((allocator_003Cstd_003A_003A_Tree_node_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E_0020_003E*)(&obj10), (_Tree_node_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E*)(*(ulong*)(&obj10)));
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E);
													throw;
												}
												if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E, 8)) != 0L)
												{
													global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E, 8)));
												}
												System.Runtime.CompilerServices.Unsafe.As<@params, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 368)) = 1;
												System.Runtime.CompilerServices.Unsafe.As<@params, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 369)) = 1;
												System.Runtime.CompilerServices.Unsafe.As<@params, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 360)) = totalSeconds;
												global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_003D((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 464)), (_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj3));
												global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 480)), &obj4);
												System.Runtime.CompilerServices.Unsafe.As<@params, bool>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 512)) = flag;
												System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj11);
												long num6 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, vector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, @params*, vector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*>)(*(ulong*)(*(long*)plugin + 456)))((nint)plugin, &obj11, &obj5);
												try
												{
													global::_003CModule_003E.std_002Evector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(&obj12, (vector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)num6);
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj11);
													throw;
												}
												try
												{
													global::_003CModule_003E.std_002Evector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy(&obj11);
													ulong num7 = (ulong)(System.Runtime.CompilerServices.Unsafe.As<vector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj12, 8)) - *(long*)(&obj12));
													if (num7 != 0)
													{
														ulong source = num7;
														byte[] array = new byte[CheckedCasts.Cast_003Cint_002Cunsigned_0020__int64_003E(source)];
														Marshal.Copy((IntPtr)(void*)(*(ulong*)(&obj12)), array, 0, array.Length);
														result = array;
														goto IL_0420;
													}
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj12);
													throw;
												}
												goto end_IL_012f;
												IL_0420:
												global::_003CModule_003E.std_002Evector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy(&obj12);
												goto IL_0437;
												end_IL_012f:;
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<@params*, void>)(&global::_003CModule_003E.fs_002Equery_002Eparams_002E_007Bdtor_007D), &obj5);
												throw;
											}
											goto end_IL_0106;
											IL_0437:
											global::_003CModule_003E.fs_002Equery_002Eparams_002E_007Bdtor_007D(&obj5);
											goto IL_044e;
											end_IL_0106:;
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiquery_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiquery_003E);
											throw;
										}
										try
										{
											try
											{
												try
												{
													result2 = null;
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj12);
													throw;
												}
												global::_003CModule_003E.std_002Evector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy(&obj12);
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<@params*, void>)(&global::_003CModule_003E.fs_002Equery_002Eparams_002E_007Bdtor_007D), &obj5);
												throw;
											}
											global::_003CModule_003E.fs_002Equery_002Eparams_002E_007Bdtor_007D(&obj5);
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiquery_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiquery_003E);
											throw;
										}
										if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, 8)) != 0L)
										{
											global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, 8)));
										}
										goto end_IL_00f2;
										IL_044e:
										if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, 8)) != 0L)
										{
											global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, 8)));
										}
										goto IL_0596;
										end_IL_00f2:;
									}
									catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
									{
										uint num8 = 0u;
										global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
										try
										{
											try
											{
												throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
											}
											catch when (((Func<bool>)delegate
											{
												// Could not convert BlockContainer to single expression
												num8 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
												return (byte)num8 != 0;
											}).Invoke())
											{
											}
											if (num8 != 0)
											{
												throw;
											}
										}
										finally
										{
											global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num8);
										}
										goto end_IL_00f2_2;
									}
									b6 = 1;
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
									b5 = 1;
									try
									{
										global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_Tidy((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj3));
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D), &obj3);
										throw;
									}
									global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D((_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj3));
									b4 = 1;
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
									b3 = 1;
									b2 = 1;
									global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
									b = 1;
									((IDisposable)marshalContext).Dispose();
									return result2;
									IL_0596:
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
									b5 = 1;
									try
									{
										global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_Tidy((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj3));
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D), &obj3);
										throw;
									}
									global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D((_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj3));
									b4 = 1;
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
									b3 = 1;
									b2 = 1;
									global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
									b = 1;
									((IDisposable)marshalContext).Dispose();
									return result;
									end_IL_00f2_2:;
								}
								finally
								{
									SubRef();
								}
							}
							catch
							{
								//try-fault
								if (b6 == 0)
								{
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
						}
						catch
						{
							//try-fault
							if (b5 == 0)
							{
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
							}
							throw;
						}
						try
						{
							global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_Tidy((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj3));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D), &obj3);
							throw;
						}
						global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D((_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj3));
					}
					catch
					{
						//try-fault
						if (b4 == 0)
						{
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
				}
				catch
				{
					//try-fault
					if (b3 == 0)
					{
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj);
					}
					throw;
				}
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
				}
				throw;
			}
			global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
		((IDisposable)marshalContext).Dispose();
		b6 = 0;
		try
		{
			byte b5 = 0;
			try
			{
				byte b4 = 0;
				try
				{
					b3 = 0;
					try
					{
						b2 = 0;
						try
						{
							b = 0;
							try
							{
								return null;
							}
							catch
							{
								//try-fault
								if (b6 == 0)
								{
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj4);
								}
								throw;
							}
						}
						catch
						{
							//try-fault
							if (b5 == 0)
							{
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
							}
							throw;
						}
					}
					catch
					{
						//try-fault
						if (b4 == 0)
						{
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						}
						throw;
					}
				}
				catch
				{
					//try-fault
					if (b3 == 0)
					{
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj);
					}
					throw;
				}
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
				}
				throw;
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
	}

	public unsafe virtual byte[] ReadDictionary(string tenantId, string fullTextIndex, long minFrequency, string startWord, int maxCount, [MarshalAs(UnmanagedType.U1)] bool useOccCount, TimeSpan timeout)
	{
		//IL_000e: Expected I8, but got I
		//IL_0216: Expected I, but got I8
		//IL_01da: Expected I, but got I8
		//IL_00f2: Expected I, but got I8
		//IL_00f4: Expected I8, but got I
		//IL_010d: Expected I, but got I8
		//IL_0134: Expected I, but got I8
		//IL_013e: Expected I, but got I8
		//IL_012f: Expected I, but got I8
		//IL_0161: Expected I, but got I8
		//IL_016c: Expected I, but got I8
		//IL_01b3: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ManagedAsserts.Verify<ArgumentNullException>(tenantId != null, "tenantId");
		ManagedAsserts.Verify<ArgumentNullException>(fullTextIndex != null, "fullTextIndex");
		ManagedAsserts.Verify<ArgumentNullException>(startWord != null, "startWord");
		if (!CheckedCasts.TryCast_003C__int64_002C__int64_003E(minFrequency))
		{
			ManagedAsserts.VerifyArgumentRange(condition: false, "minFrequency", minFrequency, "Failed to convert 'minFrequency' to 'int64_t'.");
		}
		if (!CheckedCasts.TryCast_003Cint_002Cint_003E(maxCount))
		{
			ManagedAsserts.VerifyArgumentRange(condition: false, "maxCount", maxCount, "Failed to convert 'maxCount' to 'int32_t'.");
		}
		MarshalContext marshalContext2 = new MarshalContext();
		byte b = 0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj);
		byte b2;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj3);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj4);
		byte b5;
		try
		{
			marshalContext = marshalContext2;
			marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj, tenantId);
			b2 = 0;
			try
			{
				marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj2, fullTextIndex);
				byte b3 = 0;
				try
				{
					marshalContext.Add_003Cstd_003A_003Abasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj3, startWord);
					byte b4 = 0;
					try
					{
						global::_003CModule_003E.fs_002Eutil_002Ewstring_to_string(&obj4, &obj3);
						b5 = 0;
						try
						{
							double totalSeconds = timeout.TotalSeconds;
							ifsplugin* plugin = get_plugin();
							try
							{
								byte[] result;
								System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
								try
								{
									System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E);
									long num3 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E*, basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, long, basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, int, byte, double, shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E*>)(*(ulong*)(*(long*)plugin + 232)))((nint)plugin, &shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E, &obj, &obj2, minFrequency, &obj4, maxCount, useOccCount ? ((byte)1) : ((byte)0), totalSeconds);
									long num4 = num3;
									System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E2);
									try
									{
										*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E2) = 0L;
										System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E2, 8)) = 0L;
										global::_003CModule_003E.std_002E_Ptr_base_003Cfastservermessages_003A_003Aiterm_frequency_result_003E_002E_Copy_construct_from_003Cclass_0020fastservermessages_003A_003Aiterm_frequency_result_003E((_Ptr_base_003Cfastservermessages_003A_003Aiterm_frequency_result_003E*)(&shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E2), (shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E*)num3);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E);
										throw;
									}
									try
									{
										if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E, 8)) != 0L)
										{
											global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E, 8)));
										}
										iterm_frequency_result* ptr = (iterm_frequency_result*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E2));
										System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
										global::_003CModule_003E.fastservermessages_002Epacker_002Epack(&byte_buffer, (iserializable*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E2)));
										try
										{
											ulong num5 = System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 40));
											byte[] array = new byte[CheckedCasts.Cast_003Cint_002Cunsigned_0020__int64_003E(System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 40)))];
											sbyte* ptr2 = (sbyte*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 16));
											Marshal.Copy((IntPtr)(void*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 16)), array, 0, array.Length);
											result = array;
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
											throw;
										}
										global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E2);
										throw;
									}
									if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E2, 8)) != 0L)
									{
										global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E2, 8)));
									}
								}
								catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
								{
									uint num6 = 0u;
									global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
									try
									{
										try
										{
											throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
										}
										catch when (((Func<bool>)delegate
										{
											// Could not convert BlockContainer to single expression
											num6 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
											return (byte)num6 != 0;
										}).Invoke())
										{
										}
										if (num6 != 0)
										{
											throw;
										}
									}
									finally
									{
										global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num6);
									}
									goto end_IL_00d1;
								}
								b5 = 1;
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
								b4 = 1;
								try
								{
									global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_Tidy_deallocate(&obj3);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
									throw;
								}
								b3 = 1;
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
								b2 = 1;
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
								b = 1;
								((IDisposable)marshalContext).Dispose();
								return result;
								end_IL_00d1:;
							}
							finally
							{
								SubRef();
							}
						}
						catch
						{
							//try-fault
							if (b5 == 0)
							{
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
					}
					catch
					{
						//try-fault
						if (b4 == 0)
						{
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj3);
						}
						throw;
					}
					try
					{
						global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_Tidy_deallocate(&obj3);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
						throw;
					}
				}
				catch
				{
					//try-fault
					if (b3 == 0)
					{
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
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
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
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
		((IDisposable)marshalContext).Dispose();
		b5 = 0;
		try
		{
			byte b4 = 0;
			try
			{
				byte b3 = 0;
				try
				{
					b2 = 0;
					try
					{
						b = 0;
						try
						{
							return null;
						}
						catch
						{
							//try-fault
							if (b5 == 0)
							{
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj4);
							}
							throw;
						}
					}
					catch
					{
						//try-fault
						if (b4 == 0)
						{
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj3);
						}
						throw;
					}
				}
				catch
				{
					//try-fault
					if (b3 == 0)
					{
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj2);
					}
					throw;
				}
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj);
				}
				throw;
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
	}

	public unsafe virtual byte[] GetTermFrequency(string tenantId, string fullTextIndex, IList<string> terms, [MarshalAs(UnmanagedType.U1)] bool useOccCount, TimeSpan timeout)
	{
		//IL_000e: Expected I8, but got I
		//IL_01cb: Expected I, but got I8
		//IL_018f: Expected I, but got I8
		//IL_00b6: Expected I, but got I8
		//IL_00b8: Expected I8, but got I
		//IL_00c1: Expected I, but got I8
		//IL_00e9: Expected I, but got I8
		//IL_00f3: Expected I, but got I8
		//IL_00e4: Expected I, but got I8
		//IL_0116: Expected I, but got I8
		//IL_0121: Expected I, but got I8
		//IL_0168: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ManagedAsserts.Verify<ArgumentNullException>(tenantId != null, "tenantId");
		ManagedAsserts.Verify<ArgumentNullException>(fullTextIndex != null, "fullTextIndex");
		byte condition = ((terms != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition != 0, "terms");
		MarshalContext marshalContext2 = new MarshalContext();
		byte b = 0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj);
		byte b2;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E obj3);
		byte b4;
		try
		{
			marshalContext = marshalContext2;
			marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj, tenantId);
			b2 = 0;
			try
			{
				marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj2, fullTextIndex);
				byte b3 = 0;
				try
				{
					marshalContext.Add_003Cstd_003A_003Avector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CSystem_003A_003AString_0020_005E_003E_0020_005E_003E(&obj3, terms);
					b4 = 0;
					try
					{
						double totalSeconds = timeout.TotalSeconds;
						ifsplugin* plugin = get_plugin();
						try
						{
							byte[] result;
							System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
							try
							{
								System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E obj4);
								vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E* ptr = &obj4;
								vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E* ptr2 = global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002E_007Bctor_007D(&obj4, &obj3);
								System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E);
								long num3 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E*, basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E*, byte, double, shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E*>)(*(ulong*)(*(long*)plugin + 256)))((nint)plugin, &shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E, &obj, &obj2, ptr2, useOccCount ? ((byte)1) : ((byte)0), totalSeconds);
								System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E2);
								try
								{
									global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E_002E_007Bctor_007D(&shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E2, (shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E*)num3);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E);
									throw;
								}
								try
								{
									if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E, 8)) != 0L)
									{
										global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E, 8)));
									}
									iterm_frequency_result* ptr3 = (iterm_frequency_result*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E2));
									System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
									global::_003CModule_003E.fastservermessages_002Epacker_002Epack(&byte_buffer, (iserializable*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E2)));
									try
									{
										ulong num4 = System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 40));
										byte[] array = new byte[CheckedCasts.Cast_003Cint_002Cunsigned_0020__int64_003E(System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 40)))];
										sbyte* ptr4 = (sbyte*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 16));
										Marshal.Copy((IntPtr)(void*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 16)), array, 0, array.Length);
										result = array;
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
										throw;
									}
									global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E2);
									throw;
								}
								if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E2, 8)) != 0L)
								{
									global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiterm_frequency_result_003E2, 8)));
								}
							}
							catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
							{
								uint num5 = 0u;
								global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
								try
								{
									try
									{
										throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
									}
									catch when (((Func<bool>)delegate
									{
										// Could not convert BlockContainer to single expression
										num5 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
										return (byte)num5 != 0;
									}).Invoke())
									{
									}
									if (num5 != 0)
									{
										throw;
									}
								}
								finally
								{
									global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num5);
								}
								goto end_IL_0089;
							}
							global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002E_Tidy(&obj3);
							b3 = 1;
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
							b2 = 1;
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
							b = 1;
							((IDisposable)marshalContext).Dispose();
							return result;
							end_IL_0089:;
						}
						finally
						{
							SubRef();
						}
					}
					catch
					{
						//try-fault
						if (b4 == 0)
						{
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
						}
						throw;
					}
					global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002E_Tidy(&obj3);
				}
				catch
				{
					//try-fault
					if (b3 == 0)
					{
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
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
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
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
		((IDisposable)marshalContext).Dispose();
		b4 = 0;
		try
		{
			byte b3 = 0;
			try
			{
				b2 = 0;
				try
				{
					b = 0;
					try
					{
						return null;
					}
					catch
					{
						//try-fault
						if (b4 == 0)
						{
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
						}
						throw;
					}
				}
				catch
				{
					//try-fault
					if (b3 == 0)
					{
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj2);
					}
					throw;
				}
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj);
				}
				throw;
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
	}

	public unsafe virtual void GetTermFrequency(byte[] queryBuffer, long generationId, out byte[] termFreqBuffer, string rankingModel, [MarshalAs(UnmanagedType.U1)] bool skiplistEnabled, [MarshalAs(UnmanagedType.U1)] bool precalcEnabled, TimeSpan timeout)
	{
		//IL_000e: Expected I8, but got I
		//IL_0320: Expected I, but got I8
		//IL_02de: Expected I, but got I8
		//IL_02de: Expected I, but got I8
		//IL_02ef: Expected I, but got I8
		//IL_009f: Expected I, but got I8
		//IL_009f: Expected I, but got I8
		//IL_00a1: Expected I8, but got I
		//IL_00c5: Expected I, but got I8
		//IL_00c5: Expected I, but got I8
		//IL_00c7: Expected I8, but got I
		//IL_0158: Expected I, but got I8
		//IL_01ee: Expected I, but got I8
		//IL_022b: Expected I, but got I8
		//IL_0236: Expected I, but got I8
		//IL_02c5: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ManagedAsserts.Verify<ArgumentNullException>(rankingModel != null, "rankingModel");
		if (!CheckedCasts.TryCast_003Cunsigned_0020__int64_002C__int64_003E(generationId))
		{
			ManagedAsserts.VerifyArgumentRange(condition: false, "generationId", generationId, "Failed to convert 'generationId' to 'uint64_t'.");
		}
		MarshalContext marshalContext2 = new MarshalContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E obj);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj2);
		try
		{
			marshalContext = marshalContext2;
			marshalContext.Add_003Cfl_003A_003Autil_003A_003Abyte_buffer_002Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E(&byte_buffer, queryBuffer);
			try
			{
				marshalContext.Add_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002C__int64_003E(&obj, generationId);
				try
				{
					marshalContext.Add_003Cstd_003A_003Abasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj2, rankingModel);
					try
					{
						double totalSeconds = timeout.TotalSeconds;
						ifsplugin* plugin = get_plugin();
						try
						{
							System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiquery_003E shared_ptr_003Cfastservermessages_003A_003Aiquery_003E);
							global::_003CModule_003E.fastservermessages_002Epacker_002Eunpack_query(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, (input_stream*)((ref *(_003F*)(*(int*)(*(long*)(&byte_buffer) + 12))) + (ref *(_003F*)(&byte_buffer))));
							try
							{
								long num3 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)) + 128)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)));
								System.Runtime.CompilerServices.Unsafe.SkipInit(out _GUID gUID);
								// IL cpblk instruction
								System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref gUID, num3, 16);
								System.Runtime.CompilerServices.Unsafe.SkipInit(out @params obj3);
								global::_003CModule_003E.fs_002Equery_002Eparams_002E_007Bctor_007D(&obj3);
								try
								{
									long num4 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)) + 64)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)));
									// IL cpblk instruction
									System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref obj3, num4, 16);
									System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E obj4);
									*(long*)(&obj4) = *(long*)(&obj);
									id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E* ptr = &obj4;
									try
									{
										System.Runtime.CompilerServices.Unsafe.As<@params, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 48)) = *(long*)(&obj4);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj4);
										throw;
									}
									System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj5);
									global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(&obj5, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_07ICAJMOAO_0040content_003F_0024AA_0040));
									try
									{
										System.Runtime.CompilerServices.Unsafe.SkipInit(out pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E obj6);
										pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E* right = global::_003CModule_003E.fs_002Equery_002Ecreate(&obj6, &shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, &obj5);
										try
										{
											global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002E_003D((shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 64)), (shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*)right);
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Epair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj6);
											throw;
										}
										try
										{
											global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_002E_Tidy((vector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj6, 16)));
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002E_007Bdtor_007D), &obj6);
											throw;
										}
										if (System.Runtime.CompilerServices.Unsafe.As<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj6, 8)) != 0L)
										{
											global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj6, 8)));
										}
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj5);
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
									System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj7);
									basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* right2 = global::_003CModule_003E.util_002Eguid_002Eguid_to_real_string(&obj7, &gUID);
									try
									{
										global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 16)), right2);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj7);
										throw;
									}
									try
									{
										global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(&obj7);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj7);
										throw;
									}
									System.Runtime.CompilerServices.Unsafe.As<@params, bool>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 368)) = skiplistEnabled;
									System.Runtime.CompilerServices.Unsafe.As<@params, bool>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 369)) = precalcEnabled;
									System.Runtime.CompilerServices.Unsafe.SkipInit(out map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cfs_003A_003Aterm_frequencies_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cfs_003A_003Aterm_frequencies_003E_0020_003E_0020_003E obj8);
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cfs_003A_003Aterm_frequencies_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cfs_003A_003Aterm_frequencies_003E_0020_003E_0020_003E*, @params*, basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, double, map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cfs_003A_003Aterm_frequencies_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cfs_003A_003Aterm_frequencies_003E_0020_003E_0020_003E*>)(*(ulong*)(*(long*)plugin + 248)))((nint)plugin, &obj8, &obj3, &obj2, totalSeconds);
									try
									{
										map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cfs_003A_003Aterm_frequencies_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cfs_003A_003Aterm_frequencies_003E_0020_003E_0020_003E* ptr2 = &obj8;
										System.Runtime.CompilerServices.Unsafe.SkipInit(out term_frequencies_serializer term_frequencies_serializer);
										global::_003CModule_003E.fs_002Eterm_frequencies_serializer_002E_007Bctor_007D(&term_frequencies_serializer);
										try
										{
											System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer2);
											global::_003CModule_003E.fs_002Eterm_frequencies_serializer_002Eserialize(&byte_buffer2, &obj8, plugin);
											try
											{
												termFreqBuffer = null;
												ulong num5 = System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer2, 40));
												termFreqBuffer = new byte[CheckedCasts.Cast_003Cint_002Cunsigned_0020__int64_003E(System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer2, 40)))];
												sbyte* ptr3 = (sbyte*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer2, 16));
												IntPtr source = (IntPtr)(void*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer2, 16));
												byte[] array = termFreqBuffer;
												Marshal.Copy(source, array, 0, array.Length);
												SubRef();
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer2);
												throw;
											}
											global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer2);
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<term_frequencies_serializer*, void>)(&global::_003CModule_003E.fs_002Eterm_frequencies_serializer_002E_007Bdtor_007D), &term_frequencies_serializer);
											throw;
										}
										global::_003CModule_003E.fs_002Eterm_frequencies_serializer_002E_007Bdtor_007D(&term_frequencies_serializer);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cfs_003A_003Aterm_frequencies_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cfs_003A_003Aterm_frequencies_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cfs_003A_003Aterm_frequencies_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cfs_003A_003Aterm_frequencies_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj8);
										throw;
									}
									global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cfs_003A_003Aterm_frequencies_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cfs_003A_003Aterm_frequencies_003E_0020_003E_0020_003E_002E_007Bdtor_007D(&obj8);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<@params*, void>)(&global::_003CModule_003E.fs_002Equery_002Eparams_002E_007Bdtor_007D), &obj3);
									throw;
								}
								global::_003CModule_003E.fs_002Equery_002Eparams_002E_007Bdtor_007D(&obj3);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiquery_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiquery_003E);
								throw;
							}
							if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, 8)) != 0L)
							{
								global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, 8)));
							}
						}
						catch when (((Func<bool>)delegate
						{
							// Could not convert BlockContainer to single expression
							uint exceptionCode = (uint)Marshal.GetExceptionCode();
							return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
						}).Invoke())
						{
							uint num6 = 0u;
							global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
							try
							{
								try
								{
									SubRef();
									global::_003CModule_003E._CxxThrowException(null, null);
								}
								catch when (((Func<bool>)delegate
								{
									// Could not convert BlockContainer to single expression
									num6 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
									return (byte)num6 != 0;
								}).Invoke())
								{
								}
								if (num6 != 0)
								{
									throw;
								}
							}
							finally
							{
								global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num6);
							}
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
				throw;
			}
			global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
		}
		catch
		{
			//try-fault
			((IDisposable)marshalContext).Dispose();
			throw;
		}
		((IDisposable)marshalContext).Dispose();
		try
		{
			try
			{
				try
				{
					try
					{
						return;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
				throw;
			}
		}
		catch
		{
			//try-fault
			((IDisposable)marshalContext).Dispose();
			throw;
		}
	}

	public unsafe virtual void Warmup(byte[] queryBuffer, long generationId, int warmupSpecification, string defaultIndex, TimeSpan timeout)
	{
		//IL_000e: Expected I8, but got I
		//IL_0305: Expected I, but got I8
		//IL_02c9: Expected I, but got I8
		//IL_00d3: Expected I, but got I8
		//IL_00d3: Expected I, but got I8
		//IL_00d5: Expected I8, but got I
		//IL_00f9: Expected I, but got I8
		//IL_00f9: Expected I, but got I8
		//IL_00fb: Expected I8, but got I
		//IL_015c: Expected I, but got I8
		//IL_01d5: Expected I, but got I8
		//IL_01d5: Expected I, but got I8
		//IL_01d7: Expected I8, but got I
		//IL_01e0: Expected I, but got I8
		//IL_0220: Expected I, but got I8
		//IL_022a: Expected I, but got I8
		//IL_026a: Expected I, but got I8
		//IL_024b: Expected I, but got I8
		//IL_02a2: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		byte condition = ((queryBuffer != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition != 0, "queryBuffer");
		ManagedAsserts.Verify<ArgumentNullException>(defaultIndex != null, "defaultIndex");
		if (!CheckedCasts.TryCast_003Cunsigned_0020__int64_002C__int64_003E(generationId))
		{
			ManagedAsserts.VerifyArgumentRange(condition: false, "generationId", generationId, "Failed to convert 'generationId' to 'uint64_t'.");
		}
		if (!CheckedCasts.TryCast_003Cint_002Cint_003E(warmupSpecification))
		{
			ManagedAsserts.VerifyArgumentRange(condition: false, "warmupSpecification", warmupSpecification, "Failed to convert 'warmupSpecification' to 'int32_t'.");
		}
		MarshalContext marshalContext2 = new MarshalContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E obj);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj2);
		try
		{
			marshalContext = marshalContext2;
			marshalContext.Add_003Cfl_003A_003Autil_003A_003Abyte_buffer_002Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E(&byte_buffer, queryBuffer);
			try
			{
				marshalContext.Add_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002C__int64_003E(&obj, generationId);
				try
				{
					marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj2, defaultIndex);
					try
					{
						double totalSeconds = timeout.TotalSeconds;
						ifsplugin* plugin = get_plugin();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
						try
						{
							System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiquery_003E shared_ptr_003Cfastservermessages_003A_003Aiquery_003E);
							global::_003CModule_003E.fastservermessages_002Epacker_002Eunpack_query(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, (input_stream*)((ref *(_003F*)(*(int*)(*(long*)(&byte_buffer) + 12))) + (ref *(_003F*)(&byte_buffer))));
							try
							{
								long num3 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)) + 128)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)));
								System.Runtime.CompilerServices.Unsafe.SkipInit(out _GUID gUID);
								// IL cpblk instruction
								System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref gUID, num3, 16);
								System.Runtime.CompilerServices.Unsafe.SkipInit(out @params obj3);
								global::_003CModule_003E.fs_002Equery_002Eparams_002E_007Bctor_007D(&obj3);
								try
								{
									long num4 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)) + 64)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)));
									// IL cpblk instruction
									System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref obj3, num4, 16);
									System.Runtime.CompilerServices.Unsafe.SkipInit(out pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E obj4);
									pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E* right = global::_003CModule_003E.fs_002Equery_002Ecreate(&obj4, &shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, &obj2);
									try
									{
										global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002E_003D((shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 64)), (shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*)right);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Epair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj4);
										throw;
									}
									try
									{
										global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_002E_Tidy((vector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 16)));
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002E_007Bdtor_007D), &obj4);
										throw;
									}
									if (System.Runtime.CompilerServices.Unsafe.As<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 8)) != 0L)
									{
										global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 8)));
									}
									System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E obj5);
									*(long*)(&obj5) = *(long*)(&obj);
									id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E* ptr = &obj5;
									try
									{
										System.Runtime.CompilerServices.Unsafe.As<@params, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 48)) = *(long*)(&obj5);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj5);
										throw;
									}
									System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj6);
									basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* right2 = global::_003CModule_003E.util_002Eguid_002Eguid_to_real_string(&obj6, &gUID);
									try
									{
										global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_003D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 16)), right2);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj6);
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
									System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E);
									long num5 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E*, shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)) + 144)))((nint)(*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E)), &shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E);
									try
									{
										System.Runtime.CompilerServices.Unsafe.SkipInit(out map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E obj7);
										map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E* ptr2 = global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EAN_4EE85484_CD5A_4B4B_ACDF_62D69C276B37_002Econvert(&obj7, (shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E*)num5);
										map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E* ptr3 = ptr2;
										try
										{
											global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_003D((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 320)), (_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)ptr2);
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj7);
											throw;
										}
										try
										{
											global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_Tidy((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj7));
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D), &obj7);
											throw;
										}
										_Tree_node_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E* ptr4 = (_Tree_node_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E*)(*(ulong*)(&obj7));
										global::_003CModule_003E.std_002E_Tree_node_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E_002E_Freenode0_003Cclass_0020std_003A_003Aallocator_003Cstruct_0020std_003A_003A_Tree_node_003Cstruct_0020std_003A_003Apair_003Cclass_0020std_003A_003Abasic_string_003Cchar_002Cstruct_0020std_003A_003Achar_traits_003Cchar_003E_002Cclass_0020std_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cclass_0020std_003A_003Abasic_string_003Cchar_002Cstruct_0020std_003A_003Achar_traits_003Cchar_003E_002Cclass_0020std_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E_0020_003E_0020_003E((allocator_003Cstd_003A_003A_Tree_node_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E_0020_003E*)(&obj7), (_Tree_node_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E*)(*(ulong*)(&obj7)));
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E);
										throw;
									}
									if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E, 8)) != 0L)
									{
										global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_context_003E, 8)));
									}
									System.Runtime.CompilerServices.Unsafe.As<@params, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 360)) = totalSeconds;
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, @params*, int, byte, void>)(*(ulong*)(*(long*)plugin + 480)))((nint)plugin, &obj3, warmupSpecification, 1);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<@params*, void>)(&global::_003CModule_003E.fs_002Equery_002Eparams_002E_007Bdtor_007D), &obj3);
									throw;
								}
								global::_003CModule_003E.fs_002Equery_002Eparams_002E_007Bdtor_007D(&obj3);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiquery_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiquery_003E);
								throw;
							}
							if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, 8)) != 0L)
							{
								global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, 8)));
							}
						}
						catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
						{
							uint num6 = 0u;
							global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
							try
							{
								try
								{
									throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
								}
								catch when (((Func<bool>)delegate
								{
									// Could not convert BlockContainer to single expression
									num6 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
									return (byte)num6 != 0;
								}).Invoke())
								{
								}
								if (num6 != 0)
								{
									throw;
								}
							}
							finally
							{
								global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num6);
							}
						}
						finally
						{
							SubRef();
						}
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
				throw;
			}
			global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
		}
		catch
		{
			//try-fault
			((IDisposable)marshalContext).Dispose();
			throw;
		}
		((IDisposable)marshalContext).Dispose();
		try
		{
			try
			{
				try
				{
					try
					{
						return;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
				throw;
			}
		}
		catch
		{
			//try-fault
			((IDisposable)marshalContext).Dispose();
			throw;
		}
	}

	public unsafe virtual long GetNewestGenerationId()
	{
		//IL_0009: Expected I8, but got I
		//IL_00a5: Expected I, but got I8
		//IL_0069: Expected I, but got I8
		//IL_0022: Expected I, but got I8
		//IL_0023: Expected I8, but got I
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ifsplugin* plugin = get_plugin();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E obj);
			long num2 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*>)(*(ulong*)(*(long*)plugin + 264)))((nint)plugin, &obj);
			long num3 = num2;
			ulong num4;
			try
			{
				num4 = *(ulong*)num2;
				long num5 = (long)num4;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			return (long)num4;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num6 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num6 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num6 != 0;
				}).Invoke())
				{
				}
				if (num6 != 0)
				{
					throw;
				}
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num6);
			}
		}
		finally
		{
			SubRef();
		}
		return 0L;
	}

	public static uint GetMajorIndexVersion()
	{
		global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EDLL_002ELoad();
		return global::_003CModule_003E.fs_002Eget_major_index_version();
	}

	public static uint GetMinorIndexVersion()
	{
		global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EDLL_002ELoad();
		return global::_003CModule_003E.fs_002Eget_minor_index_version();
	}

	public unsafe virtual void Pause()
	{
		//IL_0008: Expected I8, but got I
		//IL_008a: Expected I, but got I8
		//IL_0045: Expected I, but got I8
		//IL_001f: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ifsplugin* plugin = get_plugin();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ptr);
		try
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)plugin + 488)))((nint)plugin);
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ptr) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					string instance_id = _instance_id;
					exception* intPtr = ptr;
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(instance_id, new string(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, sbyte*>)(*(ulong*)(*(long*)intPtr + 8)))((nint)intPtr))));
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
		finally
		{
			SubRef();
		}
	}

	public unsafe virtual void Resume()
	{
		//IL_0008: Expected I8, but got I
		//IL_007f: Expected I, but got I8
		//IL_0045: Expected I, but got I8
		//IL_001f: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ifsplugin* plugin = get_plugin();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)plugin + 496)))((nint)plugin);
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
		finally
		{
			SubRef();
		}
	}

	public unsafe virtual int MinAvailablePartitionIds()
	{
		//IL_0014: Expected I, but got I8
		ifsplugin* plugin = get_plugin();
		try
		{
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)plugin + 48)))((nint)plugin);
		}
		finally
		{
			SubRef();
		}
	}

	public unsafe virtual long GetTotalItemCountInIndexPartitions(string updateGroup)
	{
		//IL_000e: Expected I8, but got I
		//IL_00b8: Expected I, but got I8
		//IL_007c: Expected I, but got I8
		//IL_0053: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ManagedAsserts.Verify<ArgumentNullException>(updateGroup != null, "updateGroup");
		MarshalContext marshalContext2 = new MarshalContext();
		byte b = 0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj);
		byte b2;
		try
		{
			marshalContext = marshalContext2;
			marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj, updateGroup);
			b2 = 0;
			try
			{
				ifsplugin* plugin = get_plugin();
				try
				{
					long result;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
					try
					{
						result = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, long>)(*(ulong*)(*(long*)plugin + 304)))((nint)plugin, &obj);
					}
					catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
					{
						uint num3 = 0u;
						global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
						try
						{
							try
							{
								throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
							global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num3);
						}
						goto end_IL_003f;
					}
					b2 = 1;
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
					b = 1;
					((IDisposable)marshalContext).Dispose();
					return result;
					end_IL_003f:;
				}
				finally
				{
					SubRef();
				}
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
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
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
		((IDisposable)marshalContext).Dispose();
		b2 = 0;
		try
		{
			b = 0;
			try
			{
				return 0L;
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj);
				}
				throw;
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
	}

	public unsafe virtual void ClearCaches()
	{
		//IL_0008: Expected I8, but got I
		//IL_007f: Expected I, but got I8
		//IL_0045: Expected I, but got I8
		//IL_001f: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ifsplugin* plugin = get_plugin();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)plugin + 352)))((nint)plugin);
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
		finally
		{
			SubRef();
		}
	}

	public virtual Task<PartInfo[]> MergeAsync(string updateGroup, Guid mergeId, IList<Guid> partIds, [MarshalAs(UnmanagedType.U1)] bool isMaster)
	{
		byte condition = ((partIds != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition != 0, "partIds");
		return Task.Run((Func<PartInfo[]>)new merge_wrap(this, updateGroup, mergeId, partIds, isMaster).Merge);
	}

	public unsafe virtual void AbortMerge(string updateGroup, Guid id)
	{
		//IL_0008: Expected I8, but got I
		//IL_00d0: Expected I, but got I8
		//IL_0096: Expected I, but got I8
		//IL_0048: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ManagedAsserts.Verify<ArgumentNullException>(updateGroup != null, "updateGroup");
		ifsplugin* plugin = get_plugin();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			_GUID gUID = global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cstruct_0020_GUID_002Cclass_0020System_003A_003AGuid_003E(&id);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj);
			basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E* ptr = global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cclass_0020std_003A_003Abasic_string_003Cwchar_t_002Cstruct_0020std_003A_003Achar_traits_003Cwchar_t_003E_002Cclass_0020std_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002Cclass_0020System_003A_003AString_0020_005E_003E(&obj, &updateGroup);
			try
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, _GUID*, void>)(*(ulong*)(*(long*)plugin + 376)))((nint)plugin, ptr, &gUID);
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
				return;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
		finally
		{
			SubRef();
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe virtual bool IsReadyForMerge(string updateGroup, Guid id)
	{
		//IL_0008: Expected I8, but got I
		//IL_00d6: Expected I, but got I8
		//IL_009c: Expected I, but got I8
		//IL_0048: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ManagedAsserts.Verify<ArgumentNullException>(updateGroup != null, "updateGroup");
		ifsplugin* plugin = get_plugin();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			_GUID gUID = global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cstruct_0020_GUID_002Cclass_0020System_003A_003AGuid_003E(&id);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj);
			basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E* ptr = global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cclass_0020std_003A_003Abasic_string_003Cwchar_t_002Cstruct_0020std_003A_003Achar_traits_003Cwchar_t_003E_002Cclass_0020std_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002Cclass_0020System_003A_003AString_0020_005E_003E(&obj, &updateGroup);
			bool result;
			try
			{
				result = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, _GUID*, byte>)(*(ulong*)(*(long*)plugin + 312)))((nint)plugin, ptr, &gUID) != 0;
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
			return result;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
		finally
		{
			SubRef();
		}
		return false;
	}

	public unsafe virtual byte[] GetSeedingSnapshot(string path)
	{
		//IL_000e: Expected I8, but got I
		//IL_01a6: Expected I, but got I8
		//IL_0164: Expected I, but got I8
		//IL_0164: Expected I, but got I8
		//IL_0175: Expected I, but got I8
		//IL_0057: Expected I, but got I8
		//IL_0058: Expected I8, but got I
		//IL_00a1: Expected I, but got I8
		//IL_00ab: Expected I, but got I8
		//IL_009c: Expected I, but got I8
		//IL_00cd: Expected I, but got I8
		//IL_00d8: Expected I, but got I8
		//IL_0122: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ManagedAsserts.Verify<ArgumentNullException>(path != null, "path");
		MarshalContext marshalContext2 = new MarshalContext();
		byte b = 0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj);
		byte b2;
		try
		{
			marshalContext = marshalContext2;
			marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj, path);
			b2 = 0;
			try
			{
				ifsplugin* plugin = get_plugin();
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E);
					long num3 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E*, basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E*>)(*(ulong*)(*(long*)plugin + 272)))((nint)plugin, &shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, &obj);
					long num4 = num3;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2);
					try
					{
						*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2) = 0L;
						*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2) = *(long*)num3;
						System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2, 8)) = *(long*)(num3 + 8);
						*(long*)num3 = 0L;
						*(long*)(num3 + 8) = 0L;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E);
						throw;
					}
					byte[] array;
					try
					{
						if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, 8)) != 0L)
						{
							global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, 8)));
						}
						iseeding_snapshot* ptr = (iseeding_snapshot*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2));
						System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
						global::_003CModule_003E.fastservermessages_002Epacker_002Epack(&byte_buffer, (iserializable*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2)));
						try
						{
							ulong num5 = System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 40));
							array = new byte[CheckedCasts.Cast_003Cint_002Cunsigned_0020__int64_003E(System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 40)))];
							sbyte* ptr2 = (sbyte*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 16));
							Marshal.Copy((IntPtr)(void*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 16)), array, 0, array.Length);
							SubRef();
							byte[] array2 = array;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
							throw;
						}
						global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2);
						throw;
					}
					if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2, 8)) != 0L)
					{
						global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2, 8)));
					}
					b2 = 1;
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
					b = 1;
					((IDisposable)marshalContext).Dispose();
					return array;
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					uint exceptionCode = (uint)Marshal.GetExceptionCode();
					return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
				}).Invoke())
				{
					uint num6 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
					try
					{
						try
						{
							SubRef();
							global::_003CModule_003E._CxxThrowException(null, null);
						}
						catch when (((Func<bool>)delegate
						{
							// Could not convert BlockContainer to single expression
							num6 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
							return (byte)num6 != 0;
						}).Invoke())
						{
						}
						if (num6 != 0)
						{
							throw;
						}
					}
					finally
					{
						global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num6);
					}
				}
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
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
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
		((IDisposable)marshalContext).Dispose();
		b2 = 0;
		try
		{
			b = 0;
			try
			{
				return null;
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj);
				}
				throw;
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
	}

	public unsafe virtual byte[] GetSeedingSnapshot([MarshalAs(UnmanagedType.U1)] bool forBackup)
	{
		//IL_0009: Expected I8, but got I
		//IL_0155: Expected I, but got I8
		//IL_0119: Expected I, but got I8
		//IL_0023: Expected I, but got I8
		//IL_0024: Expected I8, but got I
		//IL_0074: Expected I, but got I8
		//IL_007e: Expected I, but got I8
		//IL_006f: Expected I, but got I8
		//IL_00a0: Expected I, but got I8
		//IL_00ab: Expected I, but got I8
		//IL_00ef: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ifsplugin* plugin = get_plugin();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E);
			long num2 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E*, byte, shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E*>)(*(ulong*)(*(long*)plugin + 280)))((nint)plugin, &shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, forBackup ? ((byte)1) : ((byte)0));
			long num3 = num2;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2);
			try
			{
				*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2) = 0L;
				System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2, 8)) = 0L;
				*(long*)(&shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2) = *(long*)num2;
				System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2, 8)) = *(long*)(num2 + 8);
				*(long*)num2 = 0L;
				*(long*)(num2 + 8) = 0L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E);
				throw;
			}
			byte[] array;
			try
			{
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, 8)));
				}
				iseeding_snapshot* ptr = (iseeding_snapshot*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
				global::_003CModule_003E.fastservermessages_002Epacker_002Epack(&byte_buffer, (iserializable*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2)));
				try
				{
					ulong num4 = System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 40));
					array = new byte[CheckedCasts.Cast_003Cint_002Cunsigned_0020__int64_003E(System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 40)))];
					sbyte* ptr2 = (sbyte*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 16));
					Marshal.Copy((IntPtr)(void*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 16)), array, 0, array.Length);
					byte[] array2 = array;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
					throw;
				}
				global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2);
				throw;
			}
			if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2, 8)) != 0L)
			{
				global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiseeding_snapshot_003E2, 8)));
			}
			return array;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num5 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num5 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num5 != 0;
				}).Invoke())
				{
				}
				if (num5 != 0)
				{
					throw;
				}
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num5);
			}
		}
		finally
		{
			SubRef();
		}
		return null;
	}

	public unsafe virtual long ReleaseSeedingSnapshot(long id)
	{
		//IL_000b: Expected I8, but got I
		//IL_00b5: Expected I, but got I8
		//IL_0079: Expected I, but got I8
		//IL_0050: Expected I, but got I8
		MarshalContext marshalContext = null;
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		if (!CheckedCasts.TryCast_003C__int64_002C__int64_003E(id))
		{
			ManagedAsserts.VerifyArgumentRange(condition: false, "sid", id, "Failed to convert 'sid' to 'int64_t'.");
		}
		MarshalContext marshalContext2 = new MarshalContext();
		byte b = 0;
		try
		{
			marshalContext = marshalContext2;
			ifsplugin* plugin = get_plugin();
			try
			{
				long result;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
				try
				{
					result = (long)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, ulong>)(*(ulong*)(*(long*)plugin + 288)))((nint)plugin, id);
				}
				catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
				{
					uint num2 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
					try
					{
						try
						{
							throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
					goto end_IL_003d;
				}
				((IDisposable)marshalContext).Dispose();
				return result;
				end_IL_003d:;
			}
			finally
			{
				SubRef();
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
		((IDisposable)marshalContext).Dispose();
		b = 0;
		try
		{
			return 0L;
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
	}

	public unsafe virtual long GetSizeEstimate()
	{
		//IL_0008: Expected I8, but got I
		//IL_0085: Expected I, but got I8
		//IL_004b: Expected I, but got I8
		//IL_0021: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ifsplugin* plugin = get_plugin();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long>)(*(ulong*)(*(long*)plugin + 296)))((nint)plugin);
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
		finally
		{
			SubRef();
		}
		return -1L;
	}

	public unsafe static void SetIOLayerOverrideDll(string path)
	{
		MarshalContext marshalContext = null;
		uint num = 0u;
		global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EDLL_002ELoad();
		ManagedAsserts.Verify<ArgumentNullException>(path != null, "path");
		MarshalContext marshalContext2 = new MarshalContext();
		try
		{
			marshalContext = marshalContext2;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj);
			marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj, path);
			try
			{
				global::_003CModule_003E.fastos_002Eset_io_layer_override_dll(&obj);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj);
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
		catch
		{
			//try-fault
			((IDisposable)marshalContext).Dispose();
			throw;
		}
		((IDisposable)marshalContext).Dispose();
	}

	public unsafe virtual long[] GetIdentifiers(long first, uint count)
	{
		//IL_000b: Expected I8, but got I
		//IL_011f: Expected I, but got I8
		//IL_00e3: Expected I, but got I8
		//IL_003e: Expected I, but got I8
		//IL_0040: Expected I8, but got I
		//IL_0049: Expected I, but got I8
		MarshalContext marshalContext = null;
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		MarshalContext marshalContext2 = new MarshalContext();
		byte b = 0;
		try
		{
			marshalContext = marshalContext2;
			ifsplugin* plugin = get_plugin();
			try
			{
				long[] result;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E obj);
					id_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E* ptr = &obj;
					*(long*)(&obj) = first;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E obj2);
					long num2 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E*, id_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E*, uint, vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E*>)(*(ulong*)(*(long*)plugin + 336)))((nint)plugin, &obj2, &obj, count);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E obj3);
					try
					{
						global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_007Bctor_007D(&obj3, (vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E*)num2);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						throw;
					}
					try
					{
						global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_Tidy(&obj2);
						ulong source = (ulong)(System.Runtime.CompilerServices.Unsafe.As<vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8)) - *(long*)(&obj3) >> 3);
						long[] array = new long[CheckedCasts.Cast_003Cint_002Cunsigned_0020__int64_003E(source)];
						if (System.Runtime.CompilerServices.Unsafe.As<vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8)) - *(long*)(&obj3) >> 3 != 0)
						{
							Marshal.Copy((IntPtr)global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002Eat(&obj3, 0uL), array, 0, array.Length);
						}
						result = array;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
						throw;
					}
					global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_Tidy(&obj3);
				}
				catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
				{
					uint num3 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
					try
					{
						try
						{
							throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
					goto end_IL_001f;
				}
				((IDisposable)marshalContext).Dispose();
				return result;
				end_IL_001f:;
			}
			finally
			{
				SubRef();
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
		((IDisposable)marshalContext).Dispose();
		b = 0;
		try
		{
			return null;
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
	}

	public unsafe virtual long[] GetIdentifiersForTenant(long first, uint count, Guid tenantId)
	{
		//IL_000b: Expected I8, but got I
		//IL_012a: Expected I, but got I8
		//IL_00ee: Expected I, but got I8
		//IL_0049: Expected I, but got I8
		//IL_004b: Expected I8, but got I
		//IL_0054: Expected I, but got I8
		MarshalContext marshalContext = null;
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		MarshalContext marshalContext2 = new MarshalContext();
		byte b = 0;
		try
		{
			marshalContext = marshalContext2;
			ifsplugin* plugin = get_plugin();
			try
			{
				long[] result;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
				try
				{
					_GUID gUID = global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cstruct_0020_GUID_002Cclass_0020System_003A_003AGuid_003E(&tenantId);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E obj);
					id_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E* ptr = &obj;
					*(long*)(&obj) = first;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E obj2);
					long num2 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E*, id_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E*, uint, _GUID*, vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E*>)(*(ulong*)(*(long*)plugin + 320)))((nint)plugin, &obj2, &obj, count, &gUID);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E obj3);
					try
					{
						global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_007Bctor_007D(&obj3, (vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E*)num2);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						throw;
					}
					try
					{
						global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_Tidy(&obj2);
						ulong source = (ulong)(System.Runtime.CompilerServices.Unsafe.As<vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8)) - *(long*)(&obj3) >> 3);
						long[] array = new long[CheckedCasts.Cast_003Cint_002Cunsigned_0020__int64_003E(source)];
						if (System.Runtime.CompilerServices.Unsafe.As<vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8)) - *(long*)(&obj3) >> 3 != 0)
						{
							Marshal.Copy((IntPtr)global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002Eat(&obj3, 0uL), array, 0, array.Length);
						}
						result = array;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
						throw;
					}
					global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_Tidy(&obj3);
				}
				catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
				{
					uint num3 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
					try
					{
						try
						{
							throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
					goto end_IL_001f;
				}
				((IDisposable)marshalContext).Dispose();
				return result;
				end_IL_001f:;
			}
			finally
			{
				SubRef();
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
		((IDisposable)marshalContext).Dispose();
		b = 0;
		try
		{
			return null;
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe virtual bool ExtractDocs(Dictionary<string, long[]> idList, string rootPath)
	{
		//IL_000d: Expected I8, but got I
		//IL_0238: Expected I, but got I8
		//IL_01fc: Expected I, but got I8
		//IL_01bc: Expected I, but got I8
		//IL_00a2: Expected I, but got I8
		//IL_010f: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ManagedAsserts.Verify<ArgumentNullException>(rootPath != null, "rootPath");
		MarshalContext marshalContext2 = new MarshalContext();
		byte b = 0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj);
		byte b2;
		try
		{
			marshalContext = marshalContext2;
			marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj, rootPath);
			b2 = 0;
			try
			{
				ifsplugin* plugin = get_plugin();
				try
				{
					bool result;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
					try
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E_0020_003E_0020_003E obj2);
						System.Runtime.CompilerServices.Unsafe.SkipInit(out less_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E obj3);
						global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bctor_007D((_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj2), &obj3);
						try
						{
							Dictionary<string, long[]>.Enumerator enumerator = idList.GetEnumerator();
							System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj4);
							System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E obj5);
							System.Runtime.CompilerServices.Unsafe.SkipInit(out allocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E obj6);
							System.Runtime.CompilerServices.Unsafe.SkipInit(out pair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E obj7);
							System.Runtime.CompilerServices.Unsafe.SkipInit(out pair_003Cstd_003A_003A_Tree_iterator_003Cstd_003A_003A_Tree_val_003Cstd_003A_003A_Tree_simple_types_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E_0020_003E_0020_003E_0020_003E_002Cbool_003E obj8);
							while (enumerator.MoveNext())
							{
								ValueType valueType = enumerator.Current;
								marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj4, ((KeyValuePair<string, long[]>)valueType).Key);
								try
								{
									global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_007Bctor_007D(&obj5, CheckedCasts.Cast_003Cunsigned_0020__int64_002Cint_003E(((KeyValuePair<string, long[]>)valueType).Value.Length), &obj6);
									try
									{
										IntPtr destination = (IntPtr)(void*)(*(ulong*)(&obj5));
										Marshal.Copy(((KeyValuePair<string, long[]>)valueType).Value, 0, destination, ((KeyValuePair<string, long[]>)valueType).Value.Length);
										try
										{
											global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bctor_007D((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)(&obj7), &obj4);
											try
											{
												global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_007Bctor_007D((vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 32)), &obj5);
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj7);
												throw;
											}
											pair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E* ptr = &obj7;
											num |= 4;
											_Tree_node_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E_002Cvoid_0020_002A_003E* ptr2 = global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_Buynode_003Cstruct_0020std_003A_003Apair_003Cclass_0020std_003A_003Abasic_string_003Cchar_002Cstruct_0020std_003A_003Achar_traits_003Cchar_003E_002Cclass_0020std_003A_003Aallocator_003Cchar_003E_0020_003E_002Cclass_0020std_003A_003Avector_003Cclass_0020fs_003A_003Aid_t_003Cunsigned_0020__int64_002Cstruct_0020fs_003A_003Aextid_tag_003E_002Cclass_0020std_003A_003Aallocator_003Cclass_0020fs_003A_003Aid_t_003Cunsigned_0020__int64_002Cstruct_0020fs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E_0020_003E((_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj2), &obj7);
											global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_Insert_nohint_003Cstruct_0020std_003A_003Apair_003Cclass_0020std_003A_003Abasic_string_003Cchar_002Cstruct_0020std_003A_003Achar_traits_003Cchar_003E_002Cclass_0020std_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cclass_0020std_003A_003Avector_003Cclass_0020fs_003A_003Aid_t_003Cunsigned_0020__int64_002Cstruct_0020fs_003A_003Aextid_tag_003E_002Cclass_0020std_003A_003Aallocator_003Cclass_0020fs_003A_003Aid_t_003Cunsigned_0020__int64_002Cstruct_0020fs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E_0020_0026_002Cstruct_0020std_003A_003A_Tree_node_003Cstruct_0020std_003A_003Apair_003Cclass_0020std_003A_003Abasic_string_003Cchar_002Cstruct_0020std_003A_003Achar_traits_003Cchar_003E_002Cclass_0020std_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cclass_0020std_003A_003Avector_003Cclass_0020fs_003A_003Aid_t_003Cunsigned_0020__int64_002Cstruct_0020fs_003A_003Aextid_tag_003E_002Cclass_0020std_003A_003Aaeac236d5((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj2), &obj8, false, (pair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E*)((ulong)(nint)ptr2 + 32uL), ptr2);
											num &= 0xFFFFFFFBu;
										}
										catch
										{
											//try-fault
											if ((num & 4) != 0)
											{
												num &= 0xFFFFFFFBu;
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<pair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Epair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj7);
											}
											throw;
										}
										try
										{
											global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_Tidy((vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 32)));
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj7);
											throw;
										}
										try
										{
											global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)(&obj7));
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj7);
											throw;
										}
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj5);
										throw;
									}
									global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_Tidy(&obj5);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj4);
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
							}
							result = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E_0020_003E_0020_003E*, basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, byte>)(*(ulong*)(*(long*)plugin + 384)))((nint)plugin, &obj2, &obj) != 0;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
							throw;
						}
						global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Avector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D(&obj2);
					}
					catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
					{
						uint num3 = 0u;
						global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
						try
						{
							try
							{
								throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
							global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num3);
						}
						goto end_IL_0040;
					}
					b2 = 1;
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
					b = 1;
					((IDisposable)marshalContext).Dispose();
					return result;
					end_IL_0040:;
				}
				finally
				{
					SubRef();
				}
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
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
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
		((IDisposable)marshalContext).Dispose();
		b2 = 0;
		try
		{
			b = 0;
			try
			{
				return false;
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj);
				}
				throw;
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
	}

	public unsafe virtual PartInfo[] AddPartitions(string rootPath)
	{
		//IL_0008: Expected I8, but got I
		//IL_00ea: Expected I, but got I8
		//IL_00b0: Expected I, but got I8
		//IL_003c: Expected I, but got I8
		//IL_003e: Expected I8, but got I
		//IL_0045: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ManagedAsserts.Verify<ArgumentNullException>(rootPath != null, "rootPath");
		ifsplugin* plugin = get_plugin();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj);
			basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E* ptr = global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cclass_0020std_003A_003Abasic_string_003Cwchar_t_002Cstruct_0020std_003A_003Achar_traits_003Cwchar_t_003E_002Cclass_0020std_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002Cclass_0020System_003A_003AString_0020_005E_003E(&obj, &rootPath);
			PartInfo[] result;
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E obj2);
				long num2 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*, basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*>)(*(ulong*)(*(long*)plugin + 64)))((nint)plugin, &obj2, ptr);
				try
				{
					result = global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Ccli_003A_003Aarray_003Cclass_0020Microsoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003APartInfo_0020_005E_0020_003E_005E_002Cclass_0020std_003A_003Avector_003Cstruct_0020fs_003A_003Apart_info_002Cclass_0020std_003A_003Aallocator_003Cstruct_0020fs_003A_003Apart_info_003E_0020_003E_0020_003E((vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*)num2);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E_002E_007Bdtor_007D), &obj2);
					throw;
				}
				global::_003CModule_003E.std_002Evector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E_002E_Tidy(&obj2);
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
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
			SubRef();
		}
		return null;
	}

	public unsafe virtual void AbortIndexSplitting()
	{
		//IL_0008: Expected I8, but got I
		//IL_007f: Expected I, but got I8
		//IL_0045: Expected I, but got I8
		//IL_001f: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ifsplugin* plugin = get_plugin();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)plugin + 392)))((nint)plugin);
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
		finally
		{
			SubRef();
		}
	}

	public unsafe virtual PartInfo[] Checkpoint(long genid)
	{
		//IL_000e: Expected I8, but got I
		//IL_00f1: Expected I, but got I8
		//IL_00b5: Expected I, but got I8
		//IL_006c: Expected I, but got I8
		//IL_006e: Expected I8, but got I
		//IL_0075: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		if (_recorder != null && _recordIndexing)
		{
			_recorder.LogCheckpoint(new Checkpoint(genid));
		}
		MarshalContext marshalContext2 = new MarshalContext();
		byte b = 0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E obj);
		byte b2;
		try
		{
			marshalContext = marshalContext2;
			marshalContext.Add_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002C__int64_003E(&obj, genid);
			b2 = 0;
			try
			{
				ifsplugin* plugin = get_plugin();
				try
				{
					PartInfo[] result;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
					try
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E obj2);
						id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E* ptr = &obj2;
						*(long*)(&obj2) = *(long*)(&obj);
						System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E obj3);
						long num3 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*, id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*>)(*(ulong*)(*(long*)plugin + 88)))((nint)plugin, &obj3, &obj2);
						try
						{
							result = global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Ccli_003A_003Aarray_003Cclass_0020Microsoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003APartInfo_0020_005E_0020_003E_005E_002Cclass_0020std_003A_003Avector_003Cstruct_0020fs_003A_003Apart_info_002Cclass_0020std_003A_003Aallocator_003Cstruct_0020fs_003A_003Apart_info_003E_0020_003E_0020_003E((vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*)num3);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E_002E_007Bdtor_007D), &obj3);
							throw;
						}
						global::_003CModule_003E.std_002Evector_003Cfs_003A_003Apart_info_002Cstd_003A_003Aallocator_003Cfs_003A_003Apart_info_003E_0020_003E_002E_Tidy(&obj3);
					}
					catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
					{
						uint num4 = 0u;
						global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
						try
						{
							try
							{
								throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
							}
							catch when (((Func<bool>)delegate
							{
								// Could not convert BlockContainer to single expression
								num4 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
								return (byte)num4 != 0;
							}).Invoke())
							{
							}
							if (num4 != 0)
							{
								throw;
							}
						}
						finally
						{
							global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num4);
						}
						goto end_IL_004f;
					}
					((IDisposable)marshalContext).Dispose();
					return result;
					end_IL_004f:;
				}
				finally
				{
					SubRef();
				}
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj);
				}
				throw;
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
		((IDisposable)marshalContext).Dispose();
		b2 = 0;
		try
		{
			b = 0;
			try
			{
				return null;
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj);
				}
				throw;
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				((IDisposable)marshalContext).Dispose();
			}
			throw;
		}
	}

	public virtual string InstanceId()
	{
		return _instance_id;
	}

	public unsafe virtual ulong GetNumDocs()
	{
		//IL_0008: Expected I8, but got I
		//IL_007f: Expected I, but got I8
		//IL_003f: Expected I, but got I8
		//IL_003f: Expected I, but got I8
		//IL_004f: Expected I, but got I8
		//IL_001f: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ifsplugin* plugin = get_plugin();
		try
		{
			ulong result = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ulong>)(*(ulong*)(*(long*)plugin + 400)))((nint)plugin);
			SubRef();
			return result;
		}
		catch when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			uint exceptionCode = (uint)Marshal.GetExceptionCode();
			return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
		}).Invoke())
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					SubRef();
					global::_003CModule_003E._CxxThrowException(null, null);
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

	public unsafe virtual ulong GetTenantSize(Guid tenantId)
	{
		//IL_0008: Expected I8, but got I
		//IL_0089: Expected I, but got I8
		//IL_0049: Expected I, but got I8
		//IL_0049: Expected I, but got I8
		//IL_0059: Expected I, but got I8
		//IL_0029: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ifsplugin* plugin = get_plugin();
		try
		{
			_GUID gUID = global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EAN_58951FE8_C295_4764_8884_D4B3377BB35F_002EToGUID(tenantId);
			ulong result = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*, ulong>)(*(ulong*)(*(long*)plugin + 408)))((nint)plugin, &gUID);
			SubRef();
			return result;
		}
		catch when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			uint exceptionCode = (uint)Marshal.GetExceptionCode();
			return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
		}).Invoke())
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					SubRef();
					global::_003CModule_003E._CxxThrowException(null, null);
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

	public unsafe virtual IList<TenantSize> GetAllTenantsSize()
	{
		//IL_0009: Expected I8, but got I
		//IL_0109: Expected I, but got I8
		//IL_00c7: Expected I, but got I8
		//IL_00c7: Expected I, but got I8
		//IL_00d8: Expected I, but got I8
		//IL_0028: Expected I, but got I8
		//IL_002a: Expected I8, but got I
		//IL_0033: Expected I, but got I8
		//IL_0054: Expected I, but got I8
		//IL_005b: Expected I, but got I8
		//IL_0089: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ifsplugin* plugin = get_plugin();
		try
		{
			IList<TenantSize> list = new List<TenantSize>();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E obj);
			long num2 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, vector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E*, vector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E*>)(*(ulong*)(*(long*)plugin + 416)))((nint)plugin, &obj);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E obj2);
			try
			{
				global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E_002E_007Bctor_007D(&obj2, (vector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E*)num2);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			try
			{
				global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E_002E_Tidy(&obj);
				vector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E* ptr = &obj2;
				pair_003C_GUID_002Cunsigned_0020__int64_003E* ptr2 = (pair_003C_GUID_002Cunsigned_0020__int64_003E*)(*(ulong*)(&obj2));
				pair_003C_GUID_002Cunsigned_0020__int64_003E* ptr3 = (pair_003C_GUID_002Cunsigned_0020__int64_003E*)System.Runtime.CompilerServices.Unsafe.As<vector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8));
				while (ptr2 != ptr3)
				{
					pair_003C_GUID_002Cunsigned_0020__int64_003E* ptr4 = ptr2;
					Guid tenantId = global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EAN_58951FE8_C295_4764_8884_D4B3377BB35F_002EFromGUID(*(_GUID*)ptr2);
					list.Add(new TenantSize(tenantId, *(ulong*)((ulong)(nint)ptr2 + 16uL)));
					ptr2 = (pair_003C_GUID_002Cunsigned_0020__int64_003E*)((ulong)(nint)ptr2 + 24uL);
				}
				SubRef();
				IList<TenantSize> list2 = list;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E_002E_Tidy(&obj2);
			return list;
		}
		catch when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			uint exceptionCode = (uint)Marshal.GetExceptionCode();
			return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
		}).Invoke())
		{
			uint num3 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					SubRef();
					global::_003CModule_003E._CxxThrowException(null, null);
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
		return null;
	}

	public unsafe virtual IList<TenantStats> GetAllTenantStats(IList<byte[]> queryBuffers, int bucketIdx, int numBuckets, long maxBytes)
	{
		//IL_000e: Expected I8, but got I
		//IL_040d: Expected I, but got I8
		//IL_03d1: Expected I, but got I8
		//IL_018b: Expected I, but got I8
		//IL_018d: Expected I8, but got I
		//IL_01aa: Expected I, but got I8
		//IL_00f4: Expected I, but got I8
		//IL_013f: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ifsplugin* plugin = get_plugin();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			byte condition = ((queryBuffers != null) ? ((byte)1) : ((byte)0));
			ManagedAsserts.Verify<ArgumentNullException>(condition != 0, "queryBuffers");
			MarshalContext marshalContext2 = new MarshalContext();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_0020_003E_0020_003E obj);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out optional_003Cfs_003A_003Atenant_stats_003E optional_003Cfs_003A_003Atenant_stats_003E2);
			IList<TenantStats> result;
			try
			{
				marshalContext = marshalContext2;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _Zero_then_variadic_args_t zero_then_variadic_args_t2);
				_Zero_then_variadic_args_t zero_then_variadic_args_t = zero_then_variadic_args_t2;
				*(long*)(&obj) = 0L;
				System.Runtime.CompilerServices.Unsafe.As<vector_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj, 8)) = 0L;
				System.Runtime.CompilerServices.Unsafe.As<vector_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj, 16)) = 0L;
				try
				{
					IEnumerator<byte[]> enumerator = queryBuffers.GetEnumerator();
					try
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
						System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aiquery_003E shared_ptr_003Cfastservermessages_003A_003Aiquery_003E);
						System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj2);
						System.Runtime.CompilerServices.Unsafe.SkipInit(out pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E obj3);
						while (enumerator.MoveNext())
						{
							byte[] current = enumerator.Current;
							marshalContext.Add_003Cfl_003A_003Autil_003A_003Abyte_buffer_002Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E(&byte_buffer, current);
							try
							{
								global::_003CModule_003E.fastservermessages_002Epacker_002Eunpack_query(&shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, (input_stream*)((ref *(_003F*)(*(int*)(*(long*)(&byte_buffer) + 12))) + (ref *(_003F*)(&byte_buffer))));
								try
								{
									global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(&obj2, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_07ICAJMOAO_0040content_003F_0024AA_0040));
									try
									{
										pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E* ptr = global::_003CModule_003E.fs_002Equery_002Ecreate(&obj3, &shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, &obj2);
										pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E* ptr2 = ptr;
										try
										{
											global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_0020_003E_0020_003E_002Eemplace_back_003Cclass_0020std_003A_003Ashared_ptr_003Cclass_0020fs_003A_003Aquery_003A_003Anode_003E_0020_003E(&obj, (shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*)ptr);
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Epair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
											throw;
										}
										try
										{
											global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_002E_Tidy((vector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 16)));
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002E_007Bdtor_007D), &obj3);
											throw;
										}
										if (System.Runtime.CompilerServices.Unsafe.As<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8)) != 0L)
										{
											global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<pair_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Avector_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cunsigned_0020__int64_002Cdouble_003E_0020_003E_0020_003E_0020_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8)));
										}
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
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aiquery_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aiquery_003E);
									throw;
								}
								if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, 8)) != 0L)
								{
									global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aiquery_003E, 8)));
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
								throw;
							}
							global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
						}
					}
					finally
					{
						IEnumerator<byte[]> enumerator2 = enumerator;
						IDisposable disposable = enumerator;
						enumerator?.Dispose();
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out optional_003Cfs_003A_003Atenant_stats_003E optional_003Cfs_003A_003Atenant_stats_003E);
					long num3 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, optional_003Cfs_003A_003Atenant_stats_003E*, vector_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_0020_003E_0020_003E*, int, int, long, optional_003Cfs_003A_003Atenant_stats_003E*>)(*(ulong*)(*(long*)plugin + 424)))((nint)plugin, &optional_003Cfs_003A_003Atenant_stats_003E, &obj, bucketIdx, numBuckets, maxBytes);
					long num4 = num3;
					try
					{
						*(sbyte*)(&optional_003Cfs_003A_003Atenant_stats_003E2) = 0;
						if (*(bool*)num3)
						{
							global::_003CModule_003E.boost_002Eoptional_detail_002Eoptional_base_003Cfs_003A_003Atenant_stats_003E_002Econstruct((optional_base_003Cfs_003A_003Atenant_stats_003E*)(&optional_003Cfs_003A_003Atenant_stats_003E2), (tenant_stats*)(num3 + 8));
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<optional_003Cfs_003A_003Atenant_stats_003E*, void>)(&global::_003CModule_003E.boost_002Eoptional_003Cfs_003A_003Atenant_stats_003E_002E_007Bdtor_007D), &optional_003Cfs_003A_003Atenant_stats_003E);
						throw;
					}
					try
					{
						if (*(bool*)(&optional_003Cfs_003A_003Atenant_stats_003E))
						{
							System.Runtime.CompilerServices.Unsafe.SkipInit(out bool__003C0_003E bool__003C0_003E2);
							bool__003C0_003E bool__003C0_003E = bool__003C0_003E2;
							tenant_stats* pThis = (tenant_stats*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref optional_003Cfs_003A_003Atenant_stats_003E, 8));
							try
							{
								global::_003CModule_003E.std_002Evector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_002E_Tidy((vector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref optional_003Cfs_003A_003Atenant_stats_003E, 32)));
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E_002E_007Bdtor_007D), pThis);
								throw;
							}
							global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E_002E_Tidy((vector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref optional_003Cfs_003A_003Atenant_stats_003E, 8)));
							*(sbyte*)(&optional_003Cfs_003A_003Atenant_stats_003E) = 0;
						}
						int num5 = ((*(byte*)(&optional_003Cfs_003A_003Atenant_stats_003E2) == 0) ? 1 : 0);
						if ((byte)num5 != 0)
						{
							result = null;
							goto IL_0218;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<optional_003Cfs_003A_003Atenant_stats_003E*, void>)(&global::_003CModule_003E.boost_002Eoptional_003Cfs_003A_003Atenant_stats_003E_002E_007Bdtor_007D), &optional_003Cfs_003A_003Atenant_stats_003E2);
						throw;
					}
					goto end_IL_0058;
					IL_0218:
					global::_003CModule_003E.boost_002Eoptional_detail_002Eoptional_base_003Cfs_003A_003Atenant_stats_003E_002Edestroy((optional_base_003Cfs_003A_003Atenant_stats_003E*)(&optional_003Cfs_003A_003Atenant_stats_003E2));
					goto IL_022f;
					end_IL_0058:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				goto end_IL_0033;
				IL_022f:
				global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_0020_003E_0020_003E_002E_Tidy(&obj);
				goto IL_023f;
				end_IL_0033:;
			}
			catch
			{
				//try-fault
				((IDisposable)marshalContext).Dispose();
				throw;
			}
			IList<TenantStats> list;
			try
			{
				try
				{
					try
					{
						tenant_stats* ptr3 = (tenant_stats*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref optional_003Cfs_003A_003Atenant_stats_003E2, 8));
						System.Runtime.CompilerServices.Unsafe.SkipInit(out tenant_stats tenant_stats);
						global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E_002E_007Bctor_007D((vector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E*)(&tenant_stats), (vector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref optional_003Cfs_003A_003Atenant_stats_003E2, 8)));
						try
						{
							global::_003CModule_003E.std_002Evector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_002E_007Bctor_007D((vector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tenant_stats, 24)), (vector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref optional_003Cfs_003A_003Atenant_stats_003E2, 32)));
							try
							{
								System.Runtime.CompilerServices.Unsafe.As<tenant_stats, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tenant_stats, 48)) = System.Runtime.CompilerServices.Unsafe.As<optional_003Cfs_003A_003Atenant_stats_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref optional_003Cfs_003A_003Atenant_stats_003E2, 56));
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_002E_007Bdtor_007D), System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tenant_stats, 24)));
								throw;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &tenant_stats);
							throw;
						}
						try
						{
							list = new List<TenantStats>();
							int num6 = 0;
							System.Runtime.CompilerServices.Unsafe.SkipInit(out _GUID gUID);
							while (true)
							{
								ulong num7 = (ulong)num6;
								if (num7 >= (ulong)((System.Runtime.CompilerServices.Unsafe.As<tenant_stats, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tenant_stats, 8)) - *(long*)(&tenant_stats)) / 24))
								{
									break;
								}
								IList<ulong> list2 = new List<ulong>();
								int num8 = 0;
								while (true)
								{
									ulong num9 = System.Runtime.CompilerServices.Unsafe.As<tenant_stats, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tenant_stats, 48));
									ulong num10 = (ulong)num8;
									if (num10 >= (ulong)System.Runtime.CompilerServices.Unsafe.As<tenant_stats, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tenant_stats, 48)))
									{
										break;
									}
									list2.Add(global::_003CModule_003E.fs_002Etenant_stats_002Eget_statistic(&tenant_stats, num7, num10));
									num8++;
								}
								Guid tenantId = global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EAN_58951FE8_C295_4764_8884_D4B3377BB35F_002EFromGUID(*global::_003CModule_003E.fs_002Etenant_stats_002Eget_tenant_guid(&tenant_stats, &gUID, num7));
								list.Add(new TenantStats(tenantId, global::_003CModule_003E.fs_002Etenant_stats_002Eget_tenant_size(&tenant_stats, num7), list2));
								num6++;
							}
							IList<TenantStats> list3 = list;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<tenant_stats*, void>)(&global::_003CModule_003E.fs_002Etenant_stats_002E_007Bdtor_007D), &tenant_stats);
							throw;
						}
						try
						{
							global::_003CModule_003E.std_002Evector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_002E_Tidy((vector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tenant_stats, 24)));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &tenant_stats);
							throw;
						}
						global::_003CModule_003E.std_002Evector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E_002E_Tidy((vector_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_002Cunsigned_0020__int64_003E_0020_003E_0020_003E*)(&tenant_stats));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<optional_003Cfs_003A_003Atenant_stats_003E*, void>)(&global::_003CModule_003E.boost_002Eoptional_003Cfs_003A_003Atenant_stats_003E_002E_007Bdtor_007D), &optional_003Cfs_003A_003Atenant_stats_003E2);
						throw;
					}
					global::_003CModule_003E.boost_002Eoptional_detail_002Eoptional_base_003Cfs_003A_003Atenant_stats_003E_002Edestroy((optional_base_003Cfs_003A_003Atenant_stats_003E*)(&optional_003Cfs_003A_003Atenant_stats_003E2));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Aquery_003A_003Anode_003E_0020_003E_0020_003E_002E_Tidy(&obj);
			}
			catch
			{
				//try-fault
				((IDisposable)marshalContext).Dispose();
				throw;
			}
			((IDisposable)marshalContext).Dispose();
			return list;
			IL_023f:
			((IDisposable)marshalContext).Dispose();
			return result;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num11 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
			try
			{
				try
				{
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num11 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num11 != 0;
				}).Invoke())
				{
				}
				if (num11 != 0)
				{
					throw;
				}
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num11);
			}
		}
		finally
		{
			SubRef();
		}
		return null;
	}

	public unsafe virtual byte[] GetHealthInfo([MarshalAs(UnmanagedType.U1)] bool verbose)
	{
		//IL_0008: Expected I8, but got I
		//IL_0132: Expected I, but got I8
		//IL_00f2: Expected I, but got I8
		//IL_00f2: Expected I, but got I8
		//IL_0102: Expected I, but got I8
		//IL_0022: Expected I, but got I8
		//IL_0024: Expected I8, but got I
		//IL_002d: Expected I, but got I8
		//IL_0055: Expected I, but got I8
		//IL_005f: Expected I, but got I8
		//IL_0050: Expected I, but got I8
		//IL_0081: Expected I, but got I8
		//IL_008c: Expected I, but got I8
		//IL_00d6: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		ifsplugin* plugin = get_plugin();
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E);
			long num2 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E*, byte, shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E*>)(*(ulong*)(*(long*)plugin + 432)))((nint)plugin, &shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E, verbose ? ((byte)1) : ((byte)0));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E2);
			try
			{
				global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E_002E_007Bctor_007D(&shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E2, (shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E*)num2);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E);
				throw;
			}
			byte[] array;
			try
			{
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E, 8)));
				}
				ihealth_info* ptr = (ihealth_info*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E2));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
				global::_003CModule_003E.fastservermessages_002Epacker_002Epack(&byte_buffer, (iserializable*)(*(ulong*)(&shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E2)));
				try
				{
					ulong num3 = System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 40));
					array = new byte[CheckedCasts.Cast_003Cint_002Cunsigned_0020__int64_003E(System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 40)))];
					sbyte* ptr2 = (sbyte*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 16));
					Marshal.Copy((IntPtr)(void*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 16)), array, 0, array.Length);
					SubRef();
					byte[] array2 = array;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
					throw;
				}
				global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E_002E_007Bdtor_007D), &shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E2);
				throw;
			}
			if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E2, 8)) != 0L)
			{
				global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cfastservermessages_003A_003Aihealth_info_003E2, 8)));
			}
			return array;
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
					SubRef();
					global::_003CModule_003E._CxxThrowException(null, null);
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num4 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num4 != 0;
				}).Invoke())
				{
				}
				if (num4 != 0)
				{
					throw;
				}
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num4);
			}
		}
		return null;
	}

	public unsafe virtual void InjectMemberIssueIntoFastServer(int code, string message, int severity)
	{
		//IL_009b: Expected I, but got I8
		ifsplugin* plugin = get_plugin();
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out failure_code failure_code);
			failure_code* ptr = &failure_code;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj);
			basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* ptr2 = &obj;
			basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* ptr3 = global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cclass_0020std_003A_003Abasic_string_003Cchar_002Cstruct_0020std_003A_003Achar_traits_003Cchar_003E_002Cclass_0020std_003A_003Aallocator_003Cchar_003E_0020_003E_002Cclass_0020System_003A_003AString_0020_005E_003E(&obj, &message);
			try
			{
				*(int*)(&failure_code) = code;
				System.Runtime.CompilerServices.Unsafe.As<failure_code, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 4)) = severity;
				basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* pThis = (basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 8));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _One_then_variadic_args_t one_then_variadic_args_t2);
				_One_then_variadic_args_t one_then_variadic_args_t = one_then_variadic_args_t2;
				try
				{
					System.Runtime.CompilerServices.Unsafe.As<failure_code, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 24)) = 0L;
					System.Runtime.CompilerServices.Unsafe.As<failure_code, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 32)) = 0L;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_val_003Cstd_003A_003A_Simple_types_003Cchar_003E_0020_003E._Bxty*, void>)(&global::_003CModule_003E.std_002E_String_val_003Cstd_003A_003A_Simple_types_003Cchar_003E_0020_003E_002E_Bxty_002E_007Bdtor_007D), pThis);
					throw;
				}
				try
				{
					global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Construct_lv_contents((basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref failure_code, 8)), ptr3);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), pThis);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), ptr3);
				throw;
			}
			try
			{
				global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy_deallocate(ptr3);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002E_007Bdtor_007D), ptr3);
				throw;
			}
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, failure_code*, void>)(*(ulong*)(*(long*)plugin + 128)))((nint)plugin, &failure_code);
		}
		finally
		{
			SubRef();
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe virtual bool GetDeepReconfiguration()
	{
		//IL_0017: Expected I, but got I8
		ifsplugin* plugin = get_plugin();
		try
		{
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)plugin + 440)))((nint)plugin) != 0;
		}
		finally
		{
			SubRef();
		}
	}

	public unsafe virtual void DumpIndex(IndexDumpParameters parameters, string outputPath)
	{
		//IL_000d: Expected I8, but got I
		//IL_00dd: Expected I, but got I8
		//IL_00a2: Expected I, but got I8
		//IL_007c: Expected I, but got I8
		//IL_0136: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		byte condition = ((parameters != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition != 0, "parameters");
		ManagedAsserts.Verify<ArgumentNullException>(outputPath != null, "outputPath");
		MarshalContext marshalContext2 = new MarshalContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj);
		try
		{
			marshalContext = marshalContext2;
			marshalContext.Add_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AIndexDumpParameters_0020_005E_003E(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E, parameters);
			try
			{
				marshalContext.Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(&obj, outputPath);
				try
				{
					ifsplugin* plugin = get_plugin();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
					try
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E2);
						shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E* ptr = &shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E2;
						shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E* ptr2 = global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E_002E_007Bctor_007D(&shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E2, &shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E);
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E*, basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(*(ulong*)(*(long*)plugin + 448)))((nint)plugin, ptr2, &obj);
					}
					catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
					{
						uint num3 = 0u;
						global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
						try
						{
							try
							{
								throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
							global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num3);
						}
					}
					finally
					{
						SubRef();
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj);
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
		}
		catch
		{
			//try-fault
			((IDisposable)marshalContext).Dispose();
			throw;
		}
		((IDisposable)marshalContext).Dispose();
		try
		{
			try
			{
				try
				{
					return;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E_002E_007Bdtor_007D), &shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			((IDisposable)marshalContext).Dispose();
			throw;
		}
	}

	private void AddRefLocked()
	{
		_references++;
	}

	private void SubRefLocked()
	{
		if (--_references == 0)
		{
			Monitor.PulseAll(_path);
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private unsafe bool Restart()
	{
		//IL_0013: Expected I8, but got I
		//IL_0022: Expected I, but got I8
		//IL_0025: Expected I, but got I8
		//IL_0280: Expected I, but got I8
		//IL_0244: Expected I, but got I8
		//IL_0050: Expected I, but got I8
		//IL_0060: Expected I, but got I8
		//IL_01bd: Expected I, but got I8
		//IL_0179: Expected I, but got I8
		//IL_018d: Expected I, but got I8
		MarshalContext marshalContext = null;
		string text = null;
		string text2 = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		Monitor.Enter(_path);
		void* ptr = null;
		ifsplugin* ptr2 = null;
		global::_003CModule_003E.fs_002Eincrement_plugin_count();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			while (_references > 0)
			{
				Monitor.Wait(_path);
			}
			ptr2 = _plugin;
			_plugin = null;
			ifsplugin* intPtr = ptr2;
			ptr = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void*>)(*(ulong*)(*(long*)intPtr + 200)))((nint)intPtr);
			global::_003CModule_003E.fs_002Edelete_fsplugin(ptr2);
			MarshalContext marshalContext2 = new MarshalContext();
			bool flag;
			try
			{
				marshalContext = marshalContext2;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E obj);
				marshalContext.Add_003Cstd_003A_003Avector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AProperty_0020_005E_003E_0020_005E_003E(&obj, _propertyList);
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E obj2);
					marshalContext.Add_003Cstd_003A_003Amap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003ADictionary_003CSystem_003A_003AString_0020_005E_002CSystem_003A_003AString_0020_005E_003E_0020_005E_003E(&obj2, _configList);
					try
					{
						text = _path;
						marshal_context mc = marshalContext.mc;
						char* ptr3 = marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text, mc._clean_up_list);
						text2 = _instance_id;
						marshal_context mc2 = marshalContext.mc;
						char* ptr4 = marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text2, mc2._clean_up_list);
						System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj3);
						global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bctor_007D(&obj3, ptr4);
						try
						{
							System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj4);
							global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bctor_007D(&obj4, ptr3);
							try
							{
								ptr2 = global::_003CModule_003E.fs_002Ecreate_fsplugin_ptr(&obj4, &obj3, &obj, &obj2);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj4);
								throw;
							}
							try
							{
								global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_Tidy_deallocate(&obj4);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj4);
								throw;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj3);
							throw;
						}
						try
						{
							global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_Tidy_deallocate(&obj3);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj3);
							throw;
						}
						flag = true;
						if (ptr2 != null)
						{
							IList<RankingModel> rankModelList = _rankModelList;
							System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E obj5);
							try
							{
								MarshalContextHelper_003Cstd_003A_003Avector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003ARankingModel_0020_005E_003E_0020_005E_003E.Add(&obj5, marshalContext, rankModelList);
								num |= 4;
								System.Runtime.CompilerServices.Unsafe.SkipInit(out restart_t restart_t);
								flag = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, vector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E*, restart_t, byte>)(*(ulong*)(*(long*)ptr2 + 8)))((nint)ptr2, &obj5, *global::_003CModule_003E.fs_002Erestart_t_002Eyes(&restart_t)) != 0;
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void*, void>)(*(ulong*)(*(long*)ptr2 + 208)))((nint)ptr2, ptr);
								num &= 0xFFFFFFFBu;
							}
							catch
							{
								//try-fault
								if ((num & 4) != 0)
								{
									num &= 0xFFFFFFFBu;
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj5);
								}
								throw;
							}
							global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E_002E_Tidy(&obj5);
						}
						_plugin = ptr2;
						ptr2 = null;
						bool flag2 = flag;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						throw;
					}
					try
					{
						global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_Tidy((_Tree_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj2));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						throw;
					}
					global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D((_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj2));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E_002E_Tidy(&obj);
			}
			catch
			{
				//try-fault
				((IDisposable)marshalContext).Dispose();
				throw;
			}
			((IDisposable)marshalContext).Dispose();
			return flag;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num3 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
			try
			{
				try
				{
					throw new FastServerException(global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002EMakeErrorString(_instance_id, global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EFastServer_002Eexception_to_string(ex)));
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
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num3);
			}
		}
		finally
		{
			global::_003CModule_003E.fs_002Edecrement_plugin_count();
			global::_003CModule_003E.fs_002Edelete_fsplugin(ptr2);
			global::_003CModule_003E.fs_002Edestroy_opaque_pointer(ptr);
			Monitor.Exit(_path);
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool LatentRefinableChanged(IList<Property> oldPropertyList, IList<Property> newPropertyList)
	{
		foreach (Property oldProperty in oldPropertyList)
		{
			if (!oldProperty.Refinable && !oldProperty.Sortable)
			{
				continue;
			}
			IEnumerator<Property> enumerator2 = newPropertyList.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					Property current2 = enumerator2.Current;
					if (oldProperty.Name == current2.Name)
					{
						if (oldProperty.LatentRefinable != current2.LatentRefinable)
						{
							return true;
						}
						break;
					}
				}
			}
			finally
			{
				IEnumerator<Property> enumerator3 = enumerator2;
				IDisposable disposable = enumerator2;
				enumerator2?.Dispose();
			}
		}
		return false;
	}

	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007EPlugin();
		}
		else
		{
			base.Finalize();
		}
	}

	public virtual sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}
}
