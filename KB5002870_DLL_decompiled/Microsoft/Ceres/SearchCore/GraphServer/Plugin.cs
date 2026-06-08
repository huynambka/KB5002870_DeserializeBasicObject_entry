using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using _003CCppImplementationDetails_003E;
using Microsoft.Ceres.SearchCore.GraphServer.Operations;
using boost.noncopyable_;
using fastos;
using fl.io;
using fl.util;
using graph;
using graph.filter;
using graph_seeding_model;
using graph_status_model;
using kvs;
using logging.levels;
using msclr.interop;
using std;

namespace Microsoft.Ceres.SearchCore.GraphServer;

public class Plugin : IDisposable
{
	private int _references;

	private unsafe plugin* _plugin;

	private string _path;

	private string _instance_id;

	private Recorder _recorder;

	private Action<int, string, int> _seeding_requested;

	public unsafe Plugin(string path, string instance_id, Action<int, string, int> seeding_requested)
	{
		//IL_0008: Expected I8, but got I
		//IL_00b3: Expected I, but got I8
		//IL_006f: Expected I, but got I8
		//IL_007f: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		_seeding_requested = seeding_requested;
		base._002Ector();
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
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new GraphServerException(instance_id + ": std::exception");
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

	public unsafe Plugin(string path, string instance_id)
	{
		//IL_0008: Expected I8, but got I
		//IL_00b3: Expected I, but got I8
		//IL_006f: Expected I, but got I8
		//IL_007f: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		_seeding_requested = null;
		base._002Ector();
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
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new GraphServerException(instance_id + ": std::exception");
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

	public unsafe void Init()
	{
		//IL_0008: Expected I8, but got I
		//IL_0092: Expected I, but got I8
		//IL_0049: Expected I, but got I8
		//IL_0059: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		try
		{
			if (_recorder != null)
			{
				_recorder.LogInit(new Init());
			}
			if (!Start())
			{
				throw new Exception("Unable to init graphserver");
			}
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new GraphServerException(_instance_id + ": std::exception");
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

	public unsafe void UpdateConfig()
	{
		//IL_0008: Expected I8, but got I
		//IL_008d: Expected I, but got I8
		//IL_0044: Expected I, but got I8
		//IL_0054: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		if (_recorder != null)
		{
			_recorder.LogInit(new Init());
		}
		plugin* plugin = get_plugin();
		try
		{
			global::_003CModule_003E.graph_002Eplugin_002Ereconfigure(plugin);
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new GraphServerException(_instance_id + ": std::exception");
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

	public unsafe void SetUpRecorder()
	{
		//IL_0024: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY01PEBD _0024ArrayType_0024_0024_0024BY01PEBD);
		*(long*)(&_0024ArrayType_0024_0024_0024BY01PEBD) = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0EM_0040KIOHCCMN_0040HKEY_LOCAL_MACHINE_003F2SOFTWARE_003F2Micr_0040);
		System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01PEBD, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01PEBD, 8)) = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FB_0040CPMFNICG_0040HKEY_LOCAL_MACHINE_003F2SOFTWARE_003F2Micr_0040);
		ulong num = 0uL;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out registry_key registry_key);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out bool flag);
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
					goto IL_0096;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<registry_key*, void>)(&global::_003CModule_003E.fastos_002Eregistry_key_002E_007Bdtor_007D), &registry_key);
				throw;
			}
			global::_003CModule_003E.fastos_002Eregistry_key_002E_007Bdtor_007D(&registry_key);
			goto IL_00f7;
			IL_0096:
			try
			{
				global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bctor_007D(&obj2, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_08HIBHIEGO_0040recorder_003F_0024AA_0040));
				byte b;
				try
				{
					b = ((!global::_003CModule_003E.fastos_002Eregistry_key_002Eread_value(&registry_key, &obj2, &flag)) ? ((byte)1) : ((byte)0));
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
				if (b == 0)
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
			goto IL_00f7;
			IL_00f7:
			num++;
			if (num >= 2)
			{
				return;
			}
		}
		try
		{
			if (flag)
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

	public unsafe Indexer CreateIndexer()
	{
		//IL_0009: Expected I8, but got I
		//IL_00cc: Expected I, but got I8
		//IL_0081: Expected I, but got I8
		//IL_0092: Expected I, but got I8
		//IL_003a: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		plugin* plugin = get_plugin();
		try
		{
			indexer_impl* ptr = (indexer_impl*)global::_003CModule_003E.@new(16uL);
			indexer_impl* ptr3;
			try
			{
				if (ptr != null)
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cgraph_003A_003Aiindexer_003E shared_ptr_003Cgraph_003A_003Aiindexer_003E);
					shared_ptr_003Cgraph_003A_003Aiindexer_003E* ptr2 = &shared_ptr_003Cgraph_003A_003Aiindexer_003E;
					shared_ptr_003Cgraph_003A_003Aiindexer_003E* i = global::_003CModule_003E.graph_002Eplugin_002Eget_indexer(plugin, &shared_ptr_003Cgraph_003A_003Aiindexer_003E);
					ptr3 = global::_003CModule_003E.graph_002Eindexer_impl_002E_007Bctor_007D(ptr, i);
				}
				else
				{
					ptr3 = null;
				}
				indexer_impl* ptr4 = ptr3;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.delete(ptr);
				throw;
			}
			Indexer indexer = new Indexer(this, ptr3);
			Recorder recorder = _recorder;
			if (recorder != null)
			{
				indexer.SetRecorder(recorder);
			}
			AddRef();
			return indexer;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new GraphServerException(_instance_id + ": std::exception");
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
		return null;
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
	public unsafe bool Stop()
	{
		//IL_0009: Expected I8, but got I
		//IL_00ca: Expected I, but got I8
		//IL_007f: Expected I, but got I8
		//IL_0090: Expected I, but got I8
		//IL_0035: Expected I, but got I8
		//IL_0064: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		Monitor.Enter(_path);
		try
		{
			plugin* plugin = _plugin;
			if (plugin == null)
			{
				return false;
			}
			plugin* ptr = plugin;
			global::_003CModule_003E.graph_002Eplugin_002Eset_shutting_down(plugin);
			_plugin = null;
			while (_references > 0)
			{
				Monitor.Wait(_path);
			}
			plugin* ptr2 = ptr;
			plugin* ptr3 = ptr;
			if (ptr != null)
			{
				void* ptr4 = global::_003CModule_003E.graph_002Eplugin_002E__delDtor(ptr, 1u);
			}
			else
			{
				void* ptr4 = null;
			}
			return true;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new GraphServerException(_instance_id + ": std::exception");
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
	public unsafe bool Start()
	{
		//IL_0011: Expected I8, but got I
		//IL_0231: Expected I, but got I8
		//IL_01e6: Expected I, but got I8
		//IL_01f7: Expected I, but got I8
		//IL_0155: Expected I, but got I8
		MarshalContext marshalContext = null;
		string text = null;
		string text2 = null;
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		Monitor.Enter(_path);
		try
		{
			if (_plugin != null)
			{
				throw new InvalidOperationException("GraphServer Plugin already Initialized");
			}
			MarshalContext marshalContext2 = new MarshalContext();
			try
			{
				marshalContext = marshalContext2;
				text = _path;
				marshal_context mc = marshalContext.mc;
				char* ptr = marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text, mc._clean_up_list);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj);
				global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bctor_007D(&obj, ptr);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj2);
				try
				{
					global::_003CModule_003E.fs_002Eutil_002Ewstring_to_string(&obj2, &obj);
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
						global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_Tidy_deallocate(&obj);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
						throw;
					}
					text2 = _instance_id;
					marshal_context mc2 = marshalContext.mc;
					char* ptr2 = marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text2, mc2._clean_up_list);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj3);
					global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bctor_007D(&obj3, ptr2);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj4);
					try
					{
						global::_003CModule_003E.fs_002Eutil_002Ewstring_to_string(&obj4, &obj3);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj3);
						throw;
					}
					try
					{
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
						plugin* ptr3 = (plugin*)global::_003CModule_003E.@new(136uL);
						plugin* ptr6;
						try
						{
							if (ptr3 != null)
							{
								System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Clogging_003A_003Aconfig_003E shared_ptr_003Clogging_003A_003Aconfig_003E);
								shared_ptr_003Clogging_003A_003Aconfig_003E* ptr4 = &shared_ptr_003Clogging_003A_003Aconfig_003E;
								level level = (level)2;
								bool flag = false;
								level level2 = (level)5;
								bool flag2 = false;
								level level3 = (level)2;
								bool flag3 = true;
								System.Runtime.CompilerServices.Unsafe.SkipInit(out pair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E obj5);
								*(sbyte*)(&obj5) = 0;
								System.Runtime.CompilerServices.Unsafe.As<pair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 4)) = 2;
								System.Runtime.CompilerServices.Unsafe.SkipInit(out pair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E obj6);
								*(sbyte*)(&obj6) = 0;
								System.Runtime.CompilerServices.Unsafe.As<pair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj6, 4)) = 5;
								System.Runtime.CompilerServices.Unsafe.SkipInit(out pair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E obj7);
								*(sbyte*)(&obj7) = 1;
								System.Runtime.CompilerServices.Unsafe.As<pair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 4)) = 2;
								shared_ptr_003Clogging_003A_003Aconfig_003E* ptr5 = global::_003CModule_003E.std_002Emake_shared_003Cclass_0020logging_003A_003Aconfig_002Cstruct_0020std_003A_003Apair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E_002Cstruct_0020std_003A_003Apair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E_002Cstruct_0020std_003A_003Apair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E_0020_003E(&shared_ptr_003Clogging_003A_003Aconfig_003E, &obj7, &obj6, &obj5);
								ptr6 = global::_003CModule_003E.graph_002Eplugin_002E_007Bctor_007D(ptr3, &obj2, &obj4, ptr5);
							}
							else
							{
								ptr6 = null;
							}
							plugin* ptr7 = ptr6;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.delete(ptr3);
							throw;
						}
						_plugin = ptr6;
						bool flag4 = true;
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
				((IDisposable)marshalContext).Dispose();
				throw;
			}
			((IDisposable)marshalContext).Dispose();
			return true;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new GraphServerException(_instance_id + ": std::exception");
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

	public unsafe int Lookup(byte[] queryBuffer, long generationId, out byte[] resultBuffer)
	{
		//IL_000d: Expected I8, but got I
		//IL_0263: Expected I, but got I8
		//IL_021f: Expected I, but got I8
		//IL_02c6: Expected I, but got I8
		//IL_027d: Expected I, but got I8
		//IL_028d: Expected I, but got I8
		//IL_022f: Expected I, but got I8
		//IL_00c7: Expected I, but got I8
		//IL_00c7: Expected I, but got I8
		//IL_00fb: Expected I, but got I8
		//IL_00fb: Expected I, but got I8
		//IL_00fd: Expected I8, but got I
		//IL_011a: Expected I, but got I8
		//IL_013d: Expected I, but got I8
		//IL_0148: Expected I, but got I8
		//IL_01f6: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		byte condition = ((queryBuffer != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition != 0, "queryBuffer");
		if (!CheckedCasts.TryCast_003Cunsigned_0020__int64_002C__int64_003E(generationId))
		{
			ManagedAsserts.VerifyArgumentRange(condition: false, "generationId", generationId, "Failed to convert 'generationId' to 'uint64_t'.");
		}
		if (_recorder != null)
		{
			_recorder.LogQuery(new Query(queryBuffer, generationId));
		}
		MarshalContext marshalContext2 = new MarshalContext();
		byte b = 0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_003E obj);
		byte b3;
		try
		{
			marshalContext = marshalContext2;
			marshalContext.Add_003Cfl_003A_003Autil_003A_003Abyte_buffer_002Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E(&byte_buffer, queryBuffer);
			byte b2 = 0;
			try
			{
				marshalContext.Add_003Ckvs_003A_003Aid_t_003Cunsigned_0020__int64_003E_002C__int64_003E(&obj, generationId);
				b3 = 0;
				try
				{
					plugin* plugin = get_plugin();
					try
					{
						int result2;
						System.Runtime.CompilerServices.Unsafe.SkipInit(out consistency_exception* ptr5);
						try
						{
							System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cgraph_query_model_003A_003Aiactor_query_003E shared_ptr_003Cgraph_query_model_003A_003Aiactor_query_003E);
							global::_003CModule_003E.graph_query_model_002Epacker_002Eunpack_actor_query(&shared_ptr_003Cgraph_query_model_003A_003Aiactor_query_003E, (input_stream*)((ref *(_003F*)(*(int*)(*(long*)(&byte_buffer) + 12))) + (ref *(_003F*)(&byte_buffer))));
							try
							{
								resultBuffer = null;
								System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_003E obj2);
								id_t_003Cunsigned_0020__int64_003E* ptr = &obj2;
								*(long*)(&obj2) = *(long*)(&obj);
								System.Runtime.CompilerServices.Unsafe.SkipInit(out query query);
								global::_003CModule_003E.graph_002Equery_002E_007Bctor_007D(&query, &shared_ptr_003Cgraph_query_model_003A_003Aiactor_query_003E, &obj2);
								try
								{
									_GUID* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cgraph_query_model_003A_003Aiactor_query_003E)) + 80)))((nint)(*(long*)(&shared_ptr_003Cgraph_query_model_003A_003Aiactor_query_003E)));
									System.Runtime.CompilerServices.Unsafe.SkipInit(out tenant_t tenant_t);
									// IL cpblk instruction
									System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref tenant_t, ptr2, 16);
									System.Runtime.CompilerServices.Unsafe.SkipInit(out result result);
									global::_003CModule_003E.graph_002Eplugin_002Elookup(plugin, &result, &tenant_t, &query);
									try
									{
										System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_003E obj3);
										id_t_003Cunsigned_0020__int64_003E* pThis = &obj3;
										*(long*)(&obj3) = *(long*)(&obj);
										long num4;
										try
										{
											long num3 = *(long*)(&shared_ptr_003Cgraph_query_model_003A_003Aiactor_query_003E);
											num4 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*>)(*(ulong*)(*(long*)num3 + 64)))((nint)num3);
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_003E*, void>)(&global::_003CModule_003E.kvs_002Eid_t_003Cunsigned_0020__int64_003E_002E_007Bdtor_007D), pThis);
											throw;
										}
										System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer2);
										global::_003CModule_003E.graph_002Eresult_002Eto_cheetah_buffer(&result, &byte_buffer2, (_GUID*)num4, &obj3);
										try
										{
											ulong num5 = System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer2, 40));
											resultBuffer = new byte[CheckedCasts.Cast_003Cint_002Cunsigned_0020__int64_003E(System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer2, 40)))];
											sbyte* ptr3 = (sbyte*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer2, 16));
											IntPtr source = (IntPtr)(void*)System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer2, 16));
											byte[] array = resultBuffer;
											Marshal.Copy(source, array, 0, array.Length);
											result2 = (int)global::_003CModule_003E.graph_002Eresult_002Enum_actions(&result);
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
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<result*, void>)(&global::_003CModule_003E.graph_002Eresult_002E_007Bdtor_007D), &result);
										throw;
									}
									try
									{
										global::_003CModule_003E.std_002Evector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_Tidy((vector_003Cchar_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref result, 24)));
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_003E*, void>)(&global::_003CModule_003E.kvs_002Eid_t_003Cunsigned_0020__int64_003E_002E_007Bdtor_007D), &result);
										throw;
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<query*, void>)(&global::_003CModule_003E.graph_002Equery_002E_007Bdtor_007D), &query);
									throw;
								}
								try
								{
									filter* ptr4 = (filter*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref query, 24));
									global::_003CModule_003E.std_002E_Func_class_003Cbool_002Cgraph_model_003A_003Aaction_0020const_0020_0026_003E_002E_Tidy((_Func_class_003Cbool_002Cgraph_model_003A_003Aaction_0020const_0020_0026_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref query, 24)));
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_003E*, void>)(&global::_003CModule_003E.kvs_002Eid_t_003Cunsigned_0020__int64_003E_002E_007Bdtor_007D), &query);
									throw;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cgraph_query_model_003A_003Aiactor_query_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cgraph_query_model_003A_003Aiactor_query_003E_002E_007Bdtor_007D), &shared_ptr_003Cgraph_query_model_003A_003Aiactor_query_003E);
								throw;
							}
							if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cgraph_query_model_003A_003Aiactor_query_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cgraph_query_model_003A_003Aiactor_query_003E, 8)) != 0L)
							{
								global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cgraph_query_model_003A_003Aiactor_query_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cgraph_query_model_003A_003Aiactor_query_003E, 8)));
							}
						}
						catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVconsistency_exception_0040kvs_0040_0040_00408), 9, &ptr5) != 0)
						{
							uint num6 = 0u;
							global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
							try
							{
								try
								{
									consistency_exception* intPtr = ptr5;
									InjectMemberIssueIntoGraphServer(0, global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cclass_0020System_003A_003AString_0020_005E_003E(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, sbyte*>)(*(ulong*)(*(long*)intPtr + 8)))((nint)intPtr)), 0);
									global::_003CModule_003E._CxxThrowException(null, null);
								}
								catch when (((Func<bool>)delegate
								{
									// Could not convert BlockContainer to single expression
									num6 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
									return (byte)num6 != 0;
								}).Invoke())
								{
									goto IL_0255;
								}
								goto end_IL_0220;
								IL_0255:
								if (num6 != 0)
								{
									throw;
								}
								end_IL_0220:;
							}
							finally
							{
								global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num6);
							}
							goto end_IL_0089;
						}
						catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
						{
							uint num6 = 0u;
							global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
							try
							{
								try
								{
									throw new GraphServerException(_instance_id + ": std::exception");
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
							goto end_IL_0089;
						}
						global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
						b = 1;
						((IDisposable)marshalContext).Dispose();
						return result2;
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
					if (b3 == 0)
					{
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_003E*, void>)(&global::_003CModule_003E.kvs_002Eid_t_003Cunsigned_0020__int64_003E_002E_007Bdtor_007D), &obj);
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
		b3 = 0;
		try
		{
			byte b2 = 0;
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
					if (b3 == 0)
					{
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_003E*, void>)(&global::_003CModule_003E.kvs_002Eid_t_003Cunsigned_0020__int64_003E_002E_007Bdtor_007D), &obj);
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

	public unsafe long GetNewestGenerationId()
	{
		//IL_0008: Expected I8, but got I
		//IL_0098: Expected I, but got I8
		//IL_004f: Expected I, but got I8
		//IL_005f: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		plugin* plugin = get_plugin();
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_003E obj);
			id_t_003Cunsigned_0020__int64_003E* ptr = global::_003CModule_003E.graph_002Eplugin_002Eget_newest_generation_id(plugin, &obj);
			id_t_003Cunsigned_0020__int64_003E* ptr2 = ptr;
			ulong num2;
			try
			{
				num2 = *(ulong*)ptr;
				long num3 = (long)num2;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_003E*, void>)(&global::_003CModule_003E.kvs_002Eid_t_003Cunsigned_0020__int64_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			return (long)num2;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
		{
			uint num4 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new GraphServerException(_instance_id + ": std::exception");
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
		finally
		{
			SubRef();
		}
		return 0L;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool Checkpoint(long genid)
	{
		//IL_000e: Expected I8, but got I
		//IL_00ca: Expected I, but got I8
		//IL_0086: Expected I, but got I8
		//IL_012f: Expected I, but got I8
		//IL_00e4: Expected I, but got I8
		//IL_00f5: Expected I, but got I8
		//IL_0096: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		if (_recorder != null)
		{
			_recorder.LogCheckpoint(new Checkpoint(genid));
		}
		MarshalContext marshalContext2 = new MarshalContext();
		byte b = 0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_003E obj);
		byte b2;
		try
		{
			marshalContext = marshalContext2;
			marshalContext.Add_003Ckvs_003A_003Aid_t_003Cunsigned_0020__int64_003E_002C__int64_003E(&obj, genid);
			b2 = 0;
			try
			{
				plugin* plugin = get_plugin();
				try
				{
					bool result;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out consistency_exception* ptr2);
					bool result2;
					try
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_003E obj2);
						id_t_003Cunsigned_0020__int64_003E* ptr = &obj2;
						*(long*)(&obj2) = *(long*)(&obj);
						result = global::_003CModule_003E.graph_002Eplugin_002Echeckpoint(plugin, &obj2);
					}
					catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVconsistency_exception_0040kvs_0040_0040_00408), 9, &ptr2) != 0)
					{
						uint num3 = 0u;
						global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
						try
						{
							try
							{
								consistency_exception* intPtr = ptr2;
								InjectMemberIssueIntoGraphServer(0, global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cclass_0020System_003A_003AString_0020_005E_003E(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, sbyte*>)(*(ulong*)(*(long*)intPtr + 8)))((nint)intPtr)), 0);
								result2 = false;
							}
							catch when (((Func<bool>)delegate
							{
								// Could not convert BlockContainer to single expression
								num3 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
								return (byte)num3 != 0;
							}).Invoke())
							{
								goto IL_00bb;
							}
							goto end_IL_0087;
							IL_00bb:
							if (num3 != 0)
							{
								throw;
							}
							goto end_IL_0047;
							end_IL_0087:;
						}
						finally
						{
							global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num3);
						}
						goto IL_0136;
					}
					catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
					{
						uint num3 = 0u;
						global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
						try
						{
							try
							{
								throw new GraphServerException(_instance_id + ": std::exception");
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
						goto end_IL_0047;
					}
					((IDisposable)marshalContext).Dispose();
					return result;
					IL_0136:
					((IDisposable)marshalContext).Dispose();
					return result2;
					end_IL_0047:;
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_003E*, void>)(&global::_003CModule_003E.kvs_002Eid_t_003Cunsigned_0020__int64_003E_002E_007Bdtor_007D), &obj);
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
				return false;
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_003E*, void>)(&global::_003CModule_003E.kvs_002Eid_t_003Cunsigned_0020__int64_003E_002E_007Bdtor_007D), &obj);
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

	public unsafe void ForceCompaction()
	{
		//IL_0008: Expected I8, but got I
		//IL_0074: Expected I, but got I8
		//IL_002b: Expected I, but got I8
		//IL_003b: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		plugin* plugin = get_plugin();
		try
		{
			global::_003CModule_003E.graph_002Eplugin_002Eforce_compaction(plugin);
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new GraphServerException(_instance_id + ": std::exception");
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
	public unsafe bool IsCompactionNeededFlagSet()
	{
		//IL_0008: Expected I8, but got I
		//IL_0075: Expected I, but got I8
		//IL_002c: Expected I, but got I8
		//IL_003c: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		plugin* plugin = get_plugin();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
		try
		{
			result = global::_003CModule_003E.graph_002Eplugin_002Eis_compaction_needed_flag_set(plugin);
			return result;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new GraphServerException(_instance_id + ": std::exception");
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
		return result;
	}

	public string InstanceId()
	{
		return _instance_id;
	}

	public unsafe byte[] GetHealthInfo([MarshalAs(UnmanagedType.U1)] bool verbose)
	{
		//IL_0008: Expected I8, but got I
		//IL_00fc: Expected I, but got I8
		//IL_00bc: Expected I, but got I8
		//IL_00bc: Expected I, but got I8
		//IL_00cc: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		//IL_002a: Expected I, but got I8
		//IL_004c: Expected I, but got I8
		//IL_0057: Expected I, but got I8
		//IL_00a1: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		plugin* plugin = get_plugin();
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cgraph_status_model_003A_003Aihealth_info_003E shared_ptr_003Cgraph_status_model_003A_003Aihealth_info_003E);
			global::_003CModule_003E.graph_002Eplugin_002Eget_health_info(plugin, &shared_ptr_003Cgraph_status_model_003A_003Aihealth_info_003E, verbose);
			byte[] array;
			try
			{
				ihealth_info* ptr = (ihealth_info*)(*(ulong*)(&shared_ptr_003Cgraph_status_model_003A_003Aihealth_info_003E));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
				global::_003CModule_003E.graph_status_model_002Epacker_002Epack(&byte_buffer, (iserializable*)(*(ulong*)(&shared_ptr_003Cgraph_status_model_003A_003Aihealth_info_003E)));
				try
				{
					ulong num2 = System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 40));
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cgraph_status_model_003A_003Aihealth_info_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cgraph_status_model_003A_003Aihealth_info_003E_002E_007Bdtor_007D), &shared_ptr_003Cgraph_status_model_003A_003Aihealth_info_003E);
				throw;
			}
			if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cgraph_status_model_003A_003Aihealth_info_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cgraph_status_model_003A_003Aihealth_info_003E, 8)) != 0L)
			{
				global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cgraph_status_model_003A_003Aihealth_info_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cgraph_status_model_003A_003Aihealth_info_003E, 8)));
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

	public unsafe static void SetIOLayerOverrideDll(string path)
	{
		MarshalContext marshalContext = null;
		uint num = 0u;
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

	public unsafe Dictionary<Guid, long[]> GetActorIds(long first)
	{
		//Discarded unreachable code: IL_0185
		//IL_000b: Expected I8, but got I
		//IL_0165: Expected I, but got I8
		//IL_011a: Expected I, but got I8
		//IL_012b: Expected I, but got I8
		//IL_0073: Expected I, but got I8
		//IL_007a: Expected I, but got I8
		//IL_0097: Expected I, but got I8
		//IL_00b0: Expected I, but got I8
		MarshalContext marshalContext = null;
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		Dictionary<Guid, long[]> dictionary = new Dictionary<Guid, long[]>();
		MarshalContext marshalContext2 = new MarshalContext();
		try
		{
			marshalContext = marshalContext2;
			ulong num2 = CheckedCasts.Cast_003Cunsigned_0020__int64_002C__int64_003E(first);
			plugin* plugin = get_plugin();
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out map_003C_GUID_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_002Cstd_003A_003Aless_003C_GUID_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E_0020_003E_0020_003E obj);
				global::_003CModule_003E.graph_002Eplugin_002Eget_actor_ids(plugin, &obj, num2);
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out _Tree_iterator_003Cstd_003A_003A_Tree_val_003Cstd_003A_003A_Tree_simple_types_003Cstd_003A_003Apair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E_0020_003E_0020_003E_0020_003E obj2);
					global::_003CModule_003E.std_002Ebegin_003Cclass_0020std_003A_003Amap_003Cstruct_0020_GUID_002Cclass_0020std_003A_003Avector_003Cunsigned_0020__int64_002Cclass_0020std_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_002Cstruct_0020std_003A_003Aless_003Cstruct_0020_GUID_003E_002Cclass_0020std_003A_003Aallocator_003Cstruct_0020std_003A_003Apair_003Cstruct_0020_GUID_0020const_0020_002Cclass_0020std_003A_003Avector_003Cunsigned_0020__int64_002Cclass_0020std_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E_0020_003E_0020_003E_0020_003E(&obj2, &obj);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out _Tree_iterator_003Cstd_003A_003A_Tree_val_003Cstd_003A_003A_Tree_simple_types_003Cstd_003A_003Apair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E_0020_003E_0020_003E_0020_003E obj3);
					while (true)
					{
						*(long*)(&obj3) = *(long*)(&obj);
						int num3 = ((*(long*)(&obj2) == *(long*)(&obj)) ? 1 : 0);
						int num4 = (((byte)num3 == 0) ? 1 : 0);
						if ((byte)num4 != 0)
						{
							pair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E* ptr = (pair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E*)(*(long*)(&obj2) + 32);
							vector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E* ptr2 = (vector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E*)((ulong)(nint)ptr + 16uL);
							ulong source = (ulong)(*(long*)((ulong)(nint)ptr2 + 8uL) - *(long*)ptr2 >> 3);
							long[] array = new long[CheckedCasts.Cast_003Cint_002Cunsigned_0020__int64_003E(source)];
							ulong* ptr3 = (ulong*)(*(ulong*)ptr2);
							Marshal.Copy((IntPtr)ptr3, array, 0, array.Length);
							pair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E* ptr4 = (pair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E*)(*(long*)(&obj2) + 32);
							Guid key = global::_003CModule_003E.Microsoft_002ECeres_002ESearchCore_002EGraphServer_002EFromGUID(*(_GUID*)ptr4);
							dictionary[key] = array;
							global::_003CModule_003E.std_002E_Tree_unchecked_const_iterator_003Cstd_003A_003A_Tree_val_003Cstd_003A_003A_Tree_simple_types_003Cstd_003A_003Apair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E_0020_003E_0020_003E_002Cstd_003A_003A_Iterator_base0_003E_002E_002B_002B((_Tree_unchecked_const_iterator_003Cstd_003A_003A_Tree_val_003Cstd_003A_003A_Tree_simple_types_003Cstd_003A_003Apair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E_0020_003E_0020_003E_002Cstd_003A_003A_Iterator_base0_003E*)(&obj2));
							continue;
						}
						break;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003C_GUID_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_002Cstd_003A_003Aless_003C_GUID_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003C_GUID_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_002Cstd_003A_003Aless_003C_GUID_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				try
				{
					global::_003CModule_003E.std_002E_Tree_003Cstd_003A_003A_Tmap_traits_003C_GUID_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_002Cstd_003A_003Aless_003C_GUID_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_Tidy((_Tree_003Cstd_003A_003A_Tmap_traits_003C_GUID_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_002Cstd_003A_003Aless_003C_GUID_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003C_GUID_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_002Cstd_003A_003Aless_003C_GUID_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003C_GUID_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_002Cstd_003A_003Aless_003C_GUID_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				global::_003CModule_003E.std_002E_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003C_GUID_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_002Cstd_003A_003Aless_003C_GUID_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E_002E_007Bdtor_007D((_Tree_comp_alloc_003Cstd_003A_003A_Tmap_traits_003C_GUID_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_002Cstd_003A_003Aless_003C_GUID_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003C_GUID_0020const_0020_002Cstd_003A_003Avector_003Cunsigned_0020__int64_002Cstd_003A_003Aallocator_003Cunsigned_0020__int64_003E_0020_003E_0020_003E_0020_003E_002C0_003E_0020_003E*)(&obj));
			}
			catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
			{
				uint num5 = 0u;
				global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
				try
				{
					try
					{
						throw new GraphServerException(_instance_id + ": std::exception");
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
		}
		catch
		{
			//try-fault
			((IDisposable)marshalContext).Dispose();
			throw;
		}
		((IDisposable)marshalContext).Dispose();
		return dictionary;
	}

	public unsafe long GetSizeEstimate()
	{
		//IL_0008: Expected I8, but got I
		//IL_0078: Expected I, but got I8
		//IL_002f: Expected I, but got I8
		//IL_003f: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		plugin* plugin = get_plugin();
		try
		{
			return (long)global::_003CModule_003E.graph_002Eplugin_002Eget_size_estimate(plugin);
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new GraphServerException(_instance_id + ": std::exception");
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

	public byte[] GetSeedingSnapshot(string path)
	{
		ManagedAsserts.Verify<ArgumentNullException>(path != null, "path");
		return null;
	}

	public unsafe byte[] GetSeedingSnapshot([MarshalAs(UnmanagedType.U1)] bool forBackup)
	{
		//IL_0008: Expected I8, but got I
		//IL_00fc: Expected I, but got I8
		//IL_00b3: Expected I, but got I8
		//IL_00c3: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		//IL_002a: Expected I, but got I8
		//IL_004c: Expected I, but got I8
		//IL_0057: Expected I, but got I8
		//IL_009b: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		plugin* plugin = get_plugin();
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cgraph_seeding_model_003A_003Aiseeding_snapshot_003E shared_ptr_003Cgraph_seeding_model_003A_003Aiseeding_snapshot_003E);
			global::_003CModule_003E.graph_002Eplugin_002Eget_seeding_snapshot(plugin, &shared_ptr_003Cgraph_seeding_model_003A_003Aiseeding_snapshot_003E, forBackup);
			byte[] array;
			try
			{
				iseeding_snapshot* ptr = (iseeding_snapshot*)(*(ulong*)(&shared_ptr_003Cgraph_seeding_model_003A_003Aiseeding_snapshot_003E));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
				global::_003CModule_003E.graph_seeding_model_002Epacker_002Epack(&byte_buffer, (iserializable*)(*(ulong*)(&shared_ptr_003Cgraph_seeding_model_003A_003Aiseeding_snapshot_003E)));
				try
				{
					ulong num2 = System.Runtime.CompilerServices.Unsafe.As<byte_buffer, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref byte_buffer, 40));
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cgraph_seeding_model_003A_003Aiseeding_snapshot_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cgraph_seeding_model_003A_003Aiseeding_snapshot_003E_002E_007Bdtor_007D), &shared_ptr_003Cgraph_seeding_model_003A_003Aiseeding_snapshot_003E);
				throw;
			}
			if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cgraph_seeding_model_003A_003Aiseeding_snapshot_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cgraph_seeding_model_003A_003Aiseeding_snapshot_003E, 8)) != 0L)
			{
				global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cgraph_seeding_model_003A_003Aiseeding_snapshot_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cgraph_seeding_model_003A_003Aiseeding_snapshot_003E, 8)));
			}
			return array;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
		{
			uint num3 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new GraphServerException(_instance_id + ": std::exception");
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

	public unsafe long ReleaseSeedingSnapshot(long sid)
	{
		//IL_000b: Expected I8, but got I
		//IL_00a8: Expected I, but got I8
		//IL_005d: Expected I, but got I8
		//IL_006e: Expected I, but got I8
		MarshalContext marshalContext = null;
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		if (!CheckedCasts.TryCast_003C__int64_002C__int64_003E(sid))
		{
			ManagedAsserts.VerifyArgumentRange(condition: false, "sid", sid, "Failed to convert 'sid' to 'int64_t'.");
		}
		MarshalContext marshalContext2 = new MarshalContext();
		byte b = 0;
		try
		{
			marshalContext = marshalContext2;
			plugin* plugin = get_plugin();
			try
			{
				long result;
				try
				{
					result = (long)global::_003CModule_003E.graph_002Eplugin_002Erelease_seeding_snapshot(plugin, sid);
				}
				catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
				{
					uint num2 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
					try
					{
						try
						{
							throw new GraphServerException(_instance_id + ": std::exception");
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

	public void InjectMemberIssueIntoGraphServer(int code, string message, int severity)
	{
		if (_seeding_requested != null)
		{
			_seeding_requested(code, message, severity);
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
		//IL_0011: Expected I8, but got I
		//IL_001f: Expected I, but got I8
		//IL_0263: Expected I, but got I8
		//IL_0218: Expected I, but got I8
		//IL_0229: Expected I, but got I8
		//IL_002e: Expected I, but got I8
		//IL_005d: Expected I, but got I8
		//IL_0186: Expected I, but got I8
		MarshalContext marshalContext = null;
		string text = null;
		string text2 = null;
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		Monitor.Enter(_path);
		plugin* ptr = null;
		try
		{
			ptr = _plugin;
			_plugin = null;
			while (_references > 0)
			{
				Monitor.Wait(_path);
			}
			plugin* ptr2 = ptr;
			plugin* ptr3 = ptr;
			if (ptr != null)
			{
				void* ptr4 = global::_003CModule_003E.graph_002Eplugin_002E__delDtor(ptr, 1u);
			}
			else
			{
				void* ptr4 = null;
			}
			MarshalContext marshalContext2 = new MarshalContext();
			try
			{
				marshalContext = marshalContext2;
				text = _path;
				marshal_context mc = marshalContext.mc;
				char* ptr5 = marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text, mc._clean_up_list);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj);
				global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bctor_007D(&obj, ptr5);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj2);
				try
				{
					global::_003CModule_003E.fs_002Eutil_002Ewstring_to_string(&obj2, &obj);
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
						global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_Tidy_deallocate(&obj);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002E_String_alloc_003Cstd_003A_003A_String_base_types_003Cwchar_t_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
						throw;
					}
					text2 = _instance_id;
					marshal_context mc2 = marshalContext.mc;
					char* ptr6 = marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text2, mc2._clean_up_list);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E obj3);
					global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bctor_007D(&obj3, ptr6);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E obj4);
					try
					{
						global::_003CModule_003E.fs_002Eutil_002Ewstring_to_string(&obj4, &obj3);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), &obj3);
						throw;
					}
					try
					{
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
						plugin* ptr7 = (plugin*)global::_003CModule_003E.@new(136uL);
						plugin* ptr10;
						try
						{
							if (ptr7 != null)
							{
								System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Clogging_003A_003Aconfig_003E shared_ptr_003Clogging_003A_003Aconfig_003E);
								shared_ptr_003Clogging_003A_003Aconfig_003E* ptr8 = &shared_ptr_003Clogging_003A_003Aconfig_003E;
								level level = (level)2;
								bool flag = false;
								level level2 = (level)2;
								bool flag2 = true;
								level level3 = (level)2;
								bool flag3 = true;
								System.Runtime.CompilerServices.Unsafe.SkipInit(out pair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E obj5);
								*(sbyte*)(&obj5) = 0;
								System.Runtime.CompilerServices.Unsafe.As<pair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 4)) = 2;
								System.Runtime.CompilerServices.Unsafe.SkipInit(out pair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E obj6);
								*(sbyte*)(&obj6) = 1;
								System.Runtime.CompilerServices.Unsafe.As<pair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj6, 4)) = 2;
								System.Runtime.CompilerServices.Unsafe.SkipInit(out pair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E obj7);
								*(sbyte*)(&obj7) = 1;
								System.Runtime.CompilerServices.Unsafe.As<pair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 4)) = 2;
								shared_ptr_003Clogging_003A_003Aconfig_003E* ptr9 = global::_003CModule_003E.std_002Emake_shared_003Cclass_0020logging_003A_003Aconfig_002Cstruct_0020std_003A_003Apair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E_002Cstruct_0020std_003A_003Apair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E_002Cstruct_0020std_003A_003Apair_003Cbool_002Cenum_0020logging_003A_003Alevels_003A_003Alevel_003E_0020_003E(&shared_ptr_003Clogging_003A_003Aconfig_003E, &obj7, &obj6, &obj5);
								ptr10 = global::_003CModule_003E.graph_002Eplugin_002E_007Bctor_007D(ptr7, &obj2, &obj4, ptr9);
							}
							else
							{
								ptr10 = null;
							}
							plugin* ptr11 = ptr10;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.delete(ptr7);
							throw;
						}
						_plugin = ptr10;
						bool flag4 = true;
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
				((IDisposable)marshalContext).Dispose();
				throw;
			}
			((IDisposable)marshalContext).Dispose();
			return true;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new GraphServerException(_instance_id + ": std::exception");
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
			if (ptr != null)
			{
				global::_003CModule_003E.graph_002Eplugin_002E_007Bdtor_007D(ptr);
				global::_003CModule_003E.delete(ptr);
			}
			Monitor.Exit(_path);
		}
		return false;
	}

	private unsafe plugin* get_plugin()
	{
		Monitor.Enter(_path);
		try
		{
			plugin* plugin = _plugin;
			if (plugin != null)
			{
				_references++;
				return plugin;
			}
			throw new InvalidOperationException("GraphServer Plugin not Initialized");
		}
		finally
		{
			Monitor.Exit(_path);
		}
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
