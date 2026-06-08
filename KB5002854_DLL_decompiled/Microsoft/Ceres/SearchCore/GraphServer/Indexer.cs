using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Ceres.SearchCore.GraphServer.Operations;
using fl.io;
using fl.util;
using graph;
using kvs;
using std;

namespace Microsoft.Ceres.SearchCore.GraphServer;

public unsafe class Indexer(Plugin plugin, indexer_impl* idx) : IDisposable
{
	private Plugin _plugin = plugin;

	private unsafe indexer_impl* _idx = idx;

	private Recorder _recorder;

	private unsafe void _007EIndexer()
	{
		//IL_0019: Expected I, but got I8
		indexer_impl* idx = idx;
		if (idx != null)
		{
			ulong num = *(ulong*)((ulong)(nint)idx + 8uL);
			if (num != 0L)
			{
				global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)num);
			}
			global::_003CModule_003E.delete(idx);
		}
		plugin.SubRef();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool ProcessDocument(byte[] docBuffer)
	{
		//Discarded unreachable code: IL_026e, IL_0270, IL_0273
		//IL_000d: Expected I8, but got I
		//IL_00dc: Expected I, but got I8
		//IL_00a3: Expected I, but got I8
		//IL_00b3: Expected I, but got I8
		//IL_012b: Expected I, but got I8
		//IL_00f2: Expected I, but got I8
		//IL_0102: Expected I, but got I8
		//IL_0215: Expected I, but got I8
		//IL_01c7: Expected I, but got I8
		//IL_01d7: Expected I, but got I8
		//IL_0153: Expected I, but got I8
		//IL_0153: Expected I, but got I8
		//IL_023f: Expected I, but got I8
		//IL_0172: Expected I, but got I8
		//IL_0182: Expected I, but got I8
		//IL_0198: Expected I, but got I8
		//IL_008b: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		byte condition = ((docBuffer != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition != 0, "docBuffer");
		MarshalContext marshalContext2 = new MarshalContext();
		byte b = 0;
		try
		{
			marshalContext = marshalContext2;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
			marshalContext.Add_003Cfl_003A_003Autil_003A_003Abyte_buffer_002Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E(&byte_buffer, docBuffer);
			byte b2 = 0;
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Ckey_value_model_003A_003Airecord_003E shared_ptr_003Ckey_value_model_003A_003Airecord_003E);
				*(long*)(&shared_ptr_003Ckey_value_model_003A_003Airecord_003E) = 0L;
				System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Ckey_value_model_003A_003Airecord_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Ckey_value_model_003A_003Airecord_003E, 8)) = 0L;
				byte b3 = 0;
				try
				{
					try
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Ckey_value_model_003A_003Airecord_003E shared_ptr_003Ckey_value_model_003A_003Airecord_003E2);
						shared_ptr_003Ckey_value_model_003A_003Airecord_003E* right = global::_003CModule_003E.key_value_model_002Epacker_002Eunpack_record(&shared_ptr_003Ckey_value_model_003A_003Airecord_003E2, (input_stream*)((ref *(_003F*)(*(int*)(*(long*)(&byte_buffer) + 12))) + (ref *(_003F*)(&byte_buffer))));
						try
						{
							global::_003CModule_003E.std_002Eshared_ptr_003Ckey_value_model_003A_003Airecord_003E_002E_003D(&shared_ptr_003Ckey_value_model_003A_003Airecord_003E, right);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Ckey_value_model_003A_003Airecord_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Ckey_value_model_003A_003Airecord_003E_002E_007Bdtor_007D), &shared_ptr_003Ckey_value_model_003A_003Airecord_003E2);
							throw;
						}
						if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Ckey_value_model_003A_003Airecord_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Ckey_value_model_003A_003Airecord_003E2, 8)) != 0L)
						{
							global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Ckey_value_model_003A_003Airecord_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Ckey_value_model_003A_003Airecord_003E2, 8)));
						}
					}
					catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAUversion_error_0040cheetah_0040_0040_00408), 8, null) != 0)
					{
						uint num3 = 0u;
						global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
						try
						{
							try
							{
								throw new ArgumentException();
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
					catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAUread_error_0040cheetah_0040_0040_00408), 8, null) != 0)
					{
						uint num3 = 0u;
						global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
						try
						{
							try
							{
								throw new ArgumentException();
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
					if (_recorder != null)
					{
						_recorder.LogDoc(new Doc(docBuffer), ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Ckey_value_model_003A_003Airecord_003E)) + 112)))((nint)(*(long*)(&shared_ptr_003Ckey_value_model_003A_003Airecord_003E))));
					}
					if (idx != null)
					{
						try
						{
							indexer_impl* idx = idx;
							iindexer* ptr = (iindexer*)(*(ulong*)idx);
							bool result = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, shared_ptr_003Ckey_value_model_003A_003Airecord_003E*, byte>)(*(ulong*)(*(long*)ptr + 8)))((nint)ptr, &shared_ptr_003Ckey_value_model_003A_003Airecord_003E) != 0;
							b3 = 1;
							if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Ckey_value_model_003A_003Airecord_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Ckey_value_model_003A_003Airecord_003E, 8)) != 0L)
							{
								global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Ckey_value_model_003A_003Airecord_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Ckey_value_model_003A_003Airecord_003E, 8)));
								b2 = 1;
							}
							global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
							b = 1;
							((IDisposable)marshalContext).Dispose();
							return result;
						}
						catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
						{
							uint num3 = 0u;
							global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
							try
							{
								try
								{
									throw new GraphServerException(plugin.InstanceId() + ": std::exception");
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
					}
				}
				catch
				{
					//try-fault
					if (b3 == 0)
					{
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Ckey_value_model_003A_003Airecord_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Ckey_value_model_003A_003Airecord_003E_002E_007Bdtor_007D), &shared_ptr_003Ckey_value_model_003A_003Airecord_003E);
					}
					throw;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Ckey_value_model_003A_003Airecord_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Ckey_value_model_003A_003Airecord_003E, 8)) != 0L)
				{
					global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Ckey_value_model_003A_003Airecord_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Ckey_value_model_003A_003Airecord_003E, 8)));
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
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool PrepareGeneration()
	{
		//IL_0008: Expected I8, but got I
		//IL_00a5: Expected I, but got I8
		//IL_005f: Expected I, but got I8
		//IL_010a: Expected I, but got I8
		//IL_00bc: Expected I, but got I8
		//IL_00cc: Expected I, but got I8
		//IL_0073: Expected I, but got I8
		//IL_0034: Expected I, but got I8
		//IL_0034: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		if (_recorder != null)
		{
			_recorder.LogPrepareGeneration(new PrepareGeneration());
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out consistency_exception* ptr);
		try
		{
			long idx = *(long*)idx;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)idx + 16)))((nint)idx) != 0;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVconsistency_exception_0040kvs_0040_0040_00408), 9, &ptr) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					Plugin plugin = plugin;
					consistency_exception* intPtr = ptr;
					plugin.InjectMemberIssueIntoGraphServer(0, global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cclass_0020System_003A_003AString_0020_005E_003E(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, sbyte*>)(*(ulong*)(*(long*)intPtr + 8)))((nint)intPtr)), 0);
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
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new GraphServerException(plugin.InstanceId() + ": std::exception");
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

	public unsafe void CommitGeneration(long genid)
	{
		//IL_000d: Expected I8, but got I
		//IL_00e0: Expected I, but got I8
		//IL_009b: Expected I, but got I8
		//IL_0145: Expected I, but got I8
		//IL_00f7: Expected I, but got I8
		//IL_0107: Expected I, but got I8
		//IL_00b0: Expected I, but got I8
		//IL_0176: Expected I, but got I8
		//IL_0168: Expected I, but got I8
		//IL_0051: Expected I, but got I8
		//IL_0072: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		if (_recorder != null)
		{
			_recorder.LogCommitGeneration(new CommitGeneration(genid));
		}
		MarshalContext marshalContext2 = new MarshalContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_003E obj);
		try
		{
			marshalContext = marshalContext2;
			marshalContext.Add_003Ckvs_003A_003Aid_t_003Cunsigned_0020__int64_003E_002C__int64_003E(&obj, genid);
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out consistency_exception* ptr2);
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_003E obj2);
					id_t_003Cunsigned_0020__int64_003E* pThis = &obj2;
					*(long*)(&obj2) = *(long*)(&obj);
					iindexer* ptr;
					try
					{
						indexer_impl* idx = idx;
						ptr = (iindexer*)(*(ulong*)idx);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_003E*, void>)(&global::_003CModule_003E.kvs_002Eid_t_003Cunsigned_0020__int64_003E_002E_007Bdtor_007D), pThis);
						throw;
					}
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, id_t_003Cunsigned_0020__int64_003E*, void>)(*(ulong*)(*(long*)ptr + 24)))((nint)ptr, &obj2);
				}
				catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVconsistency_exception_0040kvs_0040_0040_00408), 9, &ptr2) != 0)
				{
					uint num3 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
					try
					{
						try
						{
							Plugin plugin = plugin;
							consistency_exception* intPtr = ptr2;
							plugin.InjectMemberIssueIntoGraphServer(0, global::_003CModule_003E.msclr_002Einterop_002Emarshal_as_003Cclass_0020System_003A_003AString_0020_005E_003E(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, sbyte*>)(*(ulong*)(*(long*)intPtr + 8)))((nint)intPtr)), 0);
							goto end_IL_009c;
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
						end_IL_009c:;
					}
					finally
					{
						global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num3);
					}
				}
				catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
				{
					uint num3 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
					try
					{
						try
						{
							throw new GraphServerException(plugin.InstanceId() + ": std::exception");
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
					indexer_impl* idx2 = idx;
					if (idx2 != null)
					{
						ulong num4 = *(ulong*)((ulong)(nint)idx2 + 8uL);
						if (num4 != 0L)
						{
							global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)num4);
						}
						global::_003CModule_003E.delete(idx2);
					}
					idx = null;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_003E*, void>)(&global::_003CModule_003E.kvs_002Eid_t_003Cunsigned_0020__int64_003E_002E_007Bdtor_007D), &obj);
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
		try
		{
			try
			{
				return;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_003E*, void>)(&global::_003CModule_003E.kvs_002Eid_t_003Cunsigned_0020__int64_003E_002E_007Bdtor_007D), &obj);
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

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Commit(long genid)
	{
		if (!PrepareGeneration())
		{
			return false;
		}
		CommitGeneration(genid);
		return plugin.Checkpoint(genid);
	}

	public unsafe void DeleteIdentifiers(long[] list)
	{
		//IL_0008: Expected I8, but got I
		//IL_0080: Expected I, but got I8
		//IL_0032: Expected I, but got I8
		//IL_0042: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		byte condition = ((list != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition != 0, "list");
		try
		{
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new GraphServerException(plugin.InstanceId() + ": std::exception");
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

	public void SetRecorder(Recorder br)
	{
		_recorder = br;
	}

	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007EIndexer();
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
