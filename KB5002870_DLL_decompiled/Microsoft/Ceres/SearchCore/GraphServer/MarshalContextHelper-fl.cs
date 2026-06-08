using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using fl.util;

namespace Microsoft.Ceres.SearchCore.GraphServer;

internal static class MarshalContextHelper_003Cfl_003A_003Autil_003A_003Abyte_buffer_002Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E
{
	public unsafe static byte_buffer* Add(byte_buffer* P_0, MarshalContext owner, byte[] source)
	{
		//IL_000a: Expected I8, but got I
		//IL_007a: Expected I, but got I8
		//IL_0039: Expected I, but got I8
		//IL_0039: Expected I, but got I8
		//IL_0049: Expected I, but got I8
		uint num = 0u;
		long num2 = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		GCHandle item = GCHandle.Alloc(source, GCHandleType.Pinned);
		try
		{
			try
			{
				owner.pinners.Add(item);
			}
			catch when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				uint exceptionCode = (uint)Marshal.GetExceptionCode();
				return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
			}).Invoke())
			{
				uint num3 = 0u;
				global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num2);
				try
				{
					try
					{
						item.Free();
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
					global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num2, (int)num3);
				}
			}
			IntPtr intPtr = item.AddrOfPinnedObject();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out byte_buffer byte_buffer);
			byte_buffer* ptr = global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E_007Bctor_007D(&byte_buffer, CheckedCasts.Cast_003Cunsigned_0020__int64_002C__int64_003E(source.LongLength), intPtr.ToPointer(), false, 1);
			try
			{
				global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E_007Bctor_007D(P_0, ptr, 1);
				num = 1u;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<byte_buffer*, void>)(&global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor), &byte_buffer);
				throw;
			}
			global::_003CModule_003E.fl_002Eutil_002Ebyte_buffer_002E__vbaseDtor(&byte_buffer);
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
}
