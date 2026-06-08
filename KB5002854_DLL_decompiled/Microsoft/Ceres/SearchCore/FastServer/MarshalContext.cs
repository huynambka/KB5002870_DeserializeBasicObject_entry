using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Microsoft.Ceres.SearchCore.FastServer.IndexDump;
using fl.util;
using fs;
using fs.config;
using msclr.interop;
using std;

namespace Microsoft.Ceres.SearchCore.FastServer;

internal sealed class MarshalContext : IDisposable
{
	internal readonly marshal_context mc;

	internal List<GCHandle> pinners;

	public MarshalContext()
	{
		marshal_context marshal_context = new marshal_context();
		try
		{
			mc = marshal_context;
			base._002Ector();
			pinners = new List<GCHandle>();
			return;
		}
		catch
		{
			//try-fault
			((IDisposable)mc).Dispose();
			throw;
		}
	}

	private void _007EMarshalContext()
	{
		List<GCHandle>.Enumerator enumerator = pinners.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				enumerator.Current.Free();
			}
			while (enumerator.MoveNext());
		}
		pinners.Clear();
	}

	public unsafe byte_buffer* Add_003Cfl_003A_003Autil_003A_003Abyte_buffer_002Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E(byte_buffer* P_0, byte[] source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cfl_003A_003Autil_003A_003Abyte_buffer_002Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E.Add(P_0, this, source);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), P_0);
			}
			throw;
		}
	}

	public unsafe id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E* Add_003Cfs_003A_003Aid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002C__int64_003E(id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E* P_0, long source)
	{
		uint num = 0u;
		try
		{
			try
			{
				*(ulong*)P_0 = CheckedCasts.Cast_003Cunsigned_0020__int64_002C__int64_003E(source);
				num = 2u;
				num = 0u;
			}
			catch
			{
				//try-fault
				if ((num & 2) != 0)
				{
					num &= 0xFFFFFFFDu;
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), P_0);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E*, void>)(&global::_003CModule_003E.fs_002Eid_t_003Cunsigned_0020__int64_002Cfs_003A_003Agenid_tag_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}

	[HandleProcessCorruptedStateExceptions]
	protected void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			try
			{
				_007EMarshalContext();
				return;
			}
			finally
			{
				((IDisposable)mc).Dispose();
			}
		}
		base.Finalize();
	}

	public sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}

	public unsafe basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E* P_0, string source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E.Add(P_0, this, source);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}

	public uint Add_003Cunsigned_0020int_002C__int64_003E(long source)
	{
		return CheckedCasts.Cast_003Cunsigned_0020int_002C__int64_003E(source);
	}

	public uint Add_003Cunsigned_0020long_002Cint_003E(int source)
	{
		return CheckedCasts.Cast_003Cunsigned_0020long_002Cint_003E(source);
	}

	public int Add_003Cint_002Cint_003E(int source)
	{
		return source;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Add_003Cbool_002Cbool_003E([MarshalAs(UnmanagedType.U1)] bool source)
	{
		return source;
	}

	public uint Add_003Cunsigned_0020int_002Cunsigned_0020int_003E(uint source)
	{
		return source;
	}

	public unsafe property* Add_003Cfs_003A_003Aconfig_003A_003Aproperty_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AProperty_0020_005E_003E(property* P_0, Property source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cfs_003A_003Aconfig_003A_003Aproperty_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AProperty_0020_005E_003E.Add(P_0, this, source);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<property*, void>)(&global::_003CModule_003E.fs_002Econfig_002Eproperty_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}

	public unsafe basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E* Add_003Cstd_003A_003Abasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E* P_0, string source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E.Add(P_0, this, source);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cwchar_t_002Cstd_003A_003Achar_traits_003Cwchar_t_003E_002Cstd_003A_003Aallocator_003Cwchar_t_003E_0020_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}

	public unsafe shared_ptr_003Cranking_003A_003Amodel_003E* Add_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003ARankingModel_0020_005E_003E(shared_ptr_003Cranking_003A_003Amodel_003E* P_0, RankingModel source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003ARankingModel_0020_005E_003E.Add(P_0, this, source);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cranking_003A_003Amodel_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cranking_003A_003Amodel_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}

	public unsafe vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E* Add_003Cstd_003A_003Avector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CSystem_003A_003AString_0020_005E_003E_0020_005E_003E(vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E* P_0, IList<string> source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Avector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CSystem_003A_003AString_0020_005E_003E_0020_005E_003E.Add(P_0, this, source);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}

	public unsafe shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E* Add_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003ABooleanOccurencesDumpParameters_0020_005E_003E(shared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E* P_0, BooleanOccurencesDumpParameters source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aboolean_occurences_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003ABooleanOccurencesDumpParameters_0020_005E_003E.Add(P_0, this, source);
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

	public unsafe shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E* Add_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003APositionOccurencesDumpParameters_0020_005E_003E(shared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E* P_0, PositionOccurencesDumpParameters source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aposition_occurences_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003APositionOccurencesDumpParameters_0020_005E_003E.Add(P_0, this, source);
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

	public unsafe shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E* Add_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003ADictionaryDumpParameters_0020_005E_003E(shared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E* P_0, DictionaryDumpParameters source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Adictionary_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003ADictionaryDumpParameters_0020_005E_003E.Add(P_0, this, source);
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

	public unsafe shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E* Add_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003ADocumentSummariesDumpParameters_0020_005E_003E(shared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E* P_0, DocumentSummariesDumpParameters source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Adocument_summaries_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003ADocumentSummariesDumpParameters_0020_005E_003E.Add(P_0, this, source);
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

	public unsafe shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E* Add_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AAttributeVectorsDumpParameters_0020_005E_003E(shared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E* P_0, AttributeVectorsDumpParameters source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aattribute_vectors_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AAttributeVectorsDumpParameters_0020_005E_003E.Add(P_0, this, source);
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

	public unsafe shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E* Add_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AExclusionListDumpParameters_0020_005E_003E(shared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E* P_0, ExclusionListDumpParameters source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aexclusion_list_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AExclusionListDumpParameters_0020_005E_003E.Add(P_0, this, source);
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

	public unsafe shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E* Add_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AIdMapDumpParameters_0020_005E_003E(shared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E* P_0, IdMapDumpParameters source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aid_map_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AIdMapDumpParameters_0020_005E_003E.Add(P_0, this, source);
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

	public unsafe shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E* Add_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AMfsDumpParameters_0020_005E_003E(shared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E* P_0, MfsDumpParameters source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Amfs_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AMfsDumpParameters_0020_005E_003E.Add(P_0, this, source);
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

	public unsafe basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E* Add_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E(basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E* P_0, string source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_002CSystem_003A_003AString_0020_005E_003E.Add(P_0, this, source);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<basic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Ebasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cfl_003A_003Adlls_003A_003Amalloc_allocator_003Cchar_003E_0020_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}

	public unsafe vector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E* Add_003Cstd_003A_003Avector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AProperty_0020_005E_003E_0020_005E_003E(vector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E* P_0, IList<Property> source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Avector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AProperty_0020_005E_003E_0020_005E_003E.Add(P_0, this, source);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cfs_003A_003Aconfig_003A_003Aproperty_002Cstd_003A_003Aallocator_003Cfs_003A_003Aconfig_003A_003Aproperty_003E_0020_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}

	public unsafe vector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E* Add_003Cstd_003A_003Avector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003ARankingModel_0020_005E_003E_0020_005E_003E(vector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E* P_0, IList<RankingModel> source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Avector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003ARankingModel_0020_005E_003E_0020_005E_003E.Add(P_0, this, source);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<vector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Evector_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Ashared_ptr_003Cranking_003A_003Amodel_003E_0020_003E_0020_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}

	public unsafe map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E* Add_003Cstd_003A_003Amap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003ADictionary_003CSystem_003A_003AString_0020_005E_002CSystem_003A_003AString_0020_005E_003E_0020_005E_003E(map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E* P_0, Dictionary<string, string> source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Amap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002CSystem_003A_003ACollections_003A_003AGeneric_003A_003ADictionary_003CSystem_003A_003AString_0020_005E_002CSystem_003A_003AString_0020_005E_003E_0020_005E_003E.Add(P_0, this, source);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<map_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.std_002Emap_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_002Cstd_003A_003Aless_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_002Cstd_003A_003Aallocator_003Cstd_003A_003Apair_003Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020const_0020_002Cstd_003A_003Abasic_string_003Cchar_002Cstd_003A_003Achar_traits_003Cchar_003E_002Cstd_003A_003Aallocator_003Cchar_003E_0020_003E_0020_003E_0020_003E_0020_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}

	public unsafe char* Add_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_003E(string source)
	{
		string text = source;
		marshal_context marshal_context = mc;
		return marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text, marshal_context._clean_up_list);
	}

	public ulong Add_003Cunsigned_0020__int64_002C__int64_003E(long source)
	{
		return CheckedCasts.Cast_003Cunsigned_0020__int64_002C__int64_003E(source);
	}

	public double Add_003Cdouble_002Cdouble_003E(double source)
	{
		return source;
	}

	public long Add_003C__int64_002C__int64_003E(long source)
	{
		return source;
	}

	public unsafe shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E* Add_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AIndexDumpParameters_0020_005E_003E(shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E* P_0, IndexDumpParameters source)
	{
		uint num = 0u;
		MarshalContextHelper_003Cstd_003A_003Ashared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E_002CMicrosoft_003A_003ACeres_003A_003ASearchCore_003A_003AFastServer_003A_003AIndexDump_003A_003AIndexDumpParameters_0020_005E_003E.Add(P_0, this, source);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<shared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E*, void>)(&global::_003CModule_003E.std_002Eshared_ptr_003Cfs_003A_003Adump_003A_003Aindex_dump_parameters_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}
}
