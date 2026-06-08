using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Ceres.SearchCore.FastServer.Operations;
using fl.io;
using fl.util;
using fs;
using std;

namespace Microsoft.Ceres.SearchCore.FastServer;

public unsafe class Indexer(Plugin plugin, indexer_impl* idx) : IIndexer
{
	private Plugin _plugin = plugin;

	private unsafe indexer_impl* _idx = idx;

	private Recorder _recorder;

	private unsafe void _007EIndexer()
	{
		global::_003CModule_003E.fs_002Eindexer_impl_002Edestroy(idx);
		plugin.SubRef();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe virtual bool ProcessDocument(List<byte[]> docBuffers)
	{
		//Discarded unreachable code: IL_02a7
		//IL_000d: Expected I8, but got I
		//IL_012c: Expected I, but got I8
		//IL_00f3: Expected I, but got I8
		//IL_0103: Expected I, but got I8
		//IL_017b: Expected I, but got I8
		//IL_0142: Expected I, but got I8
		//IL_0152: Expected I, but got I8
		//IL_0288: Expected I, but got I8
		//IL_023e: Expected I, but got I8
		//IL_01f6: Expected I, but got I8
		//IL_0206: Expected I, but got I8
		//IL_00b8: Expected I, but got I8
		//IL_00b8: Expected I, but got I8
		//IL_00db: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		byte condition = ((docBuffers != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition != 0, "docBuffers");
		long docid = -1L;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_0020_003E_0020_003E obj);
		*(long*)(&obj) = 0L;
		System.Runtime.CompilerServices.Unsafe.As<vector_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj, 8)) = 0L;
		System.Runtime.CompilerServices.Unsafe.As<vector_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj, 16)) = 0L;
		byte b = 0;
		try
		{
			List<byte[]>.Enumerator enumerator = docBuffers.GetEnumerator();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_0020_003E_0020_003E obj2);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out shared_ptr_003Cdocument_model_003A_003Aidocument_003E shared_ptr_003Cdocument_model_003A_003Aidocument_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num3);
			while (enumerator.MoveNext())
			{
				byte[] current = enumerator.Current;
				MarshalContext marshalContext2 = new MarshalContext();
				try
				{
					marshalContext = marshalContext2;
					marshalContext.Add_003Cfl_003A_003Autil_003A_003Abyte_buffer_002Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E(&byte_buffer, current);
					try
					{
						*(long*)(&obj2) = 0L;
						System.Runtime.CompilerServices.Unsafe.As<vector_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8)) = 0L;
						System.Runtime.CompilerServices.Unsafe.As<vector_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_0020_003E_0020_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 16)) = 0L;
						try
						{
							try
							{
								global::_003CModule_003E.document_model_002Epacker_002Eunpack_document(&shared_ptr_003Cdocument_model_003A_003Aidocument_003E, (input_stream*)((ref *(_003F*)(*(int*)(*(long*)(&byte_buffer) + 12))) + (ref *(_003F*)(&byte_buffer))));
								try
								{
									global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_0020_003E_0020_003E_002Eemplace_back_003Cclass_0020std_003A_003Ashared_ptr_003Cclass_0020document_model_003A_003Aidocument_003E_0020const_0020_0026_003E(&obj, &shared_ptr_003Cdocument_model_003A_003Aidocument_003E);
									docid = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long>)(*(ulong*)(*(long*)(*(ulong*)(&shared_ptr_003Cdocument_model_003A_003Aidocument_003E)) + 80)))((nint)(*(long*)(&shared_ptr_003Cdocument_model_003A_003Aidocument_003E)));
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cdocument_model_003A_003Aidocument_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cdocument_model_003A_003Aidocument_003E_002E_007Bdtor_007D), &shared_ptr_003Cdocument_model_003A_003Aidocument_003E);
									throw;
								}
								if (System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cdocument_model_003A_003Aidocument_003E, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cdocument_model_003A_003Aidocument_003E, 8)) != 0L)
								{
									global::_003CModule_003E.std_002E_Ref_count_base_002E_Decref((_Ref_count_base*)System.Runtime.CompilerServices.Unsafe.As<shared_ptr_003Cdocument_model_003A_003Aidocument_003E, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref shared_ptr_003Cdocument_model_003A_003Aidocument_003E, 8)));
								}
							}
							catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAUversion_error_0040cheetah_0040_0040_00408), 8, null) != 0)
							{
								num3 = 0u;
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
								num3 = 0u;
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
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
							throw;
						}
						global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_0020_003E_0020_003E_002E_Tidy(&obj2);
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
			}
			if (_recorder != null)
			{
				_recorder.LogDoc(new Doc(docBuffers), docid);
			}
			if (idx != null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
				try
				{
					iindexer* ptr = (iindexer*)(*(ulong*)global::_003CModule_003E.fs_002Eindexer_impl_002Eget(idx));
					bool result = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, vector_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_0020_003E_0020_003E*, byte>)(*(ulong*)(*(long*)ptr + 8)))((nint)ptr, &obj) != 0;
					b = 1;
					global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_0020_003E_0020_003E_002E_Tidy(&obj);
					return result;
				}
				catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
				{
					num3 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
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
						global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num3);
					}
				}
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
			}
			throw;
		}
		global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cdocument_model_003A_003Aidocument_003E_0020_003E_0020_003E_002E_Tidy(&obj);
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public virtual bool ProcessDocument(byte[] docBuffer)
	{
		List<byte[]> list = new List<byte[]>(1);
		list.Add(docBuffer);
		return ProcessDocument(list);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe virtual bool PrepareGeneration()
	{
		//IL_0008: Expected I8, but got I
		//IL_00a9: Expected I, but got I8
		//IL_0060: Expected I, but got I8
		//IL_0039: Expected I, but got I8
		//IL_0039: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		if (_recorder != null)
		{
			_recorder.LogPrepareGeneration(new PrepareGeneration());
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			long num2 = *(long*)global::_003CModule_003E.fs_002Eindexer_impl_002Eget(idx);
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)num2 + 24)))((nint)num2) != 0;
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
		return false;
	}

	public unsafe virtual void CommitGeneration(long genid)
	{
		//IL_000d: Expected I8, but got I
		//IL_00e0: Expected I, but got I8
		//IL_0096: Expected I, but got I8
		//IL_00fa: Expected I, but got I8
		//IL_0051: Expected I, but got I8
		//IL_0070: Expected I, but got I8
		MarshalContext marshalContext = null;
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		if (_recorder != null)
		{
			_recorder.LogCommitGeneration(new CommitGeneration(genid));
		}
		MarshalContext marshalContext2 = new MarshalContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E obj);
		try
		{
			marshalContext = marshalContext2;
			marshalContext.Add_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002C__int64_003E(&obj, genid);
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E obj2);
					id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E* pThis = &obj2;
					*(long*)(&obj2) = *(long*)(&obj);
					iindexer* ptr;
					try
					{
						ptr = (iindexer*)(*(ulong*)global::_003CModule_003E.fs_002Eindexer_impl_002Eget(idx));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), pThis);
						throw;
					}
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(*(ulong*)(*(long*)ptr + 32)))((nint)ptr, &obj2);
				}
				catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
				{
					uint num3 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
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
						global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num3);
					}
				}
				finally
				{
					global::_003CModule_003E.fs_002Eindexer_impl_002Edestroy(idx);
					idx = null;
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), &obj);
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

	public virtual PartInfo[] Commit(long genid)
	{
		if (!PrepareGeneration())
		{
			throw new FastServerException(plugin.InstanceId() + ": PrepareGeneration failed");
		}
		CommitGeneration(genid);
		return plugin.Checkpoint(genid);
	}

	public unsafe virtual void DeleteIdentifiers(long[] list)
	{
		//IL_0008: Expected I8, but got I
		//IL_0105: Expected I, but got I8
		//IL_00bc: Expected I, but got I8
		//IL_0037: Expected I, but got I8
		//IL_0060: Expected I, but got I8
		//IL_007f: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		byte condition = ((list != null) ? ((byte)1) : ((byte)0));
		ManagedAsserts.Verify<ArgumentNullException>(condition != 0, "list");
		System.Runtime.CompilerServices.Unsafe.SkipInit(out exception* ex);
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E obj);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out allocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E obj2);
			global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_007Bctor_007D(&obj, CheckedCasts.Cast_003Cunsigned_0020__int64_002Cint_003E(list.Length), &obj2);
			try
			{
				IntPtr destination = (IntPtr)(void*)(*(ulong*)(&obj));
				Marshal.Copy(list, 0, destination, list.Length);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E obj3);
				vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E* pThis = &obj3;
				vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E* ptr = global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_007Bctor_007D(&obj3, &obj);
				iindexer* ptr2;
				try
				{
					ptr2 = (iindexer*)(*(ulong*)global::_003CModule_003E.fs_002Eindexer_impl_002Eget(idx));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_007Bdtor_007D), pThis);
					throw;
				}
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E*, void>)(*(ulong*)(*(long*)ptr2 + 48)))((nint)ptr2, ptr);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_002Cstd_003A_003Aallocator_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Aextid_tag_003E_0020_003E_0020_003E_002E_Tidy(&obj);
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVexception_0040std_0040_0040_00408), 9, &ex) != 0)
		{
			uint num2 = 0u;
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

	public virtual void SetRecorder(Recorder br)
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
