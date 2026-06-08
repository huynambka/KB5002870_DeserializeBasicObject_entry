using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace msclr.interop;

internal class marshal_context : IDisposable
{
	public class internal_marshaler_003CSystem_003A_003AString_0020_005E_002Cchar_0020const_0020_002A_002C0_003E
	{
		public unsafe static string marshal_as(sbyte** _from, LinkedList<object> _clean_up_list)
		{
			//IL_0028: Expected I, but got I8
			ulong num = *(ulong*)_from;
			if (num == 0L)
			{
				return null;
			}
			long num2 = (long)num;
			long num3 = num2;
			if (*(bool*)num2)
			{
				do
				{
					num3++;
				}
				while (*(bool*)num3);
			}
			ulong count = (ulong)(num3 - num2);
			return global::_003CModule_003E.msclr_002Einterop_002Edetails_002EInternalAnsiToStringHelper((sbyte*)num, count);
		}
	}

	public class internal_marshaler_003Cchar_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E
	{
		public unsafe static sbyte* marshal_as(string* _from, LinkedList<object> _clean_up_list)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out sbyte* result);
			context_node_003Cchar_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_003E value = new context_node_003Cchar_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_003E(&result, *_from);
			_clean_up_list.AddLast(value);
			return result;
		}
	}

	public class internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E
	{
		public unsafe static char* marshal_as(string* _from, LinkedList<object> _clean_up_list)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out char* result);
			context_node_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_003E value = new context_node_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_003E(&result, *_from);
			_clean_up_list.AddLast(value);
			return result;
		}
	}

	internal readonly LinkedList<object> _clean_up_list = new LinkedList<object>();

	public unsafe string marshal_as_003CSystem_003A_003AString_0020_005E_003E(sbyte* _from)
	{
		//IL_001a: Expected I8, but got I
		//IL_0012: Expected I, but got I8
		if (_from == null)
		{
			return null;
		}
		sbyte* ptr = _from;
		if (*_from != 0)
		{
			do
			{
				ptr = (sbyte*)((ulong)(nint)ptr + 1uL);
			}
			while (*ptr != 0);
		}
		long count = (nint)(ptr - (nuint)_from);
		return global::_003CModule_003E.msclr_002Einterop_002Edetails_002EInternalAnsiToStringHelper(_from, (ulong)count);
	}

	public unsafe sbyte* marshal_as_003Cchar_0020const_0020_002A_002CSystem_003A_003AString_003E(string _from)
	{
		return internal_marshaler_003Cchar_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&_from, _clean_up_list);
	}

	private void _007Emarshal_context()
	{
		LinkedList<object>.Enumerator enumerator = _clean_up_list.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return;
		}
		do
		{
			if (enumerator.Current is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		while (enumerator.MoveNext());
	}

	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007Emarshal_context();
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

	public unsafe char* marshal_as_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_003E(string _from)
	{
		return internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&_from, _clean_up_list);
	}
}
