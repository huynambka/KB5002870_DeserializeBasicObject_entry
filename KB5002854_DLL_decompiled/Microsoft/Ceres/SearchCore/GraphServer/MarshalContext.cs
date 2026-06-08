using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using fl.util;
using kvs;
using msclr.interop;
using std;

namespace Microsoft.Ceres.SearchCore.GraphServer;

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

	public unsafe id_t_003Cunsigned_0020__int64_003E* Add_003Ckvs_003A_003Aid_t_003Cunsigned_0020__int64_003E_002C__int64_003E(id_t_003Cunsigned_0020__int64_003E* P_0, long source)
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_003E*, void>)(&global::_003CModule_003E.kvs_002Eid_t_003Cunsigned_0020__int64_003E_002E_007Bdtor_007D), P_0);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<id_t_003Cunsigned_0020__int64_003E*, void>)(&global::_003CModule_003E.kvs_002Eid_t_003Cunsigned_0020__int64_003E_002E_007Bdtor_007D), P_0);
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

	public long Add_003C__int64_002C__int64_003E(long source)
	{
		return source;
	}
}
